using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUEconomyFilm {
 static Key key;
 static void Input(){if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));}
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);PlayerPrefs.SetInt("SelectPlayer",0);D3GameData.SaveLife(10000);FUProfile.Seed("v1:1:0:99:3:0");var menu=FU.Find<SantaMainUI>();menu.Command("home");var home=menu.GetComponent<GiftHome>();home.Schedule();string before=GiftWallet.Book.Encode();var drive=(Func<Key>)Delegate.CreateDelegate(typeof(Func<Key>),typeof(FUPerformance).GetMethod("Drive",BindingFlags.Static|BindingFlags.NonPublic));int phase=0;double changed=0;float earned=0;bool toggled=false;InputSystem.onAfterUpdate+=Input;
  using(var trace=new StreamWriter(FU.D+"Videos/Automatic_Funding_Manual_Send_30.csv"))
  using(var movie=new FUMovie("Automatic_Funding_Manual_Send_30",30))
  try{trace.WriteLine("output,unityFrame,seconds,phase,panel,speed,runCoins,bank,purchased,delivered,saved,quarter,rawSha256");
   while(movie.Seconds<150){var game=FU.Find<SantaGameUI>();var main=FU.Find<SantaMainUI>();var a=D3GameAttribute.gameAttribute;double age=movie.Seconds-changed;key=phase==6?drive():Key.None;
    void Next(int next){phase=next;changed=movie.Seconds;}
    if(phase==0&&age>=3){home.Open();Next(1);}else if(phase==1&&age>=2){home.Later();Next(2);}else if(phase==2&&age>=1){main.Command("play");Next(3);}else if(phase==3&&game&&game.Ready&&!SantaFlow.Busy){Next(4);}else if(phase==4&&age>=2){if(a.distance!=0||game.gui.AutoRun)throw new Exception("Fresh Infinity must wait for Start");game.Command("start");Next(6);}else if(phase==6&&age>=22){earned=a.coin;if(earned<1)throw new Exception("Natural pickup not obtained");a.life=0;Next(7);}else if(phase==7&&game&&game.CurrentPanel=="FailPanel"){Next(8);}else if(phase==8&&age>=3){game.Command("home");Next(9);}else if(phase==9&&main&&main.Ready&&!SantaFlow.Busy){menu=main;home=main.GetComponent<GiftHome>();Next(10);}else if(phase==10&&age>=3){if(home.Showing)throw new Exception("Result auto-dispatched");home.Open();Next(11);}else if(phase==11&&age>=4){var p=GiftWallet.Book.Read();if(p.Purchased<2||p.Ready<2)throw new Exception("Actual earned coins did not purchase next wish");home.send.onClick.Invoke();Next(12);}else if(phase==12){if(!toggled&&Object.FindAnyObjectByType<GiftStage>()&&!home.loadingCover.activeSelf){home.speed.onClick.Invoke();toggled=true;}if(!home.Showing){Next(13);}}else if(phase==13&&age>=2)break;
    await Awaitable.EndOfFrameAsync();if(movie.Capture()){var p=GiftWallet.Book.Read();trace.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/30.0:F6},{phase},{FU.Find<SantaScreen>()?.CurrentPanel},{(a?a.speed:0):F4},{(a?a.coin:0):F4},{D3GameData.LoadCoin()},{p.Purchased},{p.Delivered},{p.Saved},{p.Quarter},{movie.RawHash}"));}await FU.Frames(1);
   }
   var final=GiftWallet.Book.Read();movie.Save(new{phase,earned,before,after=GiftWallet.Book.Encode(),method="Near-goal isolated save seeded at 99/100 and quarter 3/4; all filmed run coins collected by the actual controller and pickups. Failure deliberately requested after 22 seconds through the normal failure path. No result coin injection. Automatic purchase, idle Home, manual Send and two real deliveries in one continuous recording."});if(phase!=13||final.Delivered!=2||movie.Dropped!=0)throw new Exception("Incomplete automatic-funding/manual-send recording");return "Actual pickups funded the next wish; dispatch waited for Send; both ready wishes delivered";
  }finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());}
 }
}
