using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using SantaEndless.UI;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    public static Task<string> PickupsDuringActions()=>Test("PickupsDuringActions",async()=>{
        await ToHome();D3GameData.SaveLife(100);D3GameData.SaveBestScore(999999);
        await ReadyAt(7);StartDriver();int clock=Time.captureFramerate;Time.captureFramerate=60;
        try
        {
            await Press(Key.W);await FU.Until(()=>!P.characterController.isGrounded,3);
            var vertical=typeof(D3Controller).GetProperty("AnimationVerticalVelocity",BindingFlags.Instance|BindingFlags.NonPublic);
            float v=(float)vertical.GetValue(P),dt=.19f;
            float y=.45f+v*dt-P.gravity*dt*dt/2;
            await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>0,y);
            Is(!P.characterController.isGrounded&&P.timeMagnet>0,"Actual magnet pickup during airborne Jump",PowerState());
            await PowerImages("Pickup-Airborne");
            await FU.Until(()=>P.characterController.isGrounded,5);
            await Press(Key.S);
            Is(P.isRoll,"Entered actual slide");
            float remain=P.timeMagnet;
            await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>remain+.1f,.35f);
            Is(P.isRoll&&P.timeMagnet>0,"Actual magnet refresh while sliding",PowerState());
            await PowerImages("Pickup-Sliding");
            await FU.Until(()=>!P.isRoll,5);
            var old=P;PlaceItem(D3Item.TypeItem.Obstacle,.18f,.45f);
            await FU.Until(()=>A.life<=0,5);await FailPanel();
            await Tap("revive");await FU.Until(()=>Panel=="GameplayHUD"&&P.ColActivate,5);
            Is(P==old&&P.timeMagnet==0&&!P.magnetCollider.activeSelf&&
                !P.magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.activeSelf,
                "Actual death/revive clears magnet timer and authority",PowerState());
            await Pilot(.27f,false);
            Is(!PropVisible(P.magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.name),"No lingering magnet renderer after revive");
            await PowerImages("Pickup-Revive");
        }
        finally{Time.captureFramerate=clock;await ToHome();}
    });

    public static Task<string> IdleReturn()=>Test("IdleReturn",async()=>{
        await ToHome();await FU.Resolution(720,1280);
        Animator Preview()=>M.previewRoot.GetComponentsInChildren<Animator>(true)
            .FirstOrDefault(a=>a.gameObject.activeInHierarchy&&a.isHuman&&a.isActiveAndEnabled);
        async Task Verify(string label)
        {
            await FU.Frames(20);var a=Preview();
            Is(a!=null,label+" active native preview rig");
            float phase=a.GetCurrentAnimatorStateInfo(0).normalizedTime;
            await FU.Frames(35);
            Is(a&&Mathf.Abs(a.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)>.001f,label+" native idle phase advances",new{phase,after=a.GetCurrentAnimatorStateInfo(0).normalizedTime,state=StateName(a)});
            await FU.Shot("Screens/Idle-"+label+".png");
        }
        await Verify("Home");
        foreach(var panel in new[]{"settings","shop","upgrades"})
        {
            await Tap(panel);await FU.Frames(8);
            if(panel=="settings")await Tap("settingsDone");
            else if(panel=="upgrades")await Tap("upgradesDone");
            else await Tap("home");
            await FU.Until(()=>Panel=="HomePanel");
            await Verify(panel+"-return");
        }
    });

    public static Task<string> ReviveCap()=>Test("ReviveCap",async()=>{
        await ToHome();D3GameData.SaveLife(100);D3GameData.SaveBestScore(999999);
        await ReadyAt(7);PlaceItem(D3Item.TypeItem.Obstacle,.17f,.45f);
        await FU.Until(()=>A.life<=0,5);await FailPanel();
        Game.countAddSpeed=Mathf.CeilToInt((Game.speedMax-A.starterSpeed)/Game.speedAdd)+2;
        await Tap("revive");await FU.Until(()=>Panel=="GameplayHUD"&&A.life>0&&P.ColActivate,6);
        Is(Mathf.Abs(A.speed-Game.speedMax)<.01f,"Actual revive at an injected above-cap normal-step count clamps to configured maximum",
            new{A.speed,Game.speedMax,Game.speedAddEveryDistance});
        await ToHome();
    });

    public static Task<string> SpecialDeathRevive()=>Test("SpecialDeathRevive",async()=>{
        await ToHome();D3GameData.SaveLife(100);D3GameData.SaveBestScore(999999);
        await ReadyAt(7);StartDriver();int clock=Time.captureFramerate;Time.captureFramerate=60;
        try
        {
            await Collect(D3Item.TypeItem.ItemSpecial,()=>P.IsPowerMounting);
            await FU.Until(()=>P.IsSpecial&&P.characterController.isGrounded,15);
            PlaceItem(D3Item.TypeItem.Obstacle,.16f,.45f);
            await FU.Until(()=>A.life<=0,5);await FailPanel();
            Log("Actual failure during special ride",PowerState());
            await Tap("revive");await FU.Until(()=>Panel=="GameplayHUD"&&P.ColActivate,8);
            Is(!P.IsSpecial&&!P.SpecialItem.activeSelf&&!P.IsPowerMounting&&
                A.speed<=Game.speedMax&&Mathf.Abs(A.speed-A.starterSpeed)<.02f,
                "Actual special-ride death revives on normal ground speed with cleared equipment",PowerState());
        }
        finally{Time.captureFramerate=clock;await ToHome();}
    });

    public static Task<string> ColdProgress()=>Test("ColdProgress",async()=>{
        await FU.Until(()=>M&&M.Ready&&!SantaFlow.Busy&&Panel=="HomePanel",45);
        Is(Level==4&&!G&&UnityEngine.SceneManagement.SceneManager.sceneCount==1,"Saved target survives cold Editor Play reload, Home does not auto-run");
        await Tap("play");await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy);
        Is(G.DistanceLevel==5&&G.Route=="Infinity","Cold Home Play chooses next unfinished target");
        float root=P.transform.position.z;
        await FU.Frames(150);
        Is(!G.gui.AutoRun&&A.distance==0&&P.transform.position.z==root&&G.readyPrompt.activeInHierarchy,
            "Ready waits at exactly zero until actual player start");
        G.Command("start");await FU.Until(()=>G.gui.AutoRun&&A.distance>0);
        Is(!G.readyPrompt.activeInHierarchy,"Start prompt synchronized with Running");
        await ToHome();
    });

    public static Task<string> LegacyRouteSmokes()=>Test("LegacyRouteSmokes",async()=>{
        var results=new List<object>();
        foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"})
        {
            await ToHome();D3GameData.SaveLife(100);
            SantaFlow.RequestGame(route);await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy,45);
            Is(G.Route==route&&G.DistanceLevel==0,"Existing route retained "+route);
            if(!G.gui.AutoRun){G.Command("start");await FU.Until(()=>G.gui.AutoRun);}
            float first=A.distance;await Press(Key.W);await FU.Frames(15);await Press(Key.S);await FU.Frames(12);
            Is(A.distance>first&&A.life>0,"Actual movement and action inputs "+route);
            results.Add(new{route,G.DistanceLevel,A.ScoreToWin,A.UseSpecificScore,A.UseRandomScore,
                Game.UseEnemyFollower,distance=A.distance,world=G.World.name});
            FU.Save("Levels/LegacyRouteSmokes.json",results);
        }
        await ToHome();
    });

    public static Task<string> FrozenPose()=>Test("FrozenPose",async()=>{
        await ReadyAt(18);await FU.Frames(18);
        var joints=new[]{HumanBodyBones.LeftUpperLeg,HumanBodyBones.LeftLowerLeg,HumanBodyBones.LeftFoot,HumanBodyBones.LeftToes,
            HumanBodyBones.RightUpperLeg,HumanBodyBones.RightLowerLeg,HumanBodyBones.RightFoot,HumanBodyBones.RightToes,
            HumanBodyBones.LeftHand,HumanBodyBones.RightHand}.Select(b=>Anim.GetBoneTransform(b)).ToArray();
        await Awaitable.EndOfFrameAsync();
        var positions=joints.Select(t=>t.position-P.transform.position).ToArray();
        var rotations=joints.Select(t=>t.rotation).ToArray();float phase=Anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
        G.Pause();await FU.Frames(30);await Awaitable.EndOfFrameAsync();
        float movement=joints.Select((t,i)=>Vector3.Distance(t.position-P.transform.position,positions[i])).Max();
        float rotation=joints.Select((t,i)=>Quaternion.Angle(t.rotation,rotations[i])).Max();
        Is(movement<.009f&&rotation<4f&&Mathf.Abs(Anim.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.002f,
            "Grounded run retains actual rendered limb pose while menu paused",new{movementMm=movement*1000,rotationDegrees=rotation});
        G.Resume();await ToHome();
    });
}
