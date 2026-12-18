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
    static async Task PowerMovie(string name,D3Item.TypeItem? ride,int seed=12345,bool clearSpecialReturn=false)
    {
        await ToHome();D3GameData.SaveHoveBoard(24);D3GameData.SaveLife(100);D3GameData.SaveCoin(500);await FU.Resolution(720,1280);
        await ReadyAt(7,seed);StartDriver();
        Directory.CreateDirectory(Folder+"Videos");
        var stages=new HashSet<int>();bool seenRide=false,seenMagnet=false,seenBoard=false,seenDouble=false;
        bool failed=false;float length=ride.HasValue?(ride.Value==D3Item.TypeItem.ItemSprint?21:31):21;
        int fps=60;
        double quietUntil=0;
        using(var csv=new StreamWriter(Folder+"Videos/"+name+".csv"))
        using(var movie=new FUMovie(name,fps))
        {
            csv.WriteLine("output,unityFrame,seconds,speed,height,distance,state,next,magnet,jump,multiply,shield,rocket,special,mounting,board,magnet_collider,rocket_prop,special_prop,roll,health,rawSha256");
            void At(float seconds,int index,Action action)
            {
                if(movie.Seconds>=seconds&&stages.Add(index)){action();Log("Film "+name+" cue "+index,new{movie.Seconds,power=PowerState()});}
            }
            void Pickup(D3Item.TypeItem type,float y=.45f)
            {
                PlaceItem(type,.22f,y);quietUntil=movie.Seconds+.46;key=Key.None;
            }
            while(movie.Seconds<length)
            {
                key=movie.Seconds<quietUntil?Key.None:Drive(!ride.HasValue);
                At(.25f,0,()=>Pickup(D3Item.TypeItem.ItemMagnet));
                if(ride.HasValue)
                {
                    At(1.1f,1,()=>Pickup(ride.Value));
                    At(4,2,()=>key=Key.A);At(5,3,()=>key=Key.D);
                    if(clearSpecialReturn&&ride.Value==D3Item.TypeItem.ItemSpecial){
                        At(23f,10,()=>{key=Key.D;quietUntil=24.4;});
                        At(24.4f,11,()=>{key=Key.D;quietUntil=26.4;});
                    }
                }
                else
                {
                    At(1.2f,1,()=>Pickup(D3Item.TypeItem.ItemMagnet));
                    At(2.0f,2,()=>Pickup(D3Item.TypeItem.ItemJump));
                    At(2.6f,3,()=>Pickup(D3Item.TypeItem.ItemMultiply));
                    At(3.2f,4,()=>Pickup(D3Item.TypeItem.ItemShield));
                    At(4.15f,5,()=>key=Key.W);
                    At(4.40f,6,()=>key=Key.W);
                    At(5.9f,7,()=>key=Key.S);
                    At(15f,8,()=>G.Command("board"));
                    At(16.2f,9,()=>Pickup(D3Item.TypeItem.Obstacle));
                }
                await Awaitable.EndOfFrameAsync();
                if(!movie.Capture()){await FU.Frames(1);continue;}
                seenRide|=P.isSprint||P.IsSpecial;seenMagnet|=P.timeMagnet>0;seenBoard|=P.IsHoverboard;seenDouble|=StateName(Anim)=="JumpSecond";
                csv.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/(double)fps:F6},{A.speed:F3},{P.transform.position.y:F4},{A.distance:F5},{StateName(Anim)},{NextName(Anim)},{P.timeMagnet:F3},{P.timeJump:F3},{P.timeMultiply:F3},{P._ImmortalityTime:F3},{P.timeSprint:F3},{P.timeSpecial:F3},{P.IsPowerMounting},{P.IsHoverboard},{P.magnetCollider.activeSelf},{P.HoverBike.activeSelf},{P.SpecialItem.activeSelf},{P.isRoll},{A.life},{movie.RawHash}"));
                if(movie.Frames%fps==0)csv.Flush();
                if(A.life<=0){failed=true;break;}
                await FU.Frames(1);
            }
            movie.Save(new{ride=ride?.ToString(),failed,seenRide,seenMagnet,seenBoard,seenDouble,
                end=PowerState(),stagedCues=stages.Count,seed,clearSpecialReturn,method="Existing live pooled triggers placed in isolated play; actual pickup collision, item logic, timers, animation and approved camera."});
            Is(!failed&&movie.Dropped==0&&seenMagnet&&(ride.HasValue?seenRide&&!P.IsPowerMounting&&!P.isSprint&&!P.IsSpecial:seenBoard&&seenDouble),
                "Recorded full feature window "+name,new{movie.Frames,movie.Dropped,seenMagnet,seenRide,seenBoard,seenDouble});
        }
        key=Key.None;await ToHome();
    }

    public static Task<string> PowerFilms()=>Test("PowerFilms",async()=>{
        await PowerMovie("Power_Rocket_60",D3Item.TypeItem.ItemSprint);
        await PowerMovie("Power_Special_60",D3Item.TypeItem.ItemSpecial);
        await PowerMovie("Power_Buffs_Board_60",null);
    });
    public static Task<string> RocketFilm()=>Test("RocketFilm",()=>PowerMovie("Power_Rocket_60",D3Item.TypeItem.ItemSprint));
    public static Task<string> SpecialFilm()=>Test("SpecialFilm",()=>PowerMovie("Power_Special_60",D3Item.TypeItem.ItemSpecial));
    public static Task<string> SpecialClearFilm()=>Test("SpecialClearFilm",()=>PowerMovie("Power_Special_60",D3Item.TypeItem.ItemSpecial,78910,true));
    public static Task<string> BuffsFilm()=>Test("BuffsFilm",()=>PowerMovie("Power_Buffs_Board_60",null));

    public static Task<string> FootFocusFilm()=>Test("FootFocusFilm",async()=>{
        await FU.Resolution(720,1280);await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
        D3GameData.SaveLife(100);await ReadyAt(18);
        var cameraObject=new GameObject("QA rear and side foot inspection");
        var camera=cameraObject.AddComponent<Camera>();camera.depth=150;camera.nearClipPlane=.02f;camera.farClipPlane=75;camera.fieldOfView=42;
        camera.cullingMask&=~(1<<9); // diagnostic view removes the Item layer from this temporary camera only
        string name="FootFocus_18_60";
        P.ColActivate=false;A.ageless=true;
        try{
            using(var csv=new StreamWriter(Folder+"Videos/"+name+".csv"))
            using(var movie=new FUMovie(name,60)){
                csv.WriteLine("output,unityFrame,seconds,speed,height,z,state,phase,view,rawSha256");
                while(movie.Frames<360){
                    key=Key.None;bool rear=movie.Frames<180;
                    var root=P.transform.position;
                    Vector3 predicted=root+Vector3.forward*(18f/60f);
                    camera.transform.position=predicted+(rear?new Vector3(0,.55f,-1.45f):new Vector3(2.05f,.60f,.12f));
                    camera.transform.LookAt(predicted+new Vector3(0,.39f,0));
                    await Awaitable.EndOfFrameAsync();if(!movie.Capture()){await FU.Frames(1);continue;}
                    csv.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/60d:F6},{A.speed:F4},{P.transform.position.y:F5},{P.transform.position.z:F5},{StateName(Anim)},{Anim.GetCurrentAnimatorStateInfo(0).normalizedTime:F6},{(rear?"rear":"side")},{movie.RawHash}"));
                    await FU.Frames(1);
                }
                movie.Save(new{diagnosticCamera=true,physicalSpeed=18,secondsRear=3,secondsSide=3,isolatedCollisionGate=true,itemLayerExcludedOnlyFromInspectionCamera=true});
                Is(movie.Frames==360&&movie.Dropped==0,"Continuous actual rear/side high-speed boot inspection");
            }
        }finally{Object.Destroy(cameraObject);P.ColActivate=true;A.ageless=false;await ToHome();}
    });

    public static Task<string> CloseBootFilms()=>Test("CloseBootFilms",async()=>{
        await FU.Resolution(720,1280);
        foreach(float speed in new[]{7f,12.5f,18f})
        foreach(bool front in new[]{false,true})
        {
            await ReadyAt(speed);StartDriver();
            var obj=new GameObject("QA native close boot camera");var cam=obj.AddComponent<Camera>();
            cam.depth=150;cam.nearClipPlane=.03f;cam.farClipPlane=80;cam.fieldOfView=45;
            string name="Boot_"+KeySpeed(speed)+(front?"_Front":"_Side")+"_60";
            try
            {
                using(var csv=new StreamWriter(Folder+"Videos/"+name+".csv"))
                using(var movie=new FUMovie(name,60))
                {
                    csv.WriteLine("output,unityFrame,seconds,speed,height,state,phase,rawSha256");
                    while(movie.Frames<240 && A.life>0)
                    {
                        key=Key.None;
                        Vector3 target=P.transform.position+new Vector3(0,.42f,0);
                        cam.transform.position=P.transform.position+(front?new Vector3(0,.50f,1.45f):new Vector3(1.45f,.46f,0));
                        cam.transform.LookAt(target);
                        await Awaitable.EndOfFrameAsync();if(!movie.Capture()){await FU.Frames(1);continue;}
                        csv.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/60d:F6},{A.speed:F4},{P.transform.position.y:F5},{StateName(Anim)},{Anim.GetCurrentAnimatorStateInfo(0).normalizedTime:F5},{movie.RawHash}"));
                        await FU.Frames(1);
                    }
                    movie.Save(new{speed,front,temporaryDiagnosticCamera=true,protectedProductionCamera=true});
                    Is(movie.Frames==240&&movie.Dropped==0,"Close boot take "+name);
                }
            }
            finally{Object.Destroy(obj);}
            await ToHome();
        }
    });
}
