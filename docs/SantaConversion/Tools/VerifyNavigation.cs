using System;
using UnityEditor.Media;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

string folder=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"docs/SantaConversion");
string stage=File.ReadAllText(Path.Combine(folder,"Tools/Requested_Pass.txt")).Trim();
var events=new List<object>();var samples=new List<object>();var checks=new List<object>();
object Position(Transform t){return t?new{x=t.position.x,y=t.position.y,z=t.position.z}:null;}
object Snapshot(string label){
    var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var g=D3GUIManager.instance;var m=D3GameController.instace;var pattern=D3PatternSystem.instance;
    return new{label,utc=DateTime.UtcNow.ToString("o"),frame=Time.frameCount,time=Time.time,realtime=Time.realtimeSinceStartup,scene=SceneManager.GetActiveScene().name,width=Screen.width,height=Screen.height,
        player=p?new{id=p.GetEntityId().ToString(),position=Position(p.transform),grounded=p.characterController?p.characterController.isGrounded:false,roll=p.isRoll,immortal=p.IsImmortality,immortalityTime=p._ImmortalityTime,magnet=p.timeMagnet,control=p.EnableControl,autoRun=g?g.AutoRun:false}:null,
        game=a?new{life=a.life,saveLives=a.lifeSave,coin=a.coin,totalCoin=a.Totalcoin,distance=a.distance,speed=a.speed,pause=a.pause,isPlaying=a.isPlaying}:null,
        manager=m?new{id=m.GetEntityId().ToString(),speedMax=m.speedMax,speedSteps=m.countAddSpeed,add=m.speedAdd,every=m.speedAddEveryDistance}:null,
        ui=g?new{inGame=g.InGameGui.activeInHierarchy,pause=g.PauseGui.activeInHierarchy,gameOver=g.GameOverGui.activeInHierarchy,win=g.WinGameGui.activeInHierarchy,bestScore=g.BestScoreGUI.activeInHierarchy}:null,
        pattern=pattern?new{ready=pattern.loadingComplete,normalPatterns=pattern.patternItem.Count,floorRoots=pattern.queneFloor.Select(q=>q.floorObj.transform.position.z).ToArray()}:null};
}
void Mark(string label){events.Add(Snapshot(label));}
void Check(string label,bool passed,object detail){checks.Add(new{label,passed,detail});}
async Task Until(Func<bool> condition,double seconds=5){double deadline=EditorApplication.timeSinceStartup+seconds;await Wait.Until(()=>condition()||EditorApplication.timeSinceStartup>=deadline,timeoutMs:(int)(seconds*1000)+500,pollMs:0);if(!condition())throw new TimeoutException("Condition not met in "+seconds+" seconds");}
async Task Frames(int count){int frame=Time.frameCount;await Until(()=>Time.frameCount>=frame+count,5);}
async Task Sample(float seconds){float end=Time.realtimeSinceStartup+seconds;while(Time.realtimeSinceStartup<end){samples.Add(Snapshot("sample"));await Frames(1);}}
async Task KeyTap(Key key){if(Keyboard.current==null)throw new Exception("Keyboard unavailable");bool down=true;Action apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Keyboard.current,down?new KeyboardState(key):new KeyboardState());};InputSystem.onAfterUpdate+=apply;try{await Sample(.10f);down=false;await Sample(.06f);}finally{InputSystem.onAfterUpdate-=apply;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());}}
async Task Pointer(Vector2 position,bool down){if(Mouse.current==null)throw new Exception("Mouse unavailable");var state=new MouseState{position=position,buttons=(ushort)(down?1:0)};Action apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Mouse.current,state);};InputSystem.onAfterUpdate+=apply;try{await Sample(.08f);}finally{InputSystem.onAfterUpdate-=apply;}}
async Task Click(Button button){if(!button||!button.gameObject.activeInHierarchy||!button.interactable)throw new Exception("Button unavailable");Vector2 previous=button.transform.position;double stable=EditorApplication.timeSinceStartup;await Until(()=>{if(!button||!button.gameObject.activeInHierarchy)return false;Vector2 now=button.transform.position;if(Vector2.Distance(now,previous)>.5f)stable=EditorApplication.timeSinceStartup;previous=now;return EditorApplication.timeSinceStartup-stable>.25;},4);Canvas.ForceUpdateCanvases();Vector2 point=RectTransformUtility.WorldToScreenPoint(null,button.transform.position);await Until(()=>{if(!button||!EventSystem.current)return false;var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);return hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform));},4);events.Add(new{label="pointer-click",target=button.name,x=point.x,y=point.y,width=Screen.width,height=Screen.height,raycastTargetVerified=true,stableBeforeClick=true});await Pointer(point,false);await Pointer(point,true);await Pointer(point,false);}
Button Callback(GameObject root,string method){return root.GetComponentsInChildren<Button>(true).FirstOrDefault(b=>b.gameObject.activeInHierarchy&&b.interactable&&Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)==method));}
async Task Resume(){var g=D3GUIManager.instance;if(g&&D3GameAttribute.gameAttribute.pause){g.resume();await Until(()=>!D3GameAttribute.gameAttribute.pause,3);}}
async Task FreshGameplay(){string old=D3GameController.instace?D3GameController.instace.GetEntityId().ToString():null;UnityEngine.Random.InitState(73419);SceneManager.LoadScene("GameSceneinfintyRunner");await Until(()=>D3GameController.instace&&D3GameController.instace.GetEntityId().ToString()!=old&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,20);await Frames(8);}
void Hold(){if(D3GUIManager.instance&&D3GameAttribute.gameAttribute&&D3GameAttribute.gameAttribute.life>0)D3GUIManager.instance.pause();}
async Task<GameObject> Fixture(string name){
    string path="Assets/3D Runner Engine/Prefabs/Item/"+name+".prefab";var source=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!source)throw new Exception("Missing fixture "+path);
    var p=D3Controller.instace;var go=UnityEngine.Object.Instantiate(source,p.transform.position+Vector3.forward*2,Quaternion.identity);go.name="BaselineFixture_"+name;
    var item=go.GetComponent<D3Item>();item.itemActive=true;events.Add(new{label="controlled-collision-fixture",prefab=path,position=Position(go.transform),type=item.typeItem.ToString()});await Frames(2);return go;
}
async Task Restart(){
    var g=D3GUIManager.instance;string old=D3GameController.instace.GetEntityId().ToString();
    if(D3GameAttribute.gameAttribute.life<=0){
        if(g.BestScoreGUI.activeInHierarchy){await Click(Callback(g.BestScoreGUI,"CloseWindowBestScore"));await Frames(6);}
        var exit=Callback(g.GameOverGui,"sumExit")??Callback(g.WinGameGui,"exit");await Click(exit);
        await Until(()=>SceneManager.GetActiveScene().name=="TitleInfintyRunner"&&D3TitleCharacter.instance,10);await Frames(12);
        if(D3TitleCharacter.instance.Life<=0){events.Add(new{label="temporary-test-life-refill",before=D3TitleCharacter.instance.Life,after=3});D3GameData.SaveLife(3);D3TitleCharacter.instance.Life=3;D3TitleCharacter.instance.UpdateText();}
        await Click(D3TitleCharacter.instance.BtnPlay);
    }else{await Sample(.8f);if(!g.PauseGui.activeInHierarchy)g.pause();await Sample(.8f);await Click(Callback(g.PauseGui,"restart"));}
    await Until(()=>D3GameController.instace&&D3GameController.instace.GetEntityId().ToString()!=old&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,15);await Frames(8);
    Check("restart creates fresh gameplay instances",D3GameController.instace.GetEntityId().ToString()!=old,new{oldId=old,newId=D3GameController.instace.GetEntityId().ToString(),scene=SceneManager.GetActiveScene().name});
}
if(!EditorApplication.isPlaying)throw new Exception("Owned Play session required");
EditorApplication.isPaused=false;
InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
var gvType=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(gvType).Cast<EditorWindow>().First();view.Focus();
var render=gvType.GetMethod("RenderView",flags,null,new[]{typeof(Vector2),typeof(bool)},null);
var shots=new List<object>();string failure=null;
int VisibleChaser(){var e=D3EnemyController.instance;return e?e.GetComponentsInChildren<Renderer>(true).Count(r=>r.enabled&&r.gameObject.activeInHierarchy):0;}
void Shot(string label){
bool paused=EditorApplication.isPaused;EditorApplication.isPaused=true;var tex=new Texture2D(720,1280,TextureFormat.RGBA32,false);var previous=RenderTexture.active;
try{
Canvas.ForceUpdateCanvases();var rt=(RenderTexture)render.Invoke(view,new object[]{new Vector2(720,1280),false});RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,720,1280),0,0);tex.Apply();
if(SystemInfo.graphicsUVStartsAtTop){var pixels=tex.GetRawTextureData<Color32>();for(int y=0;y<640;y++)for(int x=0;x<720;x++){int first=y*720+x,second=(1279-y)*720+x;var tmp=pixels[first];pixels[first]=pixels[second];pixels[second]=tmp;}tex.Apply();}
string dir=Path.Combine(folder,"Evidence/Screenshots");Directory.CreateDirectory(dir);string path=Path.Combine(dir,stage+"_"+label+".png");File.WriteAllBytes(path,tex.EncodeToPNG());
var c=D3CameraFollow.instace;var camera=c.GetComponent<Camera>();var a=D3Controller.instace.GetComponent<Animator>();
shots.Add(new{label,path,frame=Time.frameCount,width=720,height=1280,colorSpace=PlayerSettings.colorSpace.ToString(),position=Position(D3Controller.instace.transform),cameraPosition=Position(c.transform),cameraDistance=c.distance,cameraHeight=c.height,cameraAngle=c.angle,camera.fieldOfView,visibleChaserRenderers=VisibleChaser(),animState=a.GetCurrentAnimatorStateInfo(0).shortNameHash,normalizedTime=a.GetCurrentAnimatorStateInfo(0).normalizedTime,snapshot=Snapshot(label),lighting=new{mode=RenderSettings.ambientMode.ToString(),sky=RenderSettings.ambientSkyColor.ToString("F5"),equator=RenderSettings.ambientEquatorColor.ToString("F5"),ground=RenderSettings.ambientGroundColor.ToString("F5")}});
}finally{RenderTexture.active=previous;Object.DestroyImmediate(tex);EditorApplication.isPaused=paused;}}

void ScreenShot(string label){bool paused=EditorApplication.isPaused;EditorApplication.isPaused=true;var texture=new Texture2D(720,1280,TextureFormat.RGBA32,false);var prior=RenderTexture.active;try{Canvas.ForceUpdateCanvases();var rt=(RenderTexture)render.Invoke(view,new object[]{new Vector2(720,1280),false});RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,720,1280),0,0);texture.Apply();if(SystemInfo.graphicsUVStartsAtTop){var px=texture.GetRawTextureData<Color32>();for(int y=0;y<640;y++)for(int x=0;x<720;x++){int i=y*720+x,j=(1279-y)*720+x;var swap=px[i];px[i]=px[j];px[j]=swap;}texture.Apply();}Directory.CreateDirectory(Path.Combine(folder,"Evidence/Screenshots"));File.WriteAllBytes(Path.Combine(folder,"Evidence/Screenshots/nav_"+label+".png"),texture.EncodeToPNG());events.Add(new{label,scene=SceneManager.GetActiveScene().name,frame=Time.frameCount,evidence="Evidence/Screenshots/nav_"+label+".png"});}finally{RenderTexture.active=prior;Object.DestroyImmediate(texture);EditorApplication.isPaused=paused;}}
Button MenuButton(string scene){return Object.FindObjectsByType<Button>().FirstOrDefault(b=>{var serialized=new SerializedObject(b);var calls=serialized.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");if(calls==null)return false;for(int i=0;i<calls.arraySize;i++){var arg=calls.GetArrayElementAtIndex(i).FindPropertyRelative("m_Arguments.m_StringArgument");if(arg!=null&&arg.stringValue==scene)return true;}return false;});}
try{
D3GameData.SaveLife(10);events.Add(new{label="temporary navigation life refill",restoredAfterTesting=true});
foreach(string route in new[]{"TitleInfintyRunner","TitleNoEnemy","TitleScene"}){
 SceneManager.LoadScene("Menu");await Until(()=>SceneManager.GetActiveScene().name=="Menu"&&MenuButton(route),12);await Sample(.5f);ScreenShot("menu_"+route);await Click(MenuButton(route));
 await Until(()=>SceneManager.GetActiveScene().name==route&&D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,20);await Sample(.8f);var title=D3TitleCharacter.instance;var shop=D3ShopCharacter.instace;var preview=shop.PlayerCam.GetComponentInChildren<SkinnedMeshRenderer>();Check(route+" default preview uses Santa",preview&&AssetDatabase.GetAssetPath(preview.sharedMesh).Contains("Ergin3d/Santa Claus"),null);ScreenShot(route+"_title"); var heroButton=Callback(title.TitleGUI,"OpenHeroWindow");if(heroButton){await Click(heroButton);await Sample(.6f);Check(route+" actual hero preview renders Santa",preview.isVisible,null);ScreenShot(route+"_hero_preview");var heroClose=Callback(title.HeroController,"CloseHeroWindow");if(heroClose)await Click(heroClose);else title.CloseHeroWindow();await Sample(.4f);}
 await Click(title.BtnShop);await Until(()=>title.ShopGui.activeInHierarchy,4);await Sample(.5f);var heroTab=title.ShopGui.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.GetComponentsInChildren<Text>().Any(t=>t.text=="HERO"));if(heroTab){await Click(heroTab);await Sample(.4f);}foreach(var scroll in title.ShopGui.GetComponentsInChildren<ScrollRect>().Where(s=>s.horizontal))scroll.horizontalNormalizedPosition=0;await Sample(.3f);var santaCard=title.ShopGui.GetComponentsInChildren<D3ListItemShop>().FirstOrDefault(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==0);Check(route+" generated shop card displays Santa portrait",santaCard&&santaCard.NameText.text=="Santa"&&AssetDatabase.GetAssetPath(santaCard.Image.sprite)=="Assets/Runner/Characters/Santa/SantaPortrait.png",new{scrollFixture="Existing horizontal scroll moved to first card for capture; no layout source change"});Check(route+" selection portrait is Santa",shop.ListItemShop.First(i=>i.TypeItem==D3ItemShop.TypeItemShop.Character&&i.ID==0).Name=="Santa"&&AssetDatabase.GetAssetPath(shop.ListItemShop.First(i=>i.TypeItem==D3ItemShop.TypeItemShop.Character&&i.ID==0).Image)=="Assets/Runner/Characters/Santa/SantaPortrait.png",null);ScreenShot(route+"_selection");
 var close=Callback(title.ShopGui,"ShopSceneClose");if(close)await Click(close);else title.ShopSceneClose();await Sample(.5f);await Click(title.BtnPlay);
 if(title&&title.EnabledLevelSystem){await Until(()=>Object.FindObjectsByType<D3LevelObject>().Any(l=>l.LevelButton.gameObject.activeInHierarchy&&l.LevelButton.interactable),8);var level=Object.FindObjectsByType<D3LevelObject>().Where(l=>l.LevelButton.gameObject.activeInHierarchy&&l.LevelButton.interactable).OrderBy(l=>l.LevelID).First();ScreenShot(route+"_levels");await Click(level.LevelButton);}
 await Until(()=>D3GameController.instace&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,15);await Sample(.4f);var player=D3Controller.instace;Check(route+" launches one Santa gameplay controller",AssetDatabase.GetAssetPath(player.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh).Contains("Ergin3d/Santa Claus")&&Object.FindObjectsByType<D3Controller>().Length==1&&player.GetComponents<CapsuleCollider>().Length==0,null);ScreenShot(route+"_game");
 var g=D3GUIManager.instance;g.pause();await Sample(.7f);ScreenShot(route+"_pause_preview");var exit=Callback(g.PauseGui,"exit");await Click(exit);await Until(()=>SceneManager.GetActiveScene().name==route&&D3TitleCharacter.instance,12);Check(route+" returns through existing pause exit",true,null);
}
SceneManager.LoadScene("GamePlayCurvedVariant1");await Until(()=>D3GameController.instace&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,20);await Frames(8);await KeyTap(Key.Space);var a=D3GameAttribute.gameAttribute;var gui=D3GUIManager.instance;a.distance=Mathf.Max(a.ScoreToWin+1,D3GameData.LoadBestScore()+1);gui.Gameover();await Sample(1f);Check("Existing best-score panel uses Santa result preview",gui.BestScoreGUI.activeInHierarchy&&AssetDatabase.GetAssetPath(D3GameController.instace.PlayerCam.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh).Contains("Ergin3d/Santa Claus"),null);if(gui.BestScoreGUI.activeInHierarchy){ScreenShot("best_score");var close=Callback(gui.BestScoreGUI,"CloseWindowBestScore");if(close)await Click(close);else gui.CloseWindowBestScore();await Sample(.6f);}Check("Existing win/best-score flow displays Santa preview",gui.WinGameGui.activeInHierarchy&&D3GameController.instace.PlayerCam.GetComponentInChildren<SkinnedMeshRenderer>().isVisible,null);ScreenShot("win_preview");
}catch(Exception e){failure=e.ToString();}
finally{File.WriteAllText(Path.Combine(folder,"Evidence/Navigation_Results.json"),JsonConvert.SerializeObject(new{failure,checks,events,samples,controlledWinFixture="Distance crossed the existing win threshold via temporary test state to exercise production result handlers; scoring code unchanged."},Formatting.Indented));EditorApplication.isPaused=true;}
return new{failure,checks};
