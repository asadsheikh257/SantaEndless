public sealed class CorrectionFaultScreen : SantaEndless.UI.SantaScreen
{
 public SantaEndless.UI.SantaScreen inner;
 public string phase;
 public override System.Collections.IEnumerator Prepare(string route)
 {
  if(phase=="before-resource")throw new System.InvalidOperationException("Intentional correction fixture before resource creation");
  var routine=inner.Prepare(route);
  while(routine.MoveNext()){
   yield return routine.Current;
   if(phase=="post-owners" && D3Controller.instace && D3Controller.instace.gameObject.scene==gameObject.scene && D3EnemyController.instance && D3EnemyController.instance.gameObject.scene==gameObject.scene && D3Item.instance && D3Item.instance.gameObject.scene==gameObject.scene && D3Building.instance && D3Building.instance.gameObject.scene==gameObject.scene){RollbackChecks.FailureOwners=RollbackChecks.Owners();throw new System.InvalidOperationException("Intentional correction fixture after destination owners registered, before Ready");}
  }
  RollbackChecks.FailureOwners=RollbackChecks.Owners();throw new System.InvalidOperationException("Intentional correction fixture after destination preparation, before wrapper Ready");
 }
 public override void Command(string action,int argument=0)=>inner.Command(action,argument);
 public override void Reveal()=>inner.Reveal();
}
public static class RollbackChecks
{
 public static object FailureOwners;
 static string injection;
 public static System.Collections.Generic.Dictionary<string,UnityEngine.Object> RawOwners()=>new System.Collections.Generic.Dictionary<string,UnityEngine.Object>{["gui"]=D3GUIManager.instance,["game"]=D3GameController.instace,["attribute"]=D3GameAttribute.gameAttribute,["pattern"]=D3PatternSystem.instance,["player"]=D3Controller.instace,["camera"]=D3CameraFollow.instace,["sound"]=D3SoundManager.instance,["enemy"]=D3EnemyController.instance,["item"]=D3Item.instance,["building"]=D3Building.instance,["curver"]=D3WorldCurver.WorldCurver,["levelManager"]=D3LevelSystemManager.Instance,["shop"]=D3ShopCharacter.instace,["title"]=D3TitleCharacter.instance,["best"]=D3PanelBestScore.instance};
 public static object Owners()=>RawOwners().ToDictionary(p=>p.Key,p=>(object)new{alive=(bool)p.Value,entity=p.Value?p.Value.GetEntityId().ToString():null,name=p.Value?p.Value.name:null,scene=p.Value is UnityEngine.Component c&&c?c.gameObject.scene.name:null,destroyedWrapper=!System.Object.ReferenceEquals(p.Value,null)&&!p.Value});
 static void Inject(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var root in scene.GetRootGameObjects()){
  var screen=root.GetComponentInChildren<SantaEndless.UI.SantaScreen>(true);if(!screen)continue;
  var proxy=screen.gameObject.AddComponent<CorrectionFaultScreen>();proxy.inner=screen;proxy.phase=injection;proxy.canvas=screen.canvas;proxy.events=screen.events;proxy.panels=screen.panels;proxy.feedback=screen.feedback;proxy.settings=screen.settings;proxy.upgrades=screen.upgrades;
  for(int i=0;i<16&&screen.gameObject.GetComponent<SantaEndless.UI.SantaScreen>()!=proxy;i++)UnityEditorInternal.ComponentUtility.MoveComponentUp(proxy);
  if(screen.gameObject.GetComponent<SantaEndless.UI.SantaScreen>()!=proxy)throw new System.Exception("Cannot order transient fault proxy");
 }}
 public static async System.Threading.Tasks.Task<object> Before()
 {
  UnityEditor.EditorApplication.isPaused=false;await CaptureSupport.Stable();var game=CaptureSupport.Screen as SantaEndless.UI.SantaGameUI;if(!game)throw new System.Exception("Require source Game");
  if(game.CurrentPanel=="SettingsPanel")game.Command("settingsDone");if(game.CurrentPanel=="GameplayHUD")game.Command("pause");
  var exact=RawOwners();var before=Owners();string sourceRoute=game.Route,selected=SantaEndless.UI.SantaFlow.SelectedRoute;int level=D3LevelSystemManager.Instance.CurrentLevel;bool enabled=D3LevelSystemManager.Instance.EnabledLevelSystem;
  injection="post-owners";FailureOwners=null;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Inject;
  try{SantaEndless.UI.SantaFlow.RequestGame("Levels2");await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&game&&game.CurrentPanel=="ExistingFeedback",110);}
  finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Inject;}
  var current=RawOwners();var mismatches=exact.Where(p=>!System.Object.ReferenceEquals(p.Value,current[p.Key])).Select(p=>p.Key).ToArray();
  var report=new{scope="Reproduction on unmodified baseline; transient Editor fault proxy only, no persisted failure flags",sourceRoute,preActionSelectedRoute=selected,preActionLevel=level,sourceCaller="PausePanel",before,atFailure=FailureOwners,after=Owners(),mismatches,selectedAfter=SantaEndless.UI.SantaFlow.SelectedRoute,levelAfter=D3LevelSystemManager.Instance.CurrentLevel,observedFailure=mismatches.Contains("enemy")&&mismatches.Contains("item")&&mismatches.Contains("building"),log=SantaEndless.UI.SantaFlow.TransitionLog.Last()};
  System.IO.File.WriteAllText(Harness.Doc+"/Evidence/ROLLBACK_BASELINE.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
  // Diagnostic cleanup on the BEFORE build only: restore the recorded references so
  // subsequent baseline samples are not contaminated by the deliberately broken run.
  D3EnemyController.instance=(D3EnemyController)exact["enemy"];D3Item.instance=(D3Item)exact["item"];D3Building.instance=(D3Building)exact["building"];D3WorldCurver.WorldCurver=(D3WorldCurver)exact["curver"];
  D3LevelSystemManager.Instance.CurrentLevel=level;D3LevelSystemManager.Instance.EnabledLevelSystem=enabled;typeof(SantaEndless.UI.SantaFlow).GetProperty("SelectedRoute").SetValue(null,selected);game.Command("feedbackDone");
  UnityEditor.EditorApplication.isPaused=true;if(!report.observedFailure)throw new System.Exception("Late owner failure not reproduced; see evidence");return new{report.observedFailure,report.mismatches,report.levelAfter,report.selectedAfter};
 }
 static readonly System.Collections.Generic.List<object> results=System.IO.File.Exists(Harness.Doc+"/Evidence/ROLLBACK_EVIDENCE.json")?Newtonsoft.Json.Linq.JArray.Parse(System.IO.File.ReadAllText(Harness.Doc+"/Evidence/ROLLBACK_EVIDENCE.json")).Select(v=>(object)v).ToList():new System.Collections.Generic.List<object>();
 static void Result(string id,bool pass,object detail){results.Add(new{id,utc=System.DateTime.UtcNow.ToString("o"),frame=UnityEngine.Time.frameCount,status=pass?"PASS":"FAIL",detail});System.IO.File.WriteAllText(Harness.Doc+"/Evidence/ROLLBACK_EVIDENCE.json",Newtonsoft.Json.JsonConvert.SerializeObject(results,Newtonsoft.Json.Formatting.Indented));if(!pass)throw new System.Exception(id);}
 static async System.Threading.Tasks.Task Fault(SantaEndless.UI.SantaGameUI source,string phase,string requested,bool useNext=false)
 {
  var exact=RawOwners();var before=Owners();float sourceClock=UnityEngine.Time.timeScale;int level=D3LevelSystemManager.Instance.CurrentLevel;bool enabled=D3LevelSystemManager.Instance.EnabledLevelSystem;string selected=SantaEndless.UI.SantaFlow.SelectedRoute,caller=source.CurrentPanel;float distance=D3GameAttribute.gameAttribute.distance,coins=D3GameAttribute.gameAttribute.coin;int bank=D3GameData.LoadCoin(),life=D3GameData.LoadLife();var events=UnityEngine.EventSystems.EventSystem.current;
  var scripts=source.World.GetComponentsInChildren<UnityEngine.MonoBehaviour>(true).Where(s=>s).ToDictionary(s=>s,s=>s.enabled);var tagged=source.World.GetComponentsInChildren<UnityEngine.Transform>(true).ToDictionary(t=>t,t=>t.tag);
  injection=phase;FailureOwners=null;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Inject;
  try{if(useNext)await CaptureSupport.Click("next");else SantaEndless.UI.SantaFlow.RequestGame(requested);await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&source&&source.CurrentPanel=="ExistingFeedback",110);}
  finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Inject;}
  var after=RawOwners();var mismatches=exact.Where(p=>p.Value&&!System.Object.ReferenceEquals(p.Value,after[p.Key])).Select(p=>p.Key).ToArray();
  bool tags=tagged.All(p=>p.Key&&p.Key.tag==p.Value),behaviours=scripts.All(p=>p.Key&&p.Key.enabled==p.Value);
  bool state=sourceClock==UnityEngine.Time.timeScale&&selected==SantaEndless.UI.SantaFlow.SelectedRoute&&level==D3LevelSystemManager.Instance.CurrentLevel&&enabled==D3LevelSystemManager.Instance.EnabledLevelSystem&&distance==D3GameAttribute.gameAttribute.distance&&coins==D3GameAttribute.gameAttribute.coin&&bank==D3GameData.LoadCoin()&&life==D3GameData.LoadLife();
  Result(phase+"_exact_rollback",mismatches.Length==0&&state&&tags&&behaviours&&UnityEngine.SceneManagement.SceneManager.sceneCount==1&&UnityEngine.EventSystems.EventSystem.current==events,new{requested,sourceRoute=source.Route,caller,sourceClock,recoveredClock=UnityEngine.Time.timeScale,selectedBefore=selected,selectedAfter=SantaEndless.UI.SantaFlow.SelectedRoute,preActionLevel=level,recoveredLevel=D3LevelSystemManager.Instance.CurrentLevel,before,atFailure=FailureOwners,after=Owners(),mismatches,state,tags,behaviours,distance,bank,life,log=SantaEndless.UI.SantaFlow.TransitionLog.Last()});
  source.Command("feedbackDone");Result(phase+"_caller",source.CurrentPanel==caller&&D3GameAttribute.gameAttribute.pause,new{caller,actual=source.CurrentPanel,D3GameAttribute.gameAttribute.pause});
 }
 static async System.Threading.Tasks.Task<UnityEngine.GameObject> Pickup(D3Item.TypeItem type)
 {
  var native=D3PatternSystem.instance.item_Pref.Where(g=>g).SelectMany(g=>g.GetComponentsInChildren<D3Item>(true)).First(i=>i.typeItem==type);var player=D3Controller.instace;
  var copy=UnityEngine.Object.Instantiate(native.gameObject,player.transform.position+UnityEngine.Vector3.forward*1.5f,UnityEngine.Quaternion.identity);copy.name="Correction_RuntimeNativePickup_"+type;copy.SetActive(true);copy.GetComponent<D3Item>().itemActive=true;await Harness.Frames(1);return copy;
 }
 public static async System.Threading.Tasks.Task<object> After()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;await CaptureSupport.Stable();
  if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
  var menu=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;menu.Command("home");UnityEngine.PlayerPrefs.SetInt("Life",20);SantaEndless.UI.SantaFlow.Select("Infinity");await CaptureSupport.Click("play");await CaptureSupport.Stable("GameplayHUD");await CaptureSupport.Click("start");await Harness.Delay(.35f);var game=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;game.Command("pause");
  await Fault(game,"before-resource","Levels2");await Fault(game,"post-owners","Levels2");
  var player=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var enemy=D3EnemyController.instance;float distance=a.distance,x=player.transform.position.x;game.Command("resume");await Harness.Tap(UnityEngine.InputSystem.Key.A);await Harness.Delay(.2f);float lane=player.transform.position.x;await Harness.Tap(UnityEngine.InputSystem.Key.D);await Harness.Delay(.2f);Result("post_recovery_movement",a.distance>distance&&lane<x-.5f&&D3EnemyController.instance==enemy,new{distanceBefore=distance,a.distance,x,lane,enemy=enemy.GetEntityId().ToString(),enemy.statusPlay});
  var originalItem=D3Item.instance;var fixtures=new System.Collections.Generic.List<UnityEngine.GameObject>();try{
   float coin=a.coin;fixtures.Add(await Pickup(D3Item.TypeItem.Coin));await Harness.Until(()=>a.coin>coin,6);Result("post_recovery_physical_pickup",true,new{before=coin,after=a.coin,scope="Unmodified native pickup copied onto the live runway; actual trigger"});
   float enemyZ=enemy.transform.position.z;fixtures.Add(await Pickup(D3Item.TypeItem.Obstacle));await Harness.Until(()=>a.life<=0,8);await Harness.Until(()=>game.CurrentPanel=="FailPanel"||game.CurrentPanel=="ExistingFeedback",15);if(game.CurrentPanel=="ExistingFeedback")game.Command("feedbackDone");Result("post_recovery_collision_chaser",D3EnemyController.instance==enemy&&game.CurrentPanel=="FailPanel",new{enemyZ,afterEnemyZ=enemy.transform.position.z,enemy.statusPlay,life=a.life,state=enemy.GetComponent<UnityEngine.Animator>().GetCurrentAnimatorStateInfo(0).shortNameHash,scope="Native obstacle/collision and surviving source chaser; no immunity, health or speed fixture"});
   int savedLife=D3GameData.LoadLife();distance=a.distance;await CaptureSupport.Click("revive");await Harness.Until(()=>a.life>0&&!a.pause,10);game.Command("pause");Result("post_recovery_native_revive",D3GameData.LoadLife()==savedLife-1&&a.distance>=distance,new{before=savedLife,after=D3GameData.LoadLife(),distanceBefore=distance,a.distance,a.speed,unchangedKnownReviveSpeedConcern="Observed, not rebalanced"});
  }finally{D3Item.instance=originalItem;foreach(var item in fixtures)if(item)UnityEngine.Object.Destroy(item);}
  var old=player;game.Command("retry");await CaptureSupport.Stable("GameplayHUD");Result("post_recovery_successful_retry",D3Controller.instace!=old&&D3GameAttribute.gameAttribute.distance==0&&((SantaEndless.UI.SantaGameUI)CaptureSupport.Screen).Route=="Infinity",new{owners=Owners(),state=Harness.Snapshot()});
  SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");Result("post_recovery_successful_home",UnityEngine.SceneManagement.SceneManager.sceneCount==1&&!D3Controller.instace,new{state=Harness.Snapshot()});UnityEditor.EditorApplication.isPaused=true;return new{checks=results.Count};
 }
 static float initialMinimum;
 static void HoldLoading(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){if(scene.name!="LoadingScene")return;foreach(var root in scene.GetRootGameObjects()){var flow=root.GetComponent<SantaEndless.UI.SantaFlow>();if(flow)flow.coldEntry=false;var loader=root.GetComponent<SantaEndless.UI.SantaLoader>();if(loader)loader.minimumDuration=initialMinimum;}}
 static async System.Threading.Tasks.Task<SantaEndless.UI.SantaFlow> ColdSource(float minimum){initialMinimum=minimum;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=HoldLoading;try{UnityEngine.SceneManagement.SceneManager.LoadScene("LoadingScene");await Harness.Frames(3);}finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=HoldLoading;}return UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Select(r=>r.GetComponent<SantaEndless.UI.SantaFlow>()).First(f=>f);}
 public static async System.Threading.Tasks.Task<object> ColdAndMinimums()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;await CaptureSupport.Stable();if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
  // Remove only the test session's existing persistent manager to reproduce a true
  // loader-only source; original owner data remains protected in the fresh checkpoint.
  if(D3LevelSystemManager.Instance)UnityEngine.Object.Destroy(D3LevelSystemManager.Instance.gameObject);await Harness.Frames(2);
  var flow=await ColdSource(0);var loader=flow.initialLoader;injection="before-resource";UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Inject;
  try{flow.Go("MainScene",null,true);await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&loader.retry.gameObject.activeInHierarchy,60);}finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Inject;}
  int frame=UnityEngine.Time.frameCount,render=UnityEngine.Time.renderedFrameCount;await Harness.Until(()=>UnityEngine.Time.frameCount>=frame+3&&UnityEngine.Time.renderedFrameCount>=render+2,10);UnityEditor.EditorApplication.isPaused=true;
  string shot=Harness.RawNativeShot("Cold_Loader_Failure_Visible_Retry");var bytes=System.IO.File.ReadAllBytes(Harness.Doc+"/"+shot);var hash=System.BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
  Result("cold_failure_visible_retry",UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="LoadingScene"&&!D3LevelSystemManager.Instance&&loader.retry.IsInteractable(),new{expected="InitialLoadingPanel / visible Retry",scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path,frame=UnityEngine.Time.frameCount,renderedFrame=UnityEngine.Time.renderedFrameCount,width=UnityEngine.Screen.width,height=UnityEngine.Screen.height,shot,sha256=hash,owners=Owners()});
  UnityEditor.EditorApplication.isPaused=false;await Harness.Click(loader.retry);await CaptureSupport.Stable("HomePanel");await Harness.Delay(5);Result("cold_failure_retry_success",!D3Controller.instace&&UnityEngine.SceneManagement.SceneManager.sceneCount==1,new{state=Harness.Snapshot(),handoff=SantaEndless.UI.SantaFlow.TransitionLog.Last()});
  flow=await ColdSource(3);int log=SantaEndless.UI.SantaFlow.TransitionLog.Count;float started=UnityEngine.Time.realtimeSinceStartup;for(int i=0;i<8;i++)flow.Go("MainScene",null,true);await CaptureSupport.Stable("HomePanel");Result("initial_nonzero_and_repeat_guard",UnityEngine.Time.realtimeSinceStartup-started>=3&&SantaEndless.UI.SantaFlow.TransitionLog.Count==log+1,new{minimum=3,elapsed=UnityEngine.Time.realtimeSinceStartup-started,handoff=SantaEndless.UI.SantaFlow.TransitionLog.Last()});
  var shared=UnityEngine.Resources.Load<UnityEngine.GameObject>("SantaUI/TransitionLoadingPanel").GetComponent<SantaEndless.UI.SantaLoader>();float original=shared.minimumDuration;
  try{foreach(float minimum in new[]{0f,3f}){shared.minimumDuration=minimum;var menu=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;UnityEngine.PlayerPrefs.SetInt("Life",20);SantaEndless.UI.SantaFlow.Select("Infinity");UnityEngine.Time.timeScale=0;log=SantaEndless.UI.SantaFlow.TransitionLog.Count;started=UnityEngine.Time.realtimeSinceStartup;for(int i=0;i<8;i++)menu.Command("play");await CaptureSupport.Stable("GameplayHUD");Result("secondary_game_min_"+minimum,UnityEngine.Time.realtimeSinceStartup-started>=minimum&&D3GameAttribute.gameAttribute.distance==0&&SantaEndless.UI.SantaFlow.TransitionLog.Count==log+1,new{minimum,elapsed=UnityEngine.Time.realtimeSinceStartup-started,handoff=SantaEndless.UI.SantaFlow.TransitionLog.Last(),state=Harness.Snapshot()});var game=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;game.Command("pause");UnityEngine.Time.timeScale=0;started=UnityEngine.Time.realtimeSinceStartup;for(int i=0;i<8;i++)SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");Result("secondary_home_min_"+minimum,UnityEngine.Time.realtimeSinceStartup-started>=minimum&&UnityEngine.Time.timeScale==1&&UnityEngine.SceneManagement.SceneManager.sceneCount==1,new{minimum,elapsed=UnityEngine.Time.realtimeSinceStartup-started,handoff=SantaEndless.UI.SantaFlow.TransitionLog.Last()});}}
  finally{shared.minimumDuration=original;}
  UnityEditor.EditorApplication.isPaused=true;return new{checks=results.Count,deliverySharedMinimum=shared.minimumDuration};
 }
 public static async System.Threading.Tasks.Task<object> NextFailure()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;await CaptureSupport.Stable();if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
  var menu=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;menu.Command("home");UnityEngine.PlayerPrefs.SetInt("Life",40);menu.Command("levels");await CaptureSupport.Click("selectLevel",0);UnityEngine.Random.InitState(12345);await CaptureSupport.Click("play");await CaptureSupport.Stable("GameplayHUD");var game=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;var a=D3GameAttribute.gameAttribute;
  NormalRunDriver.Start();float start=UnityEngine.Time.realtimeSinceStartup;int revives=0;
  try{while(a.distance<=a.ScoreToWin+2){await Harness.Until(()=>a.distance>a.ScoreToWin+2||game.CurrentPanel=="FailPanel"||game.CurrentPanel=="ExistingFeedback",100);if(game.CurrentPanel=="ExistingFeedback")game.Command("feedbackDone");if(game.CurrentPanel=="FailPanel"){await CaptureSupport.Click("revive");revives++;await Harness.Until(()=>a.life>0,12);}if(UnityEngine.Time.realtimeSinceStartup-start>150)throw new System.Exception("Production first-goal run timeout");}}
  finally{NormalRunDriver.Stop();}
  var oldItem=D3Item.instance;var obstacle=await Pickup(D3Item.TypeItem.Obstacle);try{await Harness.Until(()=>game.CurrentPanel=="CompletePanel"||game.CurrentPanel=="ExistingFeedback",20);if(game.CurrentPanel=="ExistingFeedback")game.Command("feedbackDone");await CaptureSupport.Stable("CompletePanel");await Harness.Frames(3);Result("actual_level1_complete_for_next",true,new{a.ScoreToWin,a.distance,revives,clock=UnityEngine.Time.timeScale,scope="Original production goal/collision/speed; native keyboard avoidance and paid revives only, no score/goal fixture"});await Fault(game,"post-owners","Levels2",true);await CaptureSupport.Click("next");await CaptureSupport.Stable("GameplayHUD");((SantaEndless.UI.SantaGameUI)CaptureSupport.Screen).Command("pause");Result("recovered_next_success",((SantaEndless.UI.SantaGameUI)CaptureSupport.Screen).Route=="Levels2"&&D3LevelSystemManager.Instance.CurrentLevel==1,new{state=Harness.Snapshot(),level=D3LevelSystemManager.Instance.CurrentLevel});}
  finally{if(obstacle)UnityEngine.Object.Destroy(obstacle);}
  UnityEditor.EditorApplication.isPaused=true;return new{checks=results.Count};
 }
 public static async System.Threading.Tasks.Task<object> PausedClockFailure(){UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;await CaptureSupport.Stable();if(CaptureSupport.Screen is SantaEndless.UI.SantaMainUI){UnityEngine.PlayerPrefs.SetInt("Life",20);SantaEndless.UI.SantaFlow.RequestGame("Infinity");await CaptureSupport.Stable("GameplayHUD");}var game=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;if(game.CurrentPanel=="SettingsPanel")game.Command("settingsDone");if(game.CurrentPanel=="GameplayHUD")game.Command("pause");UnityEngine.Time.timeScale=0;await Fault(game,"post-owners","Levels3");Result("paused_clock_caller_retained",game.CurrentPanel=="PausePanel"&&UnityEngine.Time.timeScale==0&&D3GameAttribute.gameAttribute.pause,new{game.CurrentPanel,UnityEngine.Time.timeScale});UnityEngine.Time.timeScale=1;SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");UnityEditor.EditorApplication.isPaused=true;return new{checks=results.Count};}
}
