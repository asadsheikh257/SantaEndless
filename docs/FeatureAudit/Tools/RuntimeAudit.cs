public static class FeatureRuntime
{
 static readonly System.Collections.Generic.List<object> Results=new System.Collections.Generic.List<object>();
 static readonly System.Collections.Generic.List<object> Guards=new System.Collections.Generic.List<object>();
 const System.Reflection.BindingFlags F=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 static void Save(){System.IO.File.WriteAllText(Harness.Doc+"/Evidence/RUNTIME_VALIDATION.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{results=Results,serviceIsolation=Guards},Newtonsoft.Json.Formatting.Indented));}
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
 public static async System.Threading.Tasks.Task<object> Run()
 {
  if(!UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Play required");
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  try{
   await Harness.Resolution(720,1280);
   await Check("TEST-001","Build-index-zero startup and route selection","FEAT-001","Unmodified Menu startup; native mouse UI click; service guard only affects subsequent scenes",async()=>{
    Require(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Menu","Did not start from Menu");FeatureInspect.Live("Menu");var shot=Harness.Shot("01_Menu");
    var button=UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>().First(b=>Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)=="GotoScene"&&b.name=="ButtonPlay"));
    await Harness.Click(button);await Harness.Until(()=>D3TitleCharacter.instance&&D3ShopCharacter.instace,30);await Harness.Frames(20);FeatureInspect.Live("Infinity_Title");return new{route=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,shot,snapshot=Harness.Snapshot()};
   });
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
   await Check("TEST-005","No-life title gate and currency-plus semantics","FEAT-018;FEAT-019","Temporary Life=0; native Play then close shop; no live rewarded ads",async()=>{
    var t=D3TitleCharacter.instance;UnityEngine.PlayerPrefs.SetInt("Life",0);t.UpdateText();await Harness.Click(t.BtnPlay);bool shop=t.ShopGui.activeInHierarchy;Require(shop&&!t.NoLifeGUI.activeInHierarchy,"Expected existing no-ad fallback shop");await Harness.Click(Harness.Callback(t.ShopGui,"ShopSceneClose"));UnityEngine.PlayerPrefs.SetInt("Life",5);t.UpdateText();return new{noLifeFallback="Shop",rewardedEnabled=t.EnableRewardedADOnScene};
   });
   await Check("TEST-006","Infinity Ready remains zero and start prompt transition","FEAT-002;FEAT-010","Native title Play and Space; wait 3 advancing game seconds in Ready",async()=>{
    await Harness.Click(D3TitleCharacter.instance.BtnPlay);await Harness.Until(()=>D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,40);await Harness.Delay(1);float before=D3GameAttribute.gameAttribute.distance;int frame=UnityEngine.Time.frameCount;await Harness.GameSeconds(3);float after=D3GameAttribute.gameAttribute.distance;bool prompt=D3GUIManager.instance.ImgInfoToRun.activeInHierarchy;string shot=Harness.Shot("04_Ready");await StartReady();await Harness.GameSeconds(.3f);Require(before==0&&after==0&&prompt&&!D3GUIManager.instance.ImgInfoToRun.activeInHierarchy,"Ready/start mismatch");FeatureInspect.Live("Infinity_Game");return new{before,after,frames=UnityEngine.Time.frameCount-frame,prompt,snapshot=Harness.Snapshot(),shot};
   });
   await Check("TEST-007","Lanes jump and roll","FEAT-003;FEAT-004;FEAT-005","Native A/D/W/S keyboard input; no transform/health/speed mutation",async()=>{
    var p=D3Controller.instace;float x=p.transform.position.x;await Harness.Tap(UnityEngine.InputSystem.Key.A);await Harness.Delay(.35f);float left=p.transform.position.x;await Harness.Tap(UnityEngine.InputSystem.Key.D);await Harness.Delay(.35f);float centre=p.transform.position.x;await Harness.Tap(UnityEngine.InputSystem.Key.W);await Harness.Delay(.15f);float y=p.transform.position.y;await Harness.Delay(.7f);await Harness.Tap(UnityEngine.InputSystem.Key.S);await Harness.Delay(.12f);bool roll=p.isRoll;Require(left<x-.5f&&Mathf.Abs(centre)<.5f&&y>.2f&&roll,"Movement observation mismatch");return new{x,left,centre,y,roll,snapshot=Harness.Snapshot()};
   });
   await Check("TEST-008","Pause/resume freezes distance and keeps progress","FEAT-008;FEAT-010","Native pause/resume clicks; wait 2 advancing game seconds",async()=>{
    var g=D3GUIManager.instance;await Harness.Click(Harness.Callback(g.InGameGui,"pause"));float before=D3GameAttribute.gameAttribute.distance;await Harness.GameSeconds(2);float after=D3GameAttribute.gameAttribute.distance;string shot=Harness.Shot("05_Pause");FeatureInspect.Live("Paused");await Harness.Click(Harness.Callback(g.PauseGui,"resume"));await Harness.GameSeconds(.4f);Require(before==after&&D3GameAttribute.gameAttribute.distance>after,"Pause distance mismatch");return new{before,after,resumed=D3GameAttribute.gameAttribute.distance,shot};
   });
   await Check("TEST-009","Board inventory activation","FEAT-023","Native rocket-looking board button; saved inventory from isolated profile",async()=>{
    int before=UnityEngine.PlayerPrefs.GetInt("HoveBoard");await Harness.Click(D3GUIManager.instance.ButtonHoverBoard);await Harness.Frames(3);bool active=D3Controller.instace.IsHoverboard;Require(active&&UnityEngine.PlayerPrefs.GetInt("HoveBoard")==before-1,"Board did not activate/consume");return new{before,after=UnityEngine.PlayerPrefs.GetInt("HoveBoard"),active,shot=Harness.Shot("06_Board")};
   });
   await Check("TEST-010","Natural failure and revive credit accounting","FEAT-006;FEAT-007;FEAT-009;FEAT-018","No gameplay mutation; wait for actual collision/failure; native best-close and Save Me clicks",async()=>{
    int initial=UnityEngine.PlayerPrefs.GetInt("Life");await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy||D3GUIManager.instance.BestScoreGUI.activeInHierarchy,65);await ClearBest();await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy,15);int failedSaved=UnityEngine.PlayerPrefs.GetInt("Life"),failedCache=D3GameAttribute.gameAttribute.lifeSave;float distance=D3GameAttribute.gameAttribute.distance;FeatureInspect.Live("Failure");string shot=Harness.Shot("07_Failure");await Harness.Click(D3GUIManager.instance.ButtonRevival);await Harness.Until(()=>D3GameAttribute.gameAttribute.life>0&&!D3GameAttribute.gameAttribute.pause,20);int revivedSaved=UnityEngine.PlayerPrefs.GetInt("Life"),revivedCache=D3GameAttribute.gameAttribute.lifeSave;Require(D3GameAttribute.gameAttribute.distance>=distance,"Revive reset distance");return new{initial,failedSaved,failedCache,revivedSaved,revivedCache,distance,snapshot=Harness.Snapshot(),shot};
   });
   await Check("TEST-011","Restart twice","FEAT-008","Native pause/restart controls, fresh player and zero Ready distance each time",async()=>{
    var observations=new System.Collections.Generic.List<object>();for(int i=0;i<2;i++){
     await Harness.Click(Harness.Callback(D3GUIManager.instance.InGameGui,"pause"));var old=D3GameController.instace;await Harness.Click(Harness.Callback(D3GUIManager.instance.PauseGui,"restart"));await Harness.Until(()=>D3GameController.instace&&D3GameController.instace!=old&&D3Controller.instace&&D3PatternSystem.instance.loadingComplete,40);await Harness.Delay(.6f);Require(D3GameAttribute.gameAttribute.distance==0&&!D3GUIManager.instance.AutoRun,"Restart Ready mismatch");observations.Add(Harness.Snapshot());await StartReady();await Harness.GameSeconds(.3f);
    }return new{observations};
   });
   foreach(string route in new[]{"GameSceneNoEnemy","GamePlayCurvedVariant1","GamePlayCurvedVariant2","GamePlayCurvedVariant3"}){
    string id=route=="GameSceneNoEnemy"?"TEST-012":route.EndsWith("1")?"TEST-013":route.EndsWith("2")?"TEST-014":"TEST-015";
    await Check(id,route+" representative navigation/run/pause","FEAT-011;FEAT-012;FEAT-013;FEAT-014","Normal title/level controls; isolated level-unlock fixture only; short advancing run, no goal forcing",async()=>{
     UnityEngine.PlayerPrefs.SetInt("Life",5);await Title(route=="GameSceneNoEnemy"?"TitleNoEnemy":"TitleScene");await Harness.Click(D3TitleCharacter.instance.BtnPlay);
     if(route!="GameSceneNoEnemy"){
      await Harness.Until(()=>UnityEngine.Object.FindObjectsByType<D3LevelObject>().Length==3,15);int idLevel=int.Parse(route.Substring(route.Length-1));var levels=UnityEngine.Object.FindObjectsByType<D3LevelObject>();FeatureInspect.Live("LevelSelect_"+idLevel);
      if(idLevel>1){var manager=D3LevelSystemManager.Instance;manager.LevelSystenData[idLevel-1].LevelLocked=false;manager.SaveToMemory();levels.Single(l=>l.LevelID==idLevel).SetupLevelObject(idLevel,0,false);}
      await Harness.Click(levels.Single(l=>l.LevelID==idLevel).LevelButton);
     }
     await Harness.Until(()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==route&&D3Controller.instace&&D3PatternSystem.instance.loadingComplete,40);await Harness.Delay(.7f);if(!D3GUIManager.instance.AutoRun)await StartReady();await Harness.GameSeconds(.6f);var before=Harness.Snapshot();await Harness.Click(Harness.Callback(D3GUIManager.instance.InGameGui,"pause"));float distance=D3GameAttribute.gameAttribute.distance;await Harness.GameSeconds(.5f);Require(distance==D3GameAttribute.gameAttribute.distance,"Alternate route pause mismatch");await Harness.Click(Harness.Callback(D3GUIManager.instance.PauseGui,"resume"));await Harness.GameSeconds(.3f);string shot=Harness.Shot("Route_"+route);FeatureInspect.Live(route);return new{route,before,after=Harness.Snapshot(),shot,fullProductionGoal="NOT_RUN; thresholds source/config verified"};
    });
   }
   await Check("TEST-016","Pickup branches and expiry","FEAT-015;FEAT-016;FEAT-017","Fixture invokes ItemGet on consumed pool objects; duration shortened in runtime instance only; no natural pickup-reachability claim",async()=>{
    await Harness.LoadGame("GameSceneNoEnemy");await Harness.Delay(.6f);if(!D3GUIManager.instance.AutoRun)await StartReady();var observations=new System.Collections.Generic.List<object>();
    foreach(var type in new[]{D3Item.TypeItem.Coin,D3Item.TypeItem.ItemMagnet,D3Item.TypeItem.ItemJump,D3Item.TypeItem.ItemMultiply,D3Item.TypeItem.ItemShield}){
     var item=UnityEngine.Object.FindObjectsByType<D3Item>().First(i=>i.typeItem==type);item.itemActive=true;item.duration=1;var a=D3GameAttribute.gameAttribute;var p=D3Controller.instace;float coin=a.coin;item.ItemGet(0,0,0,0,0);await Harness.Frames(2);observations.Add(new{type=type.ToString(),coinDelta=a.coin-coin,p.timeMagnet,p.timeJump,p.timeMultiply,p._ImmortalityTime,a.multiplyValue});
    }await Harness.GameSeconds(1.3f);Require(!D3Controller.instace.isMultiply&&!D3Controller.instace.isDoubleJump&&!D3Controller.instace.magnetCollider.activeInHierarchy,"Timed item did not expire");return new{observations,expired=true,snapshot=Harness.Snapshot()};
   });
   await Check("TEST-017","Results/star boundary accounting","FEAT-013;FEAT-014;FEAT-029","Explicit results fixture: known score/coins/goal; invokes existing WinGame; does NOT complete a level through gameplay",async()=>{
    await Title("TitleScene");var m=D3LevelSystemManager.Instance;await Harness.LoadGame("GamePlayCurvedVariant1");await Harness.Delay(.6f);var a=D3GameAttribute.gameAttribute;var g=D3GUIManager.instance;a.pause=true;a.isPlaying=false;int goal=a.ScoreToWin;a.distance=goal+1;a.coin=7;g.WinGame();int first=UnityEngine.PlayerPrefs.GetInt("Coin");int rating=m.LevelSystenData[0].LevelRating;bool next=!m.LevelSystenData[1].LevelLocked;g.WinGame();int second=UnityEngine.PlayerPrefs.GetInt("Coin");FeatureInspect.Live("WinFixture");string shot=Harness.Shot("08_Win_Fixture");return new{goal,distance=a.distance,rating,nextUnlocked=next,first,second,repeatedHandlerCredit=second-first,shot,fixture=true};
   });
   UnityEditor.EditorApplication.isPaused=true;Save();return new{checks=Results.Count,report=Harness.Doc+"/Evidence/RUNTIME_VALIDATION.json",serviceGuardInstalled=true};
  }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;Save();}
 }
}
