using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine.Profiling;
using Unity.Profiling;
using SantaEndless.UI;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class Metrics {
 const string Folder="docs/GiftStreet/V1/";
 static async Task WaitUntil(Func<bool> fn){double end=Time.realtimeSinceStartup+60;while(!fn()){if(Time.realtimeSinceStartup>end) throw new TimeoutException();await Awaitable.NextFrameAsync();}}
 static async Task Sample(string label){
 for(int i=0;i<40;i++) await Awaitable.NextFrameAsync();
 const int n=90; var dt=new float[n]; var gc=new long[n];var draws=new int[n];var tris=new int[n];
 using(var alloc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame")){
 for(int i=0;i<n;i++){await Awaitable.NextFrameAsync();dt[i]=Time.unscaledDeltaTime*1000;gc[i]=alloc.LastValue;draws[i]=UnityStats.drawCalls;tris[i]=UnityStats.triangles;}}
 long Mem<T>() where T:Object=>Resources.FindObjectsOfTypeAll<T>().Sum(t=>Profiler.GetRuntimeMemorySizeLong(t));
 var a=D3GameAttribute.gameAttribute;
 var data=new{label,n,Screen.width,Screen.height,frame=Time.frameCount,panel=Object.FindAnyObjectByType<SantaScreen>()?.CurrentPanel,
 distance=a?a.distance:-1,ms=dt.Average(),p95=dt.OrderBy(x=>x).ElementAt(85),draws=draws.Average(),triangles=tris.Average(),gcBytes=gc.Average(),
 used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),texture=Mem<Texture2D>(),rt=Mem<RenderTexture>(),
 skins=Object.FindObjectsByType<SkinnedMeshRenderer>().Count(x=>x.enabled),cameras=Camera.allCamerasCount,listeners=Object.FindObjectsByType<AudioListener>().Count(x=>x.enabled),
 surface=Object.FindObjectsByType<MonoBehaviour>().Count(x=>x.GetType().Name=="SantaSurface"),
 pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?.name,QualitySettings.vSyncCount,Application.targetFrameRate};
 File.WriteAllText(Folder+label+".json",JsonConvert.SerializeObject(data,Formatting.Indented));
 await Awaitable.EndOfFrameAsync();
 var pic=ScreenCapture.CaptureScreenshotAsTexture();
 File.WriteAllBytes(Folder+label+".png",pic.EncodeToPNG());Object.Destroy(pic);
 }
 static async Task Pair(string label){
 var main=Object.FindAnyObjectByType<SantaMainUI>();
 await WaitUntil(()=>main&&main.Ready&&!SantaFlow.Busy);
 await Sample(label+"Home");UnityEngine.Random.InitState(12345);main.Command("play");
 await WaitUntil(()=>!SantaFlow.Busy&&Object.FindAnyObjectByType<SantaGameUI>()?.Ready==true);
 Object.FindAnyObjectByType<SantaGameUI>().Command("start");await Sample(label+"Run");
 }
 public static Task Before()=>Pair("Before");
 public static Task After()=>Pair("After");
}
