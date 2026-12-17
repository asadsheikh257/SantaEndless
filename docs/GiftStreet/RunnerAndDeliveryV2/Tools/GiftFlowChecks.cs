using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;
public static class FUGiftFlowChecks {
 static readonly List<object> rows=new List<object>();
 static void Is(bool value,string check,object evidence=null){rows.Add(new{check,status=value?"passed":"failed",evidence,frame=Time.frameCount});FU.Save("GIFT_FLOW_CHECKS.json",rows);if(!value)throw new Exception(check);}
 static async Task Ready(string route="Infinity"){
  await FU.Home();UnityEngine.Random.InitState(12345);SantaFlow.Select(route);FU.Find<SantaMainUI>().Command("play");await FU.Until(()=>FU.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);await FU.Frames(10);
 }
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();FUProfile.Seed("");GiftWallet.RestorePresentation();FU.Find<GiftHome>().Schedule();int bank=1000;D3GameData.SaveCoin(bank);
  for(int i=0;i<4;i++){
   await Ready(i==1?"NoEnemy":"Infinity");var ui=FU.Find<SantaGameUI>();var a=D3GameAttribute.gameAttribute;
   if(!ui.gui.AutoRun){await FU.Frames(150);Is(!ui.gui.AutoRun&&a.distance==0&&ui.readyPrompt.activeInHierarchy,"Ready waits at zero "+i,new{a.distance,ui.gui.AutoRun});ui.Command("start");await FU.Until(()=>ui.gui.AutoRun);}else Is(!ui.readyPrompt.activeInHierarchy,"Existing route is already Running after explicit Play "+i,new{ui.Route,ui.gui.AutoRun});await FU.Frames(30);Is(!ui.readyPrompt.activeInHierarchy,"Start prompt follows Running "+i);
   ui.Command("pause");float distance=a.distance;await FU.Frames(60);Is(a.pause&&Mathf.Abs(a.distance-distance)<.001f,"Pause preserves distance "+i);ui.Command("settings");ui.Command("settingsDone");Is(ui.CurrentPanel=="PausePanel"&&a.pause,"Settings returns paused "+i);ui.Command("resume");await FU.Frames(10);
   // Isolated event input. The real screen callback invokes the same persisted production ledger as natural failures.
   a.pause=true;a.coin=100;ui.ShowFail();await FU.Frames(2);Is(D3GameData.LoadCoin()==1000+(i+1)*75,"Native eligible result saves one quarter "+i,new{bank=D3GameData.LoadCoin(),state=GiftWallet.Book.Encode()});string state=GiftWallet.Book.Encode();ui.ShowFail();Is(GiftWallet.Book.Encode()==state,"Duplicate real result callback is idempotent "+i);await FU.Home();
   var h=FU.Find<GiftHome>();await FU.Frames(120);Is(!h.Showing&&!Object.FindAnyObjectByType<GiftStage>(),"Result/Home never auto-dispatches "+i);h.Open();await FU.Frames(20);h.Later();Is(!h.Showing&&GiftWallet.Book.Read().Delivered==0,"Later preserves queued gifts "+i);
  }
  var bought=GiftWallet.Book.Read();Is(bought.Purchased==2&&bought.Ready==2&&bought.Saved==0&&D3GameData.LoadCoin()==1300,"Four native 100-coin inputs match acceptance example");await FU.Shot("After/ManualPendingHome.png");
  var menu=FU.Find<SantaMainUI>();var home=menu.GetComponent<GiftHome>();home.Open();await FU.Shot("After/ManualPendingProgress.png");home.send.onClick.Invoke();home.send.onClick.Invoke();await FU.Until(()=>Object.FindAnyObjectByType<GiftStage>()&&!home.loadingCover.activeSelf);Is(Object.FindObjectsByType<GiftStage>().Length==1,"Repeated Send taps create one stage");
  home.SendMessage("OnApplicationPause",true);await FU.Frames(8);Is(!home.Showing&&GiftWallet.Book.Read().Delivered==0,"OS-pause simulation cancels an unconfirmed visit");
  home.Open();home.Dispatch();home.Later();await FU.Frames(30);Is(!home.Showing&&GiftWallet.Book.Read().Delivered==0,"Interrupted loading never finishes the paid queue");
  home.Open();home.Dispatch();var field=typeof(GiftHome).GetField("loading",BindingFlags.Instance|BindingFlags.NonPublic);field.SetValue(home,Resources.LoadAsync<GameObject>("GiftStreet/__IsolatedMissingStage"));await FU.Until(()=>!home.Showing);
  Is(GiftWallet.PresentationFailed&&!GiftWallet.Ready&&PlayerPrefs.GetInt(GiftWallet.PresentationKey)==1&&GiftWallet.Book.Read().Delivered==0,"Real failed ResourceRequest preserves paid queue and pauses funding");home.Schedule();Is(!GiftWallet.Ready,"Returning Home does not silently clear a presentation failure");
  await Ready();var game=FU.Find<SantaGameUI>();game.Command("start");await FU.Until(()=>game.gui.AutoRun);D3GameAttribute.gameAttribute.coin=100;int before=D3GameData.LoadCoin();string progress=GiftWallet.Book.Read().Encode();game.ShowFail();Is(D3GameData.LoadCoin()==before+100&&GiftWallet.Book.Read().Encode()==progress,"Unavailable presentation routes the entire new result to the bank");await FU.Home();home=FU.Find<GiftHome>();home.Open();home.send.onClick.Invoke();await FU.Until(()=>Object.FindAnyObjectByType<GiftStage>()&&!home.loadingCover.activeSelf);Is(!GiftWallet.PresentationFailed&&GiftWallet.Ready&&!PlayerPrefs.HasKey(GiftWallet.PresentationKey),"Manual Retry clears failure only after a real stage validates");home.skip.onClick.Invoke();Is(GiftWallet.Book.Read().Delivered==2&&GiftWallet.Book.Read().Purchased==2,"Explicit Skip finishes only the purchased queue");
  FUProfile.Seed("v1:10:9:0:0:0");home.Open();home.Dispatch();await FU.Until(()=>Object.FindAnyObjectByType<GiftStage>()&&!home.loadingCover.activeSelf);home.run.onClick.Invoke();await FU.Until(()=>FU.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);Is(GiftWallet.Book.ReadStreet(WishList.FirstStreet).FinaleSeen&&GiftWallet.Book.ActiveStreetId==WishList.SecondStreet,"Explicit Run completes first street and unlocks second once");await FU.Home();Is(!FU.Find<GiftHome>().Showing&&GiftWallet.Book.Read().Purchased==0,"Unlocked second street waits for a new paid wish and tap");
  FUProfile.Seed("v1:1:0:25:3:0");D3GameData.SaveLife(0);home=FU.Find<GiftHome>();home.Open();home.Dispatch();home.run.onClick.Invoke();await FU.Frames(30);Is(menu=FU.Find<SantaMainUI>(),"Main remains present for no-lives return");Is(menu.CurrentPanel=="GetLivesPanel"&&!Object.FindAnyObjectByType<SantaGameUI>()&&GiftWallet.Book.Read().Delivered==1,"Run with no lives keeps existing gate and completes only paid gifts");D3GameData.SaveLife(10000);menu.Command("home");
  // Remove one actual saved front-end binding at runtime; no source asset is altered.
  home=FU.Find<GiftHome>();var send=home.send;home.send=null;home.Schedule();Is(!GiftWallet.Ready,"Missing front-end binding disables new funding");home.Open();Is(menu.CurrentPanel=="GiftProgressPanel"&&home.progressPanel.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text=="VISIT UNAVAILABLE")&&!Object.FindAnyObjectByType<GiftStage>(),"Missing binding shows a recoverable saved panel without loading or consuming gifts");home.Later();home.send=send;home.Schedule();Is(GiftWallet.Ready,"Restored saved front end becomes eligible again");
  return rows.Count+" native Ready/pause, result, manual dispatch, cancellation, failed-load/Retry and unlock assertions passed";
 }
}
