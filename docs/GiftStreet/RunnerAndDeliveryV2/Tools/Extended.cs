using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine.Profiling;
using Unity.Profiling;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class FUExtended {
 static Key key;
 static void Input(){if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));}
 static readonly Func<Key> Drive=(Func<Key>)Delegate.CreateDelegate(typeof(Func<Key>),typeof(FUPerformance).GetMethod("Drive",BindingFlags.Static|BindingFlags.NonPublic));
 static void Snapshot(string phase)=>typeof(FUPerformance).GetMethod("Checkpoint",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{"Extended",phase});
 public static async Task<string> Natural(){
  FU.Safe();if(Time.captureDeltaTime>0||ProfilerDriver.enabled)throw new Exception("No capture clock or diagnostic profiler in timed session");await FU.Home();await FU.Resolution(720,1280);QualitySettings.vSyncCount=1;Application.targetFrameRate=60;await FU.Frames(120);Snapshot("WarmHome");
  double elapsed=0,wall=Time.realtimeSinceStartupAsDouble;int segments=0;float maximum=0;var ms=new List<double>(60000);var draws=new List<int>(60000);int[] collections={GC.CollectionCount(0),GC.CollectionCount(1),GC.CollectionCount(2)};InputSystem.onAfterUpdate+=Input;
  using(var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame"))
  using(var main=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread"))
  using(var render=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Render Thread"))
  using(var csv=new StreamWriter(FU.D+"Performance/Natural900.csv"))
  try{
   csv.WriteLine("frame,wallSeconds,runningSeconds,segment,speed,controllerSpeed,x,y,z,distance,ms,draws,setpass,triangles,gcBytes,mainNs,renderNs,used,reserved,managed,pause,normal,input");
   while(elapsed<900){
    segments++;key=Key.None;await FU.Enter();await FU.Frames(40);var ui=FU.Find<SantaGameUI>();var a=D3GameAttribute.gameAttribute;var p=D3Controller.instace;double last=Time.realtimeSinceStartupAsDouble;
    while(ui&&a&&p&&ui.CurrentPanel=="GameplayHUD"&&ui.gui.AutoRun&&a.isPlaying&&a.life>0&&elapsed<900){
     key=Drive();await FU.Frames(1);double now=Time.realtimeSinceStartupAsDouble,dt=now-last;last=now;if(!a.pause){elapsed+=dt;maximum=Mathf.Max(maximum,a.speed);ms.Add(Time.unscaledDeltaTime*1000);draws.Add(UnityStats.drawCalls);}
     var pos=p.transform.position;bool normal=!p.IsSpecial&&!p.isSprint&&!p.IsHoverboard;
     csv.WriteLine(FormattableString.Invariant($"{Time.frameCount},{now-wall:F6},{elapsed:F6},{segments},{a.speed:F4},{p.speedMove:F4},{pos.x:F4},{pos.y:F4},{pos.z:F4},{a.distance:F4},{Time.unscaledDeltaTime*1000:F4},{UnityStats.drawCalls},{UnityStats.setPassCalls},{UnityStats.triangles},{(gc.Valid?gc.LastValue:-1)},{(main.Valid?main.LastValue:-1)},{(render.Valid?render.LastValue:-1)},{Profiler.GetTotalAllocatedMemoryLong()},{Profiler.GetTotalReservedMemoryLong()},{Profiler.GetMonoUsedSizeLong()},{a.pause},{normal},{key}"));
     if(Time.frameCount%300==0){csv.Flush();File.WriteAllText("Temp/FullUpdate/ExtendedStatus.json",JsonConvert.SerializeObject(new{phase="Natural",elapsed,segments,maximum,distance=a.distance}));}
    }
    File.AppendAllText(FU.D+"Performance/Natural900-Segments.jsonl",JsonConvert.SerializeObject(new{segments,elapsed,maximum,distance=a?a.distance:-1,life=a?a.life:-1,panel=ui?ui.CurrentPanel:"destroyed"})+"\n");key=Key.None;
   }
   ms.Sort();double Percentile(double f)=>ms[(int)Math.Floor((ms.Count-1)*f)];FU.Save("Performance/Natural900-Summary.json",new{elapsed,wall=Time.realtimeSinceStartupAsDouble-wall,segments,maximum,samples=ms.Count,mean=ms.Average(),p50=Percentile(.5),p95=Percentile(.95),p99=Percentile(.99),worst=ms.Last(),slow33=ms.Count(x=>x>33.33),draws=draws.Average(),collections=new[]{GC.CollectionCount(0)-collections[0],GC.CollectionCount(1)-collections[1],GC.CollectionCount(2)-collections[2]},method="Real-time natural production acceleration and collisions. Death/restart segments are individually recorded; not a continuous video or phone measurement."});
  }finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());}
  await FU.Home();await FU.Frames(120);Snapshot("AfterNatural");return "900 seconds actual natural play accumulated, with all segments and actual speeds logged";
 }
 public static async Task<string> Cycles(){
  FU.Safe();if(Time.captureDeltaTime>0)throw new Exception("Real-time cycles required");await FU.Home();var weak=new List<WeakReference>();var rows=new List<object>();InputSystem.onAfterUpdate+=Input;
  try{for(int i=0;i<10;i++){
   double start=Time.realtimeSinceStartupAsDouble;string route=new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}[i%5];await FU.Enter(0,route);var ui=FU.Find<SantaGameUI>();var world=ui.World;weak.Add(new WeakReference(world));weak.Add(new WeakReference(ui));var a=D3GameAttribute.gameAttribute;double ready=Time.realtimeSinceStartupAsDouble;
   while(Time.realtimeSinceStartupAsDouble-ready<4&&a&&a.isPlaying&&a.life>0){key=Drive();await FU.Frames(1);}key=Key.None;var distance=a.distance;var life=a.life;await FU.Home();ui=null;world=null;await FU.Frames(120);Snapshot("HomeCycle"+(i+1));rows.Add(new{cycle=i+1,route,wall=Time.realtimeSinceStartupAsDouble-start,distance,life,scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,stages=Object.FindObjectsByType<GiftStage>(FindObjectsInactive.Include).Length,cameras=Camera.allCameras.Count(c=>c.isActiveAndEnabled),listeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled),wrappersAlive=weak.Count(w=>w.IsAlive),nativeSurvivors=weak.Count(w=>w.Target is Object o&&o)});FU.Save("Performance/HomeCycles.json",rows);
  }}finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());}return "Ten real Home/game/Home cycles across all five routes, with native lifetime and settled memory observations";
 }
 public static async Task<string> MixedGifts(){
  FU.Safe();await FU.Home();var rows=new List<object>();var weak=new List<WeakReference>();
  for(int i=0;i<10;i++){
   int street=i%2;FUProfile.Full(street,i==9?9:0);var ui=FU.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();h.Open();h.Dispatch();var started=Time.realtimeSinceStartupAsDouble;
   if(i%5==0){h.Later();await FU.Frames(8);}else{
    await FU.Until(()=>FU.Find<GiftStage>()&&!h.loadingCover.activeSelf);var stage=FU.Find<GiftStage>();weak.Add(new WeakReference(stage.gameObject));Snapshot("Inside"+street+"Cycle"+(i+1));
    if(i%5==1){await FU.Until(()=>stage.Elapsed>GiftTiming.Light+.12f);h.Later();}
    else if(i%5==2){h.speed.onClick.Invoke();await FU.Until(()=>stage.Elapsed>GiftTiming.Touch+.1f);h.skip.onClick.Invoke();}
    else if(i%5==3){h.run.onClick.Invoke();await FU.Until(()=>FU.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);await FU.Frames(45);await FU.Home();}
    else {h.speed.onClick.Invoke();await FU.Until(()=>!h.Showing,260);}
    stage=null;
   }
   await FU.Home();await FU.Frames(120);Snapshot("AfterGiftCycle"+(i+1));rows.Add(new{cycle=i+1,street=WishList.Street(street).Id,operation=new[]{"cancel-loading","confirm-then-interrupt","2x-Skip","Run","normal-completion-2x"}[i%5],wall=Time.realtimeSinceStartupAsDouble-started,first=GiftWallet.Book.ReadStreet(WishList.FirstStreet).Encode(),second=GiftWallet.Book.ReadStreet(WishList.SecondStreet).Encode(),stages=Object.FindObjectsByType<GiftStage>(FindObjectsInactive.Include).Length,cameras=Camera.allCameras.Count(c=>c.isActiveAndEnabled),listeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled),nativeSurvivors=weak.Count(w=>w.Target is Object o&&o)});FU.Save("Performance/GiftCycles.json",rows);
  }return "Ten mixed real neighborhood round trips with settled resource and lifetime checks";
 }
}
