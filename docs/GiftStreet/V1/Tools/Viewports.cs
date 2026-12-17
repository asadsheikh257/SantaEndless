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
using System.Reflection;
using TMPro;
public static class Viewports {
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
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static async Task Resize(int w,int h){
    var ed=typeof(EditorWindow).Assembly;var gv=ed.GetType("UnityEditor.GameView");var sizes=ed.GetType("UnityEditor.GameViewSizes");
    var window=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();
    var proxy=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
    var group=sizes.GetProperty("currentGroup",flags).GetValue(proxy);var t=group.GetType();
    int count=(int)t.GetMethod("GetTotalCount",flags).Invoke(group,null),idx=-1;
    var labels=new List<string>();
    for(int i=0;i<count;i++){
       var item=t.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});var tag=(string)item.GetType().GetProperty("displayText",flags).GetValue(item);
       labels.Add(tag);if(tag.Contains(w+"x"+h))idx=i;
    }
    if(w==720&&h==1280)idx=3;
    if(w==480&&h==800)idx=1;
    if(idx<0){
      var item=Activator.CreateInstance(ed.GetType("UnityEditor.GameViewSize"),flags,null,new object[]{Enum.Parse(ed.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),w,h,"Street QA "+w+"x"+h},null);
      t.GetMethod("AddCustomSize",flags).Invoke(group,new[]{item});idx=count;
    }
    gv.GetProperty("selectedSizeIndex",flags).SetValue(window,idx);window.Focus();window.Repaint();await Frames(6);
    await Until(()=>Screen.width==w&&Screen.height==h,10);
 }
 static async Task Snap(string label){
    await Frames(4);await Awaitable.EndOfFrameAsync();
    var ui=Find<SantaScreen>();var p=ui.Panel(ui.CurrentPanel);
    var safe=ui.canvas.GetComponentInChildren<SantaSafeArea>(true);var q=new Vector3[4];
    var elements=p.GetComponentsInChildren<TMP_Text>().Where(x=>x.name=="Wish"||x.name=="Family"||x.name=="Summary"||x.name=="Detail"||x.name=="Label").Select(x=>{
       x.ForceMeshUpdate();x.rectTransform.GetWorldCorners(q);return new{x.name,x.text,x.fontSize,x.isTextOverflowing,lines=x.textInfo.lineCount,
       inside=q[0].x>=Screen.safeArea.xMin-.1f&&q[2].x<=Screen.safeArea.xMax+.1f&&q[2].y<=Screen.safeArea.yMax-safe.reservedTop*ui.canvas.scaleFactor+1&&q[0].y>=Screen.safeArea.yMin-.1f};}).ToArray();
    bool ok=elements.All(e=>e.inside&&!e.isTextOverflowing&&e.lines==(label.StartsWith("Large")?2:1));
    var record=new{label,ok,Screen.width,Screen.height,ui.CurrentPanel,ui.canvas.scaleFactor,safe.reservedTop,frame=Time.frameCount,elements};
    File.AppendAllText(dir+"Fit.jsonl",JsonConvert.SerializeObject(record)+"\n");
    var pic=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(dir+label+Screen.width+".jpg",pic.EncodeToJPG(92));Object.Destroy(pic);
    if(!ok)throw new Exception("Layout failed "+label+" "+Screen.width);
 }
 public static Task Native()=>Resize(720,1280);
 public static async Task<string> Test(){
   await Clear();File.WriteAllText(dir+"Fit.jsonl","");
   try{
    foreach(var size in new[]{(720,1280),(768,1024),(1080,2400),(480,800)}){
     await Resize(size.Item1,size.Item2);
     await Deliver(6,5);ClickFast();await Until(()=>stage.Elapsed>5.7f);await Snap("Street");
     home.heading.text="THE VAN DER LINDEN FAMILY";home.detail.text="10 / 10    CHOCOLATES   -   999,999";
     await Snap("Long");home.skip.onClick.Invoke();await Frames(10);
    }
    await Resize(720,1280);Seed(0);SantaFlow.Select("Infinity");menu.Command("play");await Until(()=>game&&game.Ready&&!SantaFlow.Busy);game.Command("start");await Frames(12);
    D3GameAttribute.gameAttribute.distance=1234567;D3GameAttribute.gameAttribute.coin=7654321;
    game.Record();foreach(var size in new[]{(720,1280),(768,1024),(1080,2400),(480,800)}){await Resize(size.Item1,size.Item2);await Snap("LargeBest");}
    game.Command("feedbackDone");foreach(var size in new[]{(720,1280),(768,1024),(1080,2400),(480,800)}){await Resize(size.Item1,size.Item2);await Snap("LargeFail");}
    await Clear();
   }finally{
     await Resize(720,1280);
     var sizes=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameViewSizes");
     var proxy=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
     var group=sizes.GetProperty("currentGroup",flags).GetValue(proxy);var t=group.GetType();
     for(int i=(int)t.GetMethod("GetTotalCount",flags).Invoke(group,null)-1;i>=0;i--){
       var item=t.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});
       var tag=(string)item.GetType().GetProperty("displayText",flags).GetValue(item);
       if(tag.Contains("Street QA "))t.GetMethod("RemoveCustomSize",flags).Invoke(group,new object[]{i});}
    }
   return "captured";
 }
 static void ClickFast()=>home.speed.onClick.Invoke();
}
