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
try{
await FreshGameplay();var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var g=D3GUIManager.instance;
float initialZ=p.transform.position.z;await Sample(4f);Check("Ready remains distance zero",a.distance==0&&!g.AutoRun,new{a.distance,autoRun=g.AutoRun,prompt=g.ImgInfoToRun.activeSelf});
Check("Ready player does not advance",Mathf.Abs(p.transform.position.z-initialZ)<.05f,null);Shot("ready");
await KeyTap(Key.Space);await Until(()=>g.AutoRun&&p.transform.position.z>initialZ+.2f,4);Check("Running hides the start prompt",!g.ImgInfoToRun.activeSelf,null);
await Until(()=>p.transform.position.z>=54||a.life<=0,8);if(a.life<=0)throw new Exception("Natural route failed before normal comparison capture");Shot("normal_run");
a.speed=D3GameController.instace.speedMax;events.Add(new{label="temporary-speed-cap-framing-check",speed=a.speed});
await Until(()=>p.transform.position.z>=72||a.life<=0,5);if(a.life<=0)throw new Exception("Natural route failed before maximum-speed comparison capture");Shot("maximum_speed");
Check("Intended maximum speed remains playable",a.speed==D3GameController.instace.speedMax&&p.EnableControl,new{a.speed});
g.pause();a.speed=a.starterSpeed;
if(stage=="after"){
var enemy=D3EnemyController.instance;
Check("Ordinary chaser visuals hidden without disabling catch or physics",enemy&&VisibleChaser()==0&&(enemy.mesh==(Vector3.Distance(enemy.transform.position,p.transform.position)<=5f))&&enemy.GetComponent<Collider>().enabled&&enemy.GetComponent<Animator>().enabled,new{visibleRenderers=VisibleChaser(),catchEligible=enemy?enemy.mesh:false,separation=enemy?Vector3.Distance(enemy.transform.position,p.transform.position):0f});
Check("Running camera restored after intro",Mathf.Abs(D3CameraFollow.instace.distance+3.6f)<.001f,null);
float pausedDistance=a.distance,pausedZ=p.transform.position.z,pausedCoins=a.coin;int pausedFrame=Time.frameCount;await Sample(1.5f);
Check("Paused running holds distance, coins and position",a.distance==pausedDistance&&a.coin==pausedCoins&&Mathf.Abs(p.transform.position.z-pausedZ)<.001f&&Time.frameCount>pausedFrame,new{distance=a.distance,pausedFrames=Time.frameCount-pausedFrame});
await Resume();await Sample(.25f);Check("Resume continues progress without resetting",a.distance>pausedDistance&&a.coin==pausedCoins&&g.AutoRun&&!g.ImgInfoToRun.activeSelf,null);
await Fixture("Grave");await Until(()=>a.life<=0,5);await Until(()=>g.GameOverGui.activeInHierarchy,7);await Sample(1f);float deathDistance=a.distance,deathCoins=a.coin;Shot("failure");
int lives=D3GameData.LoadLife();await Click(Callback(g.GameOverGui,"ClickOnSaveMeButtonUsingCoin"));await Until(()=>a.life>0&&a.isPlaying&&p.EnableControl,6);await Sample(.25f);
Check("Revive preserves score and run coins",a.distance>=deathDistance&&a.distance<deathDistance+10&&a.coin==deathCoins,new{deathDistance,after=a.distance,deathCoins,afterCoins=a.coin});
Check("Revive restores protected running and consumes one stored life",p.IsImmortality&&D3GameData.LoadLife()==lives-1&&g.AutoRun&&!g.ImgInfoToRun.activeSelf,new{livesBefore=lives,livesAfter=D3GameData.LoadLife()});Shot("revived");
await KeyTap(Key.W);Shot("jump_airborne");float peak=p.transform.position.y;bool airborne=peak>.2f;double jumpEnd=EditorApplication.timeSinceStartup+4;
while(EditorApplication.timeSinceStartup<jumpEnd){peak=Mathf.Max(peak,p.transform.position.y);airborne|=p.transform.position.y>.2f;await Frames(1);if(airborne&&p.transform.position.y<.1f)break;}
Check("Jump and landing retain the original capsule",airborne&&p.transform.position.y<.1f&&p.characterController.height==.9f&&p.characterController.radius==.24f,new{peak});
await KeyTap(Key.S);Shot("slide");bool rolling=p.isRoll;await Until(()=>!p.isRoll,4);Check("Roll recovers with unchanged capsule",rolling&&p.characterController.height==.9f,null);
foreach(var move in new[]{new{key=Key.A,x=-1.8f,label="left"},new{key=Key.D,x=0f,label="centre"},new{key=Key.D,x=1.8f,label="right"},new{key=Key.A,x=0f,label="return"}}){await KeyTap(move.key);await Until(()=>Mathf.Abs(p.transform.position.x-move.x)<.09f,4);Check("Lane "+move.label,true,null);}
for(int iteration=1;iteration<=2;iteration++){
await Restart();p=D3Controller.instace;a=D3GameAttribute.gameAttribute;g=D3GUIManager.instance;await Sample(3f);
Check("Restart "+iteration+" returns to zero-distance Ready",a.distance==0&&!g.AutoRun&&g.ImgInfoToRun.activeSelf&&Mathf.Abs(p.transform.position.z-32)<.05f,new{iteration,a.distance});Shot("restart_"+iteration+"_ready");
if(iteration==2){g.pause();await Sample(.7f);float readyScore=a.distance;await Resume();await Sample(.5f);Check("Paused Ready and its resume remain at zero",a.distance==0&&readyScore==0&&!g.AutoRun&&g.ImgInfoToRun.activeSelf,null);}
if(EventSystem.current)EventSystem.current.SetSelectedGameObject(null);await KeyTap(Key.Space);await Until(()=>g.AutoRun&&p.transform.position.z>35,4);
}
enemy=D3EnemyController.instance;await Until(()=>p.transform.position.z>54||a.life<=0,6);if(a.life<=0)throw new Exception("Natural obstacle interrupted chase regression");
Check("Chaser still pursues while visually hidden",enemy&&enemy.statusPlay&&enemy.mesh&&VisibleChaser()==0&&Vector3.Distance(enemy.transform.position,p.transform.position)<5,null);
enemy.ResetCount();await Sample(.12f);Check("Stumble restores the chaser presentation",VisibleChaser()>0&&D3CameraFollow.instace.distance<-3.6f,null);Shot("stumble");
await Sample(2.2f);Check("Stumble presentation returns to the same running camera",VisibleChaser()==0&&Mathf.Abs(D3CameraFollow.instace.distance+3.6f)<.001f&&enemy.mesh,null);
// Exercise the existing stumble handler, then allow its original zero-gap
// pursuit and actual collider contact to trigger the production catch path.
enemy.ResetCount();enemy.ResetCount();await Until(()=>a.life<=0||p.IsArrest,6);await Sample(.7f);
Check("Original pursuit contact still catches the player",a.life<=0&&p.IsArrest&&!enemy.statusPlay&&enemy.GetComponent<Animator>().GetBool("IsCatch")&&VisibleChaser()>0,null);Shot("catch");
await FreshGameplay();await KeyTap(Key.Space);p=D3Controller.instace;a=D3GameAttribute.gameAttribute;
await Fixture("Item_Shield");await Until(()=>p.IsImmortality,4);Check("Shield behaviour and mount retained",p.ImmortalityEffect.activeInHierarchy&&p.ImmortalityEffect.transform.parent==p.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips),null);
float coin=a.coin;await Fixture("Coin");await Until(()=>a.coin>coin,4);Check("Coin pickup behaviour retained",a.coin>=coin+1,null);
await Fixture("Item_Magnet");await Until(()=>p.timeMagnet>0&&p.magnetCollider.activeInHierarchy,4);var magnet=p.magnetCollider.GetComponent<D3Magnet>().ObjectMagnet;
Check("Magnet behaviour and RightHand mount retained",magnet.activeInHierarchy&&magnet.transform.parent==p.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand),null);Shot("shield_magnet");
await FreshGameplay();await KeyTap(Key.Space);p=D3Controller.instace;a=D3GameAttribute.gameAttribute;p.ActivateHoverboard();await Sample(.8f);
Check("Selected board remains fitted and active",p.IsHoverboard&&p.HoverBoardList.Count(b=>b&&b.activeInHierarchy)==1,null);Shot("board");p.DisebleHoverboard();
await Fixture("Item_Sprint");await Until(()=>p.isSprint&&p.HoverBike.activeInHierarchy,10);await Sample(.5f);Check("Sprint bike keeps its original behaviour",a.speed==20&&p.HoverBike.activeInHierarchy,null);Shot("sprint");
await FreshGameplay();await KeyTap(Key.Space);p=D3Controller.instace;a=D3GameAttribute.gameAttribute;await Fixture("Item_Special");await Until(()=>p.IsSpecial,5);await Sample(1f);
Check("Jetpack remains attached and active",p.SpecialItem.activeInHierarchy&&p.SpecialItem.transform.parent==p.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips),null);Shot("jetpack");
var animator=p.GetComponent<Animator>();var skin=p.GetComponentInChildren<SkinnedMeshRenderer>();var mesh=skin.sharedMesh;
Check("Santa mesh, own Avatar and controller integrated",animator.avatar.isValid&&animator.isHuman&&!animator.applyRootMotion&&Enumerable.Range(0,mesh.subMeshCount).Sum(i=>(long)mesh.GetIndexCount(i)/3)==18937&&skin.sharedMaterials.Length==3&&AssetDatabase.GetAssetPath(animator.avatar)=="Assets/Runner/Characters/Santa/SantaGameplayAvatar.asset",null);
Hold();
}
}catch(Exception e){failure=e.ToString();Mark("error");}
finally{
if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());if(Mouse.current!=null)InputSystem.QueueStateEvent(Mouse.current,new MouseState());
File.WriteAllText(Path.Combine(folder,"Evidence/Santa_"+stage+"_Scenario.json"),JsonConvert.SerializeObject(new{stage,recordedUtc=DateTime.UtcNow.ToString("o"),failure,checks,events,samples,shots},Formatting.Indented));EditorApplication.isPaused=true;}
return new{stage,failure,checks,shots=shots.Count};
