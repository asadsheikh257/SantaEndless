using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine.Profiling;
using Unity.Profiling;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class RHPerformance {
 static async Task Sample(string id,int n=180){
  if(Time.captureDeltaTime>0)throw new Exception("Fixed capture clock is forbidden during profiling");
  await RHReview.Frames(40);var dt=new float[n];var gc=new long[n];var dr=new int[n];var tr=new int[n];var cpu=new double[n];var gpu=new double[n];var timings=new FrameTiming[1];var speeds=new float[n];int running=0;
  using(var r=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame"))
   for(int i=0;i<n;i++){FrameTimingManager.CaptureFrameTimings();await RHReview.Frames(1);dt[i]=Time.unscaledDeltaTime*1000;gc[i]=r.LastValue;dr[i]=UnityStats.drawCalls;tr[i]=UnityStats.triangles;var a=D3GameAttribute.gameAttribute;speeds[i]=a?a.speed:0;if(a&&a.isPlaying&&!a.pause&&RHReview.Find<SantaGameUI>()?.gui.AutoRun==true)running++;if(FrameTimingManager.GetLatestTimings(1,timings)>0){cpu[i]=timings[0].cpuFrameTime;gpu[i]=timings[0].gpuFrameTime;}}
  long Memory<T>() where T:Object=>Resources.FindObjectsOfTypeAll<T>().Sum(x=>Profiler.GetRuntimeMemorySizeLong(x));
  var record=new{id,n,ms=dt.Average(),p95=dt.OrderBy(x=>x).ElementAt((int)(n*.95)),gc=gc.Average(),draws=dr.Average(),triangles=tr.Average(),cpu=cpu.Average(),gpu=gpu.Average(),used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),texture=Memory<Texture2D>(),rt=Memory<RenderTexture>(),mesh=Memory<Mesh>(),assemblies=AppDomain.CurrentDomain.GetAssemblies().Length,Screen.width,Screen.height,QualitySettings.vSyncCount,Application.targetFrameRate,Time.captureFramerate,pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?.name,scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,cameras=Camera.allCameras.Count(c=>c.isActiveAndEnabled),listeners=Object.FindObjectsByType<AudioListener>().Count(c=>c.isActiveAndEnabled),speedMin=speeds.Min(),speedMax=speeds.Max(),runningFrames=running};
  File.AppendAllText(RHReview.D+"Performance.jsonl",JsonConvert.SerializeObject(record)+"\n");
 }
 static async Task FixtureStreet(bool before){
  string asset=before?"Assets/SantaGiftStreet/Generated/RHOriginal.prefab":RHAuthor.Target;
  AssetDatabase.ImportAsset(asset,ImportAssetOptions.ForceSynchronousImport);
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(asset);if(!prefab)throw new Exception("Missing profiling fixture "+asset);
  await RHReview.Home();var menu=RHReview.Find<SantaMainUI>();var h=menu.GetComponent<GiftHome>();menu.Show("GiftStreetPanel");h.loadingCover.SetActive(false);h.backdrop.enabled=false;menu.previewRoot.SetActive(false);
  PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:1:0:0:0:0");var root=Object.Instantiate(prefab);var st=root.GetComponent<GiftStage>();
  try{st.Begin(GiftWallet.Book.Read()); // Equal real-time frozen pose sample. Animators run on the native clock.
   await Sample(before?"OriginalStreetFixedPose":"FittedStreetFixedPose");
  }finally{root.SetActive(false);Object.Destroy(root);h.backdrop.enabled=true;menu.Show("HomePanel");PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:10:10:0:0:1");await Resources.UnloadUnusedAssets();}
 }
 public static async Task<string> Run(){
  RHReview.Safe();File.WriteAllText(RHReview.D+"Performance.jsonl","");
  await RHReview.Home();await Sample("HomeBefore");await FixtureStreet(true);await FixtureStreet(false);
  for(int n=0;n<5;n++){
   var menu=RHReview.Find<SantaMainUI>();PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:1:0:0:0:0");menu.Reveal();await RHReview.Until(()=>RHReview.Find<GiftStage>());await Sample("ActiveStreetCycle"+n,90);RHReview.Find<GiftHome>().skip.onClick.Invoke();await RHReview.Frames(30);await Resources.UnloadUnusedAssets();await Sample("ReturnedHomeCycle"+n,90);
  }
  foreach(float speed in new[]{7f,12.5f,18f}){
   await RHReview.Home();UnityEngine.Random.InitState(12345);SantaFlow.Select("Infinity");RHReview.Find<SantaMainUI>().Command("play");await RHReview.Until(()=>RHReview.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);RHReview.Find<SantaGameUI>().Command("start");await RHReview.Until(()=>RHReview.Find<SantaGameUI>().gui.AutoRun);D3GameAttribute.gameAttribute.speed=speed;await Sample("RunnerSpeed"+speed,90);
  }
  await RHReview.Home();await Sample("HomeAfter");return "Real-time samples saved, no probes or frame capture";
 }
}
