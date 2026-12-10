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

async Task ShortPickup(string name,float duration){var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3D Runner Engine/Prefabs/Item/"+name+".prefab");var p=D3Controller.instace;var go=Object.Instantiate(source,p.transform.position+Vector3.forward*2,Quaternion.identity);var item=go.GetComponent<D3Item>();item.itemActive=true;item.duration=duration;await Frames(2);}

try{
await FreshGameplay();await KeyTap(Key.Space);var p=D3Controller.instace;var anim=p.GetComponent<Animator>();p.JumpDouble(5);await KeyTap(Key.W);float first=p.transform.position.y;await Sample(.1f);await KeyTap(Key.W);Check("Double jump enters existing second-jump state",anim.GetCurrentAnimatorStateInfo(0).IsName("JumpSecond")&&p.transform.position.y>first,new{first,second=p.transform.position.y,state=anim.GetCurrentAnimatorStateInfo(0).shortNameHash});Shot("variant_double_jump");await Until(()=>p.characterController.isGrounded,5);Check("Double jump lands with Santa still visible",p.GetComponentInChildren<SkinnedMeshRenderer>().isVisible,null);
await FreshGameplay();await KeyTap(Key.Space);p=D3Controller.instace;anim=p.GetComponent<Animator>();p.ActivateHoverboard();await Frames(3);await KeyTap(Key.W);Check("Board jump uses the original board state",p.IsHoverboard&&!p.characterController.isGrounded&&anim.GetCurrentAnimatorStateInfo(0).IsName("HoverBoardJump"),null);Shot("variant_board_jump");await Until(()=>p.characterController.isGrounded,4);await KeyTap(Key.S);Check("Board roll uses the original board state",p.IsHoverboard&&p.isRoll&&anim.GetCurrentAnimatorStateInfo(0).IsName("HoverBoardScroll"),null);Shot("variant_board_roll");await Until(()=>!p.isRoll,3);Check("Board roll returns to running",p.IsHoverboard&&!p.isRoll&&D3GameAttribute.gameAttribute.life>0,null);Hold();
}catch(Exception e){failure=e.ToString();}
finally{File.WriteAllText(Path.Combine(folder,"Evidence/Variant_Transition_Results.json"),JsonConvert.SerializeObject(new{failure,checks,events,samples,shots,fixture="Existing JumpDouble and ActivateHoverboard methods; real keyboard transitions. No source animation sampling."},Formatting.Indented));EditorApplication.isPaused=true;}
return new{failure,checks};
