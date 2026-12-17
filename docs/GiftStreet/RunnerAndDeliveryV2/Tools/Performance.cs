using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;
using Unity.Profiling;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class FUPerformance {
 static Key key;static double next;static readonly Collider[] hits=new Collider[512];
 static readonly float[] clear=new float[3],impact=new float[3],lead=new float[3];static readonly int[] action=new int[3];
 static void Input(){if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));}
 static Key Drive(){
  var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;if(!p||!a||a.pause||!p.EnableControl)return Key.None;
  var pos=p.transform.position;float v=Mathf.Max(6,a.speed);int forced=-1;float until=.65f;
  int n=Physics.OverlapBoxNonAlloc(pos+new Vector3(-pos.x,1-pos.y,16),new Vector3(3,1.8f,17),hits,Quaternion.identity,1<<9,QueryTriggerInteraction.Collide);
  for(int j=0;j<3;j++){clear[j]=impact[j]=100;action[j]=0;lead[j]=.43f;}
  for(int k=0;k<n;k++){
   var col=hits[k];if(!col.TryGetComponent<D3Item>(out var item)||!item.itemActive)continue;var kind=item.typeItem;
   int cmd=kind==D3Item.TypeItem.Obstacle_Roll?2:kind==D3Item.TypeItem.Moving_Obstacle||kind==D3Item.TypeItem.Obstacle?1:kind==D3Item.TypeItem.ItemSprint||kind==D3Item.TypeItem.ItemSpecial?3:0;if(cmd==0)continue;
   var b=col.bounds;float z=b.center.z-pos.z;if(z<-.1f||b.min.y>2.8f)continue;if(b.size.y>2.5f&&z/v<until){forced=b.center.x>0?0:2;until=z/v;}
   float relative=v+(kind==D3Item.TypeItem.Moving_Obstacle&&item.statusPlay?Mathf.Abs(item.speedMove):0);
   for(int j=0;j<3;j++)if(Mathf.Abs(b.center.x-1.8f*(j-1))<b.extents.x+.33f){float eta=(z-b.extents.z-.25f)/relative;if(eta<clear[j]){clear[j]=eta;impact[j]=z/relative;action[j]=cmd;lead[j]=b.max.y<=1f?.31f:.43f;}}
  }
  int at=Mathf.Clamp(1+Mathf.RoundToInt(pos.x/1.8f),0,2);
  if(v>17.9f&&pos.z>1040&&pos.z<1058&&pos.x> -1.7f&&Time.timeAsDouble>=next){next=Time.timeAsDouble+.32;return Key.A;}
  if(forced>=0){int dest=at+Math.Sign(forced-at);if(dest!=at&&action[dest]==2&&impact[dest]<.65f&&!p.isRoll)return Key.S;if(dest!=at&&Time.timeAsDouble>=next&&(clear[dest]>.36f||pos.y>1.15f||until<.58f)){next=Time.timeAsDouble+.29;return dest<at?Key.A:Key.D;}if(impact[dest]<lead[dest]&&action[dest]==1&&p.characterController.isGrounded)return Key.W;if(impact[dest]<.42f&&action[dest]==2&&!p.isRoll)return Key.S;if(at==forced)return Key.None;}
  if(Time.timeAsDouble<next-.2)return Key.None;int best=at;for(int j=0;j<3;j++)if(Math.Abs(at-j)==1&&clear[j]>clear[best]+.12f)best=j;
  if(forced<0&&Time.timeAsDouble>=next&&clear[at]<.88f&&clear[best]>.53f&&best!=at&&clear[at]>.23f){next=Time.timeAsDouble+.32;return best<at?Key.A:Key.D;}
  if(action[at]==2&&impact[at]<.42f&&!p.isRoll){next=Time.timeAsDouble+.1;return Key.S;}
  if((action[at]==1||action[at]==3)&&impact[at]<lead[at]&&p.characterController.isGrounded){next=Time.timeAsDouble+.15;return Key.W;}return Key.None;
 }
 static long Memory<T>()where T:Object=>Resources.FindObjectsOfTypeAll<T>().Sum(o=>Profiler.GetRuntimeMemorySizeLong(o));
 static void Checkpoint(string label,string phase){
  var objects=Resources.FindObjectsOfTypeAll<Object>();
  FU.Save("Performance/"+label+"-"+phase+".json",new{phase,utc=DateTime.UtcNow,used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),managed=Profiler.GetMonoUsedSizeLong(),managedReserved=Profiler.GetMonoHeapSizeLong(),texture=Memory<Texture2D>(),mesh=Memory<Mesh>(),material=Memory<Material>(),clip=Memory<AnimationClip>(),rt=Memory<RenderTexture>(),assemblies=AppDomain.CurrentDomain.GetAssemblies().Length,scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,cameras=Camera.allCameras.Count(c=>c.isActiveAndEnabled),listeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled),stageCount=Object.FindObjectsByType<GiftStage>(FindObjectsInactive.Include).Length,renderers=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Length,groups=objects.Where(o=>o is Texture||o is Mesh||o is Material||o is AnimationClip||o is UnityEngine.InputSystem.InputActionReference).GroupBy(o=>o.GetType().Name+"|"+o.name).Select(g=>new{g.Key,count=g.Count(),bytes=g.Sum(o=>Profiler.GetRuntimeMemorySizeLong(o))}).OrderByDescending(g=>g.bytes).ToArray()});
 }
 public static async Task<string> Before()=>await Run("Before");
 public static async Task<string> After()=>await Run("After");
 static async Task<string> Run(string label){
  FU.Safe();if(Time.captureDeltaTime>0)throw new Exception("No capture clock allowed");await FU.Home();await FU.Resolution(720,1280);QualitySettings.vSyncCount=1;Application.targetFrameRate=60;
  Directory.CreateDirectory(FU.D+"Performance");key=Key.None;InputSystem.onAfterUpdate+=Input;
  try{
   await FU.Frames(120);Checkpoint(label,"WarmHome");FU.Save("Performance/"+label+"-Conditions.json",new{label,width=Screen.width,height=Screen.height,QualitySettings.vSyncCount,Application.targetFrameRate,Time.captureFramerate,api=SystemInfo.graphicsDeviceType.ToString(),gpu=SystemInfo.graphicsDeviceName,quality=QualitySettings.names[QualitySettings.GetQualityLevel()],pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name,seed=12345,note="Real-time play using production keyboard actions and collisions. No capture, skin probe, diagnostic camera or forced GC. Raw allocation counter includes Editor/harness."});
   foreach(float speed in new[]{7f,12.5f,18f}){
    var frameMs=new List<double>(20000);var draws=new List<int>(20000);var triangles=new List<int>(20000);var gcValues=new List<long>(20000);int segments=0;double running=0,wall=Time.realtimeSinceStartupAsDouble;int[] collects={GC.CollectionCount(0),GC.CollectionCount(1),GC.CollectionCount(2)};
    using(var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame"))
    using(var main=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread"))
    using(var render=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Render Thread"))
    using(var batches=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Batches Count"))
    using(var csv=new StreamWriter(FU.D+"Performance/"+label+"-"+speed.ToString(System.Globalization.CultureInfo.InvariantCulture)+".csv")){
     csv.WriteLine("frame,wallSeconds,runningSeconds,segment,actualSpeed,controllerSpeed,x,y,z,ms,draws,batches,setpass,triangles,vertices,gcBytes,mainNs,renderNs,gpuMs,paused,normalRunning,input");
     while(running<300){
      if(Time.realtimeSinceStartupAsDouble-wall>1100)throw new Exception("Running accumulation exceeded safety bound");segments++;key=Key.None;next=0;await FU.Enter(speed);await FU.Frames(40);
      var ui=FU.Find<SantaGameUI>();var a=D3GameAttribute.gameAttribute;var p=D3Controller.instace;var timings=new FrameTiming[1];double last=Time.realtimeSinceStartupAsDouble;
      while(ui&&a&&p&&ui.CurrentPanel=="GameplayHUD"&&ui.gui.AutoRun&&a.isPlaying&&a.life>0&&running<300){
       key=Drive();FrameTimingManager.CaptureFrameTimings();await FU.Frames(1);double now=Time.realtimeSinceStartupAsDouble,dt=now-last;last=now;
       bool valid=!a.pause&&!p.IsSpecial&&!p.isSprint&&Math.Abs(a.speed-speed)<.02&&Math.Abs(p.speedMove-speed)<.02;
       if(valid){running+=dt;double ms=Time.unscaledDeltaTime*1000;frameMs.Add(ms);draws.Add(UnityStats.drawCalls);triangles.Add(UnityStats.triangles);gcValues.Add(gc.Valid?gc.LastValue:-1);}
       double gpu=FrameTimingManager.GetLatestTimings(1,timings)>0?timings[0].gpuFrameTime:-1;
       var v=p.transform.position;
       csv.WriteLine(FormattableString.Invariant($"{Time.frameCount},{now-wall:F6},{running:F6},{segments},{a.speed:F4},{p.speedMove:F4},{v.x:F4},{v.y:F4},{v.z:F4},{Time.unscaledDeltaTime*1000:F4},{UnityStats.drawCalls},{(batches.Valid?batches.LastValue:-1)},{UnityStats.setPassCalls},{UnityStats.triangles},{UnityStats.vertices},{(gc.Valid?gc.LastValue:-1)},{(main.Valid?main.LastValue:-1)},{(render.Valid?render.LastValue:-1)},{gpu:F4},{a.pause},{valid},{key}"));
       if(Time.frameCount%300==0){csv.Flush();File.WriteAllText("Temp/FullUpdate/PerformanceStatus.json",JsonConvert.SerializeObject(new{label,speed,running,segments,wall=now-wall,distance=a.distance}));}
      }
      key=Key.None;File.AppendAllText(FU.D+"Performance/"+label+"-Segments.jsonl",JsonConvert.SerializeObject(new{speed,segments,running,distance=a?a.distance:-1,panel=ui?ui.CurrentPanel:"destroyed",life=a?a.life:-1,equipment=p&&(p.isSprint||p.IsSpecial)})+"\n");
     }
    }
    frameMs.Sort();double Percentile(double f)=>frameMs[(int)Math.Min(frameMs.Count-1,Math.Floor(frameMs.Count*f))];
    FU.Save("Performance/"+label+"-"+speed.ToString(System.Globalization.CultureInfo.InvariantCulture)+"-Summary.json",new{speed,samples=frameMs.Count,running,wall=Time.realtimeSinceStartupAsDouble-wall,segments,mean=frameMs.Average(),p50=Percentile(.5),p95=Percentile(.95),p99=Percentile(.99),worst=frameMs.Last(),slow33=frameMs.Count(t=>t>33.33),draws=draws.Average(),triangles=triangles.Average(),gcBytes=gcValues.Average(),collections=new[]{GC.CollectionCount(0)-collects[0],GC.CollectionCount(1)-collects[1],GC.CollectionCount(2)-collects[2]}});
    await FU.Home();await FU.Frames(120);Checkpoint(label,"After"+speed.ToString(System.Globalization.CultureInfo.InvariantCulture));
   }
   return "Three actual 300-second running windows saved at fixed intended speeds. Interruptions logged separately.";
  }finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());}
 }
}
