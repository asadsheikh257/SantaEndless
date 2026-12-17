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
public static class Endless{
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
 public static async Task<string> Return(){
   Safe();var a=D3GameAttribute.gameAttribute;var u=game;
   string log=u.Route+" reached "+a.distance+"m / "+a.coin+" earned / "+u.CurrentPanel+" / "+progress.Encode();
   if(u.CurrentPanel=="ExistingFeedback")u.Command("feedbackDone");
   await Frames(10);log+=" / "+u.CurrentPanel+" / bank "+D3GameData.LoadCoin()+" / life "+D3GameData.LoadLife();
   await Awaitable.EndOfFrameAsync();var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(dir+"InitialResult.png",shot.EncodeToPNG());Object.Destroy(shot);
   await SendHome();await Until(()=>stage);log+=" / auto-started "+home.Showing+" / "+menu.CurrentPanel;
   await Until(()=>!home.Showing);await Frames(30);log+=" / "+menu.CurrentPanel+" / "+progress.Encode();
   File.WriteAllText(dir+"FirstRun.txt",log);return log;
 }
}
