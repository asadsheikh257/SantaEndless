public static class BeforeUi
{
 static void Guard(UnityEngine.SceneManagement.Scene s,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var r in s.GetRootGameObjects()){
  foreach(var a in r.GetComponentsInChildren<D3ADSManager>(true))a.enabled=false;
  foreach(var shop in r.GetComponentsInChildren<D3ShopCharacter>(true)){shop.enabled=false;shop.EnableInAppPurchasing=false;typeof(D3ShopCharacter).GetMethod("Init",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(shop,null);}
 }}
 public static async System.Threading.Tasks.Task<object> Run(){UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  try{await Harness.Resolution(720,1280);UnityEngine.SceneManagement.SceneManager.LoadScene("TitleInfintyRunner");await Harness.Until(()=>D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,30);await Harness.GameSeconds(1);string menu=Harness.Shot("Before_Home");await UiMeasure.Record("before_home");var frameMenu=await UiMeasure.Frame("before_home");
   UnityEngine.Random.InitState(12345);await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Until(()=>(bool)typeof(D3Controller).GetField("StopPlayer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(D3Controller.instace),15);await Harness.Tap(UnityEngine.InputSystem.Key.Space);await Harness.Until(()=>D3GUIManager.instance.AutoRun&&!D3GameAttribute.gameAttribute.pause,10);await Harness.GameSeconds(.5f);string game=Harness.Shot("Before_HUD");await UiMeasure.Record("before_game");var frameGame=await UiMeasure.Frame("before_game");UnityEditor.EditorApplication.isPaused=true;return new{menu,game,frameMenu,frameGame};
  }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;}
 }
}
