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
using UnityEngine.EventSystems;
public static class RHVerify {
 static string dir="docs/GiftStreet/RenderingAndHands/";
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
 static void Log(string label,bool ok,string detail=""){
    var screen=Find<SantaScreen>();
    var entry=new{label,ok,detail,frame=Time.frameCount,scene=SceneManager.GetActiveScene().name,scenes=SceneManager.sceneCount,
      panel=screen?screen.CurrentPanel:null,route=game?game.Route:SantaFlow.SelectedRoute,
      bank=D3GameData.LoadCoin(),life=D3GameData.LoadLife(),state=progress.Encode(),Time.timeScale,
      cameras=Camera.allCamerasCount,listeners=Object.FindObjectsByType<AudioListener>().Count(x=>x.isActiveAndEnabled),
      input=Object.FindObjectsByType<EventSystem>().Length,Screen.width,Screen.height};
    File.AppendAllText(dir+"Checks.jsonl",JsonConvert.SerializeObject(entry)+"\n");
 }
 static async Task Snap(string label){
   await Frames(4);await Awaitable.EndOfFrameAsync();var image=ScreenCapture.CaptureScreenshotAsTexture();
   File.WriteAllBytes(dir+label+".jpg",image.EncodeToJPG(93));Object.Destroy(image);
 }
 static async Task Game(string route){
    await Clear();SantaFlow.Select(route);menu.Command("play");
    await Until(()=>game&&game.Ready&&!SantaFlow.Busy);
    game.Command("start");await Frames(12);
    Log("Ready then start "+route,game.Route==route&&D3GameAttribute.gameAttribute.distance>0&&!stage,"distance "+D3GameAttribute.gameAttribute.distance+" avatar "+D3GameController.instace.selectPlayer+" chaser "+(D3EnemyController.instance&&D3EnemyController.instance.gameObject.activeInHierarchy));
 }
 static void Click(Button b){
    if(!b.interactable||!b.gameObject.activeInHierarchy)throw new Exception("Inactive control "+b.name);
    ExecuteEvents.Execute(b.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
 }
 static async Task Interrupt(){
    var h=home;h.enabled=false;await Frames(2);h.enabled=true;menu.Reveal();await Until(()=>stage&&h.Showing&&!h.loadingCover.activeSelf);
 }
 public static async Task<string> Controls(){
    await Clear();Seed(0);
    menu.Reveal();await Frames(45);Log("Empty",!stage&&!home.Showing&&menu.CurrentPanel=="HomePanel"&&Camera.allCameras.Count(c=>c.isActiveAndEnabled && !c.targetTexture)==1);
    Seed(2);menu.Reveal();await Until(()=>home.Showing);
    Log("Cover",home.loadingCover.activeSelf&&home.skip.interactable&&home.run.interactable);
    Click(home.skip);home.skip.onClick.Invoke();await Frames(30);
    Log("Loading skip twice",!home.Showing&&progress.Delivered==2&&!stage);
    PlayerPrefs.SetFloat("SFXVolume",0);await Deliver(2);
    Log("Mute",stage.effects.volume==0&&stage.doorAudio.volume==0);
    Click(home.speed);home.speed.onClick.Invoke();Log("Rapid speed taps",home.speedLabel.text=="1X"&&Time.timeScale==1);
    await Until(()=>stage.Elapsed>.745f);Click(home.speed);
    Log("Switch back mid knock",home.speedLabel.text=="2X"&&stage.doorAudio.pitch==1);
    await Until(()=>stage.Elapsed>5.5f);int bank=D3GameData.LoadCoin();
    await Interrupt();Log("Before contact restart",stage.CurrentHouse==0&&stage.Elapsed<0&&D3GameData.LoadCoin()==bank&&progress.Delivered==0);
    Click(home.speed);await Until(()=>stage.Elapsed>8.1f);
    await Interrupt();Log("Confirmed restart",stage.CurrentHouse==1&&progress.Delivered==1&&stage.doors[0].festive.activeSelf&&D3GameData.LoadCoin()==bank);
    Click(home.speed);await Until(()=>stage.Elapsed>6.22f);Click(home.skip);await Frames(8);Log("Skip during handoff",!stage&&!home.Showing&&progress.Delivered==2&&D3GameData.LoadCoin()==bank);
    PlayerPrefs.SetFloat("SFXVolume",.65f);await Deliver(10,9);Click(home.speed);
    await Until(()=>stage.Parade&&stage.Elapsed>1);
    bank=D3GameData.LoadCoin();await Interrupt();
    Log("Finale resume",stage.Parade&&progress.Delivered==10&&stage.Elapsed<.5f&&stage.treeLighting.activeSelf&&bank==D3GameData.LoadCoin());
    await Until(()=>!home.Showing);menu.Reveal();await Frames(25);
    Log("After finale",!home.Showing&&progress.FinaleSeen&&bank==D3GameData.LoadCoin());
    D3GameData.SaveLife(0);await Deliver(1);Click(home.run);await Frames(8);
    Log("Run without lives",menu.CurrentPanel=="GetLivesPanel"&&!stage&&!home.Showing&&progress.Delivered==1);
    D3GameData.SaveLife(30);await Deliver(1);Click(home.speed);await Until(()=>stage.Elapsed>11.38f);
    Click(home.run);await Until(()=>game&&game.Ready&&!SantaFlow.Busy);
    Log("Run on departure",!stage&&game.CurrentPanel=="GameplayHUD"&&!progress.Pending&&SceneManager.sceneCount==1);
    game.Command("home");await Until(()=>menu&&!SantaFlow.Busy&&menu.Ready);
    return "controls";
 }
 public static async Task<string> Results(){
    await Clear();Seed(0);D3GameData.SaveCoin(18000);D3GameData.SaveLife(30);
    menu.Command("settings");Log("Settings open",menu.CurrentPanel=="SettingsPanel");menu.Command("settingsDone");
    menu.Command("shop");Log("Shop",menu.CurrentPanel=="ShopPanel");menu.Command("home");
    menu.Command("characters");menu.Command("browse",1);menu.Command("confirmCharacter");
    await Frames(16);Log("Second roster preview",menu.shop.selectPlayer==1||PlayerPrefs.GetInt("SelectPlayer")==1);
    menu.Command("home");menu.Command("upgrades");await Frames(4);
    int bank=D3GameData.LoadCoin();menu.Command("upgrade",0);await Frames(4);
    Log("Virtual upgrade isolated",D3GameData.LoadCoin()<bank&&!progress.Pending);
    menu.Command("upgradesDone");menu.Command("home");
    await Game("NoEnemy");var g=game;var a=D3GameAttribute.gameAttribute;
    bank=D3GameData.LoadCoin();g.Command("pause");await Frames(12);
    Log("Paused",g.CurrentPanel=="PausePanel"&&D3GameData.LoadCoin()==bank&&!progress.Pending);
    g.Command("resume");await Frames(10);Log("Resumed",g.CurrentPanel=="GameplayHUD"&&!a.pause);
    g.Command("home");await SendHome();Log("Abandon",!home.Showing&&bank==D3GameData.LoadCoin()&&!progress.Pending);
    await Game("NoEnemy");g=game;a=D3GameAttribute.gameAttribute;bank=D3GameData.LoadCoin();
    int lives=D3GameData.LoadLife();
    a.coin=120;g.Record();g.Record();await Snap("Record120");
    Log("New best duplicate",D3GameData.LoadCoin()==bank+90&&progress.Purchased==1&&progress.Saved==30);
    g.Command("feedbackDone");g.gui.NoWinGame();await Frames(2);
    Log("Duplicate fail",D3GameData.LoadLife()==lives-1&&D3GameData.LoadCoin()==bank+90);
    g.Command("revive");await Frames(10);Log("First revive",D3GameData.LoadLife()==lives-2&&a.coin>=120&&g.CurrentPanel=="GameplayHUD");
    D3GameData.SaveCoin(D3GameData.LoadCoin()+57);a.coin=400;g.gui.NoWinGame();await Snap("Revived400");
    Log("Live bank and revived difference",D3GameData.LoadCoin()==bank+357&&progress.Purchased==2&&progress.Saved==0);
    g.Command("revive");await Frames(10);a.coin=401;g.gui.NoWinGame();
    Log("Second revive one coin",progress.Quarter==1&&D3GameData.LoadCoin()==bank+358&&D3GameData.LoadLife()==lives-3,
       "Kit failure writes cached lifeSave minus one. Immediate re-fail repeats the saved revive balance.");
    g.Command("retry");g.Command("retry");await Until(()=>game&&game!=g&&game.Ready&&!SantaFlow.Busy);
    Log("Rapid retry",game.Route=="NoEnemy"&&progress.Purchased==2&&!stage&&progress.Delivered==0);
    game.Command("start");await Frames(8);D3GameAttribute.gameAttribute.coin=3;game.gui.NoWinGame();
    Log("Quarter carry across retry",progress.Quarter==0&&progress.Saved==1&&D3GameData.LoadCoin()==bank+360);
    await Clear();menu.Command("characters");menu.Command("browse",0);menu.Command("confirmCharacter");menu.Command("home");
    Seed(0);await Game("Infinity");bank=D3GameData.LoadCoin();
    D3GameAttribute.gameAttribute.coin=0;game.gui.NoWinGame();Log("First free zero",bank==D3GameData.LoadCoin()&&progress.Purchased==1);
    await Clear();
    for(int i=1;i<=3;i++){
      D3LevelSystemManager.Instance.CurrentLevel=i-1;await Game("Levels"+i);
      string state=progress.Encode();bank=D3GameData.LoadCoin();g=game;a=D3GameAttribute.gameAttribute;
      a.coin=28;g.gui.NoWinGame();Log("Finite fail "+i,g.CurrentPanel=="FailPanel"&&bank==D3GameData.LoadCoin()&&progress.Encode()==state);
      g.Command("retry");await Until(()=>game&&game!=g&&game.Ready&&!SantaFlow.Busy);game.Command("start");await Frames(6);
      a=D3GameAttribute.gameAttribute;bank=D3GameData.LoadCoin();a.coin=28;a.distance=a.ScoreToWin+1;
      game.gui.WinGame();game.gui.WinGame();await Frames(5);
      Log("Finite win "+i,game.CurrentPanel=="CompletePanel"&&bank+28==D3GameData.LoadCoin()&&progress.Encode()==state,"goal "+a.ScoreToWin);
      await Clear();
    }
    return "results";
 }
 public static async Task<string> FailLoad(){
    await Clear();Seed(1);int saved=D3GameData.LoadCoin();
    var h=home;var flags=BindingFlags.Instance|BindingFlags.NonPublic;
    typeof(GiftHome).GetMethod("Begin",flags).Invoke(h,null);
    typeof(GiftHome).GetField("loading",flags).SetValue(h,Resources.LoadAsync<GameObject>("GiftStreet/TestMissing"));
    await Until(()=>!h.Showing);await Frames(15);
    Log("Injected missing resource",!stage&&menu.CurrentPanel=="HomePanel"&&progress.Pending&&progress.Delivered==0&&saved==D3GameData.LoadCoin()&&!GiftWallet.Ready);
    PlayerPrefs.Save();return "Injected expected missing-resource fault. Re-enter Play with one pending.";
 }
}
