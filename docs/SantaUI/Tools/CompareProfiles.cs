public static class CompareProfiles
{
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var root in scene.GetRootGameObjects()){
  foreach(var ads in root.GetComponentsInChildren<D3ADSManager>(true))ads.enabled=false;
  foreach(var shop in root.GetComponentsInChildren<D3ShopCharacter>(true)){shop.enabled=false;shop.EnableInAppPurchasing=false;typeof(D3ShopCharacter).GetMethod("Init",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(shop,null);}
 }}
 static void SaveRender(){float[] C(UnityEngine.Color c)=>new[]{c.r,c.g,c.b,c.a};var probe=UnityEngine.RenderSettings.ambientProbe;var coefficients=System.Linq.Enumerable.Range(0,27).Select(i=>probe[i/9,i%9]).ToArray();System.IO.File.WriteAllText(Harness.Doc+"/Evidence/SOURCE_TITLE_RENDER.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{ambientMode=(int)UnityEngine.RenderSettings.ambientMode,sky=C(UnityEngine.RenderSettings.ambientSkyColor),equator=C(UnityEngine.RenderSettings.ambientEquatorColor),ground=C(UnityEngine.RenderSettings.ambientGroundColor),ambient=C(UnityEngine.RenderSettings.ambientLight),coefficients,UnityEngine.RenderSettings.ambientIntensity,UnityEngine.RenderSettings.fog,skybox=UnityEditor.AssetDatabase.GetAssetPath(UnityEngine.RenderSettings.skybox),skyboxName=UnityEngine.RenderSettings.skybox?UnityEngine.RenderSettings.skybox.name:"none"},Newtonsoft.Json.Formatting.Indented));}
 public static async System.Threading.Tasks.Task<object> Before()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  try{
   await Harness.Resolution(720,1280);
   UnityEngine.PlayerPrefs.SetInt("SelectPlayer",0);UnityEngine.PlayerPrefs.SetInt("Coin",10000);UnityEngine.PlayerPrefs.SetInt("Life",5);UnityEngine.PlayerPrefs.SetInt("HoveBoard",3);
   UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/TitleInfintyRunner.unity",new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
   await Harness.Until(()=>D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,35);await Harness.Delay(1);await UnityEngine.Resources.UnloadUnusedAssets();SaveRender();Harness.Shot("Before_Comparable_TitleHome");await UiMeasure.Record("before_title_home");await UiMeasure.Frame("before_title_home");
   UnityEditor.EditorApplication.isPaused=false;UnityEngine.Random.InitState(12345);
   UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity",new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
   await Harness.Until(()=>D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete&&D3GUIManager.instance&&!D3GUIManager.instance.santaUI,40);await Harness.Delay(1.5f);await UnityEngine.Resources.UnloadUnusedAssets();Harness.Shot("Before_Comparable_Ready");await UiMeasure.Record("before_ready");await UiMeasure.Frame("before_ready");
   return new{scope="Preserved legacy scenes with optional modern bridges null; services disabled before Start; comparable 720 portrait, seed12345 Ready, native settings unchanged"};
  }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;UnityEditor.EditorApplication.isPaused=true;}
 }
 public static async System.Threading.Tasks.Task<object> After()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;
  try{
   await Harness.Resolution(720,1280);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",0);UnityEngine.PlayerPrefs.SetInt("Coin",10000);UnityEngine.PlayerPrefs.SetInt("Life",5);UnityEngine.PlayerPrefs.SetInt("HoveBoard",3);
   if(!(UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>()))UnityEngine.SceneManagement.SceneManager.LoadScene("LoadingScene");
   await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>().Ready,50);
   var menu=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>();menu.Command("home");menu.Refresh();await Harness.Delay(1);await UnityEngine.Resources.UnloadUnusedAssets();Harness.Shot("After_Comparable_Home");await UiMeasure.Record("after_title_home");await UiMeasure.Frame("after_title_home");
   UnityEditor.EditorApplication.isPaused=false;UnityEngine.Random.InitState(12345);SantaEndless.UI.SantaFlow.Select("Infinity");menu.Command("play");
   await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>().Ready,50);await Harness.Delay(1.5f);await UnityEngine.Resources.UnloadUnusedAssets();Harness.Shot("After_Comparable_Ready");await UiMeasure.Record("after_ready");await UiMeasure.Frame("after_ready");
   return new{scope="Actual new Home and Infinity Ready; same counter and Frame Debugger harness, 720 portrait, seed12345; Editor memory includes caches and is not phone memory"};
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
}
