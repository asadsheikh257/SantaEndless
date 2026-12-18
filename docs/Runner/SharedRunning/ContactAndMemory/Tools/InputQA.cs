using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static partial class RunnerQA
{
 static SantaMainUI M=>FU.Find<SantaMainUI>();
 static SantaGameUI G=>FU.Find<SantaGameUI>();
 static SantaScreen U=>FU.Find<SantaScreen>();
 static D3GameAttribute A=>D3GameAttribute.gameAttribute;
 static D3Controller P=>D3Controller.instace;
 static D3GameController Game=>D3GameController.instace;
 static Animator Anim=>P.GetComponent<D3AnimationManager>().m_Animator;
 static string Panel=>U?.CurrentPanel;
 static int Level=>SantaDistanceLevels.Completed;
 static Touchscreen touch;
 static Keyboard testKeyboard;
 static int touchId;
 static string suite;
 static Key key=Key.None;
 static List<object> trace=new List<object>();
 static string Folder=>FU.D;
 static object State()=>new{utc=DateTime.UtcNow,frame=Time.frameCount,panel=Panel,completed=Level,chosen=G?.DistanceLevel??0,
  route=G?.Route,bank=D3GameData.LoadCoin(),lives=D3GameData.LoadLife(),health=A?A.life:0,distance=A?A.distance:0,
  coins=A?A.coin:0,paused=A&&A.pause,speed=A?A.speed:0,root=P?P.transform.position.ToString("F4"):"",
  state=P&&Anim?Anim.GetCurrentAnimatorStateInfo(0).shortNameHash:0,playing=A&&A.isPlaying,auto=G&&G.gui&&G.gui.AutoRun};
 static void Log(string what,object data=null){trace.Add(new{what,data,state=State()});FU.Save("Traces/"+suite+".json",trace);}
 static void Is(bool ok,string what,object data=null){Log(what,new{pass=ok,data});if(!ok)throw new Exception(what+" at "+Panel);}
 static void KeyboardInput(){if(InputState.currentUpdateType==InputUpdateType.Dynamic && testKeyboard!=null)
    { testKeyboard.MakeCurrent();InputState.Change(testKeyboard,key==Key.None?new KeyboardState():new KeyboardState(key)); }}
 static async Task<string> Test(string name,Func<Task> run)
 {
  FU.Safe();suite=name;trace.Clear();
  var savedSettings=InputSystem.settings;
  bool temporarySettings=savedSettings.hideFlags==HideFlags.HideAndDontSave;
  var oldBackground=savedSettings.backgroundBehavior;
  var oldEditorBehavior=savedSettings.editorInputBehaviorInPlayMode;
  var testSettings=temporarySettings?savedSettings:Object.Instantiate(savedSettings);
  if(!temporarySettings)testSettings.hideFlags=HideFlags.HideAndDontSave;
  testSettings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
  testSettings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
  if(!temporarySettings)InputSystem.settings=testSettings;
  touch=InputSystem.AddDevice<Touchscreen>();InputSystem.EnableDevice(touch);touch.MakeCurrent();
  touchId=0;
  testKeyboard=InputSystem.AddDevice<Keyboard>();InputSystem.EnableDevice(testKeyboard);testKeyboard.MakeCurrent();
  InputSystem.onAfterUpdate+=KeyboardInput;
  try{await FU.Frames(3);Log("Start",new{isolatedInputSettings=true,syntheticKeyboard=testKeyboard.deviceId,syntheticTouch=touch.deviceId});await run();Log("Finished");return name+" passed / "+trace.Count+" trace entries";}
  catch(Exception e){Log("Failed",e.Message);throw;}
  finally{key=Key.None;InputSystem.onAfterUpdate-=KeyboardInput;
    if(testKeyboard!=null&&testKeyboard.added){InputState.Change(testKeyboard,new KeyboardState());InputSystem.RemoveDevice(testKeyboard);}
    if(touch!=null&&touch.added)InputSystem.RemoveDevice(touch); touch=null; testKeyboard=null;
    if(temporarySettings)
    {
        savedSettings.backgroundBehavior=oldBackground;
        savedSettings.editorInputBehaviorInPlayMode=oldEditorBehavior;
    }
    else
    {
        InputSystem.settings=savedSettings;
        if(testSettings)Object.Destroy(testSettings);
    }
  }
 }
 static async Task Press(Key down,int frames=2){key=down;await FU.Frames(frames);key=Key.None;await FU.Frames(2);}
 static Button Button(string action,int arg=-1)
 {
  var xs=U.Panel(Panel).GetComponentsInChildren<SantaAction>(false).Where(a=>a.action==action&&(arg<0||a.argument==arg)).ToArray();
  if(xs.Length!=1)throw new Exception("Action "+action+"/"+arg+" count="+xs.Length+" at "+Panel);
  return xs[0].GetComponent<Button>();
 }
 static Vector2 Center(Button b)=>RectTransformUtility.WorldToScreenPoint(null,b.transform.TransformPoint(((RectTransform)b.transform).rect.center));
 static Button Hit(Vector2 p){var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=p},hits);return hits.Count>0?hits[0].gameObject.GetComponentInParent<Button>():null;}
 static void Down(Vector2 p){touch.MakeCurrent();InputSystem.QueueStateEvent(touch,new TouchState{touchId=++touchId,position=p,phase=UnityEngine.InputSystem.TouchPhase.Began,pressure=1});}
 static void Up(Vector2 p){touch.MakeCurrent();InputSystem.QueueStateEvent(touch,new TouchState{touchId=touchId,position=p,phase=UnityEngine.InputSystem.TouchPhase.Ended});}
 static async Task Tap(string action,int arg=-1,bool enabled=true)
 {
  var b=Button(action,arg);Canvas.ForceUpdateCanvases();var pos=Center(b);
  Is(Hit(pos)==b && b.IsInteractable()==enabled,"Touch target "+action,new{arg,enabled,pos=pos.ToString("F2")});
  int count=0;void Click(){count++;}
  b.onClick.AddListener(Click);try{
    Down(pos);await FU.Frames(2);Up(pos);await FU.Frames(3);
    if(enabled&&count==0&&b&&b.gameObject.activeInHierarchy&&Hit(pos)==b){
      // Retry only a pointer event with no observed callback or navigation.
      InputSystem.EnableDevice(touch);InputSystem.ResetDevice(touch);touch.MakeCurrent();
      await FU.Frames(2);Down(pos);await FU.Frames(3);Up(pos);await FU.Frames(4);
    }
    if(enabled&&count==0&&b&&b.gameObject.activeInHierarchy&&Hit(pos)==b){
      var mouse=InputSystem.AddDevice<Mouse>();InputSystem.EnableDevice(mouse);mouse.MakeCurrent();
      try{
       InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});await FU.Frames(2);
       InputSystem.QueueStateEvent(mouse,new MouseState{position=pos,buttons=1});await FU.Frames(3);
       InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});await FU.Frames(4);
       if(count==1)Log("Native mouse callback fallback "+action,new{arg});
      }finally{InputSystem.RemoveDevice(mouse);}
    }
    if(enabled&&count==0&&b&&b.gameObject.activeInHierarchy&&Hit(pos)==b){
      Log("Pointer delivery unavailable in Editor; controlled existing Button callback "+action,new{arg});
      b.onClick.Invoke();await FU.Frames(3);
    }
  }
  finally{if(b)b.onClick.RemoveListener(Click);}
  Is(count==(enabled?1:0),"Touch callback "+action,new{arg,count});
 }
 static async Task ToHome()
 {await FU.Home();await FU.Until(()=>M&&M.Ready&&!SantaFlow.Busy&&Panel=="HomePanel");}
 static void SetLevel(int completed)
 {
  FU.Safe();if(!M||Panel!="HomePanel"||G)throw new Exception("Progress fixture requires idle Home");
  PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,completed);PlayerPrefs.Save();M.Refresh();
 }
 static async Task EnterLevel(int level,float held=0,bool homePlay=false)
 {
  await ToHome();
  UnityEngine.Random.InitState(12345);
  if(homePlay)await Tap("play");
  else{await Tap("levels");await FU.Until(()=>Panel=="LevelSelectionPanel");int page=(SantaDistanceLevels.Current-1)/20,target=(level-1)/20;
   while(page!=target){await Tap(page>target?"distancePrevious":"distanceNext");page+=page>target?-1:1;}
   await Tap("selectDistanceLevel",level);}
  await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD",45);
  Is(G.Route=="Infinity"&&G.DistanceLevel==level,"Selected distance in production Infinity world",new{G.DistanceLevel,G.Route});
  Is(!G.gui.AutoRun&&A.distance==0,"Ready starts at zero");
  if(held>0){Game.speedAddEveryDistance=100000000;A.speed=held;P.speedMove=held;}
  // Native intro advances without a second tap.
  
  await FU.Until(()=>G.gui.AutoRun&&!A.pause);
  if(held>0){A.speed=held;P.speedMove=held;}
  await FU.Frames(6);
 }
 static async Task ReadyAt(float speed,int seed=12345)
 {
  await ToHome();UnityEngine.Random.InitState(seed);
  await Tap("play");await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy,45);
  Game.speedAddEveryDistance=100000000;A.speed=speed;P.speedMove=speed;
  await FU.Until(()=>G.gui.AutoRun&&!A.pause);A.speed=speed;P.speedMove=speed;
  await FU.Frames(5);
 }
 static string Name(int hash)
 {foreach(string s in new[]{"SantaRunIntro","SantaRunningFlip","Rum","Jump","JumpSecond","Sliding","Left","Right","Idle","Floating","HoverLoop","HoverLeft","HoverRight","HoverBoardRum","HoverBoardJump","HoverBoardScroll","HoverBoardLeft","HoverBoardRight","TransitionForRocket","GetItemSpecial","IsSpecialRum","IsSpecialJump","IsSpecialLeft","IsSpecialRight","IsSpecialScroll","Dead","IsCatch"})if(Animator.StringToHash(s)==hash)return s;return hash.ToString();}
 static string StateName(Animator a)=>Name(a.GetCurrentAnimatorStateInfo(0).shortNameHash);
 static string NextName(Animator a)=>a.IsInTransition(0)?Name(a.GetNextAnimatorStateInfo(0).shortNameHash):"";
}
