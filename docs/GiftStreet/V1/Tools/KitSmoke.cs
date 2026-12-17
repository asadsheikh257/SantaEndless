using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class KitSmoke
{
 const string Path="docs/GiftStreet/V1/KitSmoke.jsonl";
 static async Task Frames(int n){for(int i=0;i<n;i++)await Awaitable.NextFrameAsync();}
 static async Task Until(Func<bool> fn){float end=Time.realtimeSinceStartup+40;while(!fn()){if(Time.realtimeSinceStartup>end)throw new Exception("timeout");await Awaitable.NextFrameAsync();}}
 static void Log(string label,bool ok,object data)
 {File.AppendAllText(Path,JsonConvert.SerializeObject(new{label,ok,data,frame=Time.frameCount})+"\n");}
 static async Task Tap(Key key)
 {
  var previous=Keyboard.current;
  var device=InputSystem.AddDevice<Keyboard>();
  device.MakeCurrent();
  bool down=true;Action listener=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputSystem.QueueStateEvent(device,down?new KeyboardState(key):new KeyboardState());};
  InputSystem.onBeforeUpdate+=listener;
  try{await Frames(4);down=false;await Frames(4);}finally{InputSystem.onBeforeUpdate-=listener;InputSystem.RemoveDevice(device);if(previous!=null)previous.MakeCurrent();}
 }
 static async Task Swipe(Vector2 from, Vector2 to)
 {
   Vector2 pos=from;bool down=true;
   Action send=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputSystem.QueueStateEvent(Mouse.current,new MouseState{position=pos,buttons=(ushort)(down?1:0)});};
   InputSystem.onBeforeUpdate+=send;
   try{await Frames(3);pos=to;await Frames(4);down=false;await Frames(3);}
   finally{InputSystem.onBeforeUpdate-=send;InputSystem.QueueStateEvent(Mouse.current,new MouseState{position=to});}
 }
 static async Task Control(SantaGameUI ui, Vector2 direction, KeyCode configured)
 {
  if(!ui.gui.KeyInput&&ui.gui.TouchInput)await Swipe(new Vector2(Screen.width*.5f,Screen.height*.5f),new Vector2(Screen.width*.5f,Screen.height*.5f)+direction);
  else await Tap((Key)Enum.Parse(typeof(Key),configured.ToString(),true));
 }
 public static async Task<string> Test()
 {
  if(!Application.isPlaying||!File.Exists("Temp/StreetFixture.flag"))throw new Exception("test fixture");
  File.WriteAllText(Path,"");
  var main=Object.FindAnyObjectByType<SantaMainUI>();
  if(!main)throw new Exception("Home");
  D3GameData.SaveHoveBoard(6);SantaFlow.Select("NoEnemy");main.Command("play");
  await Until(()=>!SantaFlow.Busy&&Object.FindAnyObjectByType<SantaGameUI>()?.Ready==true);
  var ui=Object.FindAnyObjectByType<SantaGameUI>();ui.Command("start");await Frames(6);
  var a=D3GameAttribute.gameAttribute;var p=D3Controller.instace;
  Log("Production input",true,new{ui.gui.KeyInput,ui.gui.TouchInput,ui.gui.KeyCodeRight,ui.gui.KeyCodeUP,ui.gui.KeyCodeDown});
  float x=p.transform.position.x;
  await Control(ui,new Vector2(130,1),ui.gui.KeyCodeRight);Log("Configured lane",p.transform.position.x>x,new{before=x,after=p.transform.position.x});
  float y=p.transform.position.y;await Control(ui,new Vector2(1,130),ui.gui.KeyCodeUP);await Frames(5);
  Log("Configured jump",p.transform.position.y>y+.03f,new{before=y,after=p.transform.position.y});
  await Frames(50);await Control(ui,new Vector2(1,-130),ui.gui.KeyCodeDown);
  Log("Configured roll",p.isRoll,new{p.isRoll});
  ui.Command("board");await Frames(4);Log("Board control",p.IsHoverboard,new{p.IsHoverboard,stock=D3GameData.LoadHoveBoard()});
  var item=Object.FindObjectsByType<D3Item>().FirstOrDefault(i=>i.itemActive&&i.typeItem==D3Item.TypeItem.Coin);
  if(item){
   float coins=a.coin;int bank=D3GameData.LoadCoin();
   item.ItemGet(0,0,0,0,0);
   Log("Native coin pickup callback",a.coin>coins&&bank==D3GameData.LoadCoin(),new{before=coins,after=a.coin,bank,mode="existing ItemGet callback"});
  }else Log("Native coin pickup callback",false,new{reason="No active coin in current chunks"});
  ui.Command("pause");float dist=a.distance;int balance=D3GameData.LoadCoin();await Frames(12);
  Log("Pause score",a.distance==dist&&balance==D3GameData.LoadCoin(),new{dist,after=a.distance});
  ui.Command("settings");ui.settings.music.value=.21f;ui.settings.sfx.value=.31f;ui.Command("settingsDone");
  Log("Paused settings",ui.CurrentPanel=="PausePanel"&&a.pause&&Mathf.Abs(PlayerPrefs.GetFloat("SFXVolume")-.31f)<.001,new{ui.CurrentPanel,a.pause});
  ui.Command("resume");await Frames(12);Log("Resume progress",a.distance>dist,new{dist,after=a.distance});
  var power=Object.FindObjectsByType<D3Item>().FirstOrDefault(i=>i.itemActive&&i.typeItem==D3Item.TypeItem.ItemMagnet);
  if(power){power.ItemGet(0,0,0,0,0);await Frames(2);Log("Native magnet pickup callback",p.timeMagnet>0,new{p.timeMagnet,mode="existing ItemGet callback"});}
  else{p.Magnet(2);await Frames(2);Log("Magnet native controller",p.timeMagnet>0,new{p.timeMagnet,mode="controller callback, no active magnet pickup"});}
  ui.Command("home");await Until(()=>!SantaFlow.Busy&&Object.FindAnyObjectByType<SantaMainUI>()?.Ready==true);
  return "Native controls and callback regression recorded";
 }
}
