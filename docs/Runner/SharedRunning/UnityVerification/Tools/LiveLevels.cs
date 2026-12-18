using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    static async Task FailPanel()
    {
        key=Key.None;
        await FU.Until(()=>Panel=="FailPanel"||Panel=="ExistingFeedback",15);
        if(Panel=="ExistingFeedback")
        {
            await Tap("feedbackDone");await FU.Until(()=>Panel=="FailPanel",15);
        }
    }
    public static Task<string> ReviveProbe()=>Test("ReviveProbe",async()=>{
        await ToHome();D3GameData.SaveLife(100);D3GameData.SaveBestScore(999999);SetLevel(0);
        await EnterLevel(1,7,true);
        PlaceItem(D3Item.TypeItem.Obstacle,.17f,.45f);
        await FU.Until(()=>A.life<=0,5);await FailPanel();
        float distance=A.distance;int lives=D3GameData.LoadLife();var player=P;
        await Tap("revive");await FU.Until(()=>Panel=="GameplayHUD"&&A.life>0);
        await FU.Frames(40);
        Log("Actual revive",new{P.ColActivate,health=A.life,distance=A.distance,old=distance,lives=D3GameData.LoadLife(),
            beforeLives=lives,playerSame=P==player,ownerEnemy=!!D3EnemyController.instance});
        Is(P.ColActivate&&A.life>0&&P==player&&D3GameData.LoadLife()==lives-1&&A.distance>=distance,
            "Revive restores collision and input while preserving accumulated distance and charging one life");
        float coin=A.coin;await Collect(D3Item.TypeItem.Coin,()=>A.coin>coin);
        await ToHome();
    });

    public static Task<string> LiveLevels()=>Test("LiveLevels",async()=>{
        await ToHome();SetLevel(0);D3GameData.SaveCoin(500);D3GameData.SaveLife(100);D3GameData.SaveBestScore(999999);
        await FU.Resolution(720,1280);Directory.CreateDirectory(Folder+"Videos");
        var results=new List<object>();
        for(int level=1;level<=3;level++)
        {
            bool completed=false;
            for(int attempt=1;attempt<=3&&!completed;attempt++)
            {
                await ToHome();D3GameData.SaveHoveBoard(24);
                await EnterLevel(level,0,level!=2);
                StartDriver();
                int fps=level==1?30:60;int oldClock=Time.captureFramerate;
                var original=G;var owner=P;var world=G.World;
                int target=SantaDistanceLevels.Target(level);int bank=D3GameData.LoadCoin(),lives=D3GameData.LoadLife();
                string name="Natural_Level"+level+(attempt>1?"_take"+attempt:"");
                FUMovie film=level==1?new FUMovie(name,fps):null;
                if(film==null)Time.captureFramerate=fps;
                int frames=0;float reached=0;float post=0;float start=Time.time;float coinsAtTarget=0;int postActions=0;bool genuineFail=false;
                try
                {
                    using(var csv=new StreamWriter(Folder+"Levels/"+name+".csv"))
                    {
                        csv.WriteLine("frame,time,level,completed,distance,speed,coins,bank,lives,health,panel,state,input,chaser,rawSha256");
                        while(A.life>0 && G==original && Time.time-start<180)
                        {
                            if(reached==0)
                            {
                                key=Drive();
                            }
                            else if(post<6)
                            {
                                key=Drive();
                                if(key==Key.None&&postActions==0&&post>.35f){key=Key.W;postActions++;}
                                else if(key==Key.None&&postActions==1&&post>1.4f){key=Key.S;postActions++;}
                                else if(key==Key.None&&postActions==2&&post>2.6f){key=Key.A;postActions++;}
                                else if(key==Key.None&&postActions==3&&post>3.8f){key=Key.D;postActions++;}
                            }
                            else key=Key.None; // Deliberately keep the real lane until a genuine hit.
                            await Awaitable.EndOfFrameAsync();if(film!=null)film.Capture();frames++;
                            csv.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.time-start:F5},{G.DistanceLevel},{Level},{A.distance:F5},{A.speed:F3},{A.coin},{D3GameData.LoadCoin()},{D3GameData.LoadLife()},{A.life},{Panel},{StateName(Anim)},{key},{(D3EnemyController.instance&&D3EnemyController.instance.statusPlay)},{film?.RawHash}"));
                            if(reached==0&&Level>=level)
                            {
                                reached=Time.time;coinsAtTarget=A.coin;
                                Is(A.distance>=target&&G==original&&P==owner&&G.World==world&&Panel=="GameplayHUD"&&A.isPlaying&&G.gui.AutoRun&&
                                    D3GameData.LoadCoin()==bank&&D3GameData.LoadLife()==lives&&!A.pause,
                                    "Live target "+level+" continues with original world/player and unsettled wallet",State());
                                if(film!=null)film.Photo(name+"-Milestone.png");
                            }
                            if(reached>0)post=Time.time-reached;
                            if(frames%fps==0)csv.Flush();
                            if(A.life<=0){genuineFail=true;break;}
                            await FU.Frames(1);
                        }
                        if(A.life<=0&&film!=null)
                        {
                            key=Key.None;
                            double until=Time.realtimeSinceStartupAsDouble+15;
                            while(Time.realtimeSinceStartupAsDouble<until&&Panel!="FailPanel"&&Panel!="ExistingFeedback")
                            {
                                await Awaitable.EndOfFrameAsync();
                                if(film.Capture())
                                {
                                    frames++;
                                    csv.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.time-start:F5},{G.DistanceLevel},{Level},{A.distance:F5},{A.speed:F3},{A.coin},{D3GameData.LoadCoin()},{D3GameData.LoadLife()},{A.life},{Panel},{StateName(Anim)},None,{(D3EnemyController.instance&&D3EnemyController.instance.statusPlay)},{film.RawHash}"));
                                }
                                await FU.Frames(1);
                            }
                            await Awaitable.EndOfFrameAsync();
                            if(film.Capture())
                            {
                                frames++;
                                csv.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.time-start:F5},{G.DistanceLevel},{Level},{A.distance:F5},{A.speed:F3},{A.coin},{D3GameData.LoadCoin()},{D3GameData.LoadLife()},{A.life},{Panel},{StateName(Anim)},None,{(D3EnemyController.instance&&D3EnemyController.instance.statusPlay)},{film.RawHash}"));
                            }
                        }
                    }
                    // A collision can occur before the next EndOfFrame
                    // continuation. Confirm the real engine life state too.
                    genuineFail |= A.life<=0;
                    film?.Save(new{level,target,frames,genuineFail,reached=reached>0,postSeconds=post,postActions,
                        coinsAtTarget,endCoins=A.coin,autoBoards,end=A.distance,actualNaturalSpeed=true});
                    completed=reached>0&&post>=3&&genuineFail;
                    results.Add(new{level,attempt,reached=reached>0,postSeconds=post,genuineFail,postActions,
                        coinsAtTarget,coinsAtEnd=A.coin,distance=A.distance,autoBoards,completed});
                    FU.Save("Levels/LiveResults.json",results);
                    Log(name,new{completed,reached,post,genuineFail,end=A.distance,autoBoards,coins=A.coin});
                }
                finally{film?.Dispose();Time.captureFramerate=oldClock;key=Key.None;}
                if(A.life<=0)await FailPanel();
                if(completed)
                {
                    await FU.Shot("Screens/Level-"+level+"-Failure.png");
                    if(level==1)
                    {
                        float distance=A.distance;int beforeLives=D3GameData.LoadLife();
                        await Tap("revive");await FU.Until(()=>Panel=="GameplayHUD"&&A.life>0);
                        await FU.Until(()=>P.ColActivate,4);
                        Is(Level==1&&G.DistanceLevel==1&&A.distance>=distance&&D3GameData.LoadLife()==beforeLives-1,"Revive keeps level and cumulative progress");
                        await PowerPause("Post-revive",()=>P._ImmortalityTime);
                        await Tap("pause");await Tap("retry");await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy&&G!=original);
                        Is(G.DistanceLevel==1&&Level==1&&A.distance==0&&!G.gui.AutoRun,"Retry starts same target with existing completion");
                    }
                }
                await ToHome();
                if(!completed)SetLevel(level-1);
            }
            Is(completed,"Uninterrupted normal level "+level+" through milestone, continuing to real failure");
        }
        // Replay a legitimately passed earlier level and hit its target in the actual engine.
        await EnterLevel(1,7);var before=Level;A.distance=300;G.EngineTick();
        Is(Level==before&&G.DistanceLevel==1&&Panel=="GameplayHUD","Replay previously passed level gives no second progression");
        await ToHome();
    });

    public static Task<string> RollbackAndDeath()=>Test("RollbackAndDeath",async()=>{
        await ToHome();D3GameData.SaveLife(100);D3GameData.SaveBestScore(999999);SetLevel(3);
        await EnterLevel(4,7,true);await Tap("pause");
        var old=G;var p=P;var a=A;var game=Game;var enemy=D3EnemyController.instance;var item=D3Item.instance;
        var building=D3Building.instance;var patterns=D3PatternSystem.instance;var cam=D3CameraFollow.instace;
        var route=SantaFlow.SelectedRoute;var ev=EventSystem.current;
        float d=A.distance;bool injected=false;
        void BreakDestination(Scene scene,LoadSceneMode mode)
        {
            var destination=scene.GetRootGameObjects().Select(r=>r.GetComponentInChildren<SantaGameUI>(true)).FirstOrDefault(x=>x&&x!=old);
            if(!destination)return;
            destination.goal=null; injected=true; // Refresh at end of actual destination Prepare faults after native world registration.
        }
        SceneManager.sceneLoaded+=BreakDestination;
        try
        {
            await Tap("retry");await FU.Until(()=>!SantaFlow.Busy&&G==old&&Panel=="ExistingFeedback",90);
        }
        finally{SceneManager.sceneLoaded-=BreakDestination;}
        Is(injected&&P==p&&A==a&&Game==game&&D3EnemyController.instance==enemy&&D3Building.instance==building&&
            D3Item.instance==item&&D3PatternSystem.instance==patterns&&D3CameraFollow.instace==cam&&
            route==SantaFlow.SelectedRoute&&EventSystem.current==ev&&G.DistanceLevel==4&&A.distance==d,
            "Post-registration destination failure restores exact source owners, route, distance and panel",SantaFlow.TransitionLog.Last());
        await FU.Frames(6);
        await Tap("feedbackDone");await FU.Until(()=>Panel=="PausePanel");await Tap("resume");
        float distance=A.distance;await Pilot(.5f,false);
        Is(A.distance>distance&&P==p,"Recovered world resumes ordinary movement");
        // Actual collision before the result. Set only the boundary distance
        // in the protected test build-up; the real result callback must unlock.
        PlaceItem(D3Item.TypeItem.Obstacle,.16f,.45f);await FU.Until(()=>A.life<=0,5);
        Is(Level==3,"No advance before target on genuine death");
        A.distance=SantaDistanceLevels.Target(4);
        G.EngineTick();await FailPanel();
        Is(Level==4&&G.DistanceLevel==4,"Death at exact target completes once through real result callback");
        await ToHome();
    });
}
