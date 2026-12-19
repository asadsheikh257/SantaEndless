using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SantaEndless.UI;
using SantaEndless.Gifts;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Runs only in the connected Editor against the isolated test profile.
// Places existing hazards/pickups in the live lane so the actual collision
// and item logic, rather than an Animator call or health assignment, is tested.
public static class DeathPlayChecks
{
    const string Folder = "docs/Runner/DeathAnimation/";
    const string Marker = "Temp/DeathAnimationQA/OwnerProfile.active";
    static readonly int Dead = Animator.StringToHash("Dead");
    static readonly List<object> checks = new List<object>();
    static readonly List<object> samples = new List<object>();
    static SantaGameUI Game => Object.FindAnyObjectByType<SantaGameUI>();
    static SantaMainUI Main => Object.FindAnyObjectByType<SantaMainUI>();
    static D3Controller Player => D3Controller.instace;
    static Animator Anim => Player.GetComponent<D3AnimationManager>().m_Animator;
    static D3GameAttribute Attributes => D3GameAttribute.gameAttribute;
    static string Panel => Object.FindAnyObjectByType<SantaScreen>()?.CurrentPanel;
    static string suite;
    static Film film;

    static void Safe()
    {
        if (!Application.isPlaying || !File.Exists(Marker))
            throw new InvalidOperationException("Live isolated test profile required.");
    }

    static void Write(string name, object value) =>
        File.WriteAllText(Folder + name, JsonConvert.SerializeObject(value, Formatting.Indented));

    static void Check(bool passed, string description, object observed = null)
    {
        checks.Add(new { passed, description, frame = Time.frameCount, panel = Panel, observed });
        Write(suite + "-Checks.json", checks);
        if (!passed) throw new Exception(description + " (panel " + Panel + ")");
    }

    static async Task Frame()
    {
        await Awaitable.NextFrameAsync();
        await Awaitable.EndOfFrameAsync();
        film?.Capture();
    }

    static async Task Wait(Func<bool> condition, float seconds = 35)
    {
        double until = Time.realtimeSinceStartupAsDouble + seconds;
        while (!condition())
        {
            if (Time.realtimeSinceStartupAsDouble > until) throw new TimeoutException("Wait at " + Panel);
            await Frame();
        }
    }

    static async Task Home()
    {
        if (Game) Game.Command("home");
        await Wait(() => Main && Main.Ready && !SantaFlow.Busy);
        var gifts = Main.GetComponent<GiftHome>();
        if (gifts && gifts.Showing) gifts.skip.onClick.Invoke();
        Main.Command("home");
        await Wait(() => Panel == "HomePanel");
    }

    static async Task Portrait()
    {
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var assembly = typeof(EditorWindow).Assembly;
        var viewType = assembly.GetType("UnityEditor.GameView");
        var view = Resources.FindObjectsOfTypeAll(viewType).Cast<EditorWindow>().First();
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var sizes = sizesType.GetProperty("instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy).GetValue(null);
        var group = sizesType.GetProperty("currentGroup", flags).GetValue(sizes);
        var groupType = group.GetType();
        int count = (int)groupType.GetMethod("GetTotalCount", flags).Invoke(group, null);
        for (int i = 0; i < count; i++)
        {
            var size = groupType.GetMethod("GetGameViewSize", flags).Invoke(group, new object[] { i });
            if ((int)size.GetType().GetProperty("width", flags).GetValue(size) != 720 ||
                (int)size.GetType().GetProperty("height", flags).GetValue(size) != 1280) continue;
            viewType.GetProperty("selectedSizeIndex", flags).SetValue(view, i);
            view.Repaint();
            await Wait(() => Screen.width == 720 && Screen.height == 1280, 15);
            return;
        }
        throw new Exception("Expected existing 720x1280 Game view.");
    }

    static async Task Run(int id, float speed = 7f)
    {
        await Home();
        // Set only the isolated profile's selection. The actual route loads
        // the production catalog prefab and existing root Animator.
        D3GameData.SaveLife(50);
        D3GameData.SaveBestScore(999999);
        D3GameData.SaveHoveBoard(8);
        PlayerPrefs.SetInt("SelectPlayer", id);
        Main.shop.selectPlayer = id;
        Main.Refresh();
        UnityEngine.Random.InitState(12345);
        Main.Command("play");
        await Wait(() => Game && Game.Ready && !SantaFlow.Busy && Panel == "GameplayHUD");
        await Wait(() => Player && Game.gui.AutoRun && Attributes.isPlaying && !Attributes.pause && Player.ColActivate);
        await Wait(() => Player.characterController.isGrounded && !Anim.IsInTransition(0));
        Attributes.speed = speed; // existing production range, test fixture only
        await Frame();
        Check(D3GameController.instace.selectPlayer == id && Attributes.life == 1 &&
            !Anim.applyRootMotion && !Anim.GetBool("IsDead"), "Production running spawn " + id,
            new { character = Player.Name, controller = Anim.runtimeAnimatorController.name, speed = Attributes.speed });
    }

    static string SourceName(D3Item item)
    {
        var prefabs = D3PatternSystem.instance.item_Pref;
        return item.name.StartsWith("Item", StringComparison.Ordinal) && item.itemID > 0 && item.itemID <= prefabs.Count
            ? prefabs[item.itemID - 1].name : item.name;
    }

    static D3Item Stage(string name, D3Item.TypeItem kind, bool allowOriginalPrefab = false, float? approachDistance = null)
    {
        var candidates = Game.World.GetComponentsInChildren<D3Item>(true)
            .Where(candidate => candidate.typeItem == kind && SourceName(candidate).StartsWith(name, StringComparison.OrdinalIgnoreCase) &&
                candidate.gameObject.activeInHierarchy && candidate.TryGetComponent<Collider>(out var collider) &&
                collider.enabled && collider.isTrigger).ToArray();
        // An unused pooled object can be reserved by chunk generation again
        // before the high-speed player reaches it. Prefer an owned, upcoming
        // instance. For a named hazard with no owned instance, stage its exact
        // original prefab in the test scene instead of racing the free list.
        var item = candidates.Where(candidate => candidate.itemActive &&
                candidate.transform.position.z > Player.transform.position.z + 3f &&
                candidate.name.StartsWith("Item[", StringComparison.Ordinal))
            .OrderBy(candidate => candidate.transform.position.z).FirstOrDefault();
        string origin = "live route pool";
        if (!item && allowOriginalPrefab)
        {
            string path = "Assets/3D Runner Engine/Prefabs/Item/" + name + ".prefab";
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (original)
            {
                item = Object.Instantiate(original, Game.World.transform).GetComponent<D3Item>();
                origin = "original local prefab staged in Play Mode";
            }
        }
        if (!item)
            item = candidates.OrderBy(candidate => candidate.itemActive ? 1 : 0)
                .ThenBy(candidate => candidate.name.StartsWith("Item[", StringComparison.Ordinal) ? 0 : 1)
                .ThenByDescending(candidate => Mathf.Abs(candidate.transform.position.z - Player.transform.position.z)).FirstOrDefault();
        if (!item) throw new Exception("No real local collider for " + name + " (" + kind + ")");
        bool wasActive = item.itemActive;
        item.itemActive = true;
        item.useAbsorb = false;
        item.statusPlay = true;
        item.ShowMesh();
        var collider = item.GetComponent<Collider>();
        var root = Player.transform.position;
        // Preserve prefab's collider, height and mesh. Place it on the road
        // ahead of the live capsule, with the near face visible before hit.
        item.transform.position = new Vector3(item.transform.position.x, 0f, item.transform.position.z);
        Physics.SyncTransforms();
        Vector3 center = collider.bounds.center;
        float ahead = approachDistance ?? Mathf.Max(1.3f, Attributes.speed * .16f);
        item.transform.position += new Vector3(root.x - center.x, 0f, root.z + ahead + collider.bounds.extents.z - center.z);
        Physics.SyncTransforms();
        // The production chunk already started active moving items. Do not
        // introduce a second movement coroutine by staging such an instance.
        if (kind == D3Item.TypeItem.Moving_Obstacle && (!wasActive || origin != "live route pool"))
            item.UseMovingItem();
        Check(item.itemActive && collider.CompareTag("Item") && collider.enabled && collider.isTrigger,
            "Actual staged " + name, new { origin, item = item.name, prefab = SourceName(item), type = kind.ToString(),
                item.decreaseLife, item.speedMove, root = root.ToString("F3"), center = collider.bounds.center.ToString("F3"), collider = collider.GetType().Name });
        return item;
    }

    static void Shot(string name)
    {
        Directory.CreateDirectory(Folder + "Screenshots");
        var texture = ScreenCapture.CaptureScreenshotAsTexture();
        try
        {
            File.WriteAllBytes(Folder + "Screenshots/" + name + ".png", texture.EncodeToPNG());
        }
        finally { Object.Destroy(texture); }
    }

    static void Side(string name)
    {
        var original = D3CameraFollow.instace.GetComponent<Camera>();
        if (!original) original = Camera.main;
        var go = new GameObject("Temporary impact inspection camera");
        var camera = go.AddComponent<Camera>();
        var target = new RenderTexture(768, 768, 24);
        var previous = RenderTexture.active;
        var image = new Texture2D(768, 768, TextureFormat.RGB24, false);
        try
        {
            camera.CopyFrom(original);
            camera.enabled = false;
            camera.targetTexture = target;
            camera.fieldOfView = 43;
            var root = Player.transform.position;
            camera.transform.position = root + new Vector3(2.65f, .52f, -.50f);
            camera.transform.LookAt(root + new Vector3(0, .32f, -.47f));
            camera.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 768, 768), 0, 0, false);
            Directory.CreateDirectory(Folder + "Screenshots");
            File.WriteAllBytes(Folder + "Screenshots/" + name + "-Side.png", image.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            camera.targetTexture = null;
            target.Release();
            Object.Destroy(target);
            Object.Destroy(image);
            Object.Destroy(go);
        }
    }

    static float LowestSkin(Mesh mesh, SkinnedMeshRenderer[] skins)
    {
        float minimum = float.PositiveInfinity;
        foreach (var skin in skins)
        {
            skin.BakeMesh(mesh);
            foreach (var vertex in mesh.vertices)
                minimum = Mathf.Min(minimum, skin.transform.TransformPoint(vertex).y);
        }
        return minimum;
    }

    static async Task Hit(string tag, string name, D3Item.TypeItem kind, bool record = false, bool revive = false,
        bool allowOriginalPrefab = false, float? groundFloor = null)
    {
        var player = Player;
        var root = player.transform;
        var capsule = player.characterController;
        float originalHeight = capsule.height;
        float originalRadius = capsule.radius;
        int originalLives = D3GameData.LoadLife();
        float floor = groundFloor ?? root.position.y - .03f;
        string character = player.Name;
        var skin = player.GetComponentsInChildren<SkinnedMeshRenderer>(false)
            .Where(renderer => renderer.enabled && renderer.sharedMesh).ToArray();
        var baked = new Mesh();
        int clock = Time.captureFramerate;
        Time.captureFramerate = 30;
        try
        {
            if (record) film = new Film(tag);
            // The airborne fixture needs to meet the actual vehicle before
            // the normal jump clears its height.
            var item = Stage(name, kind, allowOriginalPrefab, groundFloor.HasValue ? .45f : (float?)null);
            var collider = item.GetComponent<Collider>();
            await Wait(() => Attributes.life <= 0, 5);
            float hitTime = Time.time;
            Vector3 impactRoot = root.position;
            float impactHazardZ = item.transform.position.z;
            float impactDistance = Attributes.distance;
            float colliderDistance = Vector3.Distance(collider.ClosestPoint(capsule.bounds.center), capsule.bounds.center);
            float tolerance = capsule.height * .5f + (Attributes.speed + Mathf.Max(0, item.speedMove)) * Time.deltaTime + .1f;
            Check(item.decreaseLife == 1 && !item.statusPlay && colliderDistance <= tolerance,
                "Real health-consuming contact " + tag,
                new { item = item.name, Attributes.life, impactDistance, colliderDistance, tolerance });
            if (groundFloor.HasValue)
                Check(impactRoot.y - floor > .15f, "Actual collider hit while above road", new { height = impactRoot.y - floor });
            await Wait(() => Anim.GetCurrentAnimatorStateInfo(0).shortNameHash == Dead ||
                (Anim.IsInTransition(0) && Anim.GetNextAnimatorStateInfo(0).shortNameHash == Dead), 2);
            float maximumPhase = 0, lowest = float.PositiveInfinity, phaseAtFail = 0;
            float failureTime = -1, lowestHead = float.PositiveInfinity, lowestHealth = Attributes.life;
            float chaserSeparation = -1;
            bool capturedMid = false, capturedFloor = false, sawClip = false, sawFail = false;
            while (Time.time - hitTime < 1.75f)
            {
                await Frame();
                lowestHealth = Mathf.Min(lowestHealth, Attributes.life);
                var state = Anim.GetCurrentAnimatorStateInfo(0);
                var next = Anim.IsInTransition(0) ? Anim.GetNextAnimatorStateInfo(0) : state;
                if (state.shortNameHash == Dead)
                {
                    sawClip |= Anim.GetCurrentAnimatorClipInfo(0).Any(info => info.clip && info.clip.name == "Falling Back Death");
                    float phase = Mathf.Clamp01(state.normalizedTime);
                    maximumPhase = Mathf.Max(maximumPhase, phase);
                    float surface = LowestSkin(baked, skin) - floor;
                    float head = Anim.GetBoneTransform(HumanBodyBones.Head).position.y - floor;
                    if (phase > .12f) lowest = Mathf.Min(lowest, surface);
                    lowestHead = Mathf.Min(lowestHead, head);
                    samples.Add(new { tag, character, unityFrame = Time.frameCount, seconds = Time.time - hitTime, phase,
                        panel = Panel, surfaceAboveRoad = surface, headAboveRoad = head, root = root.position.ToString("F3"),
                        Attributes.life, Attributes.distance });
                    if (!capturedMid && phase >= .27f)
                    {
                        Shot(tag + "-Fall");
                        capturedMid = true;
                    }
                    if (!capturedFloor && phase >= .56f)
                    {
                        var officer = D3EnemyController.instance;
                        if (officer && officer.mesh)
                            chaserSeparation = Mathf.Abs(officer.transform.position.x - root.position.x);
                        Shot(tag + "-Landing");
                        if (record || character == "Karen") Side(tag + "-Landing");
                        capturedFloor = true;
                    }
                    if (!sawFail && Panel == "FailPanel")
                    {
                        sawFail = true;
                        phaseAtFail = phase;
                        failureTime = Time.time - hitTime;
                        Shot(tag + "-Failure");
                    }
                }
                else if (next.shortNameHash != Dead && Panel == "FailPanel")
                    throw new Exception("Unexpected animation state during failure " + next.shortNameHash);
            }
            Write(suite + "-Frames.json", samples);
            Check(sawClip && capturedMid && capturedFloor && maximumPhase >= .99f && lowestHead < .4f,
                "Complete non-looping fall on actual rig " + tag,
                new { character, sawClip, maximumPhase, lowestHead, lowestSkinAboveRoad = lowest });
            Check(sawFail && phaseAtFail >= .55f && failureTime >= .9f && failureTime < 1.18f &&
                D3GameData.LoadLife() == originalLives - 1 && Attributes.life == 0 && lowestHealth == 0 &&
                capsule.height == originalHeight && capsule.radius == originalRadius && !Anim.applyRootMotion &&
                Mathf.Abs(root.position.y - impactRoot.y) < .01f && root.position.z <= impactRoot.z + .05f &&
                root.position.z >= impactRoot.z - .55f,
                "Original damage, root setback, collision and fail timing " + tag,
                new { failureTime, phaseAtFail, originalLives, currentLives = D3GameData.LoadLife(), lowestHealth,
                    displacement = (root.position - impactRoot).ToString("F3"), capsule.height, capsule.radius });
            Check(lowest >= -.055f, "Skinned fall remains above the road " + tag,
                new { lowest, reference = floor });
            Check(chaserSeparation < 0 || chaserSeparation >= 1.35f,
                "Officer has cleared the fall sightline " + tag, new { chaserSeparation });
            if (kind == D3Item.TypeItem.Moving_Obstacle)
                Check(Mathf.Abs(item.transform.position.z - impactHazardZ) < .08f,
                    "Lethal moving hazard holds at contact during the visible fall " + tag,
                    new { impactHazardZ, finalHazardZ = item.transform.position.z });
            if (revive)
            {
                float distance = Attributes.distance;
                int lives = D3GameData.LoadLife();
                Game.Command("revive");
                await Wait(() => Panel == "GameplayHUD" && Attributes.life > 0 && !Attributes.pause && Player.ColActivate, 20);
                await Wait(() => !Anim.GetBool("IsDead") && Anim.GetCurrentAnimatorStateInfo(0).shortNameHash != Dead, 5);
                await Wait(() => Attributes.distance > distance + .1f, 5);
                Check(Player == player && D3GameData.LoadLife() == lives - 1 &&
                    Anim.cullingMode == AnimatorCullingMode.CullUpdateTransforms && !Anim.GetBool("IsDead"),
                    "Existing revive restores live running and original Animator settings",
                    new { distance, currentDistance = Attributes.distance, beforeLives = lives, afterLives = D3GameData.LoadLife(), culling = Anim.cullingMode.ToString() });
                Shot(tag + "-Revived");
            }
        }
        finally
        {
            if (film != null) { var current = film; film = null; current.Dispose(); }
            Time.captureFramerate = clock;
            Object.Destroy(baked);
        }
    }

    static void Begin(string label)
    {
        Safe();
        suite = label;
        checks.Clear();
        samples.Clear();
    }

    public static async Task<string> SantaHazards()
    {
        Begin("SantaHazards");
        await Home();
        await Portrait();
        await Run(0);
        Write("InfinityPool.json", Game.World.GetComponentsInChildren<D3Item>(true)
            .Where(item => item.TryGetComponent<Collider>(out _))
            .GroupBy(item => new { name = SourceName(item), type = item.typeItem.ToString(), item.decreaseLife })
            .Select(group => new { group.Key, count = group.Count() }).ToArray());
        await Hit("Santa-Barrier-7", "Barrier", D3Item.TypeItem.Obstacle, true, true);
        // The new game route exercises the saved controller again.
        await Run(0, 12.5f);
        await Hit("Santa-Zombie-12_5", "Zomebie_01", D3Item.TypeItem.Moving_Obstacle, true, allowOriginalPrefab: true);
        await Run(0, 18f);
        await Hit("Santa-MovingVehicle-18", "BusMoving", D3Item.TypeItem.Moving_Obstacle, true, true, allowOriginalPrefab: true);
        await Run(0);
        await Hit("Santa-OverheadBarrier", "Obstacle_Roll", D3Item.TypeItem.Obstacle_Roll, allowOriginalPrefab: true);
        var failed = Game;
        Game.Command("retry");
        await Wait(() => Game && Game != failed && Game.Ready && !SantaFlow.Busy && Panel == "GameplayHUD");
        await Wait(() => Game.gui.AutoRun && Attributes.life == 1 && !Attributes.pause && Player.ColActivate);
        Check(!Anim.GetBool("IsDead") && !Anim.applyRootMotion, "Existing retry starts a fresh playable runner.");
        await Home();
        return "Santa damage routes checked.";
    }

    public static async Task<string> Roster()
    {
        Begin("Roster");
        for (int id = 1; id <= 7; id++)
        {
            await Run(id);
            await Hit(Player.Name + "-Barrier", "Barrier", D3Item.TypeItem.Obstacle);
        }
        await Home();
        return "Seven additional actual playable Humanoid rigs checked.";
    }

    public static async Task<string> AirborneImpact()
    {
        Begin("AirborneImpact");
        await Run(0);
        float floor = Player.transform.position.y - .03f;
        var gui = Game.gui;
        bool keys = gui.KeyInput, touches = gui.TouchInput;
        // Supply the existing direction input for a deterministic real
        // controller jump. Its normal MoveForward and collider perform it.
        try
        {
            gui.KeyInput = gui.TouchInput = false;
            Player.directInput = D3Controller.DirectionInput.Up;
            await Wait(() => Player.transform.position.y - floor > .22f, 3);
        }
        finally
        {
            Player.directInput = D3Controller.DirectionInput.Null;
            gui.KeyInput = keys;
            gui.TouchInput = touches;
        }
        await Hit("Santa-AirborneBus", "Bus", D3Item.TypeItem.Obstacle, allowOriginalPrefab: true, groundFloor: floor);
        await Home();
        return "Airborne collision and grounded visual landing checked.";
    }

    static async Task Protect(string label, Func<bool> remainsProtected)
    {
        var original = Player;
        var item = Stage("Barrier", D3Item.TypeItem.Obstacle, true);
        // HideObj relocates the item rather than clearing itemActive.
        await Wait(() => !item.statusPlay || Attributes.life <= 0, 5);
        Check(Attributes.life > 0 && Player == original && !Anim.GetBool("IsDead") &&
            remainsProtected() && !item.statusPlay && Vector3.Distance(Player.transform.position, item.transform.position) > 20f,
            "Protected collision does not fall: " + label,
            new { health = Attributes.life, Player.IsHoverboard, Player.IsImmortality, Player.isSprint });
    }

    public static async Task<string> Protections()
    {
        Begin("Protections");
        await Run(0);
        Game.Command("board");
        await Wait(() => Player.IsHoverboard, 4);
        await Protect("board", () => !Player.IsHoverboard);
        await Run(0);
        Stage("Item_Shield", D3Item.TypeItem.ItemShield, true);
        await Wait(() => Player.IsImmortality, 5);
        await Protect("shield", () => Player.IsImmortality);
        await Run(0);
        Stage("Item_Sprint", D3Item.TypeItem.ItemSprint, true);
        await Wait(() => Player.isSprint && !Player.IsPowerMounting, 10);
        // During the rocket flight, align a real obstacle with the elevated
        // capsule to exercise the same protected impact path.
        var obstacle = Stage("Barrier", D3Item.TypeItem.Obstacle, true);
        obstacle.transform.position += Vector3.up * Player.transform.position.y;
        Physics.SyncTransforms();
        await Wait(() => !obstacle.statusPlay || Attributes.life <= 0, 6);
        Check(Attributes.life > 0 && Player.isSprint && !Anim.GetBool("IsDead") &&
            !obstacle.statusPlay && Vector3.Distance(Player.transform.position, obstacle.transform.position) > 20f,
            "Protected sprint collision does not fall", new { Attributes.life, Player.isSprint });
        await Home();
        return "Board, shield and rocket protection checked.";
    }

    public static async Task<string> PoliceCatch()
    {
        Begin("PoliceCatch");
        await Run(0);
        await Wait(() => D3EnemyController.instance && D3EnemyController.instance.mesh, 5);
        var officer = D3EnemyController.instance;
        // Exercise the actual pursuit-stage API and contact gate without
        // setting health, IsArrest or either Animator's state from the test.
        for (int i = 0; i < 3; i++)
        {
            officer.Mistake(1);
            float until = Time.time + .60f;
            await Wait(() => Time.time >= until || Attributes.life <= 0, 4);
        }
        await Wait(() => Attributes.life <= 0, 8);
        Check(Player.IsArrest && Anim.GetBool("IsCatch") && !Anim.GetBool("IsDead") &&
            officer.GetComponent<Animator>().GetBool("IsCatch"),
            "Police catch retains its original distinct animation",
            new { Player.IsArrest, playerCatch = Anim.GetBool("IsCatch"), playerDead = Anim.GetBool("IsDead") });
        await Wait(() => Panel == "FailPanel");
        await Home();
        return "Existing pursuit-stage and arrest path checked.";
    }

    sealed class Film : IDisposable
    {
        readonly System.Diagnostics.Process encoder;
        readonly Texture2D texture;
        readonly byte[] rgb;
        readonly StreamWriter trace;
        readonly string name;
        int frames, lastFrame, skipped;
        public Film(string label)
        {
            name = label;
            Directory.CreateDirectory(Folder + "Videos");
            string executable = File.ReadAllText("Temp/DeathAnimationQA/Encoder.txt").Trim();
            string args = "-v error -y -f rawvideo -pixel_format rgb24 -video_size 720x1280 -framerate 30 -i pipe:0 -an " +
                "-vf vflip,scale=out_color_matrix=bt709,format=yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 19 " +
                "-colorspace bt709 -color_trc bt709 -color_primaries bt709 " + Folder + "Videos/" + label + ".mp4";
            encoder = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(executable, args)
                { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true });
            texture = new Texture2D(720, 1280, TextureFormat.RGB24, false);
            rgb = new byte[720 * 1280 * 3];
            trace = new StreamWriter(Folder + "Videos/" + label + ".csv");
            trace.WriteLine("unity_frame,time,panel,health,animation_phase");
        }
        public void Capture()
        {
            if (Time.frameCount == lastFrame) return;
            if (lastFrame > 0) skipped += Mathf.Max(0, Time.frameCount - lastFrame - 1);
            lastFrame = Time.frameCount;
            texture.ReadPixels(new Rect(0, 0, 720, 1280), 0, 0, false);
            texture.GetRawTextureData<byte>().CopyTo(rgb);
            encoder.StandardInput.BaseStream.Write(rgb, 0, rgb.Length);
            trace.WriteLine(FormattableString.Invariant($"{lastFrame},{Time.time},{Panel},{Attributes.life},{Anim.GetCurrentAnimatorStateInfo(0).normalizedTime}"));
            frames++;
        }
        public void Dispose()
        {
            encoder.StandardInput.Close();
            bool closed = encoder.WaitForExit(15000);
            int exit = closed ? encoder.ExitCode : -1;
            trace.Dispose();
            encoder.Dispose();
            Object.Destroy(texture);
            Write("Videos/" + name + "-Metadata.json", new { frames, skipped, fps = 30, width = 720, height = 1280, exit });
            if (exit != 0) throw new Exception("Video encoding failed: " + exit);
        }
    }
}
