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
