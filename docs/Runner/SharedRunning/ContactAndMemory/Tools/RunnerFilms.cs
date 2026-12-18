using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using SantaEndless.UI;
using Newtonsoft.Json;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    static async Task<bool> FilmRun(float speed,int fps,int seed,int attempt,int duration=30)
    {
        await ToHome(); await FU.Resolution(720,1280);
        D3GameData.SaveHoveBoard(24);D3GameData.SaveLife(100);D3GameData.SaveCoin(500);
        SetLevel(0);
        string name="Shared_Run_"+KeySpeed(speed)+"_"+fps+"fps"+(attempt==1?"":"_take"+attempt);
        Directory.CreateDirectory(Folder+"Videos");
        await OpenIntro(speed,true,seed);StartDriver();
        var owner=P;var ui=G;var a=A;float firstZ=P.transform.position.z,firstDistance=A.distance;
        var keys=new Dictionary<string,int>();int normal=0,runFrames=0,introFrames=0,flips=0,jumps=0;bool failed=false;
        float min=999,max=0;int speedMismatch=0;int cursor=0,boardFrames=0;
        float[] actions={.28f,1.48f,2.7f,3.6f,4.2f,5.15f,6.2f,7.3f};Key[] moves={Key.W,Key.W,Key.A,Key.D,Key.S,Key.W,Key.D,Key.A};
        using(var csv=new StreamWriter(Folder+"Videos/"+name+".csv"))
        using(var movie=new FUMovie(name,fps))
        {
            csv.WriteLine("output,unityFrame,seconds,speed,controllerSpeed,x,y,z,distance,state,phase,grounded,roll,key,life,pause,board,bike,jetpack,chaserActive,rawSha256");
            while(runFrames<fps*duration && movie.Seconds<duration+4)
            {
                bool running=ui.gui.AutoRun&&!a.pause;
                float t=runFrames/(float)fps;Key decision=running?Drive():Key.None;
                if(running&&t<8 && cursor<actions.Length && t>=actions[cursor] && decision==Key.None)
                {decision=moves[cursor++];nextInput=Time.timeAsDouble+.12;}
                key=decision;
                if(key!=Key.None){string k=key.ToString();keys.TryGetValue(k,out int count);keys[k]=count+1;}
                await Awaitable.EndOfFrameAsync();
                if(!movie.Capture()){await FU.Frames(1);continue;}
                var pos=owner.transform.position;var state=Anim.GetCurrentAnimatorStateInfo(0);
                min=Mathf.Min(min,a.speed);max=Mathf.Max(max,a.speed);
                if(running){
                    runFrames++;
                    if(Mathf.Abs(a.speed-speed)>.02f||Mathf.Abs(owner.speedMove-speed)>.02f)speedMismatch++;
                }else if(!ui.gui.AutoRun)introFrames++;
                if(StateName(Anim)=="Rum"&&!owner.IsHoverboard)normal++;
                if(StateName(Anim)=="SantaRunningFlip")flips++;
                if(StateName(Anim)=="Jump")jumps++;
                if(owner.IsHoverboard)boardFrames++;
                csv.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/(double)fps:F6},{a.speed:F4},{owner.speedMove:F4},{pos.x:F5},{pos.y:F5},{pos.z:F5},{a.distance:F4},{StateName(Anim)},{state.normalizedTime:F6},{owner.characterController.isGrounded},{owner.isRoll},{key},{a.life},{a.pause},{owner.IsHoverboard},{owner.isSprint},{owner.IsSpecial},{(D3EnemyController.instance&&D3EnemyController.instance.statusPlay)},{movie.RawHash}"));
                if(movie.Frames%fps==0)
                {
                    csv.Flush();File.WriteAllText("Temp/SharedRunningQA/FilmStatus.txt",$"{name} {movie.Seconds:F0}/{duration}s speed={a.speed:F2} distance={a.distance:F1} health={a.life} boards={autoBoards}");
                }
                if(a.life<=0||(ui.gui.AutoRun&&(a.pause||Mathf.Abs(a.speed-speed)>.02f||owner.isSprint||owner.IsSpecial||owner.IsPowerMounting)))
                {failed=true;break;}
                await FU.Frames(1);
            }
            failed|=runFrames<fps*duration||movie.Dropped!=0||speedMismatch>0||introFrames<1;
            movie.Save(new{requestedHold=speed,minimum=min,maximum=max,duration,failed,normalFrames=normal,boardFrames,
                introFrames,runFrames,flips,jumps,
                firstDistance,endDistance=a.distance,rootTravel=owner.transform.position.z-firstZ,
                keys,autoBoards,route=ui.Route,seed,attempt,speedMismatch,gameplayCamera="Saved production camera",
                setup="Test-only held gameplay speed and normal ramp disabled. All movement, collision, chaser and pickups through the production engine. Automated real key actions and board callback if a hit is imminent."});
            Log(name,new{movie.Frames,movie.Seconds,movie.Dropped,failed,min,max,speedMismatch,normal,flips,jumps,introFrames,autoBoards,seed,end=a.distance});
        }
        key=Key.None;
        await ToHome();
        return !failed;
    }

    public static Task<string> Films()=>Test("Films",async()=>{
        await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
        consumeBoardForFootage=true;
        var results=new List<object>();
        foreach(float speed in new[]{7f,12.5f,18f})
        foreach(int fps in new[]{30,60})
        {
            bool pass=false;int attempt=0;
            while(!pass&&attempt<3)
            {
                ++attempt;
                int seed=attempt==1?12345:attempt==2?78910:24680;
                pass=await FilmRun(speed,fps,seed,attempt);
            }
            results.Add(new{speed,fps,pass,attempt});
            FU.Save("Videos/TakeResults.json",results);
        }
        Is(results.Count==6,"Six combinations attempted",results);
        consumeBoardForFootage=false;
    });

    public static Task<string> AlternateFilms()=>Test("AlternateFilms",async()=>{
        consumeBoardForFootage=true;
        try
        {
            var results=new List<object>();
            // Prioritize the high-speed and previously board-heavy takes.
            foreach(var combo in new[]{(18f,30),(18f,60),(12.5f,30),(7f,30),(12.5f,60),(7f,60)})
            {
                float speed=combo.Item1;int fps=combo.Item2;
                bool pass=false;int attempt=4;
                while(!pass&&attempt<=6)
                {
                    consumeBoardForFootage=attempt<6;
                    pass=await FilmRun(speed,fps,attempt==4?12345:attempt==5?78910:24680,attempt);
                    if(!pass)attempt++;
                }
                results.Add(new{speed,fps,pass,attempt});
                FU.Save("Videos/AlternateTakeResults.json",results);
            }
        }
        finally{consumeBoardForFootage=false;}
    });
}
