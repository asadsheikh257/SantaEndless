using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;
using Object=UnityEngine.Object;
using System.Threading.Tasks;
using UnityEngine.Profiling;
using Unity.Profiling;
using Newtonsoft.Json;
using static UnityEngine.Mathf;

using UnityEditorInternal;
public static class Cycles{
 static string dir="docs/GiftStreet/V1/";
 static T Find<T>() where T:Object=>Object.FindAnyObjectByType<T>();
 static GiftHome home=>Find<GiftHome>();static SantaMainUI menu=>Find<SantaMainUI>();static SantaGameUI game=>Find<SantaGameUI>();
 static GiftStage stage=>Find<GiftStage>();static GiftProgress progress=>GiftWallet.Book.Read();
 static async Task Frames(int n){for(int i=0;i<n;i++)await Awaitable.NextFrameAsync();}
 static async Task Until(Func<bool> fn,float seconds=40){
    float end=Time.realtimeSinceStartup+seconds;
    while(!fn()){if(Time.realtimeSinceStartup>end)throw new Exception("Timeout at "+Find<SantaScreen>()?.CurrentPanel+" "+progress.Encode());await Awaitable.NextFrameAsync();}
 }
 static void Safe(){
   if(!Application.isPlaying||!GiftWallet.Ready||!File.Exists("Temp/StreetFixture.flag")||!File.Exists("Temp/GiftRestore.json"))
       throw new Exception("Requires isolated fixture with active permit");
 }
 static void Seed(int count,int done=0){
    Safe();int total=Enumerable.Range(0,count).Sum(k=>WishList.Cost(k))*4;
    PlayerPrefs.DeleteKey("Santa.GiftStreet.v1");
    if(count>0){
     new GiftRun().Result(GiftWallet.Book,"Infinity",total,true);
     for(int j=0;j<done;j++)if(!GiftWallet.Book.Confirm(j))throw new Exception("Resume seed");}
    if(progress.Purchased!=count||progress.Delivered!=done)throw new Exception("Fixture failed");PlayerPrefs.Save();
 }
 static async Task SendHome(){
   if(game){game.Command("home");await Until(()=>menu&&menu.Ready&&!SantaFlow.Busy);}
   else if(!menu)await Until(()=>menu&&menu.Ready&&!SantaFlow.Busy);
   await Frames(3);
 }
 static async Task Clear(){
    Safe();await SendHome();
    if(home.Showing)home.skip.onClick.Invoke();
    menu.Command("home");await Frames(5);
 }
 static async Task Deliver(int count,int first=0){
    await Clear();Seed(count,first);menu.Reveal();
    await Until(()=>stage&&home.Showing&&!home.loadingCover.activeSelf);await Frames(1);
 }
 static async Task Sample(string label,int n=60){
 await Frames(32);
 var dt=new float[n];var dr=new int[n];var tris=new int[n];var alloc=new long[n];
 using(var r=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame"))
 for(int i=0;i<n;i++){
   await Awaitable.NextFrameAsync();dt[i]=Time.unscaledDeltaTime*1000;dr[i]=UnityStats.drawCalls;tris[i]=UnityStats.triangles;alloc[i]=r.LastValue;
 }
 long Mem<T>() where T:Object=>Resources.FindObjectsOfTypeAll<T>().Sum(t=>Profiler.GetRuntimeMemorySizeLong(t));
 var assets=Resources.FindObjectsOfTypeAll<Material>().Where(x=>x.name.StartsWith("GS ")).ToArray();
 var textures=Resources.FindObjectsOfTypeAll<Texture2D>().Where(x=>x.name.Contains("Superhero_")||x.name=="GiftSwatches"||x.name=="NewYorkAtlas1"||x.name=="holiday_bits_texture").ToArray();
 var record=new{label,ms=dt.Average(),p95=dt.OrderBy(x=>x).ElementAt(n*95/100),draws=dr.Average(),triangles=tris.Average(),gcBytes=alloc.Average(),
 used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),textures=Mem<Texture2D>(),renderTextures=Mem<RenderTexture>(),
 skins=Object.FindObjectsByType<SkinnedMeshRenderer>().Count(r=>r.enabled),cameras=Camera.allCamerasCount,listeners=Object.FindObjectsByType<AudioListener>().Count(a=>a.enabled),
 shots=Object.FindObjectsByType<Unity.Cinemachine.CinemachineCamera>().Length,stages=Object.FindObjectsByType<GiftStage>().Length,materials=assets.Length,streetTextures=textures.Length,
 sounds=Resources.FindObjectsOfTypeAll<AudioClip>().Count(t=>t.name=="BrassLatch"||t.name=="Footfall"||t.name=="StreetFinale"||t.name=="PorchGlow"||t.name.StartsWith("237937")),
 scene=SceneManager.GetActiveScene().name,scenes=SceneManager.sceneCount,panel=Find<SantaScreen>().CurrentPanel,progress=progress.Encode(),
 sfx=stage?stage.effects.volume:-1,AudioListener.volume,AudioListener.pause,muted=EditorUtility.audioMasterMute,Application.isFocused};
 File.AppendAllText(dir+"Cycles.jsonl",JsonConvert.SerializeObject(record)+"\n");
 }
 public static async Task<string> Check(){
   await Clear();Seed(0);File.WriteAllText(dir+"Cycles.jsonl","");
   await Sample("Home",90);
   for(int i=1;i<=5;i++){
     await Deliver(1);
     if(i%2==0)home.speed.onClick.Invoke();
     await Sample("Street"+i);
     if(i==1||i==3)await Until(()=>stage.Elapsed>=6.37f);
     if(i==4)await Until(()=>stage.Elapsed>=11.2f);
     if(i==5)await Until(()=>!home.Showing);
     else{var b=home.skip;b.onClick.Invoke();b.onClick.Invoke();}
     await Frames(90);
     await Sample("Return"+i);
   }
   menu.Command("play");await Until(()=>!SantaFlow.Busy&&game&&game.Ready);game.Command("start");await Sample("Run",90);
   return "Five cycles and run";
 }
}
