using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

// Invoked through the connected Editor. This authoring tool stays outside Assets.
public static class DeathNativeAuthoring
{
    const string Folder = "docs/Runner/DeathAnimation/";
    const string Source = "Assets/Runner/Characters/SharedMotion/Falling Back Death.fbx";
    const string ClipName = "Falling Back Death";
    static readonly string[] Controllers =
    {
        "Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller",
        "Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller"
    };

    static AnimatorController Graph(string path) =>
        AssetDatabase.LoadAssetAtPath<AnimatorController>(path);

    static AnimatorState State(AnimatorController controller, string name) =>
        controller.layers[0].stateMachine.states.Select(child => child.state).Single(state => state.name == name);

    static object Transition(AnimatorStateTransition transition) => new
    {
        destination = transition.destinationState ? transition.destinationState.name : "",
        transition.hasExitTime, transition.exitTime, transition.hasFixedDuration,
        transition.duration, transition.canTransitionToSelf,
        conditions = transition.conditions.Select(condition => new
        {
            mode = condition.mode.ToString(), condition.parameter, condition.threshold
        }).ToArray()
    };

    static object MotionInfo(Motion motion)
    {
        if (motion is AnimationClip clip)
            return new
            {
                clip.name, path = AssetDatabase.GetAssetPath(clip), clip.length,
                clip.frameRate, clip.isLooping, clip.humanMotion
            };
        if (motion is BlendTree tree)
            return new
            {
                tree.name, path = AssetDatabase.GetAssetPath(tree), tree.blendParameter,
                children = tree.children.Select(child => new
                {
                    motion = MotionInfo(child.motion), child.threshold, child.timeScale
                }).ToArray()
            };
        return null;
    }

    static GameObject RoutePrefab(string name) =>
        AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaUI/Resources/Routes/" + name + ".prefab");

    static D3GameController GamePrefab() => RoutePrefab("Infinity").GetComponentInChildren<D3GameController>(true);

    static int FailureDelay(string route) =>
        RoutePrefab(route).GetComponentInChildren<D3GameAttribute>(true).TimeToShowTheWindowDeath;

    static object Describe()
    {
        var game = GamePrefab();
        return new
        {
            scene = SceneManager.GetActiveScene().path,
            sceneDirty = SceneManager.GetActiveScene().isDirty,
            failureDelays = new[] { "Infinity", "NoEnemy", "Levels1", "Levels2", "Levels3" }
                .Select(route => new { route, seconds = FailureDelay(route) }).ToArray(),
            graphs = Controllers.Select(path =>
            {
                var controller = Graph(path);
                var machine = controller.layers[0].stateMachine;
                return new
                {
                    path, guid = AssetDatabase.AssetPathToGUID(path),
                    parameters = controller.parameters.Select(parameter => new
                    {
                        parameter.name, type = parameter.type.ToString(),
                        parameter.defaultBool, parameter.defaultFloat, parameter.defaultInt
                    }).ToArray(),
                    defaultState = machine.defaultState.name,
                    anyState = machine.anyStateTransitions.Select(Transition).ToArray(),
                    states = machine.states.Select(child => child.state).Select(state => new
                    {
                        state.name, state.speed, state.speedParameter, state.speedParameterActive,
                        state.iKOnFeet, state.writeDefaultValues,
                        motion = MotionInfo(state.motion), transitions = state.transitions.Select(Transition).ToArray()
                    }).ToArray()
                };
            }).ToArray(),
            roster = game.playerPref.Select((player, id) =>
            {
                var animator = player.GetComponent<D3AnimationManager>().m_Animator;
                return new
                {
                    id, player.Name, prefab = AssetDatabase.GetAssetPath(player.gameObject),
                    controller = AssetDatabase.GetAssetPath(animator.runtimeAnimatorController),
                    avatar = AssetDatabase.GetAssetPath(animator.avatar),
                    valid = animator.avatar.isValid, human = animator.isHuman, animator.applyRootMotion
                };
            }).ToArray(),
            obstacles = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/3D Runner Engine/Prefabs/Item" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => new { path, item = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<D3Item>() })
                .Where(entry => entry.item && entry.item.decreaseLife > 0)
                .Select(entry => new { entry.path, type = entry.item.typeItem.ToString(), entry.item.decreaseLife })
                .ToArray()
        };
    }

    static void Write(string filename, object value) =>
        File.WriteAllText(Folder + filename, JsonConvert.SerializeObject(value, Formatting.Indented));

    public static object Before()
    {
        var result = Describe();
        Write("NativeBefore.json", result);
        return new { recorded = "NativeBefore.json", roster = GamePrefab().playerPref.Count };
    }

    public static object VisualRoots()
    {
        var roots = GamePrefab().playerPref.Select(player =>
        {
            var root = player.transform;
            var animator = player.GetComponent<D3AnimationManager>().m_Animator;
            var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            Transform Top(Transform bone)
            {
                while (bone.parent && bone.parent != root && bone != root) bone = bone.parent;
                return bone;
            }
            var skins = player.GetComponentsInChildren<SkinnedMeshRenderer>(false)
                .Where(renderer => renderer.enabled && renderer.sharedMesh).ToArray();
            return new
            {
                character = player.Name, hips = hips.name, skeletonRoot = Top(hips).name,
                skins = skins.Select(skin => new
                {
                    skin = skin.name, rendererRoot = Top(skin.transform).name,
                    boneRoots = skin.bones.Where(bone => bone).Select(bone => Top(bone).name).Distinct().ToArray(),
                    outsideHips = skin.bones.Where(bone => bone && bone != hips && !bone.IsChildOf(hips)).Select(bone => bone.name).Distinct().ToArray()
                }).ToArray()
            };
        }).ToArray();
        Write("VisualRoots.json", roots);
        return roots;
    }

    public static object RouteBindings()
    {
        var expected = Clip();
        var routes = new[] { "Infinity", "NoEnemy", "Levels1", "Levels2", "Levels3" }.Select(route =>
        {
            var game = RoutePrefab(route).GetComponentInChildren<D3GameController>(true);
            return new
            {
                route, failureDelay = FailureDelay(route),
                players = game.playerPref.Select(player =>
                {
                    var manager = player.GetComponent<D3AnimationManager>();
                    var animator = manager.m_Animator;
                    var graph = animator.runtimeAnimatorController as AnimatorController;
                    var curve = new SerializedObject(manager).FindProperty("deathGroundCorrection").animationCurveValue;
                    return new
                    {
                        character = player.Name, prefab = AssetDatabase.GetAssetPath(player.gameObject),
                        controller = AssetDatabase.GetAssetPath(graph), avatarValid = animator.avatar.isValid,
                        animator.applyRootMotion, deathMotion = State(graph, "Dead").motion == expected,
                        groundCurveKeys = curve.length
                    };
                }).ToArray()
            };
        }).ToArray();
        Write("RouteBindings.json", routes);
        bool verified = routes.All(route => route.failureDelay == 1 && route.players.Length == 8 &&
            route.players.All(player => player.avatarValid && !player.applyRootMotion && player.deathMotion && player.groundCurveKeys == 79));
        if (!verified) throw new InvalidOperationException("Unexpected saved route/roster impact binding.");
        return new { routes = routes.Length, bindings = routes.Sum(route => route.players.Length), verified };
    }

    // Import only the supplied motion. FBX bytes remain as provided.
    public static object Import()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Import from Edit Mode.");
        AssetDatabase.ImportAsset(Source, ImportAssetOptions.ForceSynchronousImport);
        var importer = (ModelImporter)AssetImporter.GetAtPath(Source);
        importer.importAnimation = true;
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.importCameras = false;
        importer.importLights = false;
        importer.SaveAndReimport();
        importer = (ModelImporter)AssetImporter.GetAtPath(Source);
        var config = importer.defaultClipAnimations.Single();
        config.name = ClipName;
        config.loopTime = false;
        config.loopPose = false;
        // The world owner retains its existing half-metre impact setback.
        // Bake authored root motion into the pose so the capsule cannot move
        // under animation control, retaining the actual backwards collapse.
        config.lockRootRotation = true;
        config.lockRootPositionXZ = true;
        config.lockRootHeightY = true;
        config.keepOriginalOrientation = true;
        config.keepOriginalPositionXZ = true;
        config.keepOriginalPositionY = true;
        config.heightFromFeet = false;
        importer.clipAnimations = new[] { config };
        importer.SaveAndReimport();
        var clip = Clip();
        var avatar = AssetDatabase.LoadAllAssetsAtPath(Source).OfType<Avatar>().Single();
        if (!clip.humanMotion || !avatar.isValid || !avatar.isHuman || clip.isLooping)
            throw new InvalidOperationException("Expected a valid non-looping Humanoid source take.");
        var result = new
        {
            source = Source, guid = AssetDatabase.AssetPathToGUID(Source), clip.name, clip.length,
            clip.frameRate, clip.humanMotion, clip.isLooping, avatar = avatar.name,
            config.firstFrame, config.lastFrame, config.takeName, config.lockRootHeightY,
            config.lockRootPositionXZ, config.lockRootRotation
        };
        Write("SourceImport.json", result);
        return result;
    }

    static AnimationClip Clip() =>
        AssetDatabase.LoadAllAssetsAtPath(Source).OfType<AnimationClip>().Single(clip => clip.name == ClipName);

    public static object Measure() => SampleRetarget(false);
    public static object Calibrate() => SampleRetarget(true);

    static object SampleRetarget(bool authorCurves)
    {
        var clip = Clip();
        var scene = EditorSceneManager.NewPreviewScene();
        var rows = new List<object>();
        var profiles = new Dictionary<string, AnimationCurve>();
        var summaries = new List<object>();
        try
        {
            foreach (var prefab in GamePrefab().playerPref)
            {
                var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, scene);
                var animator = player.GetComponent<D3AnimationManager>().m_Animator;
                var skins = player.GetComponentsInChildren<SkinnedMeshRenderer>(false)
                    .Where(renderer => renderer.enabled && renderer.sharedMesh).ToArray();
                if (skins.Length == 0) throw new InvalidOperationException("No dressed character skin for " + prefab.Name);
                var mesh = new Mesh();
                var graph = PlayableGraph.Create("Falling impact retarget measurement");
                var curve = new AnimationCurve();
                try
                {
                    graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                    var playable = AnimationClipPlayable.Create(graph, clip);
                    playable.SetApplyFootIK(false);
                    var output = AnimationPlayableOutput.Create(graph, "Humanoid", animator);
                    output.SetSourcePlayable(playable);
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    graph.Play();
                    float lowest = float.PositiveInfinity;
                    float highestCorrection = 0;
                    int frameCount = Mathf.RoundToInt(clip.length * clip.frameRate);
                    for (int frame = 0; frame <= frameCount; frame += authorCurves ? 1 : 3)
                    {
                        float time = Mathf.Min(clip.length, frame / clip.frameRate);
                        playable.SetTime(time);
                        graph.Evaluate(0);
                        var bounds = SkinBounds(player, skins, mesh);
                        float lift = Mathf.Max(0, -.025f - bounds.min.y);
                        lowest = Mathf.Min(lowest, bounds.min.y);
                        highestCorrection = Mathf.Max(highestCorrection, lift);
                        if (authorCurves)
                        {
                            // Ground calibration follows the actual skin, including
                            // different head/hand/foot sizes, over the complete take.
                            curve.AddKey(time / clip.length, lift);
                        }
                        var head = player.transform.InverseTransformPoint(animator.GetBoneTransform(HumanBodyBones.Head).position);
                        var hips = player.transform.InverseTransformPoint(animator.GetBoneTransform(HumanBodyBones.Hips).position);
                        rows.Add(new
                        {
                            character = prefab.Name, frame, time, headY = head.y, headZ = head.z,
                            hipY = hips.y, hipZ = hips.z, minY = bounds.min.y, minZ = bounds.min.z, maxZ = bounds.max.z,
                            floorCorrection = lift
                        });
                    }
                    if (authorCurves)
                    {
                        for (int i = 0; i < curve.length; i++)
                        {
                            AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
                            AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
                        }
                        string path = AssetDatabase.GetAssetPath(prefab.gameObject);
                        profiles.Add(path, curve);
                        summaries.Add(new { character = prefab.Name, path, samples = curve.length, skinCount = skins.Length, lowest, highestCorrection });
                    }
                }
                finally
                {
                    graph.Destroy();
                    UnityEngine.Object.DestroyImmediate(mesh);
                    UnityEngine.Object.DestroyImmediate(player);
                }
            }
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }

        if (authorCurves)
        {
            foreach (var profile in profiles)
            {
                var root = PrefabUtility.LoadPrefabContents(profile.Key);
                try
                {
                    var serialized = new SerializedObject(root.GetComponent<D3AnimationManager>());
                    serialized.FindProperty("deathGroundCorrection").animationCurveValue = profile.Value;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    PrefabUtility.SaveAsPrefabAsset(root, profile.Key);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            Write("Calibrations.json", summaries);
            Write("CalibrationSamples.json", rows);
        }
        else Write("RetargetSamples.json", rows);
        return new { samples = rows.Count, calibrated = profiles.Count };
    }

    static Bounds SkinBounds(GameObject player, SkinnedMeshRenderer[] skins, Mesh mesh)
    {
        var bounds = new Bounds();
        bool first = true;
        foreach (var skin in skins)
        {
            skin.BakeMesh(mesh);
            var matrix = player.transform.worldToLocalMatrix * skin.transform.localToWorldMatrix;
            foreach (var position in mesh.vertices)
            {
                var vertex = matrix.MultiplyPoint3x4(position);
                if (first) { bounds = new Bounds(vertex, Vector3.zero); first = false; }
                else bounds.Encapsulate(vertex);
            }
        }
        return bounds;
    }

    public static object Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Save Animator assets from Edit Mode.");
        var clip = Clip();
        var graphs = Controllers.Select(Graph).ToArray();
        var states = graphs.Select(graph => State(graph, "Dead")).ToArray();
        if (states.Any(state => !state))
            throw new InvalidOperationException("Missing existing Dead state.");
        // The source's principal fall lands at about 1.2 seconds, with a
        // short settling movement and a long terminal hold afterwards. At
        // 1.7x the body finishes falling within the original feedback window.
        // The rest of the clip can settle beneath the existing results UI.
        float window = FailureDelay("Infinity");
        if (window <= 0)
            throw new InvalidOperationException("Expected a positive existing failure presentation delay.");
        foreach (var state in states)
        {
            Undo.RecordObject(state, "Install falling impact animation");
            state.motion = clip;
            state.speed = 1.70f / window;
            state.speedParameterActive = false;
            state.iKOnFeet = false;
            EditorUtility.SetDirty(state);
        }
        foreach (var graph in graphs)
        {
            EditorUtility.SetDirty(graph);
            AssetDatabase.SaveAssetIfDirty(graph);
        }
        var result = Describe();
        Write("NativeAfter.json", result);
        return new { clip = clip.name, clip.length, window, speed = states[0].speed };
    }
}
