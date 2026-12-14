public static class RouteChecks
{
 static readonly System.Collections.Generic.List<object> rows=System.IO.File.Exists(Harness.Doc+"/Evidence/ROUTE_CHECKS.json")?Newtonsoft.Json.Linq.JArray.Parse(System.IO.File.ReadAllText(Harness.Doc+"/Evidence/ROUTE_CHECKS.json")).Select(t=>(object)t).ToList():new System.Collections.Generic.List<object>();
 static string route;
 static SantaEndless.UI.SantaScreen Screen=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>();
 static void Check(string id,bool pass,object detail=null){rows.Add(new{route,id,status=pass?"PASS":"FAIL",detail,utc=System.DateTime.UtcNow.ToString("o")});System.IO.File.WriteAllText(Harness.Doc+"/Evidence/ROUTE_CHECKS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));if(!pass)throw new System.Exception(route+"/"+id);}
 static async System.Threading.Tasks.Task Stable(){await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Screen&&Screen.Ready,100);await Harness.Frames(3);}
 static async System.Threading.Tasks.Task Click(string action,int arg=0){var a=Screen.GetComponentsInChildren<SantaEndless.UI.SantaAction>(true).First(x=>x.action==action&&x.argument==arg&&x.gameObject.activeInHierarchy);await Harness.Click(a.GetComponent<UnityEngine.UI.Button>());await Harness.Frames(2);}
 static async System.Threading.Tasks.Task<UnityEngine.GameObject> Pickup(D3Item.TypeItem type)
 {
  var prefab=D3PatternSystem.instance.item_Pref.Where(g=>g).SelectMany(g=>g.GetComponentsInChildren<D3Item>(true)).First(i=>i.typeItem==type);var p=D3Controller.instace;
  var copy=UnityEngine.Object.Instantiate(prefab.gameObject,p.transform.position+UnityEngine.Vector3.forward*2,UnityEngine.Quaternion.identity);copy.name="UIValidation_RuntimePickup_"+type;copy.SetActive(true);copy.GetComponent<D3Item>().itemActive=true;await Harness.Frames(1);return copy;
 }
 public static System.Threading.Tasks.Task<object> Infinity()=>Run("Infinity");
 public static System.Threading.Tasks.Task<object> NoEnemy()=>Run("NoEnemy");
 public static System.Threading.Tasks.Task<object> Level1()=>Run("Levels1");
 public static System.Threading.Tasks.Task<object> Level2()=>Run("Levels2");
 public static System.Threading.Tasks.Task<object> Level3()=>Run("Levels3");
 static async System.Threading.Tasks.Task<object> Run(string id)
 {
  route=id;UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;var fixtures=new System.Collections.Generic.List<UnityEngine.GameObject>();
  try{
   await Harness.Resolution(720,1280);await Stable();
   if(Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await Stable();}
   var menu=(SantaEndless.UI.SantaMainUI)Screen;menu.Command("home");UnityEngine.PlayerPrefs.SetInt("Life",80);UnityEngine.PlayerPrefs.SetInt("HoveBoard",20);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",0);menu.shop.InitializeSantaUI();menu.Refresh();
   if(id.StartsWith("Levels")){
    int level=int.Parse(id.Substring(6))-1;bool originallyLocked=D3LevelSystemManager.Instance.LevelSystenData[level].LevelLocked;
    if(originallyLocked){D3LevelSystemManager.Instance.LevelSystenData[level].LevelLocked=false;D3LevelSystemManager.Instance.SaveToMemory();}
    await Click("levels");await Click("selectLevel",level);Check("level_selection_waits_for_Play",menu.CurrentPanel=="HomePanel"&&!D3Controller.instace,new{level,originallyLocked,fixture="Only the isolated test profile unlocks this row to reach every route; production lock defaults unchanged"});
   }else{await Click("modes");await Click("selectMode",id=="Infinity"?0:1);Check("mode_selection_waits_for_Play",menu.CurrentPanel=="HomePanel"&&!D3Controller.instace);}
   await Click("play");var hidden=new System.Collections.Generic.List<object>();
   while(SantaEndless.UI.SantaFlow.Busy){var a=D3GameAttribute.gameAttribute;if(a)hidden.Add(new{a.distance,a.pause,a.isPlaying,timeScale=UnityEngine.Time.timeScale});await Harness.Frames(1);}
   await Stable();var game=(SantaEndless.UI.SantaGameUI)Screen;var attributes=D3GameAttribute.gameAttribute;var player=D3Controller.instace;
   Check("hidden_load_gate",hidden.All(x=>{var v=Newtonsoft.Json.Linq.JObject.FromObject(x);return (float)v["distance"]==0&&(bool)v["pause"]&&!(bool)v["isPlaying"]&&(float)v["timeScale"]==0;}),new{samples=hidden});
   Check("actual_route_config",game.Route==id&&D3GameController.instace.UseEnemyFollower==(id=="Infinity"||id=="Levels1"||id=="Levels2")&&(!id.StartsWith("Levels")||attributes.ScoreToWin>=attributes.MinScoreToWin&&attributes.ScoreToWin<attributes.MaxScoreToWin),new{snapshot=Harness.Snapshot(),patterns=D3PatternSystem.instance.patternItem.Count,firstFloor=D3PatternSystem.instance.queneFloor[0].floorObj.name});
   if(id=="Infinity") {await Harness.Delay(1);await Click("pause");Check("Ready_pause_does_not_start",!game.gui.AutoRun&&attributes.distance==0);await Click("resume");await Click("start");}
   await Harness.Until(()=>game.gui.AutoRun&&!attributes.pause,8);await Harness.Delay(.3f);
   float x=player.transform.position.x;await Harness.Tap(UnityEngine.InputSystem.Key.A);await Harness.Delay(.2f);float left=player.transform.position.x;await Harness.Tap(UnityEngine.InputSystem.Key.D);await Harness.Delay(.2f);Check("lane_controls",left<x-.8f,new{x,left,returned=player.transform.position.x});
   float y=player.transform.position.y;await Harness.Tap(UnityEngine.InputSystem.Key.W);await Harness.Delay(.17f);Check("jump",player.transform.position.y>y+.1f,new{y,after=player.transform.position.y});await Harness.Delay(.8f);
   await Harness.Tap(UnityEngine.InputSystem.Key.S);await Harness.Delay(.1f);Check("slide",player.isRoll,new{player.isRoll});await Harness.Delay(.8f);
   int stock=D3GameData.LoadHoveBoard();await Click("board");Check("board_mount_and_cost",player.IsHoverboard&&D3GameData.LoadHoveBoard()==stock-1&&player.HoverBoardList.Count(b=>b.activeInHierarchy)==1,new{stockAfter=D3GameData.LoadHoveBoard(),selected=player.selectHoverBoardr});
   float oldCoins=attributes.coin;fixtures.Add(await Pickup(D3Item.TypeItem.Coin));await Harness.Until(()=>attributes.coin>oldCoins,6);Check("physical_coin_pickup",attributes.coin>oldCoins,new{oldCoins,attributes.coin});
   fixtures.Add(await Pickup(D3Item.TypeItem.ItemMagnet));await Harness.Until(()=>player.timeMagnet>0,6);await Harness.Delay(.2f);Check("magnet_HUD",game.effectRoots[0].activeInHierarchy,new{player.timeMagnet});
   if(id=="Infinity"){
    foreach(var entry in new[]{new{type=D3Item.TypeItem.ItemJump,index=1},new{type=D3Item.TypeItem.ItemMultiply,index=2},new{type=D3Item.TypeItem.ItemShield,index=3},new{type=D3Item.TypeItem.ItemSpecial,index=5},new{type=D3Item.TypeItem.ItemSprint,index=4}}){
     fixtures.Add(await Pickup(entry.type));await Harness.Until(()=>game.effectRoots[entry.index].activeInHierarchy,10);Check("physical_effect_"+entry.type,true,new{timer=game.effectTimes[entry.index].text,shot=Harness.Shot("Effect_"+entry.type),fixture="Unmodified native pickup copied onto the live runway; actual trigger/callback"});
     if(entry.index>=4){await Click("pause");UnityEngine.Time.timeScale=4;await Harness.Until(()=>!player.isSprint&&!player.IsSpecial&&player.timeSpecial<=0&&player.timeSprint<=0,30);UnityEngine.Time.timeScale=1;Check("effect_expiry_modal_"+entry.type,game.CurrentPanel=="PausePanel"&&attributes.pause);await Click("retry");await Stable();game=(SantaEndless.UI.SantaGameUI)Screen;attributes=D3GameAttribute.gameAttribute;player=D3Controller.instace;if(!game.gui.AutoRun)await Click("start");await Harness.Delay(.3f);}
    }
   }
   await Click("pause");float distance=attributes.distance;await Click("settings");await Harness.Delay(.5f);Check("pause_settings_gate",attributes.pause&&attributes.distance==distance&&game.CurrentPanel=="SettingsPanel",new{distance,after=attributes.distance});await Click("settingsDone");Check("settings_returns_Pause",attributes.pause&&game.CurrentPanel=="PausePanel");await Click("upgrades");await Click("upgradesDone");Check("upgrades_returns_Pause",attributes.pause&&game.CurrentPanel=="PausePanel");
   // Existing effect clocks continue in the kit's pause state. Observe expiry without moving the runner.
   UnityEngine.Time.timeScale=4;await Harness.Until(()=>!player.isSprint&&!player.IsSpecial&&player._ImmortalityTime<=0,45);UnityEngine.Time.timeScale=1;Check("effect_exit_keeps_modal",game.CurrentPanel=="PausePanel"&&attributes.pause,new{player.isSprint,player.IsSpecial,attributes.distance});await Click("resume");
   for(int hit=0;hit<5 && attributes.life>0;hit++){fixtures.Add(await Pickup(D3Item.TypeItem.Obstacle));await Harness.Delay(1.8f);}
   await Harness.Until(()=>game.CurrentPanel=="FailPanel"||game.CurrentPanel=="ExistingFeedback",15);if(game.CurrentPanel=="ExistingFeedback")await Click("feedbackDone");Check("real_failure_panel",game.CurrentPanel=="FailPanel"&&attributes.life==0,new{snapshot=Harness.Snapshot(),shot=Harness.Shot(id+"_Fail")});
   distance=attributes.distance;float coins=attributes.coin;int life=D3GameData.LoadLife();await Click("revive");await Harness.Until(()=>attributes.life>0&&!attributes.pause,15);Check("revive_cost_and_progress",D3GameData.LoadLife()==life-1&&attributes.distance>=distance&&attributes.coin>=coins,new{beforeLife=life,afterLife=D3GameData.LoadLife(),beforeDistance=distance,afterDistance=attributes.distance,coinsBefore=coins,coinsAfter=attributes.coin});
   for(int n=0;n<2;n++){await Click("pause");var previous=player;await Click("retry");await Stable();game=(SantaEndless.UI.SantaGameUI)Screen;player=D3Controller.instace;attributes=D3GameAttribute.gameAttribute;Check("retry_"+n,previous!=player&&game.Route==id&&attributes.distance<10&&attributes.coin==0,new{snapshot=Harness.Snapshot()});if(!game.gui.AutoRun)await Click("start");await Harness.Delay(.25f);}
   await Click("pause");Check("stable_owners",UnityEngine.SceneManagement.SceneManager.sceneCount==1&&UnityEngine.Object.FindObjectsByType<D3Controller>().Length==1&&UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Count(e=>e.isActiveAndEnabled)==1&&UnityEngine.Object.FindObjectsByType<UnityEngine.AudioListener>().Count(e=>e.isActiveAndEnabled)==1,new{snapshot=Harness.Snapshot(),avatar=UnityEditor.AssetDatabase.GetAssetPath(player.GetComponent<UnityEngine.Animator>().avatar),player.characterController.height,player.characterController.radius});
   return new{route=id,status="PASS",checks=rows.Count};
  }finally{UnityEngine.Time.timeScale=1;foreach(var item in fixtures)if(item)UnityEngine.Object.DestroyImmediate(item);UnityEditor.EditorApplication.isPaused=true;}
 }
}
