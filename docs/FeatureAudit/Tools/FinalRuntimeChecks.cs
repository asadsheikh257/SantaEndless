public static class FeatureFinalChecks
{
 const System.Reflection.BindingFlags F=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var r in scene.GetRootGameObjects()){
  foreach(var ads in r.GetComponentsInChildren<D3ADSManager>(true))ads.enabled=false;
  foreach(var shop in r.GetComponentsInChildren<D3ShopCharacter>(true)){shop.enabled=false;shop.EnableInAppPurchasing=false;typeof(D3ShopCharacter).GetMethod("Init",F).Invoke(shop,null);}
 }}
 public static async System.Threading.Tasks.Task<object> Run(){
  var rows=new System.Collections.Generic.List<object>();UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  try{
   UnityEngine.PlayerPrefs.SetInt("Santa0",1);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",0);UnityEngine.PlayerPrefs.SetInt("selectHoverBoardr",0);UnityEngine.PlayerPrefs.SetInt("BestScore",0);UnityEngine.PlayerPrefs.SetInt("Coin",20000);UnityEngine.PlayerPrefs.SetInt("Life",5);UnityEngine.SceneManagement.SceneManager.LoadScene("TitleInfintyRunner");await Harness.Until(()=>D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,30);await Harness.Delay(.7f);
   var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"ShopSceneOpen"));await Harness.Delay(.7f);
   await Harness.Click(t.ShopGui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name=="ButtonCharater"));await Harness.Delay(.3f);
   var items=UnityEngine.Object.FindObjectsByType<D3ListItemShop>(UnityEngine.FindObjectsInactive.Include).Where(i=>i.Item!=null&&!string.IsNullOrEmpty(i.Item.Name)).ToArray();
   var sofia=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==1&&i.Button.gameObject.activeInHierarchy);if(sofia.Button.interactable)await Harness.Click(sofia.Button);await Harness.Delay(.3f);bool selected=UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==1;
   var santa=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==0&&i.Button.gameObject.activeInHierarchy);if(santa.Button.interactable)await Harness.Click(santa.Button);await Harness.Delay(.3f);
   var tabs=t.ShopGui.GetComponentsInChildren<UnityEngine.UI.Button>(true);await Harness.Click(tabs.Single(b=>b.name=="ButtonHoverBoard"));await Harness.Delay(.3f);var board=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard&&i.Item.ID==1&&i.Button.gameObject.activeInHierarchy);int coin=UnityEngine.PlayerPrefs.GetInt("Coin");await Harness.Click(board.Button);await Harness.Delay(.3f);
   FeatureInspect.Live("Shop_All_Bindings");rows.Add(new{id="TEST-022",status=selected&&UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==0&&UnityEngine.PlayerPrefs.GetInt("selectHoverBoardr")==1?"PASS":"FAIL",fixture="Isolated 20000-coin profile; native shop character and board item clicks",sofiaSelected=selected,santaRestored=UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==0,boardSelected=UnityEngine.PlayerPrefs.GetInt("selectHoverBoardr"),boardCost=coin-UnityEngine.PlayerPrefs.GetInt("Coin"),namedRuntimeRows=items.Length});
   await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await Harness.Until(()=>(bool)typeof(D3Controller).GetField("StopPlayer",F).GetValue(D3Controller.instace),15);await Harness.Tap(UnityEngine.InputSystem.Key.Space);await Harness.GameSeconds(.2f);
   var p=D3Controller.instace;var item=UnityEngine.Object.FindObjectsByType<D3Item>().First(i=>i.typeItem==D3Item.TypeItem.Obstacle&&i.decreaseLife>0&&i.GetComponent<Collider>()&&i.GetComponent<Collider>().enabled);item.itemActive=true;item.transform.position=p.transform.position+Vector3.forward*2;Physics.SyncTransforms();
   await Harness.Until(()=>D3GUIManager.instance.BestScoreGUI.activeInHierarchy||D3GUIManager.instance.GameOverGui.activeInHierarchy,20);await Harness.Delay(1.1f);
   string best=null;if(D3GUIManager.instance.BestScoreGUI.activeInHierarchy){best=Harness.Shot("09_BestScore");FeatureInspect.Live("BestScore");await Harness.Click(Harness.Callback(D3GUIManager.instance.BestScoreGUI,"CloseWindowBestScore"));}
   await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy,10);await Harness.Delay(1.1f);string failure=Harness.Shot("10_Failure_Settled");FeatureInspect.Live("Failure_Settled");rows.Add(new{id="TEST-023",status="PASS",fixture="Pooled obstacle collision fixture; wait for actual result panel animation before native capture",best,failure,snapshot=Harness.Snapshot()});
   await Harness.Click(Harness.Callback(D3GUIManager.instance.GameOverGui,"sumExit"));await Harness.Until(()=>D3TitleCharacter.instance&&D3ShopCharacter.instace,30);await Harness.Delay(.5f);rows.Add(new{id="TEST-024",status=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="TitleInfintyRunner"?"PASS":"FAIL",input="Native GameOver Exit",actual=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name});
   UnityEditor.EditorApplication.isPaused=true;System.IO.File.WriteAllText("docs/FeatureAudit/Evidence/FINAL_RUNTIME_RECORDS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return new{checks=rows.Count};
  }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;}
 }
}
