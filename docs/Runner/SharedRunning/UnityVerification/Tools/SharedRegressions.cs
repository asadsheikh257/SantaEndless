using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;
public static partial class RunnerQA {
 static GiftRun RunReceipt(SantaGameUI ui)=>(GiftRun)typeof(SantaGameUI).GetField("giftRun",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
 static async Task Fresh(float speed=7){
  await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);
  D3GameData.SaveLife(100);D3GameData.SaveHoveBoard(12);D3GameData.SaveBestScore(999999);SetLevel(0);
  await OpenIntro(speed);await FU.Until(()=>G.gui.AutoRun&&!A.pause&&P.characterController.isGrounded,10);
  await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
 }
 static async Task EnterJump(string state){
  await FU.Until(()=>P.characterController.isGrounded&&StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
  await Press(Key.W);
  await FU.Until(()=>!P.characterController.isGrounded&&(StateName(Anim)==state||NextName(Anim)==state),3);
  Is(!P.characterController.isGrounded,"Actual airborne "+state,PowerState());
 }
 static async Task LandJump(){
  await FU.Until(()=>P.characterController.isGrounded&&StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
 }
 public static Task<string> IntroRecovery()=>Test("IntroRecovery",async()=>{
  await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);D3GameData.SaveLife(100);SetLevel(0);
  int clock=Time.captureFramerate;Time.captureFramerate=60;
  try{
   await OpenIntro(7);var old=G;var player=P;var a=A;var world=Game;var receipt=RunReceipt(G);
   await Press(Key.Escape);await FU.Until(()=>Panel=="PausePanel",5);
   float phase=Anim.GetCurrentAnimatorStateInfo(0).normalizedTime;var origin=P.transform.position;
   await FU.Frames(24);
   Is(A.pause&&!G.gui.AutoRun&&!P.ColActivate&&!ReceiptBegun()&&A.distance==0&&A.coin==0&&
       Mathf.Abs(Anim.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.001f&&Vector3.Distance(origin,P.transform.position)<.001f,
       "Actual paused intro freezes phase, score, collision and receipt");
   await Tap("settings");await FU.Until(()=>Panel=="SettingsPanel");await FU.Shot("Screens/Intro-Settings.png");
   await Tap("settingsDone");await FU.Until(()=>Panel=="PausePanel");
   Is(Mathf.Abs(Anim.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.001f&&!ReceiptBegun(),"Settings return retains intro phase");
   // Capture the live owners immediately before retry, after normal scene
   // activation and settings return have completed.
   var building=D3Building.instance;var item=D3Item.instance;var patterns=D3PatternSystem.instance;var camera=D3CameraFollow.instace;var events=EventSystem.current;var officer=D3EnemyController.instance;
   bool injected=false;
   void BreakDestination(Scene scene,LoadSceneMode mode){
    var destination=scene.GetRootGameObjects().Select(r=>r.GetComponentInChildren<SantaGameUI>(true)).FirstOrDefault(x=>x&&x!=old);
    if(destination){injected=true;destination.goal=null;}
   }
   SceneManager.sceneLoaded+=BreakDestination;
   try{await Tap("retry");await FU.Until(()=>!SantaFlow.Busy&&G==old&&Panel=="ExistingFeedback",90);}
   finally{SceneManager.sceneLoaded-=BreakDestination;}
   var exact=new[]{injected,P==player,A==a,Game==world,D3Building.instance==building,D3Item.instance==item,D3PatternSystem.instance==patterns,D3CameraFollow.instace==camera,EventSystem.current==events,D3EnemyController.instance==officer,!G.gui.AutoRun,!ReceiptBegun(),!P.ColActivate,A.distance==0};
   Is(exact.All(x=>x),
      "Failed destination registered owners then restored the exact paused intro",new{injected,player=P==player,attributes=A==a,game=Game==world,building=D3Building.instance==building,item=D3Item.instance==item,pattern=D3PatternSystem.instance==patterns,camera=D3CameraFollow.instace==camera,events=EventSystem.current==events,enemy=D3EnemyController.instance==officer,auto=G.gui.AutoRun,begun=ReceiptBegun(),P.ColActivate,A.distance,log=SantaFlow.TransitionLog.Last()});
   // The transition loader is destroyed at the end of the handoff frame.
   // Wait for the restored feedback panel's completed render and hit target.
   await FU.Frames(6);await Awaitable.EndOfFrameAsync();
   await Tap("feedbackDone");await FU.Until(()=>Panel=="PausePanel");await Tap("resume");
   await FU.Until(()=>G.gui.AutoRun&&!A.pause&&A.distance>0,5);
   var enemy=D3EnemyController.instance;
   Is(P==player&&ReceiptBegun()&&GiftWallet.Book.CurrentRunId==receipt.Id&&enemy,"Recovered intro starts the actual run, chaser and receipt once");
   await Tap("pause");await Tap("resume");await FU.Frames(12);
   Is(D3EnemyController.instance==enemy&&GiftWallet.Book.CurrentRunId==receipt.Id,"Ordinary pause never repeats receipt or officer");
   await ToHome();
   await OpenIntro(7);await Press(Key.Escape);await FU.Until(()=>Panel=="PausePanel");await Tap("home");await FU.Until(()=>M&&M.Ready&&!SantaFlow.Busy&&Panel=="HomePanel");
   await OpenIntro(7);await FU.Until(()=>G.gui.AutoRun&&!A.pause,5);
   Is(ReceiptBegun()&&GiftWallet.Book.CurrentRunId==RunReceipt(G).Id&&RunReceipt(G).Id!=receipt.Id,"Home during turn and fresh Play dispatch a new receipt once");
   await ToHome();
  }finally{Time.captureFramerate=clock;await ToHome();}
 });
 public static Task<string> ActionEdges()=>Test("ActionEdges",async()=>{
  await FU.Resolution(720,1280);int clock=Time.captureFramerate;Time.captureFramerate=60;
  try{
   await Fresh();StartDriver();A.ageless=true;
   await EnterJump("Jump");await LandJump();
   await EnterJump("SantaRunningFlip");
   await FU.Until(()=>StateName(Anim)=="SantaRunningFlip"&&Anim.GetCurrentAnimatorStateInfo(0).normalizedTime>.23f,3);
   await PowerPause("Flip actual pause",()=>Anim.GetCurrentAnimatorStateInfo(0).normalizedTime,true);
   await Press(Key.S);await FU.Until(()=>P.characterController.isGrounded,5);
   await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
   await Press(Key.S);Is(P.isRoll||StateName(Anim)=="Sliding"||NextName(Anim)=="Sliding","Quick-ground into actual slide");
   await FU.Until(()=>!P.isRoll&&StateName(Anim)=="Rum",5);
   await Press(Key.A);await Pilot(.35f,false);await Press(Key.D);await Pilot(.35f,false);
   await ToHome();
   await Fresh();StartDriver();A.ageless=true;
   await Collect(D3Item.TypeItem.ItemJump,()=>P.timeJump>0);
   await EnterJump("Jump");await LandJump();
   await EnterJump("SantaRunningFlip");await FU.Until(()=>StateName(Anim)=="SantaRunningFlip"&&Anim.GetCurrentAnimatorStateInfo(0).normalizedTime>.16f,3);
   await Press(Key.W);await FU.Until(()=>StateName(Anim)=="JumpSecond"||NextName(Anim)=="JumpSecond",3);
   Is(!P.characterController.isGrounded,"Actual double-jump interrupts the optional flip",PowerState());await PowerImages("Flip-Interrupted-Double");
   await LandJump();await ToHome();
   await Fresh();StartDriver();A.ageless=true;
   await EnterJump("Jump");await LandJump();await EnterJump("SantaRunningFlip");
   var verticalProperty=typeof(D3Controller).GetProperty("AnimationVerticalVelocity",BindingFlags.Instance|BindingFlags.NonPublic);
   float v=(float)verticalProperty.GetValue(P);float dt=.19f;float y=.45f+v*dt-P.gravity*dt*dt*.5f;
   await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>0,y);
   Is(!P.characterController.isGrounded,"Actual magnet collected in midair during flip",PowerState());
   await LandJump();await EnterJump("Jump");await LandJump();
   P.timeMagnet=.25f;await FU.Until(()=>P.timeMagnet<=0,4);await FU.Until(()=>Anim.GetFloat("IsMagnet")<.01f,4);
   await EnterJump("Jump");await LandJump();await EnterJump("SantaRunningFlip");await LandJump();
   Is(P.timeMagnet<=0,"Magnet uses ordinary jump and retains alternating eligibility after expiry",PowerState());
   A.ageless=false;var run=RunReceipt(G);var owner=P;PlaceItem(D3Item.TypeItem.Obstacle,.18f,.45f);await FU.Until(()=>A.life<=0,6);await FailPanel();
   await Tap("revive");await FU.Until(()=>Panel=="GameplayHUD"&&A.life>0&&P.ColActivate,8);
   Is(P==owner&&RunReceipt(G).Id==run.Id&&GiftWallet.Book.CurrentRunId==run.Id,"Actual death and revive retain original receipt and player");
   await ToHome();
  }finally{Time.captureFramerate=clock;await ToHome();}
 });
 public static Task<string> RoutesIntro()=>Test("RoutesIntro",async()=>{
  await ToHome();if(M.shop.selectPlayer!=0)await SelectCatalog(0);int clock=Time.captureFramerate;Time.captureFramerate=60;
  try{
   var rows=new List<object>();
   foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}){
    await ToHome();D3GameData.SaveLife(100);SantaFlow.RequestGame(route);
    await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD",55);
    Is(!G.gui.AutoRun&&A.distance==0&&A.coin==0&&!ReceiptBegun()&&StateName(Anim)=="SantaRunIntro","Route "+route+" actual intro gate");
    await FU.Until(()=>G.gui.AutoRun&&!A.pause&&A.distance>0,8);
    Is(ReceiptBegun()&&GiftWallet.Book.CurrentRunId==RunReceipt(G).Id&&(!Game.UseEnemyFollower||D3EnemyController.instance),"Route "+route+" real run/receipt and expected chaser");
    await Press(Key.W);await Pilot(.45f,false);
    rows.Add(new{route,playing=A.isPlaying,receipt=ReceiptBegun(),goal=A.ScoreToWin,Game.UseEnemyFollower,actualDistance=A.distance,actualSpeed=A.speed,enemy=D3EnemyController.instance!=null});
    await ToHome();
   }
   FU.Save("Routes/IntroSmokes.json",rows);
  }finally{Time.captureFramerate=clock;await ToHome();}
 });
}
