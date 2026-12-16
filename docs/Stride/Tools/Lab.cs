using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;using UnityEngine.UI;using UnityEngine.EventSystems;using Unity.Pipeline.Scripting;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using Object=UnityEngine.Object;
public static class Harness {
 public const string Doc="docs/Stride";
 public static async Task Until(Func<bool> test,double seconds=12){double end=EditorApplication.timeSinceStartup+seconds;await Wait.Until(()=>test()||EditorApplication.timeSinceStartup>=end,timeoutMs:(int)(seconds*1000)+1000,pollMs:0);if(!test())throw new TimeoutException("Condition not reached within "+seconds+"s");}
 public static async Task Frames(int n){int first=Time.frameCount;await Until(()=>Time.frameCount>=first+n,10);}
 public static async Task Delay(float seconds){float end=Time.realtimeSinceStartup+seconds;await Until(()=>Time.realtimeSinceStartup>=end,seconds+8);}
 public static async Task GameSeconds(float seconds){float end=Time.time+seconds;await Until(()=>Time.time>=end,seconds*5+10);}
 public static async Task Tap(Key key){Action apply=null;bool down=true;apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Keyboard.current,down?new KeyboardState(key):new KeyboardState());};InputSystem.onAfterUpdate+=apply;try{await Delay(.07f);down=false;await Delay(.07f);}finally{InputSystem.onAfterUpdate-=apply;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());}}
 public static async Task Pointer(Vector2 point,bool down){Action apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Mouse.current,new MouseState{position=point,buttons=(ushort)(down?1:0)});};InputSystem.onAfterUpdate+=apply;try{await Delay(.07f);}finally{InputSystem.onAfterUpdate-=apply;}}
 public static async Task Click(Button button){if(!button)throw new Exception("Unavailable button");await Until(()=>button&&button.gameObject.activeInHierarchy&&button.IsInteractable(),8);var scroll=button.GetComponentInParent<ScrollRect>();if(scroll&&scroll.viewport){Canvas.ForceUpdateCanvases();scroll.StopMovement();var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,button.GetComponent<RectTransform>());var content=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,scroll.content);var viewport=scroll.viewport.rect;float dx=viewport.center.x-bounds.center.x,dy=viewport.center.y-bounds.center.y;if(scroll.horizontal&&(bounds.min.x<viewport.xMin||bounds.max.x>viewport.xMax)&&content.size.x>viewport.width+1)scroll.horizontalNormalizedPosition=Mathf.Clamp01(scroll.horizontalNormalizedPosition-dx/(content.size.x-viewport.width));if(scroll.vertical&&(bounds.min.y<viewport.yMin||bounds.max.y>viewport.yMax)&&content.size.y>viewport.height+1)scroll.verticalNormalizedPosition=Mathf.Clamp01(scroll.verticalNormalizedPosition-dy/(content.size.y-viewport.height));await Frames(3);}Vector3 last=button.transform.position;double stable=EditorApplication.timeSinceStartup;await Until(()=>{Vector3 current=button.transform.position;if(Vector3.Distance(last,current)>.1f)stable=EditorApplication.timeSinceStartup;last=current;return EditorApplication.timeSinceStartup-stable>.25;},6);Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;Vector2 point=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));await Until(()=>{var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);if(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform)))return true;foreach(float fx in new[]{.1f,.3f,.5f,.7f,.9f})foreach(float fy in new[]{.1f,.3f,.5f,.7f,.9f}){Vector2 candidate=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(new Vector3(rect.rect.xMin+rect.rect.width*fx,rect.rect.yMin+rect.rect.height*fy)));hits.Clear();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=candidate},hits);if(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform))){point=candidate;return true;}}return false;},6);await Pointer(point,false);await Pointer(point,true);await Pointer(point,false);}
 public static Button Callback(GameObject root,string method)=>root.GetComponentsInChildren<Button>(true).FirstOrDefault(b=>b.gameObject.activeInHierarchy&&b.interactable&&Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)==method));
 public static async Task Resolution(int width,int height){var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var asm=typeof(EditorWindow).Assembly;var gv=asm.GetType("UnityEditor.GameView");var sizes=asm.GetType("UnityEditor.GameViewSizes");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var singleton=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);var group=sizes.GetProperty("currentGroup",flags).GetValue(singleton);var gt=group.GetType();int count=(int)gt.GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;for(int i=0;i<count;i++){var size=gt.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});string text=(string)size.GetType().GetProperty("displayText",flags).GetValue(size);if(text.Contains("PolishTest "+width+"x"+height))selected=i;}if(selected<0)throw new Exception("Owned portrait size missing");gv.GetProperty("selectedSizeIndex",flags).SetValue(view,selected);view.Focus();view.Repaint();await Frames(5);await Until(()=>Screen.width==width&&Screen.height==height,10);}
 public static object Snapshot(){var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var g=D3GUIManager.instance;var screen=Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>();return new{utc=DateTime.UtcNow.ToString("o"),scene=SceneManager.GetActiveScene().path,frame=Time.frameCount,time=Time.time,width=Screen.width,height=Screen.height,player=p?new{entity=p.GetEntityId().ToString(),x=p.transform.position.x,y=p.transform.position.y,z=p.transform.position.z,p.IsHoverboard,p.isSprint,p.IsSpecial,p.isRoll,p.timeMagnet,p.IsImmortality,p.EnableControl}:null,game=a?new{a.distance,a.coin,a.speed,a.starterSpeed,a.ScoreToWin,a.UseRandomScore,a.UseSpecificScore,a.MinScoreToWin,a.MaxScoreToWin,a.pause,a.life,a.lifeSave,a.isPlaying}:null,ui=g?new{ready=!g.AutoRun,pause=g.santaUI?g.santaUI.CurrentPanel=="PausePanel":g.PauseGui.activeInHierarchy,loss=g.santaUI?g.santaUI.CurrentPanel=="FailPanel":g.GameOverGui.activeInHierarchy,win=g.santaUI?g.santaUI.CurrentPanel=="CompletePanel":g.WinGameGui.activeInHierarchy,best=g.santaUI?g.santaUI.CurrentPanel=="ExistingFeedback":g.BestScoreGUI.activeInHierarchy}:null,modern=screen?new{screen.CurrentPanel,screen.Ready,SantaEndless.UI.SantaFlow.Busy,scenes=SceneManager.sceneCount}:null};}
 public static string RawNativeShot(string label){bool paused=EditorApplication.isPaused;EditorApplication.isPaused=true;var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var gv=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var render=gv.GetMethod("RenderView",flags,null,new[]{typeof(Vector2),typeof(bool)},null);int w=Screen.width,h=Screen.height;var image=new Texture2D(w,h,TextureFormat.RGBA32,false);var previous=RenderTexture.active;string path=Doc+"/Evidence/Screenshots/"+label+".png";Directory.CreateDirectory(Path.GetDirectoryName(path));try{Canvas.ForceUpdateCanvases();RenderTexture.active=(RenderTexture)render.Invoke(view,new object[]{new Vector2(w,h),false});image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();if(SystemInfo.graphicsUVStartsAtTop){var pixels=image.GetRawTextureData<Color32>();for(int y=0;y<h/2;y++)for(int x=0;x<w;x++){int a=y*w+x,b=(h-1-y)*w+x;var value=pixels[a];pixels[a]=pixels[b];pixels[b]=value;}image.Apply();}File.WriteAllBytes(path,image.EncodeToPNG());}finally{RenderTexture.active=previous;Object.DestroyImmediate(image);EditorApplication.isPaused=paused;}return path.Substring(Doc.Length+1);}
 public static async Task LoadGame(string name){string previous=D3GameController.instace?D3GameController.instace.GetEntityId().ToString():null;SceneManager.LoadScene(name);await Until(()=>SceneManager.GetActiveScene().name==name&&D3GameController.instace&&D3GameController.instace.GetEntityId().ToString()!=previous&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,30);await Frames(10);if(D3GUIManager.instance)await Until(()=>!D3GUIManager.instance.PanelFade.activeInHierarchy,20);}
 public static async Task EnterGameRoute(string scene){string title=scene=="GameSceneinfintyRunner"?"TitleInfintyRunner":scene=="GameSceneNoEnemy"?"TitleNoEnemy":"TitleScene";SceneManager.LoadScene(title);await Until(()=>SceneManager.GetActiveScene().name==title&&D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,40);await Delay(.5f);await Click(D3TitleCharacter.instance.BtnPlay);if(title=="TitleScene"){int id=int.Parse(scene.Substring(scene.Length-1));await Until(()=>Object.FindObjectsByType<D3LevelObject>().Any(l=>l.LevelID==id&&l.LevelButton.gameObject.activeInHierarchy&&l.LevelButton.interactable),15);await Click(Object.FindObjectsByType<D3LevelObject>().Single(l=>l.LevelID==id&&l.LevelButton.gameObject.activeInHierarchy).LevelButton);}await Until(()=>SceneManager.GetActiveScene().name==scene&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,40);await Frames(5);if(D3GUIManager.instance)await Until(()=>!D3GUIManager.instance.PanelFade.activeInHierarchy,20);}

}
public static class CaptureSupport
{
 public static SantaEndless.UI.SantaScreen Screen=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>();
 public static async System.Threading.Tasks.Task Stable(string panel=null){await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Screen&&Screen.Ready&&(panel==null||Screen.CurrentPanel==panel),100);}
 public static async System.Threading.Tasks.Task<object> Shot(string label,string expected,bool assertLayout=false)
 {
  bool priorPause=UnityEditor.EditorApplication.isPaused;UnityEditor.EditorApplication.isPaused=false;
  try{
   await Stable(expected);
   foreach(var text in Screen.GetComponentsInChildren<TMPro.TMP_Text>(false))text.ForceMeshUpdate();UnityEngine.Canvas.ForceUpdateCanvases();
   int requestedFrame=UnityEngine.Time.frameCount,requestedRender=UnityEngine.Time.renderedFrameCount;
   await Harness.Until(()=>Screen&&Screen.CurrentPanel==expected&&UnityEngine.Time.frameCount>=requestedFrame+3&&UnityEngine.Time.renderedFrameCount>=requestedRender+2,20);
   // Pause only AFTER actual completed renders. The native Game-view read then has
   // stable pixels; no end-of-frame await is attempted while the Editor is paused.
   UnityEditor.EditorApplication.isPaused=true;
   var settled=new System.Threading.Tasks.TaskCompletionSource<bool>();UnityEditor.EditorApplication.delayCall+=()=>settled.SetResult(true);await settled.Task;
   if(!Screen||Screen.CurrentPanel!=expected)throw new System.Exception("Capture state changed");
   var screen=Screen;int frame=UnityEngine.Time.frameCount,render=UnityEngine.Time.renderedFrameCount;
   var safe=screen.GetComponent<SantaEndless.UI.SantaSafeArea>();var corners=new UnityEngine.Vector3[4];safe.contentRoot.GetWorldCorners(corners);
   string image=Harness.RawNativeShot(label);string full=Harness.Doc+"/"+image;byte[] bytes=System.IO.File.ReadAllBytes(full);string sha=System.BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
   var report=new{label,expectedPanel=expected,actualPanel=screen.CurrentPanel,scene=screen.gameObject.scene.path,route=screen is SantaEndless.UI.SantaGameUI game?game.Route:"Home",requestedFrame,requestedRender,frame,renderedFrame=render,frameAfter=UnityEngine.Time.frameCount,renderAfter=UnityEngine.Time.renderedFrameCount,width=UnityEngine.Screen.width,height=UnityEngine.Screen.height,safeArea=new{x=UnityEngine.Screen.safeArea.x,y=UnityEngine.Screen.safeArea.y,width=UnityEngine.Screen.safeArea.width,height=UnityEngine.Screen.safeArea.height},safeAreaFixture=!safe.enabled?"Explicit runtime RectTransform fixture; native Screen.safeArea unchanged":"Native Screen.safeArea",reservedReferenceUnits=safe.reservedTop,contentTop=corners.Max(p=>p.y),safeAnchorMin=safe.safeAreaRoot.anchorMin.ToString(),safeAnchorMax=safe.safeAreaRoot.anchorMax.ToString(),clock=new{timeScale=UnityEngine.Time.timeScale,editorPaused=UnityEditor.EditorApplication.isPaused,gamePaused=D3GameAttribute.gameAttribute?D3GameAttribute.gameAttribute.pause:(bool?)null},foregroundPanels=screen.panels.Count(p=>p.gameObject.activeInHierarchy),image,sha256=sha,bytes=bytes.Length,method="Wait expected panel + TMP/layout + >=3 PlayerLoop and >=2 rendered frames, then freeze and read the native Game-view render target. No generated/cropped/recolored pixels."};
   System.IO.File.WriteAllText(Harness.Doc+"/Evidence/"+label+".capture.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
   if(report.actualPanel!=expected||report.foregroundPanels!=1||report.frameAfter!=frame||report.renderAfter!=render||bytes.Length<1000)throw new System.Exception("Capture output/frame/state invalid: "+label);
   return report;
  }finally{UnityEditor.EditorApplication.isPaused=priorPause;}
 }
 public static async System.Threading.Tasks.Task Click(string action,int arg=0){var a=Screen.GetComponentsInChildren<SantaEndless.UI.SantaAction>(true).First(x=>x.action==action&&x.argument==arg&&x.gameObject.activeInHierarchy);await Harness.Click(a.GetComponent<UnityEngine.UI.Button>());}
}
public static class NormalRunDriver
{
 static D3Controller player;
 static readonly UnityEngine.Collider[] hits=new UnityEngine.Collider[64];
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState none=new UnityEngine.InputSystem.LowLevel.KeyboardState();
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState left=new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.A);
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState right=new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.D);
 static readonly UnityEngine.InputSystem.LowLevel.KeyboardState jump=new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.W);
 static int lastPulse=-100;
 static bool Blocked(float x){var p=player.transform.position;int count=UnityEngine.Physics.OverlapBoxNonAlloc(new UnityEngine.Vector3(x,.5f,p.z+5),new UnityEngine.Vector3(.28f,.4f,2.5f),hits,UnityEngine.Quaternion.identity,~0,UnityEngine.QueryTriggerInteraction.Collide);for(int i=0;i<count;i++){var c=hits[i];if(!c||c.transform.IsChildOf(player.transform))continue;var item=c.GetComponentInParent<D3Item>();if(item&&item.typeItem==D3Item.TypeItem.Obstacle)return true;}return false;}
 static void Input(){if(UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||!player||!D3GameAttribute.gameAttribute||D3GameAttribute.gameAttribute.pause)return;var state=none;int frame=UnityEngine.Time.frameCount;if(frame-lastPulse>12&&Blocked(player.transform.position.x)){float x=player.transform.position.x;if(x>-.5f&&!Blocked(-2)){state=left;lastPulse=frame;}else if(x<.5f&&!Blocked(2)){state=right;lastPulse=frame;}else if(!player.isRoll){state=jump;lastPulse=frame;}}UnityEngine.InputSystem.LowLevel.InputState.Change(UnityEngine.InputSystem.Keyboard.current,state);}
 public static void Start(){Stop();player=D3Controller.instace;lastPulse=-100;UnityEngine.InputSystem.InputSystem.onAfterUpdate+=Input;}
 public static void Stop(){UnityEngine.InputSystem.InputSystem.onAfterUpdate-=Input;player=null;System.Array.Clear(hits,0,hits.Length);}
}
public static class BaselineStates
{
 public static async System.Threading.Tasks.Task<object> Menu(){UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;UnityEngine.QualitySettings.vSyncCount=0;UnityEngine.Application.targetFrameRate=60;await CaptureSupport.Stable("HomePanel");await Harness.Resolution(720,1280);var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;await CaptureSupport.Shot("Final_Home_Santa_720","HomePanel");await CaptureSupport.Click("characters");await CaptureSupport.Shot("Final_Characters_Santa_720","CharacterSelectionPanel");ui.Command("home");await CaptureSupport.Click("settings");await CaptureSupport.Shot("Final_Main_Settings_720","SettingsPanel");ui.Command("settingsDone");return new{panel=ui.CurrentPanel,scope="Matched pre-profile panel sequence"};}
 public static async System.Threading.Tasks.Task<object> Ready(){UnityEditor.EditorApplication.isPaused=false;var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;ui.Command("home");UnityEngine.Random.InitState(12345);SantaEndless.UI.SantaFlow.Select("Infinity");await CaptureSupport.Click("play");await CaptureSupport.Stable("GameplayHUD");await Harness.Delay(.75f);return Harness.Snapshot();}
 public static async System.Threading.Tasks.Task<object> Run(){UnityEditor.EditorApplication.isPaused=false;await CaptureSupport.Stable();var game=CaptureSupport.Screen as SantaEndless.UI.SantaGameUI;if(game.CurrentPanel!="GameplayHUD"||game.gui.AutoRun){UnityEngine.Random.InitState(12345);game.Command("retry");await CaptureSupport.Stable("GameplayHUD");}NormalRunDriver.Start();await CaptureSupport.Click("start");await Harness.Until(()=>D3GUIManager.instance.AutoRun&&D3GameAttribute.gameAttribute.distance>=10,12);UnityEditor.EditorApplication.isPaused=true;return Harness.Snapshot();}
 public static async System.Threading.Tasks.Task<object> PausedSettings(){UnityEditor.EditorApplication.isPaused=false;var ui=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;ui.Command("pause");ui.Command("settings");await CaptureSupport.Stable("SettingsPanel");await CaptureSupport.Shot("Final_Game_Settings_720","SettingsPanel");return Harness.Snapshot();}
}

public static class Lab {
 static string Dir="docs/Stride/Evidence/";
 static string Tag=>File.ReadAllText("Temp/StrideTag").Trim();
 static async Task Enter(float speed,int id=0){
  EditorApplication.isPaused=false;Time.timeScale=1;Time.captureFramerate=0;QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
  await CaptureSupport.Stable();
  if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
  await Harness.Resolution(720,1280);
  var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
  ui.shop.selectPlayer=id;PlayerPrefs.SetInt("SelectPlayer",id);PlayerPrefs.SetInt("Life",20);ui.Show("HomePanel");
  SantaEndless.UI.SantaFlow.Select("Infinity");UnityEngine.Random.InitState(12345);ui.Command("play");await CaptureSupport.Stable("GameplayHUD");
  await Harness.Frames(8); Time.captureFramerate=120;UnityEngine.Random.InitState(12345);
  ((SantaEndless.UI.SantaGameUI)CaptureSupport.Screen).Command("start");D3GameAttribute.gameAttribute.speed=speed;
 }
 public static async Task<object> Probe(){
  await Enter(18);
  var root=D3Controller.instace.transform;var a=root.GetComponent<Animator>();
  var bones=new[]{HumanBodyBones.LeftToes,HumanBodyBones.RightToes,HumanBodyBones.LeftFoot,HumanBodyBones.RightFoot,HumanBodyBones.LeftUpperLeg,HumanBodyBones.LeftLowerLeg}.Select(a.GetBoneTransform).ToArray();
  var data=new List<float[]>();
  var skin=root.GetComponentInChildren<SkinnedMeshRenderer>();var m=new Mesh();var verts=new List<Vector3>();
  try{for(int i=0;i<134;i++){
   await Awaitable.EndOfFrameAsync();
   var s=a.GetCurrentAnimatorStateInfo(0);var p=root.position;var row=new List<float>{i,s.normalizedTime,p.z,p.y,s.IsName("Rum")?1:0};
   foreach(var bone in bones){var q=bone.position-p;row.Add(q.y);row.Add(q.z);}
   skin.BakeMesh(m);m.GetVertices(verts);var mat=skin.transform.localToWorldMatrix;float l=999,r=999;
   foreach(var v in verts){var q=mat.MultiplyPoint3x4(v)-p;if(q.x<0)l=Mathf.Min(l,q.y);else r=Mathf.Min(r,q.y);}
   row.Add(l);row.Add(r);data.Add(row.ToArray());
  }}finally{Object.DestroyImmediate(m);Time.captureFramerate=0;EditorApplication.isPaused=true;}
  File.WriteAllText(Dir+Tag+"Probe.json",JsonConvert.SerializeObject(data));return new{root.name,count=data.Count};
 }
 static object Memory(){
  return new{allocated=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),managed=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(),heap=UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong(),assets=new[]{typeof(Texture2D),typeof(RenderTexture),typeof(AnimationClip),typeof(Material),typeof(Mesh),typeof(Animator),typeof(AudioClip),typeof(SkinnedMeshRenderer),typeof(GameObject)}.Select(t=>{var o=Resources.FindObjectsOfTypeAll(t);return new{t.Name,count=o.Length,bytes=o.Sum(v=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(v))};}).ToArray()};
 }
 public static async Task<object> Compare(){
  var tag=Tag;var reports=new List<object>();Directory.CreateDirectory(Dir+"Profiler");
  try{for(int j=0;j<4;j++){
   await Enter(18);var player=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var cam=D3CameraFollow.instace;
   var rows=new float[96,8];var enemy=D3EnemyController.instance;
   for(int k=0;k<42;k++)await Awaitable.EndOfFrameAsync();
   var pre=Memory();
   for(int k=0;k<20;k++)await Awaitable.EndOfFrameAsync();
   UnityEditorInternal.ProfilerDriver.ClearAllFrames();
   UnityEditorInternal.ProfilerDriver.profileEditor=false;
   UnityEditorInternal.ProfilerDriver.enabled=true;
   for(int k=0;k<96;k++){
    await Awaitable.EndOfFrameAsync();
    rows[k,0]=a.distance;rows[k,1]=player.transform.position.z;rows[k,2]=cam.transform.position.z;rows[k,3]=UnityStats.drawCalls;rows[k,4]=UnityStats.triangles;rows[k,5]=UnityStats.setPassCalls;rows[k,6]=a.speed;rows[k,7]=Time.frameCount;
   }
   UnityEditorInternal.ProfilerDriver.enabled=false;
   if(j>0)UnityEditorInternal.ProfilerDriver.SaveProfile(Path.GetFullPath(Dir+"Profiler/"+tag+j+".data"));
   var post=Memory();
   reports.Add(new{j,pre,post,rows,state=Harness.Snapshot(),cam=cam.transform.position.ToString("F4"),enemy=enemy?enemy.transform.position.ToString("F4"):"none"});
   File.WriteAllText(Dir+tag+"Stats.json",JsonConvert.SerializeObject(reports));
  }}finally{UnityEditorInternal.ProfilerDriver.enabled=false;Time.captureFramerate=0;EditorApplication.isPaused=true;}
  return reports.Count;
 }
 public static async Task<object> Draw(){
 await Enter(7);Time.captureFramerate=60;
 for(int i=0;i<86;i++)await Awaitable.EndOfFrameAsync();
 Time.timeScale=0;Time.captureFramerate=0;
 var e=Object.FindAnyObjectByType<D3EnemyController>();var c=D3CameraFollow.instace;var r=D3Controller.instace;
 var rows=new List<object>();var renderers=Object.FindObjectsByType<Renderer>();
 var groups=renderers.Where(x=>x.isVisible).SelectMany(x=>x.sharedMaterials.Where(m=>m).Select(m=>new{m,x})).GroupBy(x=>x.m).Select(g=>new{g.Key.name,g.Key.enableInstancing,shader=g.Key.shader.name,count=g.Count(),kind=g.First().x.GetType().Name}).ToArray();
 async Task Sample(string label){
 for(int k=0;k<6;k++)await Awaitable.EndOfFrameAsync();
 rows.Add(new{label,UnityStats.drawCalls,UnityStats.triangles,UnityStats.setPassCalls,visible=renderers.Count(x=>x.isVisible),eye=c.transform.position.ToString("F4"),player=r.transform.position.ToString("F4")});
 }
 var parts=e?e.GetComponentsInChildren<Renderer>():new Renderer[0];
 var old=c.transform.position;var rig=e?e.transform.Find("Bip001"):null;
 try{
 await Sample("full");
 c.enabled=false;
 await Sample("no camera callbacks");
 c.enabled=true;
 foreach(var x in parts)x.forceRenderingOff=true;
 await Sample("chaser suppressed");
 foreach(var x in parts)x.forceRenderingOff=false;
 await Sample("restored");
 var particles=renderers.OfType<ParticleSystemRenderer>().Where(x=>x.enabled&&!x.forceRenderingOff).ToArray();
 foreach(var x in particles)x.forceRenderingOff=true;
 await Sample("no particles");
 foreach(var x in particles)x.forceRenderingOff=false;
 await Sample("restored again");
 var details=renderers.Where(x=>x.isVisible&&x.GetComponent<MeshFilter>()).GroupBy(x=>x.GetComponent<MeshFilter>()?.sharedMesh?.name??x.name).Select(g=>new{g.Key,count=g.Count(),slots=g.First().sharedMaterials.Length,sub=g.First().GetComponent<MeshFilter>()?.sharedMesh?.subMeshCount,shadows=g.First().shadowCastingMode.ToString()}).ToArray();
 var anim=e.GetComponent<Animator>();var pos=rig.localPosition;var prior=(Vector3)typeof(D3EnemyController).GetField("unshiftedRigPosition",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(e);
 e.enabled=false;anim.enabled=false;rig.localPosition=prior;
 await Sample("previous rig offset");
 rig.localPosition=pos;await Sample("current offset frozen");
 anim.enabled=true;e.enabled=true;
 var layers=Object.FindObjectsByType<Collider>().GroupBy(x=>x.gameObject.layer).Select(g=>new{g.Key,count=g.Count(),obstacles=g.Count(x=>x.TryGetComponent<D3Item>(out var item)&&item.typeItem.ToString().Contains("Obstacle"))});
 File.WriteAllText(Dir+Tag+"Draw.json",JsonConvert.SerializeObject(new{rows,groups,layers,details,prior=prior.ToString(),pos=pos.ToString(),chaser=parts.Length,rig=rig?rig.position.ToString():null,state=Harness.Snapshot()},Formatting.Indented));
 }finally{EditorApplication.isPaused=true;Time.timeScale=1;}
 return rows;
 }
 public static async Task<object> Radio(){
  await Enter(7);Time.captureFramerate=60;
  for(int i=0;i<86;i++)await Awaitable.EndOfFrameAsync();
  Time.timeScale=0;Time.captureFramerate=0;
  var e=Object.FindAnyObjectByType<D3EnemyController>();
  var filters=e.GetComponentsInChildren<MeshFilter>();
  var a=filters.Single(m=>m.name=="ChamferBox004");var b=filters.Single(m=>m.name=="Cylinder003");
  var antenna=b.GetComponent<MeshRenderer>();
  var old=a.sharedMesh;
  var mesh=new Mesh();
  mesh.CombineMeshes(new[]{new CombineInstance{mesh=old,transform=Matrix4x4.identity},new CombineInstance{mesh=b.sharedMesh,transform=Matrix4x4.TRS(b.transform.localPosition,b.transform.localRotation,b.transform.localScale)}});
  var rows=new List<object>();
  try{
   foreach(bool merged in new[]{false,true,false}){
    a.sharedMesh=merged?mesh:old;antenna.enabled=!merged;
    for(int i=0;i<5;i++)await Awaitable.EndOfFrameAsync();
    var image=ScreenCapture.CaptureScreenshotAsTexture();
    var pixels=image.EncodeToPNG();Object.DestroyImmediate(image);
    File.WriteAllBytes(Dir+"Screenshots/Radio"+rows.Count+".png",pixels);
    rows.Add(new{merged,UnityStats.drawCalls,UnityStats.triangles,hash=BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(pixels))});
   }
   File.WriteAllText(Dir+"Radio.json",JsonConvert.SerializeObject(rows));
   return rows;
  }finally{a.sharedMesh=old;antenna.enabled=true;Object.DestroyImmediate(mesh);EditorApplication.isPaused=true;Time.timeScale=1;}
 }
}
