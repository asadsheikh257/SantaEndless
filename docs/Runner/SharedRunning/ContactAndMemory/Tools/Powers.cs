using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using SantaEndless.UI;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    static D3Item PlaceItem(D3Item.TypeItem type,float ahead=.22f,float y=.45f)
    {
        // Test-only staging of an existing local pooled collider. The actual
        // player's OnTriggerEnter and D3Item.ItemGet consume it normally.
        var item=G.World.GetComponentsInChildren<D3Item>(true)
            .Where(i=>i.typeItem==type&&i.TryGetComponent<Collider>(out var c)&&c.enabled&&i.gameObject.activeInHierarchy)
            .OrderBy(i=>i.itemActive?1:0)
            .ThenByDescending(i=>Mathf.Abs(i.transform.position.z-P.transform.position.z)).FirstOrDefault();
        if(!item)throw new Exception("No usable local pooled item: "+type);
        item.itemActive=true;item.useAbsorb=false;item.statusPlay=true;item.ShowMesh();
        var col=item.GetComponent<Collider>();var pos=P.transform.position+new Vector3(0,y,Mathf.Max(.65f,A.speed*ahead));
        item.transform.position+=pos-col.bounds.center;Physics.SyncTransforms();
        Log("Placed actual pooled trigger "+type,new{item.name,position=item.transform.position.ToString("F3"),item.duration,item.itemEffectValue,collision=col.GetType().Name});
        return item;
    }
    static async Task Collect(D3Item.TypeItem type,Func<bool> active,float y=.45f)
    {
        var item=PlaceItem(type,.19f,y);float deadline=Time.time+2f;key=Key.None;
        while(Time.time<deadline&&!active()&&A.life>0)await FU.Frames(1);
        Is(active()&&A.life>0,"Production trigger consumed "+type,new{item=item.name,power=PowerState()});
    }
    static async Task Pilot(float seconds,bool drive=true)
    {
        float until=Time.time+seconds;
        while(Time.time<until&&A&&A.life>0&&G&&Panel=="GameplayHUD")
        {key=drive?Drive():Key.None;await FU.Frames(1);}
        key=Key.None;
        if(!A||A.life<=0)throw new Exception("Natural obstacle caused failure during power test");
    }
    static async Task PowerPause(string label,Func<float> remaining,bool keyboard=false)
    {
        if(keyboard)await Press(Key.Escape);else await Tap("pause");
        await FU.Until(()=>Panel=="PausePanel");
        var pos=P.transform.position;float meter=A.distance,timer=remaining(), phase=Anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
        await FU.Frames(45);
        Is(Mathf.Abs(remaining()-timer)<.001f&&Vector3.Distance(pos,P.transform.position)<.001f&&
            Mathf.Abs(A.distance-meter)<.001f&&Mathf.Abs(Anim.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.001f,
            label+" pauses movement, timer and pose",PowerState());
        if(keyboard)await Press(Key.Escape);else await Tap("resume");
        await FU.Until(()=>Panel=="GameplayHUD");
    }
    static async Task PowerImages(string tag)
    {
        await Awaitable.EndOfFrameAsync();
        Photo("Powers/"+tag+"-side",new Vector3(2.1f,.73f,.08f),new Vector3(0,.57f,0));
        Photo("Powers/"+tag+"-front",new Vector3(0,.76f,2.05f),new Vector3(0,.57f,0));
        await FU.Frames(1);
    }
    static bool PropVisible(string key)=>P.GetComponentsInChildren<Transform>(true)
        .Any(t=>t.name==key+" (equipment presentation)"&&t.gameObject.activeInHierarchy);

    public static Task<string> Buffs()=>Test("Buffs",async()=>{
        await ToHome();D3GameData.SaveHoveBoard(12);D3GameData.SaveLife(100);
        await ReadyAt(7);StartDriver();int clock=Time.captureFramerate;Time.captureFramerate=60;
        try
        {
            float initial=P.timeMagnet;var magnet=P.magnetCollider.GetComponent<D3Magnet>();
            var target=magnet.ObjectMagnet.transform;var local=target.localPosition;var scale=target.localScale;
            float radius=P.magnetCollider.GetComponent<SphereCollider>().radius;
            await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>initial);
            await Pilot(.5f,false);await PowerImages("Magnet-Active");
            Is(PropVisible(target.name)&&target.localPosition==local&&target.localScale==scale&&
                P.magnetCollider.GetComponent<SphereCollider>().radius==radius,"Magnet visual with unchanged absorb target and radius");
            await PowerPause("Magnet",()=>P.timeMagnet);
            float old=P.timeMagnet;await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>old+.1f);
            await Collect(D3Item.TypeItem.ItemJump,()=>P.timeJump>0&&P.isDoubleJump);
            await Collect(D3Item.TypeItem.ItemMultiply,()=>P.timeMultiply>0&&P.isMultiply);
            float coins=A.coin;await Collect(D3Item.TypeItem.Coin,()=>A.coin>coins);
            await Collect(D3Item.TypeItem.ItemShield,()=>P.IsImmortality&&P._ImmortalityTime>0);
            await Press(Key.W);await FU.Until(()=>!P.characterController.isGrounded,3);
            await Pilot(.12f,false);await Press(Key.W);await PowerImages("DoubleJump-WithMagnet");
            Is(StateName(Anim)=="JumpSecond"||NextName(Anim)=="JumpSecond","Second jump native transition",PowerState());
            await FU.Until(()=>P.characterController.isGrounded,4);
            await Press(Key.S);await PowerImages("Slide-WithCompatibleBuffs");
            Is(P.isRoll,"Slide action active");
            await PowerPause("Slide",()=>P.GetComponent<D3AnimationManager>().timesliding);
            await FU.Until(()=>!P.isRoll,4);
            while(P.timeMagnet>0 && A.life>0) await Pilot(.12f);
            Is(!P.magnetCollider.activeSelf&&!magnet.ObjectMagnet.activeSelf,"Magnet authority ends at expiry",PowerState());
            await Pilot(.23f);await PowerImages("Magnet-Expired");
            Is(!PropVisible(target.name),"Magnet renderer envelope ended");
            while((P.timeJump>0||P.timeMultiply>0||P._ImmortalityTime>0)&&A.life>0)await Pilot(.15f);
            Is(!P.isDoubleJump&&!P.isMultiply&&!P.IsImmortality,"Compatible timers independently expire",PowerState());
            int uses=(int)A.HoveBoard;await Tap("board");await Pilot(.25f,false);
            Is(P.IsHoverboard&&A.HoveBoard==uses-1,"Real board button charged one use");
            await PowerImages("Board-Hold");await Press(Key.A);await Pilot(.35f,false);await Press(Key.W);
            await PowerImages("Board-Jump");await FU.Until(()=>P.characterController.isGrounded,4);
            PlaceItem(D3Item.TypeItem.Obstacle,.20f,.45f);await FU.Until(()=>!P.IsHoverboard,3);
            Is(A.life>0,"Actual obstacle consumed board without taking health",PowerState());
            await Pilot(.3f,false);await PowerImages("Board-Dismount");
        }
        finally{Time.captureFramerate=clock;key=Key.None;await ToHome();}
    });

    static async Task Ride(D3Item.TypeItem type)
    {
        await ReadyAt(7);StartDriver();int clock=Time.captureFramerate;Time.captureFramerate=60;
        bool rocket=type==D3Item.TypeItem.ItemSprint;
        string name=rocket?"Rocket":"Special";float before=A.speed;
        try
        {
            await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>0);
            await Collect(type,()=>P.IsPowerMounting);
            float z=P.transform.position.z,meter=A.distance,activeSpeed=A.speed;
            await PowerImages(name+"-Mount");
            await PowerPause(name+" mount",()=>rocket?P.timeSprint:P.timeSpecial);
            Is(P.IsPowerMounting&&A.pause,"Resume preserves internal mount gate",PowerState());
            await FU.Until(()=>rocket?P.isSprint:P.IsSpecial,8);
            Is(P.transform.position.z>=z-.05f&&A.distance>=meter-.01f&&P.timeMagnet>0&&A.speed==activeSpeed,
                name+" mount preserves root, distance, compatible magnet and actual ride speed",PowerState());
            await Pilot(.3f,false);await PowerImages(name+"-Hold");
            string prop=rocket?P.HoverBike.name:P.SpecialItem.name;
            Is(PropVisible(prop),name+" visual presentation");
            int steps=Game.countAddSpeed;Game.speedAddEveryDistance=.65f;
            await Pilot(.25f,false);Game.speedAddEveryDistance=100000000;
            Is(Game.countAddSpeed>steps&&Mathf.Abs(A.speed-activeSpeed)<.001f,"Milestone increments normal speed count while ride owns speed",PowerState());
            await Press(Key.A);await Pilot(.4f,false);await PowerImages(name+"-Lane");
            await Press(Key.D);await Pilot(.4f,false);
            while((rocket?P.timeSprint:P.timeSpecial)>.55f && A.life>0)
                await Pilot(.12f,true);
            Is(A.life>0,"Ride reached final timer window",PowerState());
            await PowerPause(name+" before expiry",()=>rocket?P.timeSprint:P.timeSpecial,!rocket);
            while((rocket?P.isSprint:P.IsSpecial)&&A.life>0){key=Drive(false);await FU.Frames(1);}
            key=Key.None;
            float expected=Mathf.Min(Game.speedMax,before+Game.countAddSpeed*Game.speedAdd);
            Is(A.life>0&&Mathf.Abs(A.speed-expected)<.02f&&P.transform.position.z>=z&&A.distance>=meter&&
                (rocket? !P.HoverBike.activeSelf:!P.SpecialItem.activeSelf),name+" ends without revival side effects",PowerState());
            await PowerImages(name+"-Exit");
            if(rocket)Is(StateName(Anim)=="Floating"||NextName(Anim)=="Floating"||P.characterController.isGrounded,"Rocket recovery uses airborne Floating",PowerState());
            await Pilot(.25f);Is(!PropVisible(prop),name+" visual envelope ended");
            await FU.Until(()=>P.characterController.isGrounded,6);
            await PowerImages(name+"-Landing");
        }
        finally{Time.captureFramerate=clock;key=Key.None;await ToHome();}
    }
    public static Task<string> Rocket()=>Test("Rocket",()=>Ride(D3Item.TypeItem.ItemSprint));
    public static Task<string> Special()=>Test("Special",()=>Ride(D3Item.TypeItem.ItemSpecial));
}
