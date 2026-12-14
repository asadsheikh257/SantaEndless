public static class CaptureRouteLighting
{
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var root in scene.GetRootGameObjects())foreach(var ads in root.GetComponentsInChildren<D3ADSManager>(true))ads.enabled=false;}
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=0;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  var result=new System.Collections.Generic.List<object>();
  try{foreach(var name in new[]{"DemoInfinityRunner/GameSceneinfintyRunner","DemoNoEnemy/GameSceneNoEnemy","DemoRunnerLevelSystem/GamePlayCurvedVariant1","DemoRunnerLevelSystem/GamePlayCurvedVariant2","DemoRunnerLevelSystem/GamePlayCurvedVariant3"}){
   UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/3D Runner Engine/SceneGame/"+name+".unity",new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
   await Harness.Until(()=>D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete&&D3Controller.instace.gameObject.scene==UnityEngine.SceneManagement.SceneManager.GetActiveScene(),40);await Harness.Frames(2);
   var probe=UnityEngine.RenderSettings.ambientProbe;result.Add(new{source=name,coefficients=System.Linq.Enumerable.Range(0,27).Select(i=>probe[i/9,i%9]).ToArray(),ambient=new[]{UnityEngine.RenderSettings.ambientLight.r,UnityEngine.RenderSettings.ambientLight.g,UnityEngine.RenderSettings.ambientLight.b,UnityEngine.RenderSettings.ambientLight.a},reflectionMode=(int)UnityEngine.RenderSettings.defaultReflectionMode,lightmaps=UnityEngine.LightmapSettings.lightmaps.Length});
  }System.IO.File.WriteAllText(Harness.Doc+"/Evidence/SOURCE_ROUTE_LIGHTING_EXTRA.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return new{routes=result.Count};}
  finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;UnityEngine.Time.timeScale=1;UnityEditor.EditorApplication.isPaused=true;}
 }
}
