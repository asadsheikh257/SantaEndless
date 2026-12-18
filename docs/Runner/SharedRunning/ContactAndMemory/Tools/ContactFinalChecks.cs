using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public static partial class RunnerQA
{
    public static Task<string> ItemMotionAndVisibility()=>Test("ItemMotionAndVisibility",async()=>{
        await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
        await ReadyAt(7);int prior=Time.captureFramerate;Time.captureFramerate=60;
        try{
            A.ageless=true;
            var coin=PlaceItem(D3Item.TypeItem.Coin,.70f,.45f);
            var animation=coin.itemRotate?coin.itemRotate.GetComponent<Animation>():null;
            if(!animation)throw new Exception("Expected native rotating coin");
            animation.Stop();
            float coinsBefore=A.coin;bool rotated=false,consumed=false;double deadline=Time.timeAsDouble+3;
            while(Time.timeAsDouble<deadline&&!consumed)
            {
                rotated|=animation.isPlaying;
                consumed=coin.transform.localPosition.x < -99f&&coin.transform.localPosition.y < -99f&&coin.transform.localPosition.z < -99f;
                await FU.Frames(1);
            }
            Is(rotated&&A.coin>coinsBefore&&consumed,"Actual coin sensor rotates, pickup credits coins and hides the consumed coin off-map",new{rotated,coinsBefore,coinsAfter=A.coin,coin.itemActive,position=coin.transform.localPosition.ToString("F3")});
            // The existing HideObj parks a consumed coin off-map; a later
            // floor recycle changes itemActive. Exercise that real visibility
            // gate in a controlled fixture on the off-map item.
            coin.itemActive=false;await FU.Frames(2);
            bool hidden=Enumerable.Range(0,coin.transform.childCount).All(n=>!coin.transform.GetChild(n).gameObject.activeSelf);
            coin.itemActive=true;await FU.Frames(2);
            bool shown=Enumerable.Range(0,coin.transform.childCount).All(n=>coin.transform.GetChild(n).gameObject.activeSelf);
            coin.itemActive=false;await FU.Frames(2);
            Is(hidden&&shown,"Existing itemActive gate disables and enables all direct children",new{hidden,shown,coin.transform.childCount});
            var mover=PlaceItem(D3Item.TypeItem.Moving_Obstacle,1.25f,.40f);
            if(mover.speedMove<=0)throw new Exception("Native moving obstacle has no travel");
            // Keep the existing actual sensor path. The isolated ageless
            // fixture protects this short controlled obstacle inspection.
            Physics.SyncTransforms();
            float initialZ=mover.transform.position.z;deadline=Time.timeAsDouble+2;bool moving=false;
            while(Time.timeAsDouble<deadline){moving|=mover.transform.position.z<initialZ-.10f;if(moving)break;await FU.Frames(1);}
            Is(moving&&mover.itemActive,"Actual Item-tag sensor starts pooled moving-obstacle travel",new{initialZ,finalZ=mover.transform.position.z,mover.speedMove,mover.itemActive});
            await PowerPause("Moving obstacle",()=>mover.transform.position.z);
            var old=G;await Tap("pause");await Tap("retry");await FU.Until(()=>G&&G!=old&&G.Ready&&!SantaFlow.Busy,55);
            Is(!G.gui.AutoRun&&A.distance==0,"Actual Retry restores zero distance and native intro after item tests");
            A.ageless=false;await ToHome();
        }finally{Time.captureFramerate=prior;if(A)A.ageless=false;await ToHome();}
    });

    public static async Task<string> ContactRegressions()
    {
        var outcomes=new List<object>();int failed=0;
        async Task Run(string name,Func<Task<string>> check)
        {
            try{string result=await check();outcomes.Add(new{name,pass=true,result});}
            catch(Exception e){failed++;outcomes.Add(new{name,pass=false,result=e.Message});Time.captureFramerate=0;key=Key.None;try{await ToHome();}catch{}}
            FU.Save("RegressionResults.json",outcomes);
        }
        await Run("ItemMotionAndVisibility",ItemMotionAndVisibility);
        await Run("FinalJumps",FinalJumps);
        await Run("ActionEdges",ActionEdges);
        await Run("RosterPowerTransitions",Roster);
        await Run("Buffs",Buffs);
        await Run("Rocket",Rocket);
        await Run("Special",Special);
        await Run("RoutesIntro",RoutesIntro);
        await Run("IntroRecovery",IntroRecovery);
        return $"Native regressions completed: {outcomes.Count-failed}/{outcomes.Count} passed. Check actual results.";
    }

    public static Task<string> HighSpeedFilms()=>Test("HighSpeedFilms",async()=>{
        await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
        consumeBoardForFootage=true;
        foreach(int fps in new[]{30,60})
        {
            bool pass=false;int attempt=0;
            while(!pass&&attempt<3){attempt++;pass=await FilmRun(18,fps,attempt==1?12345:attempt==2?78910:24680,attempt,18);}
            Is(pass,"Actual uninterrupted high-speed "+fps+" FPS final film",new{attempt});
        }
        consumeBoardForFootage=false;
    });

    public static Task<string> HighSpeedRecovery()=>Test("HighSpeedRecovery",async()=>{
        await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
        await ReadyAt(18);int clock=Time.captureFramerate;Time.captureFramerate=120;
        var owner=P;bool collision=P.ColActivate;P.ColActivate=false;A.ageless=true;
        try{
            await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0)&&P.characterController.isGrounded,5);
            await Tap("pause");await FU.Until(()=>Panel=="PausePanel");
            await Awaitable.EndOfFrameAsync();
            var root=P.transform.position;float distance=A.distance,phase=Anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
            var left=Bone(HumanBodyBones.LeftFoot);var right=Bone(HumanBodyBones.RightFoot);
            var lp=left.position;var rp=right.position;var lq=left.rotation;var rq=right.rotation;
            await FU.Frames(30);await Awaitable.EndOfFrameAsync();
            float drift=Mathf.Max(Vector3.Distance(lp,left.position),Vector3.Distance(rp,right.position));
            Is(Vector3.Distance(root,P.transform.position)<.001f&&Mathf.Abs(A.distance-distance)<.001f&&Mathf.Abs(Anim.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.001f&&drift<.001f&&Quaternion.Angle(left.rotation,lq)<.1f&&Quaternion.Angle(right.rotation,rq)<.1f,
                "Actual maximum-speed pause freezes the corrected shoe transforms, root, score and phase",new{drift,phase,distance});
            await Tap("resume");await FU.Until(()=>Panel=="GameplayHUD"&&A.distance>distance,4);
            Is(P==owner&&Mathf.Abs(A.speed-18)<.02f,"Maximum-speed Resume keeps the real player and held speed");
            await Press(Key.A);await FU.Until(()=>P.transform.position.x < -1.7f,3);
            await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),3);
            await Press(Key.D);await FU.Until(()=>Mathf.Abs(P.transform.position.x)<.12f,3);
            await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0)&&P.characterController.isGrounded,4);
            Is(P==owner&&Mathf.Abs(A.speed-18)<.02f,"Native high-speed left/return lane motions recover ordinary grounded Rum",PowerState());
            await PowerImages("HighSpeed-Lane-Recovered");
        }finally{if(owner)owner.ColActivate=collision;if(A)A.ageless=false;Time.captureFramerate=clock;await ToHome();}
    });

    public static Task<string> HighSpeedFootFilm()=>Test("HighSpeedFootFilm",async()=>{
        await FU.Resolution(720,1280);await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
        await ReadyAt(18);var cameraObject=new GameObject("QA close-foot inspection only");
        var camera=cameraObject.AddComponent<Camera>();camera.depth=150;camera.nearClipPlane=.02f;camera.farClipPlane=70;camera.fieldOfView=42;
        camera.cullingMask&=~(1<<9);var owner=P;bool collision=P.ColActivate;P.ColActivate=false;A.ageless=true;
        string name="HighSpeedFoot_18_60";
        Directory.CreateDirectory(Folder+"Videos");
        try{
            using var csv=new StreamWriter(Folder+"Videos/"+name+".csv");
            using var movie=new FUMovie(name,60);
            csv.WriteLine("output,unityFrame,seconds,speed,root_y,root_z,state,phase,view,rawSha256");
            while(movie.Frames<180){
                key=Key.None;bool rear=movie.Frames<90;
                Vector3 predicted=P.transform.position+Vector3.forward*(18f/60);
                camera.transform.position=predicted+(rear?new Vector3(0,.55f,-1.45f):new Vector3(2.05f,.60f,.12f));
                camera.transform.LookAt(predicted+new Vector3(0,.39f,0));
                await Awaitable.EndOfFrameAsync();
                if(!P.characterController.isGrounded||Mathf.Abs(P.transform.position.y-.03f)>.012f)throw new Exception("Close inspection reached non-flat geometry");
                if(!movie.Capture()){await FU.Frames(1);continue;}
                csv.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/60d:F6},{A.speed:F4},{P.transform.position.y:F5},{P.transform.position.z:F5},{StateName(Anim)},{Anim.GetCurrentAnimatorStateInfo(0).normalizedTime:F6},{(rear?"rear":"side")},{movie.RawHash}"));
                await FU.Frames(1);
            }
            movie.Save(new{diagnosticCamera=true,physicalSpeed=18,secondsRear=1.5,secondsSide=1.5,collisionFixture=true,itemLayerOmittedOnlyForTemporaryInspection=true});
            Is(movie.Frames==180&&movie.Dropped==0,"Continuous flat-road maximum-speed foot inspection");
        }finally{UnityEngine.Object.Destroy(cameraObject);if(owner)owner.ColActivate=collision;if(A)A.ageless=false;await ToHome();}
    });

    public static async Task<string> FinalContactRetests()
    {
        Time.captureFramerate=0;
        var outcomes=new List<object>();int failed=0;
        async Task Run(string name,Func<Task<string>> check)
        {
            try{string result=await check();outcomes.Add(new{name,pass=true,result});}
            catch(Exception e){failed++;outcomes.Add(new{name,pass=false,result=e.Message});Time.captureFramerate=0;key=Key.None;try{await ToHome();}catch{}}
            FU.Save("FinalMotionRetests.json",outcomes);
        }
        await Run("ItemMotionAndVisibility",ItemMotionAndVisibility);
        await Run("HighSpeedRecovery",HighSpeedRecovery);
        await Run("HighSpeedFootFilm",HighSpeedFootFilm);
        await Run("HighSpeedFilms",HighSpeedFilms);
        return $"Final retests: {outcomes.Count-failed}/{outcomes.Count} passed.";
    }
}
