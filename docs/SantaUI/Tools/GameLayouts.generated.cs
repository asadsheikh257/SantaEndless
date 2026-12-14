using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;using UnityEngine.UI;using UnityEngine.EventSystems;using Unity.Pipeline.Scripting;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using Object=UnityEngine.Object;
public static class Harness {
 public const string Doc="docs/SantaUI";
 public static async Task Until(Func<bool> test,double seconds=12){double end=EditorApplication.timeSinceStartup+seconds;await Wait.Until(()=>test()||EditorApplication.timeSinceStartup>=end,timeoutMs:(int)(seconds*1000)+1000,pollMs:0);if(!test())throw new TimeoutException("Condition not reached within "+seconds+"s");}
 public static async Task Frames(int n){int first=Time.frameCount;await Until(()=>Time.frameCount>=first+n,10);}
 public static async Task Delay(float seconds){float end=Time.realtimeSinceStartup+seconds;await Until(()=>Time.realtimeSinceStartup>=end,seconds+8);}
 public static async Task GameSeconds(float seconds){float end=Time.time+seconds;await Until(()=>Time.time>=end,seconds*5+10);}
 public static async Task Tap(Key key){Action apply=null;bool down=true;apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Keyboard.current,down?new KeyboardState(key):new KeyboardState());};InputSystem.onAfterUpdate+=apply;try{await Delay(.07f);down=false;await Delay(.07f);}finally{InputSystem.onAfterUpdate-=apply;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());}}
 public static async Task Pointer(Vector2 point,bool down){Action apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Mouse.current,new MouseState{position=point,buttons=(ushort)(down?1:0)});};InputSystem.onAfterUpdate+=apply;try{await Delay(.07f);}finally{InputSystem.onAfterUpdate-=apply;}}
 public static async Task Click(Button button){if(!button)throw new Exception("Unavailable button");await Until(()=>button&&button.gameObject.activeInHierarchy&&button.IsInteractable(),8);var scroll=button.GetComponentInParent<ScrollRect>();if(scroll&&scroll.viewport){Canvas.ForceUpdateCanvases();scroll.StopMovement();var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,button.GetComponent<RectTransform>());var content=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,scroll.content);var viewport=scroll.viewport.rect;float dx=viewport.center.x-bounds.center.x,dy=viewport.center.y-bounds.center.y;if(scroll.horizontal&&(bounds.min.x<viewport.xMin||bounds.max.x>viewport.xMax)&&content.size.x>viewport.width+1)scroll.horizontalNormalizedPosition=Mathf.Clamp01(scroll.horizontalNormalizedPosition-dx/(content.size.x-viewport.width));if(scroll.vertical&&(bounds.min.y<viewport.yMin||bounds.max.y>viewport.yMax)&&content.size.y>viewport.height+1)scroll.verticalNormalizedPosition=Mathf.Clamp01(scroll.verticalNormalizedPosition-dy/(content.size.y-viewport.height));await Frames(3);}Vector3 last=button.transform.position;double stable=EditorApplication.timeSinceStartup;await Until(()=>{Vector3 current=button.transform.position;if(Vector3.Distance(last,current)>.1f)stable=EditorApplication.timeSinceStartup;last=current;return EditorApplication.timeSinceStartup-stable>.25;},6);Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;Vector2 point=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));await Until(()=>{var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);if(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform)))return true;foreach(float fx in new[]{.1f,.3f,.5f,.7f,.9f})foreach(float fy in new[]{.1f,.3f,.5f,.7f,.9f}){Vector2 candidate=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(new Vector3(rect.rect.xMin+rect.rect.width*fx,rect.rect.yMin+rect.rect.height*fy)));hits.Clear();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=candidate},hits);if(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform))){point=candidate;return true;}}return false;},6);await Pointer(point,false);await Pointer(point,true);await Pointer(point,false);}
 public static Button Callback(GameObject root,string method)=>root.GetComponentsInChildren<Button>(true).FirstOrDefault(b=>b.gameObject.activeInHierarchy&&b.interactable&&Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)==method));
 public static async Task Resolution(int width,int height){var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var asm=typeof(EditorWindow).Assembly;var gv=asm.GetType("UnityEditor.GameView");var sizes=asm.GetType("UnityEditor.GameViewSizes");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var singleton=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);var group=sizes.GetProperty("currentGroup",flags).GetValue(singleton);var gt=group.GetType();int count=(int)gt.GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;for(int i=0;i<count;i++){var size=gt.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});string text=(string)size.GetType().GetProperty("displayText",flags).GetValue(size);if(text.Contains("SantaUI "+width+"x"+height))selected=i;}if(selected<0)throw new Exception("Owned portrait size missing");gv.GetProperty("selectedSizeIndex",flags).SetValue(view,selected);view.Focus();view.Repaint();await Frames(5);await Until(()=>Screen.width==width&&Screen.height==height,10);}
 public static object Snapshot(){var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var g=D3GUIManager.instance;var screen=Object.FindFirstObjectByType<SantaEndless.UI.SantaScreen>();return new{utc=DateTime.UtcNow.ToString("o"),scene=SceneManager.GetActiveScene().path,frame=Time.frameCount,time=Time.time,width=Screen.width,height=Screen.height,player=p?new{entity=p.GetEntityId().ToString(),x=p.transform.position.x,y=p.transform.position.y,z=p.transform.position.z,p.IsHoverboard,p.isSprint,p.IsSpecial,p.isRoll,p.timeMagnet,p.IsImmortality,p.EnableControl}:null,game=a?new{a.distance,a.coin,a.speed,a.starterSpeed,a.ScoreToWin,a.UseRandomScore,a.UseSpecificScore,a.MinScoreToWin,a.MaxScoreToWin,a.pause,a.life,a.lifeSave,a.isPlaying}:null,ui=g?new{ready=!g.AutoRun,pause=g.santaUI?g.santaUI.CurrentPanel=="PausePanel":g.PauseGui.activeInHierarchy,loss=g.santaUI?g.santaUI.CurrentPanel=="FailPanel":g.GameOverGui.activeInHierarchy,win=g.santaUI?g.santaUI.CurrentPanel=="CompletePanel":g.WinGameGui.activeInHierarchy,best=g.santaUI?g.santaUI.CurrentPanel=="ExistingFeedback":g.BestScoreGUI.activeInHierarchy}:null,modern=screen?new{screen.CurrentPanel,screen.Ready,SantaEndless.UI.SantaFlow.Busy,scenes=SceneManager.sceneCount}:null};}
 public static string Shot(string label){bool paused=EditorApplication.isPaused;EditorApplication.isPaused=true;var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var gv=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var render=gv.GetMethod("RenderView",flags,null,new[]{typeof(Vector2),typeof(bool)},null);int w=Screen.width,h=Screen.height;var image=new Texture2D(w,h,TextureFormat.RGBA32,false);var previous=RenderTexture.active;string path=Doc+"/Evidence/Screenshots/"+label+".png";Directory.CreateDirectory(Path.GetDirectoryName(path));try{Canvas.ForceUpdateCanvases();RenderTexture.active=(RenderTexture)render.Invoke(view,new object[]{new Vector2(w,h),false});image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();if(SystemInfo.graphicsUVStartsAtTop){var pixels=image.GetRawTextureData<Color32>();for(int y=0;y<h/2;y++)for(int x=0;x<w;x++){int a=y*w+x,b=(h-1-y)*w+x;var value=pixels[a];pixels[a]=pixels[b];pixels[b]=value;}image.Apply();}File.WriteAllBytes(path,image.EncodeToPNG());}finally{RenderTexture.active=previous;Object.DestroyImmediate(image);EditorApplication.isPaused=paused;}return path.Substring(Doc.Length+1);}
 public static async Task LoadGame(string name){string previous=D3GameController.instace?D3GameController.instace.GetEntityId().ToString():null;SceneManager.LoadScene(name);await Until(()=>SceneManager.GetActiveScene().name==name&&D3GameController.instace&&D3GameController.instace.GetEntityId().ToString()!=previous&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,30);await Frames(10);if(D3GUIManager.instance)await Until(()=>!D3GUIManager.instance.PanelFade.activeInHierarchy,20);}
 public static async Task EnterGameRoute(string scene){string title=scene=="GameSceneinfintyRunner"?"TitleInfintyRunner":scene=="GameSceneNoEnemy"?"TitleNoEnemy":"TitleScene";SceneManager.LoadScene(title);await Until(()=>SceneManager.GetActiveScene().name==title&&D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,40);await Delay(.5f);await Click(D3TitleCharacter.instance.BtnPlay);if(title=="TitleScene"){int id=int.Parse(scene.Substring(scene.Length-1));await Until(()=>Object.FindObjectsByType<D3LevelObject>().Any(l=>l.LevelID==id&&l.LevelButton.gameObject.activeInHierarchy&&l.LevelButton.interactable),15);await Click(Object.FindObjectsByType<D3LevelObject>().Single(l=>l.LevelID==id&&l.LevelButton.gameObject.activeInHierarchy).LevelButton);}await Until(()=>SceneManager.GetActiveScene().name==scene&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,40);await Frames(5);if(D3GUIManager.instance)await Until(()=>!D3GUIManager.instance.PanelFade.activeInHierarchy,20);}

}
public static class FullChecks
{
 static readonly System.Collections.Generic.List<object> rows=System.IO.File.Exists(Harness.Doc+"/Evidence/FULL_CHECKS.json")?Newtonsoft.Json.Linq.JArray.Parse(System.IO.File.ReadAllText(Harness.Doc+"/Evidence/FULL_CHECKS.json")).Select(t=>(object)t).ToList():new System.Collections.Generic.List<object>();
 static void Record(string id,bool pass,object detail){rows.Add(new{id,status=pass?"PASS":"FAIL",detail,utc=System.DateTime.UtcNow.ToString("o")});System.IO.File.WriteAllText(Harness.Doc+"/Evidence/FULL_CHECKS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));if(!pass)throw new System.Exception(id);}
 static SantaEndless.UI.SantaScreen Screen=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>();
 static async System.Threading.Tasks.Task Stable(){await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Screen&&Screen.Ready,100);await Harness.Frames(3);}
 static async System.Threading.Tasks.Task Click(string action,int arg=0){var a=Screen.GetComponentsInChildren<SantaEndless.UI.SantaAction>(true).First(x=>x.action==action&&x.argument==arg&&x.gameObject.activeInHierarchy);await Harness.Click(a.GetComponent<UnityEngine.UI.Button>());await Harness.Frames(2);}
 static void StableOwners(string label)
 {
  var s=Screen;var roots=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
  var listeners=UnityEngine.Object.FindObjectsByType<UnityEngine.AudioListener>().Count(c=>c.isActiveAndEnabled);
  var events=UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Count(e=>e.isActiveAndEnabled);
  var cameras=UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>().Where(c=>c.isActiveAndEnabled).Select(c=>new{c.name,target=c.targetTexture?c.targetTexture.name:"screen"}).ToArray();
  Record(label,UnityEngine.SceneManagement.SceneManager.sceneCount==1&&s.panels.Count(p=>p.gameObject.activeInHierarchy)==1&&events==1&&listeners==1,new{scene=s.gameObject.scene.name,s.CurrentPanel,listeners,events,cameras,controllers=UnityEngine.Object.FindObjectsByType<D3Controller>().Length});
 }
 public static object Layout(string label)
 {
  UnityEngine.Canvas.ForceUpdateCanvases();var s=Screen;var safe=s.GetComponent<SantaEndless.UI.SantaSafeArea>();var points=new UnityEngine.Vector3[4];safe.contentRoot.GetWorldCorners(points);float maxY=points.Max(p=>p.y);
  var violations=s.GetComponentsInChildren<UnityEngine.UI.Selectable>(false).Where(c=>c.isActiveAndEnabled).Select(c=>{((UnityEngine.RectTransform)c.transform).GetWorldCorners(points);return new{name=c.name,top=points.Max(p=>p.y)};}).Where(c=>c.top>maxY+1).ToArray();
  var text=s.GetComponentsInChildren<TMPro.TMP_Text>(false).Where(t=>t.isActiveAndEnabled).Select(t=>new{t.name,t.text,t.isTextOverflowing,width=t.rectTransform.rect.width,height=t.rectTransform.rect.height,t.fontSize}).ToArray();
  var report=new{label,width=UnityEngine.Screen.width,height=UnityEngine.Screen.height,contentTop=maxY,reserved=safe.reservedTop,violations,text,shot=Harness.Shot(label)};
  System.IO.File.WriteAllText(Harness.Doc+"/Evidence/"+label+".json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
  Record(label,violations.Length==0,new{overflows=text.Where(t=>t.isTextOverflowing).ToArray(),report.shot});return report;
 }
 public static async System.Threading.Tasks.Task<object> MainLayouts()
 {
  UnityEditor.EditorApplication.isPaused=false;
  try{
   await Stable();if(Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await Stable();}
   var ui=(SantaEndless.UI.SantaMainUI)Screen;
   foreach(var size in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400}})
   {
    await Harness.Resolution(size[0],size[1]);
    foreach(var pair in new[]{new[]{"home",""},new[]{"characters",""},new[]{"shop",""},new[]{"settings","settingsDone"},new[]{"upgrades","upgradesDone"}})
    {
     if(ui.CurrentPanel!="HomePanel") ui.Command("home");if(pair[0]!="home")await Click(pair[0]);await Harness.Frames(3);Layout("Layout_"+size[0]+"_"+ui.CurrentPanel);
     if(pair[1]!="")await Click(pair[1]);
    }
   }
   // Representative notch fixture: inject the safe-area anchors once, disable only the fitter's automatic screen refresh.
   await Harness.Resolution(720,1280);ui.Command("home");var fitter=ui.GetComponent<SantaEndless.UI.SantaSafeArea>();fitter.enabled=false;var oldMin=fitter.safeAreaRoot.anchorMin;var oldMax=fitter.safeAreaRoot.anchorMax;
   try{fitter.safeAreaRoot.anchorMin=new UnityEngine.Vector2(0,34f/1280);fitter.safeAreaRoot.anchorMax=new UnityEngine.Vector2(1,1-54f/1280);await Harness.Frames(2);Layout("Layout_720_SafeArea_Fixture");}
   finally{fitter.safeAreaRoot.anchorMin=oldMin;fitter.safeAreaRoot.anchorMax=oldMax;fitter.enabled=true;}
   StableOwners("Main_stable_owners");return new{layouts=16};
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
 public static async System.Threading.Tasks.Task<object> CatalogTransactions()
 {
  UnityEditor.EditorApplication.isPaused=false;
  try{
   await Stable();if(Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await Stable();}
   var ui=(SantaEndless.UI.SantaMainUI)Screen;ui.Command("home");
   int selected=UnityEngine.PlayerPrefs.GetInt("SelectPlayer");await Click("characters");
   var browsed=new System.Collections.Generic.List<object>();
   for(int i=0;i<8;i++){await Click("browse",i);browsed.Add(new{id=i,item=ui.shop.ListItemShop[ui.characters[i].catalogIndex].Name,selected=UnityEngine.PlayerPrefs.GetInt("SelectPlayer"),preview=ui.shop.PlayerCam.name,status=ui.Panel("CharacterSelectionPanel").values.Single(t=>t.name=="Ownership").text});}
   Record("all_8_characters_browse_no_purchase",UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==selected,new{browsed});
   await Click("browse",1);await Click("confirmCharacter");Record("free_character_claim",UnityEngine.PlayerPrefs.GetInt("Sofia1")==1&&UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==1,new{coins=D3GameData.LoadCoin()});
   await Click("browse",0);await Click("confirmCharacter");
   await Click("browse",6);int coin=D3GameData.LoadCoin();int ownership=UnityEngine.PlayerPrefs.GetInt(ui.shop.ListItemShop[ui.characters[6].catalogIndex].Name+6);bool disabled=!ui.characterConfirm.interactable;ui.Command("confirmCharacter");
   Record("unavailable_cash_guard",disabled&&D3GameData.LoadCoin()==coin&&UnityEngine.PlayerPrefs.GetInt(ui.shop.ListItemShop[ui.characters[6].catalogIndex].Name+6)==ownership,new{disabled,noCharge=true,noGrant=true});
   if(ui.CurrentPanel=="ExistingFeedback")await Click("feedbackDone");ui.Command("home");await Click("shop");
   int stock=D3GameData.LoadHoveBoard();coin=D3GameData.LoadCoin();await Click("buyOffer",0);Record("board_use_1_for_2000",D3GameData.LoadHoveBoard()==stock+1&&D3GameData.LoadCoin()==coin-2000,new{stock=D3GameData.LoadHoveBoard(),coins=D3GameData.LoadCoin()});await Click("feedbackDone");
   int life=D3GameData.LoadLife();coin=D3GameData.LoadCoin();await Click("buyOffer",1);Record("three_life_for_2000",D3GameData.LoadLife()==life+3&&D3GameData.LoadCoin()==coin-2000,new{life=D3GameData.LoadLife()});await Click("feedbackDone");
   life=D3GameData.LoadLife();coin=D3GameData.LoadCoin();await Click("buyOffer",2);Record("native_free_life",D3GameData.LoadLife()==life+1&&D3GameData.LoadCoin()==coin,new{life=D3GameData.LoadLife()});await Click("feedbackDone");
   UnityEngine.PlayerPrefs.SetInt("Coin",0);ui.Refresh();bool noFunds=!ui.offers[0].button.interactable;ui.Command("buyOffer",0);Record("insufficient_coins",noFunds&&D3GameData.LoadCoin()==0,new{noFunds});await Click("feedbackDone");
   UnityEngine.PlayerPrefs.SetInt("Coin",100000);ui.Refresh();await Click("boards");
   var boardRows=new System.Collections.Generic.List<object>();
   foreach(var row in ui.boards){var scroll=row.GetComponentInParent<UnityEngine.UI.ScrollRect>();int id=ui.shop.ListItemShop[row.catalogIndex].ID;scroll.verticalNormalizedPosition=1-id/9f;await Harness.Frames(2);boardRows.Add(new{id,index=row.catalogIndex,name=ui.shop.ListItemShop[row.catalogIndex].Name,row.button.interactable});}
   Record("all_10_boards",ui.boards.Length==10&&boardRows.Count==10,new{boardRows,shot=Harness.Shot("Boards_LastRows")});
   await Harness.Click(ui.boards[0].button);Record("board_free_claim",UnityEngine.PlayerPrefs.GetInt(ui.shop.ListItemShop[ui.boards[0].catalogIndex].Name+0)==1,new{selected=UnityEngine.PlayerPrefs.GetInt("selectHoverBoardr")});
   await Harness.Click(ui.boards[1].button);Record("board_coin_selection",UnityEngine.PlayerPrefs.GetInt("selectHoverBoardr")==1,new{coins=D3GameData.LoadCoin()});await Harness.Click(ui.boards[0].button);
   ui.Command("home");await Click("upgrades");var player=ui.shop.ListItemShop[ui.characters[0].catalogIndex].OnlyForCharacterTypeAddPrefab;player.LoadData();float before=player.CurrentAddSprintTime;int cost=player.CurrentPriceSprintTime;coin=D3GameData.LoadCoin();await Click("upgrade",0);player.LoadData();Record("native_upgrade_once",player.CurrentAddSprintTime>before&&D3GameData.LoadCoin()==coin-cost,new{before,after=player.CurrentAddSprintTime,cost});
   UnityEngine.PlayerPrefs.SetFloat(player.name+"SprintTime",player.AddSprintTimeMax);ui.RefreshUpgrades();Layout("Upgrade_MAX_Fixture");Record("upgrade_MAX",!ui.upgrades.rows[0].buy.interactable&&ui.upgrades.rows[0].caption.text=="MAX",new{cap=player.AddSprintTimeMax});UnityEngine.PlayerPrefs.SetFloat(player.name+"SprintTime",player.AddSprintTime);ui.RefreshUpgrades();await Click("upgradesDone");
   await Click("settings");ui.settings.music.value=.37f;ui.settings.sfx.value=.46f;await Click("settingsDone");UnityEngine.PlayerPrefs.Save();Record("settings_persistence",System.Math.Abs(UnityEngine.PlayerPrefs.GetFloat("musicVolume")-.37f)<.001&&System.Math.Abs(UnityEngine.PlayerPrefs.GetFloat("SFXVolume")-.46f)<.001,new{music=ui.sound.musicVolume,sfx=ui.sound.SFXVolume});
   Record("no_hidden_main_preview",ui.shop.PlayerCam.activeInHierarchy&&UnityEngine.Object.FindObjectsByType<D3Controller>().Length==0,new{selected=ui.shop.selectPlayer,stored=UnityEngine.PlayerPrefs.GetInt("SelectPlayer")});
   ui.Command("home");return new{transactions="completed"};
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
}
public static class GameLayouts
{
 static SantaEndless.UI.SantaGameUI Game=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>();
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;
  try{
   if(!Game||Game.CurrentPanel!="CompletePanel")throw new System.Exception("Capture actual completed result before retry");
   foreach(var size in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400}}){await Harness.Resolution(size[0],size[1]);await Harness.Frames(2);FullChecks.Layout("Layout_"+size[0]+"_ActualComplete");}
   Game.Command("retry");await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Game&&Game.Ready,100);Game.Command("pause");
   foreach(var size in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400}}){
    await Harness.Resolution(size[0],size[1]);Game.Command("resume");await Harness.Frames(3);FullChecks.Layout("Layout_"+size[0]+"_HUD");Game.Command("pause");FullChecks.Layout("Layout_"+size[0]+"_Pause");Game.Command("settings");FullChecks.Layout("Layout_"+size[0]+"_GameSettings");Game.Command("settingsDone");Game.Command("upgrades");FullChecks.Layout("Layout_"+size[0]+"_GameUpgrades");Game.Command("upgradesDone");
   }
   await Harness.Resolution(720,1280);var a=D3GameAttribute.gameAttribute;float speed=a.speed;try{a.speed=D3GameController.instace.speedMax;Game.Command("resume");await Harness.Frames(4);Harness.Shot("HUD_MaximumSpeed_Visibility_Fixture");Game.Command("pause");}finally{a.speed=speed;}
   return new{layouts=15,maximumSpeedFixture=18,scope="Actual completed result and actual running HUD captured; one temporary maximum-speed input for layout visibility only, restored immediately"};
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
}
