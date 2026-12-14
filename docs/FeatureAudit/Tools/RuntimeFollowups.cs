public static class FeatureFollowups
{
 static readonly System.Collections.Generic.List<object> Results=new System.Collections.Generic.List<object>();
 static readonly System.Collections.Generic.List<object> Guards=new System.Collections.Generic.List<object>();
 const System.Reflection.BindingFlags F=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 static void Save(){System.IO.File.WriteAllText(Harness.Doc+"/Evidence/RUNTIME_FOLLOWUP_RESULTS.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{results=Results,serviceIsolation=Guards},Newtonsoft.Json.Formatting.Indented));}
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode)
 {
  foreach(var root in scene.GetRootGameObjects()){
   foreach(var ads in root.GetComponentsInChildren<D3ADSManager>(true)){ads.enabled=false;Guards.Add(new{scene=scene.name,type="D3ADSManager",method="disabled before Start; InitializeAds never invoked"});}
   foreach(var shop in root.GetComponentsInChildren<D3ShopCharacter>(true)){
    shop.enabled=false;shop.EnableInAppPurchasing=false;
    typeof(D3ShopCharacter).GetMethod("Init",F).Invoke(shop,null);
    Guards.Add(new{scene=scene.name,type="D3ShopCharacter",method="Start disabled before execution; private Init invoked for local virtual shop only; UnityServices.InitializeAsync and InitializeIAP bypassed"});
   }
  }
 }
 static async System.Threading.Tasks.Task Check(string id,string name,string features,string method,System.Func<System.Threading.Tasks.Task<object>> test)
 {
  try{var observation=await test();Results.Add(new{id,name,features,method,status="PASS",observation});}
  catch(System.Exception e){Results.Add(new{id,name,features,method,status="FAIL",error=e.ToString(),snapshot=Harness.Snapshot()});}
  Save();
 }
 static void Require(bool yes,string message){if(!yes)throw new System.Exception(message);}
 static async System.Threading.Tasks.Task StartReady(){await Harness.Until(()=>D3Controller.instace&&D3Controller.instace.EnableControl&&(bool)typeof(D3Controller).GetField("StopPlayer",F).GetValue(D3Controller.instace),15);await Harness.Tap(UnityEngine.InputSystem.Key.Space);await Harness.Until(()=>D3GUIManager.instance.AutoRun&&!D3GameAttribute.gameAttribute.pause,10);}
 static async System.Threading.Tasks.Task Title(string name){UnityEngine.SceneManagement.SceneManager.LoadScene(name);await Harness.Until(()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==name&&D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,30);await Harness.Frames(15);}
 static async System.Threading.Tasks.Task ClearBest(){if(D3GUIManager.instance.BestScoreGUI.activeInHierarchy)await Harness.Click(Harness.Callback(D3GUIManager.instance.BestScoreGUI,"CloseWindowBestScore"));}
 public static async System.Threading.Tasks.Task<object> Run(){
 UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
 try{await Title("TitleInfintyRunner");
   await Check("TEST-002","Settings sliders accept and close","FEAT-030","Native open/accept clicks; slider.value fixture calls configured UnityEvent",async()=>{
    var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"OpenSettings"));var sound=D3SoundManager.instance;var before=new{sound.musicVolume,sound.SFXVolume};sound.musicVolumeSlider.value=.37f;sound.SFXVolumeSlider.value=.46f;await Harness.Frames(2);await Harness.Click(t.SettingGUI.GetComponentsInChildren<UnityEngine.UI.Button>().First(b=>b.onClick.GetPersistentEventCount()>1));Require(UnityEngine.PlayerPrefs.GetFloat("MusicVolume")==.37f||UnityEngine.PlayerPrefs.GetFloat("musicVolume")==.37f||sound.musicVolume==.37f,"Music did not update");return new{before,after=new{sound.musicVolume,sound.SFXVolume},closed=!t.SettingGUI.activeInHierarchy};
   });
   await Check("TEST-003","Hero upgrade purchase and max/insufficient states","FEAT-024;FEAT-025;FEAT-026;FEAT-027;FEAT-028","Native Hero/upgrade clicks; explicit temporary affordable, insufficient and max preference fixtures",async()=>{
    var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"OpenHeroWindow"));var h=t.HeroController.GetComponent<D3HeroController>();var c=D3ShopCharacter.instace.ListItemShop.First(i=>i.TypeItem==D3ItemShop.TypeItemShop.Character&&i.ID==0).OnlyForCharacterTypeAddPrefab;
    c.LoadData();int old=UnityEngine.PlayerPrefs.GetInt("Coin"),price=c.CurrentPriceSprintTime;float amount=c.CurrentAddSprintTime;await Harness.Click(h.ButtonSprintTime);c.LoadData();int delta=old-UnityEngine.PlayerPrefs.GetInt("Coin");Require(delta==price,"Upgrade price not debited");var purchase=new{before=amount,after=c.CurrentAddSprintTime,price,coinDelta=delta,nextPrice=c.CurrentPriceSprintTime};
    UnityEngine.PlayerPrefs.SetInt("Coin",0);t.UpdateText();h.UpdateText();bool insufficient=!h.ButtonSprintTime.interactable;
    UnityEngine.PlayerPrefs.SetFloat(c.name+"SprintTime",c.AddSprintTimeMax);h.UpdateText();bool max=!h.ButtonSprintTime.interactable&&h.ButtonTextSprintTime.text==h.FinishUpgradeText;
    UnityEngine.PlayerPrefs.SetFloat(c.name+"SprintTime",c.AddSprintTime);UnityEngine.PlayerPrefs.SetInt(c.name+"CurrentPriceSprintTime",c.InitialPriceSprintTime);UnityEngine.PlayerPrefs.SetInt("Coin",10000);t.UpdateText();h.UpdateText();FeatureInspect.Live("Hero");string shot=Harness.Shot("02_Hero");await Harness.Click(Harness.Callback(t.HeroController,"CloseHeroWindow"));Require(insufficient&&max,"State gate missing");return new{purchase,insufficient,max,shot};
   });
   await Check("TEST-004","Virtual shop free life, priced consumable and owned Santa","FEAT-019;FEAT-020;FEAT-021;FEAT-022","Native Shop/tab/item clicks; IAP disabled in-memory, virtual-only generation",async()=>{
    var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"ShopSceneOpen"));var items=UnityEngine.Resources.FindObjectsOfTypeAll<D3ListItemShop>().Where(i=>i.gameObject.scene.IsValid()&&i.Item!=null&&i.Item.ProductType==D3ItemShop.D3ProductType.VirtualMoney).ToArray();
    var tabs=t.ShopGui.GetComponentsInChildren<UnityEngine.UI.Button>(true);await Harness.Click(tabs.Single(b=>b.name=="ButtonItems"));await Harness.Frames(5);
    var free=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Life&&i.Item.Price==0&&i.Button.gameObject.activeInHierarchy);int oldLife=UnityEngine.PlayerPrefs.GetInt("Life"),oldCoin=UnityEngine.PlayerPrefs.GetInt("Coin");await Harness.Click(free.Button);Require(UnityEngine.PlayerPrefs.GetInt("Life")==oldLife+free.Item.Cant&&UnityEngine.PlayerPrefs.GetInt("Coin")==oldCoin,"Free life mismatch");
    var paid=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.HoverboardKeyUse&&i.Button.gameObject.activeInHierarchy);int oldBoard=UnityEngine.PlayerPrefs.GetInt("HoveBoard");await Harness.Click(paid.Button);Require(UnityEngine.PlayerPrefs.GetInt("HoveBoard")==oldBoard+paid.Item.Cant,"Board count mismatch");
    await Harness.Click(tabs.Single(b=>b.name=="ButtonCharater"));await Harness.Frames(5);FeatureInspect.Live("Shop");string shot=Harness.Shot("03_Shop");var santa=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==0&&i.Button.gameObject.activeInHierarchy);bool owned=!santa.Button.interactable&&santa.ButtonText.text==santa.InUseText;await Harness.Click(Harness.Callback(t.ShopGui,"ShopSceneClose"));Require(owned,"Santa owned/equipped state mismatch");return new{virtualRows=items.Length,freeLifeDelta=free.Item.Cant,boardDelta=paid.Item.Cant,boardPrice=paid.Item.Price,owned,shot};
   });

 await Check("TEST-010","Failure/revive accounting with physical obstacle fixture","FEAT-006;FEAT-009;FEAT-018","Native gameplay start; existing pooled obstacle placed in running lane; real trigger collision and native Save Me click. No natural-failure claim",async()=>{
  UnityEngine.PlayerPrefs.SetInt("Life",5);await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await StartReady();await Harness.GameSeconds(.3f);
  var a=D3GameAttribute.gameAttribute;int initial=UnityEngine.PlayerPrefs.GetInt("Life");var p=D3Controller.instace;
  var item=UnityEngine.Object.FindObjectsByType<D3Item>().First(i=>i.typeItem==D3Item.TypeItem.Obstacle&&i.decreaseLife>0&&i.GetComponent<Collider>()&&i.GetComponent<Collider>().enabled);item.itemActive=true;item.transform.position=p.transform.position+Vector3.forward*2;Physics.SyncTransforms();
  await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy||D3GUIManager.instance.BestScoreGUI.activeInHierarchy,20);await ClearBest();await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy,10);
  int failedSaved=UnityEngine.PlayerPrefs.GetInt("Life"),failedCache=a.lifeSave;float distance=a.distance;FeatureInspect.Live("Failure");string shot=Harness.Shot("07_Failure");await Harness.Click(D3GUIManager.instance.ButtonRevival);await Harness.Until(()=>a.life>0&&!a.pause,20);int revivedSaved=UnityEngine.PlayerPrefs.GetInt("Life"),revivedCache=a.lifeSave;Require(a.distance>=distance,"Revive reset distance");return new{initial,failedSaved,failedCache,revivedSaved,revivedCache,distance,snapshot=Harness.Snapshot(),shot};
 });
 await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await StartReady();await Harness.GameSeconds(.2f);
   await Check("TEST-011","Restart twice","FEAT-008","Native pause/restart controls, fresh player and zero Ready distance each time",async()=>{
    var observations=new System.Collections.Generic.List<object>();for(int i=0;i<2;i++){
     await Harness.Click(Harness.Callback(D3GUIManager.instance.InGameGui,"pause"));var old=D3GameController.instace;await Harness.Click(Harness.Callback(D3GUIManager.instance.PauseGui,"restart"));await Harness.Until(()=>D3GameController.instace&&D3GameController.instace!=old&&D3Controller.instace&&D3PatternSystem.instance.loadingComplete,40);await Harness.Delay(.6f);Require(D3GameAttribute.gameAttribute.distance==0&&!D3GUIManager.instance.AutoRun,"Restart Ready mismatch");observations.Add(Harness.Snapshot());await StartReady();await Harness.GameSeconds(.3f);
    }return new{observations};
   });

 await Check("TEST-018","First-time title lives and no-life saved-state refresh","FEAT-018;FEAT-031","Isolated cache FirstTime=0 then native title startup, upgrade defaults preseeded; no owner save data",async()=>{UnityEngine.PlayerPrefs.DeleteKey("FirstTime");UnityEngine.PlayerPrefs.SetInt("Life",0);await Title("TitleInfintyRunner");Require(UnityEngine.PlayerPrefs.GetInt("Life")==3,"Initial life count mismatch");FeatureInspect.Live("Title_Retry");return new{FirstTime=UnityEngine.PlayerPrefs.GetInt("FirstTime"),initialLives=UnityEngine.PlayerPrefs.GetInt("Life"),configured=D3TitleCharacter.instance.lifeInitial};});
 await Check("TEST-019","Pause timer observation","FEAT-008;FEAT-015","Magnet(2) fixture then native pause; existing game time continues; report observed countdown",async()=>{await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await StartReady();D3Controller.instace.Magnet(2);await Harness.Click(Harness.Callback(D3GUIManager.instance.InGameGui,"pause"));float before=D3Controller.instace.timeMagnet;float d=D3GameAttribute.gameAttribute.distance;await Harness.GameSeconds(1);float after=D3Controller.instace.timeMagnet;Require(d==D3GameAttribute.gameAttribute.distance,"Distance accrued in pause");return new{before,after,timerContinued=after<before,paused=D3GameAttribute.gameAttribute.pause,distanceUnchanged=true};});
 await Check("TEST-020","Runtime ownership migration","FEAT-032","Isolated preference fixture, direct existing MigrateLegacyPreferences; no raw private data",async()=>{await Harness.Frames(1);UnityEngine.PlayerPrefs.DeleteKey("Santa0");UnityEngine.PlayerPrefs.SetInt("Karl0",1);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",9);bool migrated=SantaEndlessRunner.SantaSaveCompatibility.MigrateLegacyPreferences();bool copied=UnityEngine.PlayerPrefs.GetInt("Santa0")==1&&UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==0;UnityEngine.PlayerPrefs.SetInt("Santa0",0);bool protectedDestination=!SantaEndlessRunner.SantaSaveCompatibility.MigrateLegacyPreferences()&&UnityEngine.PlayerPrefs.GetInt("Santa0")==0;Require(copied&&protectedDestination,"Migration mismatch");return new{migrated,copied,protectedDestination};});
 await Check("TEST-021","Revive speed-cap branch diagnostic","FEAT-009;FEAT-010","Explicit counter fixture 23 increments; direct existing Revival; no natural maximum-speed reach claim",async()=>{await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);var a=D3GameAttribute.gameAttribute;D3GameController.instace.countAddSpeed=23;a.pause=true;a.Revival();await Harness.Frames(1);return new{countFixture=23,a.starterSpeed,speedAdd=D3GameController.instace.speedAdd,cap=D3GameController.instace.speedMax,actual=a.speed,assignmentSource="D3GameAttribute.Revival speedAddEveryDistance",exceedsCap=a.speed>D3GameController.instace.speedMax};});
 UnityEditor.EditorApplication.isPaused=true;Save();return new{checks=Results.Count};
 }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;Save();}
 }
}
