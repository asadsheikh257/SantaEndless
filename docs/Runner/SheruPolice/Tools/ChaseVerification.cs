using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SantaEndless.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// Run only within the backed-up Editor profile. These tools are outside Assets.
public static class SheruChaseVerification
{
    const string Evidence="docs/Runner/SheruPolice/Evidence/";
    static SantaMainUI HomeUI=>Object.FindAnyObjectByType<SantaMainUI>();
    static SantaGameUI GameUI=>Object.FindAnyObjectByType<SantaGameUI>();
    static D3Controller Player=>D3Controller.instace;
    static D3GameAttribute Game=>D3GameAttribute.gameAttribute;
    static D3EnemyController Officer=>D3EnemyController.instance;
    static D3GameController World=>D3GameController.instace;
    static void Guard()
    {
        if(!Application.isPlaying || !File.Exists("Temp/SheruPoliceQA/OwnerProfile.active"))
            throw new InvalidOperationException("Isolated owner profile and Play Mode required.");
    }
    static void Save(string file,object data)=>File.WriteAllText(Evidence+file,JsonConvert.SerializeObject(data,Formatting.Indented));
    static async Task Frames(int count)
    {
        for(int i=0;i<count;i++) await Awaitable.NextFrameAsync();
    }
    static async Task Until(Func<bool> condition,double timeout=45)
    {
        double deadline=Time.realtimeSinceStartupAsDouble+timeout;
        while(!condition())
        {
            if(Time.realtimeSinceStartupAsDouble>deadline) throw new TimeoutException("Scene or action did not become ready.");
            await Frames(1);
        }
    }
    static async Task Home()
    {
        Time.captureFramerate=0;
        if(GameUI && !SantaFlow.Busy) SantaFlow.Home();
        await Until(()=>HomeUI && HomeUI.Ready && HomeUI.CurrentPanel=="HomePanel" && !SantaFlow.Busy);
        await Frames(3);
    }
    static async Task Enter(string route,float speed)
    {
        await Home();
        UnityEngine.Random.InitState(12345);
        if(route=="Infinity")
            HomeUI.Command("play");
        else SantaFlow.RequestGame(route);
        await Until(()=>GameUI && GameUI.Ready && GameUI.CurrentPanel=="GameplayHUD" && !SantaFlow.Busy);
        if(!GameUI.gui.AutoRun) GameUI.Command("start");
        await Until(()=>Game && Player && Game.isPlaying && !Game.pause && GameUI.gui.AutoRun && Player.ColActivate);
        bool expect=World.UseEnemyFollower;
        if(expect) await Until(()=>Officer);
        if(speed>0)
        {
            // Isolate the intended running-speed bands without changing assets or real progress.
            World.speedAddEveryDistance=1000000f;
            Game.speed=speed;
            Player.speedMove=speed;
        }
        await Frames(2);
    }
    static async Task SelectSanta()
    {
        await Home();
        var menu=HomeUI;
        if(menu.shop.selectPlayer==0)return;
        menu.Command("characters");
        menu.Command("browse",0);
        menu.Command("confirmCharacter");
        menu.Command("home");
        Check(menu.shop.selectPlayer==0,"Santa selection failed.");
    }
    static void IsolatePursuit(Collider allowed=null,bool clearVisuals=false)
    {
        // Only for the deterministic pursuit measurements. Preserve visual world and use
        // real player movement, but disable hazard/power-up triggers on cloned runtime objects.
        foreach(var item in Object.FindObjectsByType<D3Item>())
        {
            if(item.typeItem==D3Item.TypeItem.Coin) continue;
            var collider=item.GetComponent<Collider>();
            if(collider&&collider!=allowed) collider.enabled=false;
            if(clearVisuals&&collider!=allowed)
                foreach(var renderer in item.GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
        }
    }
    static float Read(string name)
    {
        var field=typeof(D3EnemyController).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);
        return field==null||!Officer?-1:Convert.ToSingle(field.GetValue(Officer));
    }
    static object Sample(float t)
    {
        var e=Officer;
        var camera=World.cameraFol;
        var state=e.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        return new
        {
            t,frame=Time.frameCount,Game.distance,Game.speed,Game.life,
            playerX=Player.transform.position.x,playerZ=Player.transform.position.z,
            officerX=e.transform.position.x,officerZ=e.transform.position.z,
            gap=Read("gap"),target=Read("distance"),stages=Read("hitPlayer"),e.mesh,e.statusPlay,
            cameraX=camera.transform.position.x,cameraY=camera.transform.position.y,
            cameraZ=camera.transform.position.z,cameraDistance=camera.distance,phase=state.normalizedTime,
            animation=state.shortNameHash,arrest=Player.IsArrest,
            pursuit=e.Phase.ToString(),officerSpeed=e.ForwardSpeed,
            cadence=e.GetComponent<Animator>().GetFloat("PursuitCadence"),
            Game.pause,Game.isPlaying,Player.ColActivate,Player.EnableControl,
            actualPlayerSpeed=Player.speedMove,grounded=Player.characterController.isGrounded,
            panel=GameUI.CurrentPanel,GameUI.gui.AutoRun,Player.isSprint,Player.IsSpecial
        };
    }
    static async Task Shot(string file)
    {
        Canvas.ForceUpdateCanvases();
        await Awaitable.EndOfFrameAsync();
        var screenshot=ScreenCapture.CaptureScreenshotAsTexture();
        try{File.WriteAllBytes(Evidence+file+".png",screenshot.EncodeToPNG());}
        finally{Object.Destroy(screenshot);}
    }
    public static async Task<object> Baseline()
    {
        Guard();
        await Enter("Infinity",7f);
        var frames=new List<object>();
        Time.captureFramerate=30;
        try
        {
            for(int i=0;i<420;i++)
            {
                IsolatePursuit();
                await Awaitable.EndOfFrameAsync();
                if(i%15==0) frames.Add(Sample(i/30f));
                if(i==12 || i==210 || i==405) await Shot("Before-"+i);
                if(Game.life<=0) throw new Exception("Unexpected failure during isolated baseline.");
            }
            var result=new {method="Real Infinity movement at 7 m/s with runtime obstacle and power-up triggers disabled for isolation.",
                width=Screen.width,height=Screen.height,frames,finalGap=Read("gap"),visible=Officer.mesh,
                cameraDistance=World.cameraFol.distance};
            Save("BeforePursuit.json",result);
            return new { samples=frames.Count,result.finalGap,result.visible,result.cameraDistance };
        }
        finally { Time.captureFramerate=0; await Home(); }
    }

    public static async Task<object> Observe()
    {
        Guard();
        await SelectSanta();
        await Enter("Infinity",7f);
        var officer=Officer;
        var animator=officer.GetComponent<Animator>();
        var skin=officer.GetComponentInChildren<SkinnedMeshRenderer>();
        if(!animator.isHuman||!animator.avatar.isValid||!skin||skin.sharedMaterial.name!="SheruPolice")
            throw new Exception("Expected live Sheru Humanoid and material.");
        var frames=new List<object>();
        Time.captureFramerate=30;
        try
        {
            D3EnemyController.PursuitPhase last=officer.Phase;
            bool hidden=false,returned=false;
            for(int i=0;i<600;i++)
            {
                IsolatePursuit();
                await Awaitable.EndOfFrameAsync();
                if(i%6==0)frames.Add(Sample(i/30f));
                if(i==12||i==30||i==42)await Shot("After-Opening-"+i);
                if(officer.Phase!=last)
                {
                    await Shot("After-Phase-"+officer.Phase);
                    last=officer.Phase;
                }
                if(!officer.mesh&&!hidden)
                {
                    hidden=true;
                    await Shot("After-Hidden");
                }
                if(hidden&&officer.mesh&&!returned&&officer.CurrentGap<officer.Opening-.04f)
                {
                    returned=true;
                    await Shot("After-Returned");
                }
                if(Game.life<=0)throw new Exception("Unexpected failure in controlled pursuit.");
                if(returned&&officer.Phase==D3EnemyController.PursuitPhase.Near&&i>420)break;
            }
            var result=new {width=Screen.width,height=Screen.height,hidden,returned,frames,
                avatar=animator.avatar.name,skin=skin.name,bones=skin.bones.Length,material=skin.sharedMaterial.name,
                cameraDistance=World.cameraFol.distance,Game.life};
            Save("FinalFraming.json",result);
            if(!hidden||!returned)throw new Exception("Chaser did not leave and return during clean running.");
            return new {hidden,returned,count=frames.Count,result.avatar,result.bones,result.life};
        }
        finally{Time.captureFramerate=0;await Home();}
    }

    static void Check(bool value,string message)
    {
        if(!value)throw new Exception(message);
    }
    static async Task Steps(int frames,Collider allow=null,bool hide=false)
    {
        for(int i=0;i<frames;i++)
        {
            IsolatePursuit(allow,hide);
            await Awaitable.EndOfFrameAsync();
        }
    }
    static async Task PursuitUntil(Func<bool> ready,int frames=900,Collider allow=null)
    {
        for(int i=0;i<frames;i++)
        {
            if(ready())return;
            await Steps(1,allow);
        }
        throw new Exception("Pursuit condition did not arrive in "+frames+" frames.");
    }
    static async Task SetPortrait()
    {
        var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        var assembly=typeof(EditorWindow).Assembly;
        var gameView=assembly.GetType("UnityEditor.GameView");
        var view=Resources.FindObjectsOfTypeAll(gameView).Cast<EditorWindow>().First();
        var sizes=assembly.GetType("UnityEditor.GameViewSizes");
        var singleton=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
        var group=sizes.GetProperty("currentGroup",flags).GetValue(singleton);
        var groupType=group.GetType();
        int count=(int)groupType.GetMethod("GetTotalCount",flags).Invoke(group,null);
        for(int i=0;i<count;i++)
        {
            var size=groupType.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});
            string label=(string)size.GetType().GetProperty("displayText",flags).GetValue(size);
            if(!label.Replace(" ","").Contains("720x1280"))continue;
            gameView.GetProperty("selectedSizeIndex",flags).SetValue(view,i);
            view.Repaint();
            await Until(()=>Screen.width==720&&Screen.height==1280,10);
            return;
        }
        // The original portrait GameView is also valid; never create a new
        // permanent size preset just for this test.
        Check(Screen.height>Screen.width,"Portrait GameView required.");
    }
    static void SnapshotPose(string name,SkinnedMeshRenderer skin,Mesh mesh)
    {
        var preview=new PreviewRenderUtility();
        var go=new GameObject("Live Sheru pose",typeof(MeshFilter),typeof(MeshRenderer));
        preview.AddSingleGO(go);
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=go.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=skin.sharedMaterial;
        go.transform.SetPositionAndRotation(skin.transform.position-Officer.transform.position,skin.transform.rotation);
        go.transform.localScale=mesh.bounds.size.magnitude>.5f?Vector3.one:skin.transform.lossyScale;
        preview.lights[0].intensity=1.3f;
        preview.lights[0].transform.rotation=Quaternion.Euler(35,145,0);
        preview.lights[1].intensity=.8f;
        preview.ambientColor=new Color(.44f,.44f,.44f);
        bool asyncBefore=ShaderUtil.allowAsyncCompilation;
        ShaderUtil.allowAsyncCompilation=false;
        try
        {
            foreach(var view in new[]{("Front",Vector3.forward),("Side",Vector3.right)})
            {
                var target=renderer.bounds.center;
                var camera=preview.camera;
                camera.transform.SetPositionAndRotation(target+view.Item2*4f,Quaternion.LookRotation(-view.Item2));
                camera.orthographic=true;camera.orthographicSize=1.1f;
                camera.clearFlags=CameraClearFlags.Color;camera.backgroundColor=new Color(.18f,.21f,.25f);
                camera.nearClipPlane=.05f;camera.farClipPlane=20f;
                preview.BeginStaticPreview(new Rect(0,0,512,640));
                preview.Render(true,false);
                var image=preview.EndStaticPreview();
                try{File.WriteAllBytes(Evidence+name+"-"+view.Item1+".png",image.EncodeToPNG());}
                finally{Object.DestroyImmediate(image);}
            }
        }
        finally{ShaderUtil.allowAsyncCompilation=asyncBefore;preview.Cleanup();}
    }
    static float Sole(SkinnedMeshRenderer skin,Mesh baked,int[] indices)
    {
        var vertices=baked.vertices;
        Vector3 scale=baked.bounds.size.magnitude>.5f?Vector3.one:skin.transform.lossyScale;
        float minimum=float.PositiveInfinity;
        foreach(int index in indices)
            minimum=Mathf.Min(minimum,(skin.transform.position+skin.transform.rotation*Vector3.Scale(vertices[index],scale)).y);
        return minimum-World.posStart.y;
    }
    static readonly int RunHash=Animator.StringToHash("Run");
    public static async Task<object> Cycles()
    {
        Guard();
        await Home();
        await SetPortrait();
        var indices=JObject.Parse(File.ReadAllText(Evidence+"Motion/ShoeVertexIndices.json"));
        int[] left=indices["left"].ToObject<int[]>(),right=indices["right"].ToObject<int[]>();
        var summaries=new List<object>();
        foreach(float speed in new[]{7f,12.5f,18f})
        {
            await Enter("Infinity",speed);
            var e=Officer;var animator=e.GetComponent<Animator>();var skin=e.GetComponentInChildren<SkinnedMeshRenderer>();
            Check(skin.sharedMaterial.name=="SheruPolice"&&animator.isHuman&&animator.avatar.isValid,"Live avatar not Sheru.");
            Check(skin.sharedMesh.vertexCount==(int)indices["vertices"],"Boot mesh indices no longer match.");
            string label=speed.ToString(System.Globalization.CultureInfo.InvariantCulture).Replace('.','p');
            var samples=new List<object>();var contacts=new List<object>();
            var baked=new Mesh();
            bool wasHidden=false,showAgain=false,nearAgain=false,pausePassed=false;
            int disappearances=0,returns=0;
            float minGap=float.PositiveInfinity,maxGap=0,maxSpeed=0,minSpeed=float.PositiveInfinity,minSole=float.PositiveInfinity;
            int stationaryFrames=0,stationaryRunFrames=0;
            var captured=new HashSet<int>();
            Time.captureFramerate=30;
            try
            {
                for(int i=0;i<960;i++)
                {
                    await Steps(1,null,true);
                    float gap=e.CurrentGap,pace=e.ForwardSpeed;
                    minGap=Mathf.Min(minGap,gap);maxGap=Mathf.Max(maxGap,gap);
                    maxSpeed=Mathf.Max(maxSpeed,pace);if(i>5&&pace>.05f)minSpeed=Mathf.Min(minSpeed,pace);
                    if(pace<=.05f)stationaryFrames++;
                    else stationaryFrames=0;
                    if(stationaryFrames>10&&e.mesh&&OnState(animator,"Run"))stationaryRunFrames++;
                    if(!e.mesh&&!wasHidden){wasHidden=true;disappearances++;}
                    if(wasHidden&&e.mesh){wasHidden=false;returns++;showAgain=true;}
                    if(showAgain&&e.Phase==D3EnemyController.PursuitPhase.Near)nearAgain=true;
                    if(i%6==0)samples.Add(Sample(i/30f));
                    if(e.mesh&&pace>.05f&&!animator.IsInTransition(0)&&animator.GetCurrentAnimatorStateInfo(0).shortNameHash==RunHash&&i%3==0)
                    {
                        skin.BakeMesh(baked,false);
                        float l=Sole(skin,baked,left),r=Sole(skin,baked,right);
                        minSole=Mathf.Min(minSole,l,r);
                        float phase=animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                        contacts.Add(new {i,phase,gap,pace,left=l,right=r});
                        int band=Mathf.FloorToInt(Mathf.Repeat(phase,1)*4);
                        if(gap<2.05f&&captured.Add(band))SnapshotPose("Live-"+label+"-Phase"+band,skin,baked);
                    }
                    if(!pausePassed&&speed==7f&&e.Phase==D3EnemyController.PursuitPhase.Closing)
                    {
                        GameUI.Command("pause");
                        await Frames(3);
                        Check(Game.pause&&GameUI.CurrentPanel=="PausePanel","Pause did not enter.");
                        float frozenGap=e.CurrentGap,phase=animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                        Vector3 frozen=e.transform.position;
                        await Frames(30);
                        Check(Mathf.Abs(e.CurrentGap-frozenGap)<.002f&&Vector3.Distance(frozen,e.transform.position)<.002f&&
                            Mathf.Abs(animator.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.002f,"Chaser advanced while paused.");
                        GameUI.Command("resume");
                        await Until(()=>!Game.pause&&GameUI.CurrentPanel=="GameplayHUD");
                        pausePassed=true;
                    }
                    Check(Game.life>0&&!Player.IsArrest,"A clean pursuit must never cause arrest.");
                }
                Check(disappearances>0&&returns>0&&nearAgain&&maxSpeed>speed+1f&&minSpeed<speed-.3f,
                    "Missing clean fallback or faster approach at "+speed);
                Check(minGap>=1.55f&&maxGap<=7.01f,"Unexpected normal pursuit bounds.");
                Check(stationaryRunFrames==0,"Officer kept running in place during a sustained stationary runner.");
                var result=new {speed,minGap,maxGap,minSpeed,maxSpeed,disappearances,returns,nearAgain,
                    pausePassed,minSole,contactSamples=contacts.Count,stationaryRunFrames,life=Game.life,modelBytes=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(skin.sharedMesh),
                    textureBytes=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(skin.sharedMaterial.mainTexture),
                    width=Screen.width,height=Screen.height,samples,contacts,
                    fixture="Real player and chaser movement, cloned hazard and power-up triggers/renderers disabled to isolate pursuit."};
                Save("Cycles-"+label+".json",result);
                summaries.Add(new {speed,minGap,maxGap,minSpeed,maxSpeed,disappearances,returns,nearAgain,pausePassed,minSole,stationaryRunFrames,contactSamples=contacts.Count});
            }
            finally{Object.Destroy(baked);Time.captureFramerate=0;await Home();}
        }
        Save("CycleSummary.json",summaries);
        return summaries;
    }

    static Collider StageObstacle(D3Item.TypeItem kind,Vector3 near,float ahead,bool beforePlayer)
    {
        // Reposition one actual runtime pool item for a repeatable native
        // collision/avoidance test. No prefab or route data is modified.
        var candidates=Object.FindObjectsByType<D3Item>().Where(item=>item.typeItem==kind&&item.decreaseLife>0&&
            item.gameObject.activeInHierarchy&&item.GetComponent<Collider>()).ToArray();
        Check(candidates.Length>0,"No pooled "+kind+" obstacle.");
        Collider chosen=null;
        float best=float.PositiveInfinity;
        foreach(var item in candidates)
        {
            var collider=item.GetComponent<Collider>();
            collider.enabled=true;
            Physics.SyncTransforms();
            float size=collider.bounds.size.z;
            collider.enabled=false;
            if(size>0&&size<best){chosen=collider;best=size;}
        }
        Check(chosen,"No usable obstacle collider.");
        var selected=chosen.GetComponent<D3Item>();
        selected.StopAllCoroutines();
        selected.itemActive=true;selected.statusPlay=false;
        chosen.enabled=true;
        selected.transform.position=new Vector3(near.x,World.posStart.y,near.z+ahead);
        Physics.SyncTransforms();
        var bounds=chosen.bounds;
        float z=beforePlayer?Mathf.Min(near.z+ahead,Player.transform.position.z-.8f-bounds.extents.z):near.z+ahead+bounds.extents.z;
        selected.transform.position+=new Vector3(near.x-bounds.center.x,0,z-bounds.center.z);
        Physics.SyncTransforms();
        return chosen;
    }
    static bool OnState(Animator animator,string name)
    {
        int hash=Animator.StringToHash(name);
        return animator.GetCurrentAnimatorStateInfo(0).shortNameHash==hash||
            animator.IsInTransition(0)&&animator.GetNextAnimatorStateInfo(0).shortNameHash==hash;
    }
    public static async Task<object> AvoidanceAndPower()
    {
        Guard();
        await Enter("Infinity",7f);
        var results=new List<object>();
        Time.captureFramerate=30;
        try
        {
            foreach(var action in new[]{("Jump",D3Item.TypeItem.Obstacle),("Sliding",D3Item.TypeItem.Obstacle_Roll)})
            {
                var e=Officer;var animator=e.GetComponent<Animator>();
                await PursuitUntil(()=>e.mesh&&e.CurrentGap>2.55f&&e.CurrentGap<3.1f,900);
                var item=StageObstacle(action.Item2,e.transform.position,1.05f,true);
                string itemName=item.name;
                await PursuitUntil(()=>OnState(animator,action.Item1),90,item);
                item.enabled=false;
                await Steps(7);
                var skin=e.GetComponentInChildren<SkinnedMeshRenderer>();
                var mesh=new Mesh();
                skin.BakeMesh(mesh,false);
                try{SnapshotPose("Actual-"+action.Item1,skin,mesh);}
                finally{Object.Destroy(mesh);}
                await PursuitUntil(()=>OnState(animator,"Run")&&!animator.IsInTransition(0),120);
                Check(Game.life>0,"Avoidance should not damage the player behind the tested obstacle.");
                results.Add(new {action=action.Item1,item=itemName,reached=true,returnedToRun=true,life=Game.life});
            }
            var officer=Officer;
            Player.ItemImmortality(1.25f);
            float stages=Read("hitPlayer");
            officer.Mistake(1);
            Check(Read("hitPlayer")==stages,"Protected runner armed a mistake.");
            await PursuitUntil(()=>!Player.IsImmortality,180);
            results.Add(new {action="shield",protectedMistakeIgnored=true,expired=true});
            foreach(bool rocket in new[]{false,true})
            {
                await PursuitUntil(()=>officer.mesh&&officer.Phase==D3EnemyController.PursuitPhase.Near,900);
                if(rocket)Player.ItemSpecial(20f,1.4f);
                else Player.Sprint(20f,1.4f);
                Check(!officer.mesh&&officer.Phase==D3EnemyController.PursuitPhase.Suspended,"Ride did not hide the officer.");
                await PursuitUntil(()=>rocket?Player.IsSpecial:Player.isSprint,240);
                await Steps(5);
                await Shot(rocket?"Rocket-Escape":"Bike-Escape");
                await PursuitUntil(()=>!Player.isSprint&&!Player.IsSpecial&&!Player.IsPowerMounting,600);
                await PursuitUntil(()=>officer.mesh&&officer.Phase==D3EnemyController.PursuitPhase.Near,1200);
                results.Add(new {action=rocket?"special rocket":"sprint bike",hiddenDuringRide=true,returned=true,life=Game.life,gap=officer.CurrentGap});
            }
            Save("ActionsAndPower.json",results);
            return results;
        }
        finally{Time.captureFramerate=0;await Home();}
    }

    public static async Task<object> MistakesAndRecovery()
    {
        Guard();
        await SelectSanta();
        D3GameData.SaveLife(5);D3GameData.SaveHoveBoard(5);PlayerPrefs.Save();
        await Enter("Infinity",7f);
        var officer=Officer;
        var results=new List<object>();
        Time.captureFramerate=30;
        try
        {
            await PursuitUntil(()=>!officer.mesh&&officer.Phase==D3EnemyController.PursuitPhase.Regrouping,420);
            GameUI.Command("board");
            await PursuitUntil(()=>Player.IsHoverboard,120);
            Check(Read("hitPlayer")==0,"Equipping board alone changed pursuit.");
            var obstacle=StageObstacle(D3Item.TypeItem.Obstacle,Player.transform.position,2f,false);
            string obstacleName=obstacle.name;
            await PursuitUntil(()=>!Player.IsHoverboard&&Read("hitPlayer")==1,180,obstacle);
            obstacle.enabled=false;
            Check(Game.life==1&&Read("reason")==2,"Actual board collision did not trigger first mistake.");
            await Steps(1,null,true);
            await PursuitUntil(()=>officer.mesh&&officer.CurrentGap<1.60f&&Read("cooldown")==0,240);
            results.Add(new {eventName="real board collision",obstacle=obstacleName,stage=Read("hitPlayer"),gap=officer.CurrentGap,Game.life});
            await Shot("Pressure-First");
            officer.Mistake(1);
            await PursuitUntil(()=>Read("hitPlayer")==2&&officer.CurrentGap<1.07f&&Read("cooldown")==0,120);
            results.Add(new {eventName="blocked-lane feedback through production Mistake API",stage=Read("hitPlayer"),gap=officer.CurrentGap,Game.life});
            await Shot("Pressure-Second");
            officer.Mistake(1);
            await PursuitUntil(()=>Player.IsArrest&&officer.Phase==D3EnemyController.PursuitPhase.Caught,180);
            Check(Game.life<=0,"Third staged mistake did not apply the existing arrest consequence.");
            var caughtOfficer=officer;
            await Steps(7,null,true);
            await Shot("Arrest-Gameplay");
            await Until(()=>GameUI.CurrentPanel=="FailPanel"||GameUI.CurrentPanel=="ExistingFeedback",25);
            if(GameUI.CurrentPanel=="ExistingFeedback")
            {
                await Shot("Arrest-Record");
                GameUI.Command("feedbackDone");
                await Until(()=>GameUI.CurrentPanel=="FailPanel");
            }
            results.Add(new {eventName="third mistake and real catch",caught=true,Game.life,panel=GameUI.CurrentPanel});
            await Shot("Arrest-Fail");
            int before=D3GameData.LoadLife();
            GameUI.Command("revive");
            await PursuitUntil(()=>Game.life>0&&GameUI.CurrentPanel=="GameplayHUD"&&!Game.pause&&Player.ColActivate&&
                officer&&officer.statusPlay&&officer.mesh,600);
            Check(ReferenceEquals(Officer,caughtOfficer)&&D3GameData.LoadLife()==before-1,"Revive did not reuse officer or cost exactly one existing life.");
            results.Add(new {eventName="revive",sameOfficer=true,walletBefore=before,walletAfter=D3GameData.LoadLife(),gap=officer.CurrentGap,Game.life});
            await Shot("Revived");
            GameUI.Command("pause");
            await Until(()=>GameUI.CurrentPanel=="PausePanel");
            GameUI.Command("retry");
            await Until(()=>!SantaFlow.Busy&&GameUI&&GameUI.Ready&&GameUI.CurrentPanel=="GameplayHUD");
            await Until(()=>Officer&&!ReferenceEquals(Officer,caughtOfficer)&&GameUI.gui.AutoRun&&!Game.pause&&Player.ColActivate);
            Check(Object.FindObjectsByType<D3EnemyController>().Length==1,"Restart duplicated chaser.");
            results.Add(new {eventName="restart",newOfficer=true,instances=1,phase=Officer.Phase.ToString(),Game.life});
            await Shot("Restarted");
            Save("MistakesRecovery.json",results);
            return results;
        }
        finally{Time.captureFramerate=0;await Home();}
    }

    public static async Task<object> RoutesAndRoster()
    {
        Guard();
        var results=new List<object>();
        foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"})
        {
            await Enter(route,7f);
            for(int i=0;i<12;i++)await Steps(1);
            bool expected=route=="Infinity"||route=="Levels1"||route=="Levels2";
            Check((Officer!=null)==expected,"Route chaser flag changed: "+route);
            int count=Object.FindObjectsByType<D3EnemyController>().Length;
            Check(count==(expected?1:0),"Unexpected chaser count");
            results.Add(new {route,expected,count,avatar=Officer?Officer.GetComponent<Animator>().avatar.name:"",
                actualRoute=GameUI.Route,player=Player.Name,Game.life});
            await Home();
            Check(!Officer&&SceneManager.sceneCount==1,"Chaser persisted after route unload");
        }
        for(int id=0;id<8;id++)
        {
            var menu=HomeUI;
            var item=menu.shop.ListItemShop[menu.characters[id].catalogIndex];
            PlayerPrefs.SetInt(item.Name+item.ID,1);
            menu.Command("characters");menu.Command("browse",id);
            if(menu.shop.selectPlayer!=id)menu.Command("confirmCharacter");
            menu.Command("home");
            await Enter("Infinity",7f);
            Check(World.selectPlayer==id&&Officer&&Officer.GetComponent<Animator>().isHuman,"Roster chase binding failed "+id);
            float start=Game.distance;
            await PursuitUntil(()=>Game.distance>start+3f,120);
            results.Add(new {roster=id,player=Player.Name,avatar=Officer.GetComponent<Animator>().avatar.name,
                separation=Officer.CurrentGap,Game.life});
            await Home();
        }
        Save("RoutesAndRoster.json",results);
        return results;
    }

    public static async Task<object> FatalObstacle()
    {
        Guard();
        await SelectSanta();
        D3GameData.SaveLife(5);
        await Enter("Infinity",7f);
        var officer=Officer;
        Time.captureFramerate=30;
        try
        {
            await Steps(2);
            var obstacle=StageObstacle(D3Item.TypeItem.Obstacle,Player.transform.position,.65f,false);
            string obstacleName=obstacle.name;
            await PursuitUntil(()=>Game.life<=0,90,obstacle);
            Check(!Player.IsArrest,"Obstacle failure was wrongly classified as an arrest.");
            obstacle.enabled=false;
            await Steps(15,null,true);
            var separation=Mathf.Abs(officer.transform.position.x-Player.transform.position.x);
            var result=new {obstacle=obstacleName,life=Game.life,arrest=Player.IsArrest,
                officerLateralSeparation=separation,officerGap=officer.CurrentGap,
                officerMesh=officer.mesh,officerIdleOrStep=OnState(officer.GetComponent<Animator>(),"Idle")||
                    OnState(officer.GetComponent<Animator>(),"Left")||OnState(officer.GetComponent<Animator>(),"Right")};
            Check(separation>=1.35f&&result.officerIdleOrStep,"Officer did not clear the player's fall presentation.");
            await Shot("FatalObstacle-Fall");
            await Until(()=>GameUI.CurrentPanel=="FailPanel"||GameUI.CurrentPanel=="ExistingFeedback",25);
            if(GameUI.CurrentPanel=="ExistingFeedback")GameUI.Command("feedbackDone");
            await Until(()=>GameUI.CurrentPanel=="FailPanel");
            Save("FatalObstacle.json",result);
            return result;
        }
        finally{Time.captureFramerate=0;await Home();}
    }

    static Key inputKey;
    static float nextInput;
    static readonly Collider[] driverHits=new Collider[512];
    static readonly float[] laneClear=new float[3],laneImpact=new float[3],laneLead=new float[3];
    static readonly int[] laneAction=new int[3];
    static void SendInput()
    {
        if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)
            InputState.Change(Keyboard.current,inputKey==Key.None?new KeyboardState():new KeyboardState(inputKey));
    }
    // Use actual keyboard actions, reading the real obstacle colliders. This
    // is a test driver only; it never changes the player's transform or health.
    static Key Drive()
    {
        if(!Player||Game.pause||!Player.EnableControl||Game.life<=0)return Key.None;
        var pos=Player.transform.position;
        float speed=Mathf.Max(5f,Game.speed);
        for(int lane=0;lane<3;lane++){laneClear[lane]=laneImpact[lane]=100;laneAction[lane]=0;laneLead[lane]=.43f;}
        int count=Physics.OverlapBoxNonAlloc(pos+new Vector3(-pos.x,1-pos.y,16),new Vector3(3,1.8f,17),
            driverHits,Quaternion.identity,~0,QueryTriggerInteraction.Collide);
        for(int i=0;i<count;i++)
        {
            var collider=driverHits[i];
            driverHits[i]=null;
            if(!collider||!collider.TryGetComponent<D3Item>(out var item)||!item.itemActive)continue;
            var type=item.typeItem;
            int cmd=type==D3Item.TypeItem.Obstacle_Roll?2:
                type==D3Item.TypeItem.Obstacle||type==D3Item.TypeItem.Moving_Obstacle?1:
                type==D3Item.TypeItem.ItemSprint||type==D3Item.TypeItem.ItemSpecial?3:0;
            if(cmd==0)continue;
            var bounds=collider.bounds;
            float dz=bounds.center.z-pos.z;
            if(dz<-.1f||bounds.min.y>2.8f)continue;
            float relative=speed+(type==D3Item.TypeItem.Moving_Obstacle&&item.statusPlay?Mathf.Abs(item.speedMove):0);
            for(int lane=0;lane<3;lane++)
            {
                if(Mathf.Abs(bounds.center.x-1.8f*(lane-1))>bounds.extents.x+.32f)continue;
                float eta=(dz-bounds.extents.z-.25f)/relative;
                if(eta>=laneClear[lane])continue;
                laneClear[lane]=eta;laneImpact[lane]=dz/relative;laneAction[lane]=cmd;
                laneLead[lane]=bounds.max.y<=1.0f?.31f:.43f;
            }
        }
        if(Time.time<nextInput)return Key.None;
        int at=Mathf.Clamp(1+Mathf.RoundToInt(pos.x/1.8f),0,2),best=at;
        for(int lane=0;lane<3;lane++)
            if(Mathf.Abs(lane-at)==1&&laneClear[lane]>laneClear[best]+.12f)best=lane;
        if(laneClear[at]<.95f&&best!=at&&laneClear[best]>.50f&&laneClear[at]>.12f)
        {
            nextInput=Time.time+.28f;
            return best<at?Key.A:Key.D;
        }
        if(laneAction[at]==2&&laneImpact[at]<.42f&&!Player.isRoll)
        {nextInput=Time.time+.15f;return Key.S;}
        if((laneAction[at]==1||laneAction[at]==3)&&laneImpact[at]<laneLead[at]&&Player.characterController.isGrounded)
        {nextInput=Time.time+.15f;return Key.W;}
        return Key.None;
    }

    public static Task<object> RecordCycle()=>Record("Sheru_Approach_And_Escape",18f,435,true);
    public static Task<object> RecordGameplay()=>Record("Sheru_Real_Gameplay",7f,660,false);
    static async Task<object> Record(string name,float speed,int count,bool isolated)
    {
        Guard();
        await SelectSanta();
        await SetPortrait();
        D3GameData.SaveLife(5);D3GameData.SaveHoveBoard(3);
        await Enter("Infinity",speed);
        Check(Officer&&Officer.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial.name=="SheruPolice","Recording requires live Sheru.");
        string video=Path.GetFullPath(Evidence+name+".mp4");
        var attributes=new UnityEditor.Media.VideoTrackAttributes
        {
            frameRate=new UnityEditor.Media.MediaRational(30,1),width=(uint)Screen.width,height=(uint)Screen.height,
            includeAlpha=false,bitRateMode=UnityEditor.VideoBitrateMode.High
        };
        var rows=new List<object>();
        int previousFrame=-1,gaps=0,revives=0;
        float failTime=0;
        Time.captureFramerate=30;
        inputKey=Key.None;nextInput=0;
        if(!isolated)InputSystem.onAfterUpdate+=SendInput;
        try
        {
            using(var encoder=new UnityEditor.Media.MediaEncoder(video,attributes))
            {
                for(int i=0;i<count;i++)
                {
                    if(isolated)IsolatePursuit(null,true);
                    else
                    {
                        if(GameUI.CurrentPanel=="ExistingFeedback")GameUI.Command("feedbackDone");
                        if(GameUI.CurrentPanel=="FailPanel")
                        {
                            failTime+=Time.unscaledDeltaTime;
                            inputKey=Key.None;
                            if(failTime>.65f&&revives==0&&D3GameData.LoadLife()>0)
                            {GameUI.Command("revive");revives++;}
                        }
                        else
                        {
                            failTime=0;
                            inputKey=Drive();
                            if(i==30)inputKey=Key.D;
                            if(i==65)inputKey=Key.A;
                        }
                    }
                    await Awaitable.EndOfFrameAsync();
                    var image=ScreenCapture.CaptureScreenshotAsTexture();
                    try
                    {
                        if(!encoder.AddFrame(image))throw new Exception("Native encoder rejected frame "+i);
                        if(i==30)File.WriteAllBytes(Evidence+name+"-NativeFrame30.png",image.EncodeToPNG());
                    }
                    finally{Object.Destroy(image);}
                    int frame=Time.frameCount;
                    if(previousFrame>=0)gaps+=Math.Max(0,frame-previousFrame-1);
                    previousFrame=frame;
                    rows.Add(new {i,frame,dt=Time.deltaTime,gap=Officer?Officer.CurrentGap:-1f,
                        speed=Game.speed,officerSpeed=Officer?Officer.ForwardSpeed:0,
                        phase=Officer?Officer.Phase.ToString():"",mesh=Officer&&Officer.mesh,
                        life=Game.life,playerZ=Player.transform.position.z,Game.distance,GameUI.CurrentPanel,input=inputKey.ToString()});
                }
            }
            var result=new {name,speed,count,width=Screen.width,height=Screen.height,fps=30,gaps,revives,isolated,
                bytes=new FileInfo(video).Length,rows};
            Save(name+".json",result);
            return new {result.name,result.count,result.width,result.height,result.fps,result.gaps,result.revives,result.bytes};
        }
        finally
        {
            InputSystem.onAfterUpdate-=SendInput;
            inputKey=Key.None;
            if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());
            Time.captureFramerate=0;
            await Home();
        }
    }
}
