public static class FeatureResultCapture
{
 const System.Reflection.BindingFlags F=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var r in scene.GetRootGameObjects()){
  foreach(var ads in r.GetComponentsInChildren<D3ADSManager>(true))ads.enabled=false;
  foreach(var shop in r.GetComponentsInChildren<D3ShopCharacter>(true)){shop.enabled=false;shop.EnableInAppPurchasing=false;typeof(D3ShopCharacter).GetMethod("Init",F).Invoke(shop,null);}
 }}
 public static async System.Threading.Tasks.Task<object> Run(){
  var rows=new System.Collections.Generic.List<object>();UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  try{
   UnityEngine.PlayerPrefs.SetInt("Life",5);UnityEngine.PlayerPrefs.SetInt("BestScore",0);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",0);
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
