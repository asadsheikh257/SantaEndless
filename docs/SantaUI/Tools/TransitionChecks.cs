public static class TransitionChecks
{
 static SantaEndless.UI.SantaScreen Screen=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>();
 static readonly System.Collections.Generic.List<object> rows=new System.Collections.Generic.List<object>();
 static void Check(string name,bool passed,object detail){rows.Add(new{name,passed,detail});System.IO.File.WriteAllText(Harness.Doc+"/Evidence/TRANSITION_TRIALS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));if(!passed)throw new System.Exception(name);}
 static async System.Threading.Tasks.Task Stable(){await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Screen&&Screen.Ready,100);await Harness.Frames(3);}
 static void FailResource(UnityEngine.SceneManagement.Scene s,UnityEngine.SceneManagement.LoadSceneMode mode)
 {foreach(var r in s.GetRootGameObjects()){var g=r.GetComponentInChildren<SantaEndless.UI.SantaGameUI>(true);if(g)foreach(var c in g.routes)c.resource="UIValidation_Missing_Resource";}}
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;await Stable();
  var prefab=UnityEngine.Resources.Load<UnityEngine.GameObject>("SantaUI/TransitionLoadingPanel");var loader=prefab.GetComponent<SantaEndless.UI.SantaLoader>();float original=loader.minimumDuration;
  try{
   foreach(float minimum in new[]{0f,6f}){
    loader.minimumDuration=minimum;
    if(Screen is SantaEndless.UI.SantaGameUI) Screen.Command("pause");
    UnityEngine.Time.timeScale=0;int logs=SantaEndless.UI.SantaFlow.TransitionLog.Count;float start=UnityEngine.Time.realtimeSinceStartup;
    for(int i=0;i<8;i++)SantaEndless.UI.SantaFlow.Home();await Stable();
    float elapsed=UnityEngine.Time.realtimeSinceStartup-start;
    Check("Home_min_"+minimum,elapsed>=minimum&&UnityEngine.Time.timeScale==1&&Screen is SantaEndless.UI.SantaMainUI&&SantaEndless.UI.SantaFlow.TransitionLog.Count==logs+1,new{minimum,elapsed,repeatedRequests=8,log=SantaEndless.UI.SantaFlow.TransitionLog.Last(),snapshot=Harness.Snapshot()});
    var m=(SantaEndless.UI.SantaMainUI)Screen;m.Command("home");UnityEngine.PlayerPrefs.SetInt("Life",30);SantaEndless.UI.SantaFlow.Select("Infinity");start=UnityEngine.Time.realtimeSinceStartup;logs=SantaEndless.UI.SantaFlow.TransitionLog.Count;
    for(int i=0;i<8;i++)m.Command("play");await Stable();
    elapsed=UnityEngine.Time.realtimeSinceStartup-start;
    Check("Game_min_"+minimum,elapsed>=minimum&&D3GameAttribute.gameAttribute.distance==0&&SantaEndless.UI.SantaFlow.TransitionLog.Count==logs+1,new{minimum,elapsed,log=SantaEndless.UI.SantaFlow.TransitionLog.Last(),snapshot=Harness.Snapshot()});
   }
   loader.minimumDuration=original;
   var game=(SantaEndless.UI.SantaGameUI)Screen;game.Command("start");await Harness.Delay(.4f);game.Command("pause");float distance=D3GameAttribute.gameAttribute.distance;var actor=D3Controller.instace;
   UnityEngine.SceneManagement.SceneManager.sceneLoaded+=FailResource;
   try{SantaEndless.UI.SantaFlow.RequestGame("Infinity");await Stable();}
   finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=FailResource;}
   Check("missing_resource_fallback",Screen==game&&game.CurrentPanel=="ExistingFeedback"&&D3Controller.instace==actor&&D3GameAttribute.gameAttribute.distance==distance,new{snapshot=Harness.Snapshot(),log=SantaEndless.UI.SantaFlow.TransitionLog.Last()});
   game.Command("feedbackDone");Check("fallback_returns_caller",game.CurrentPanel=="PausePanel"&&D3GameAttribute.gameAttribute.pause,new{snapshot=Harness.Snapshot()});game.Command("resume");await Harness.Delay(.5f);Check("fallback_runner_still_moves",D3GameAttribute.gameAttribute.distance>distance,new{distanceBefore=distance,after=D3GameAttribute.gameAttribute.distance});game.Command("pause");
   var memory=UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.Texture2D>().Select(t=>new{path=UnityEditor.AssetDatabase.GetAssetPath(t),t.name,bytes=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t)}).Where(t=>t.path.StartsWith("Assets/SantaUI")||t.path.Contains("New Gui/Player")||t.path.Contains("New Gui/HoverBoard")||t.path.Contains("SantaPortrait")).ToArray();
   System.IO.File.WriteAllText(Harness.Doc+"/Evidence/GAME_LOADED_UI_RESOURCES.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{textures=memory,animators=UnityEngine.Object.FindObjectsByType<UnityEngine.Animator>(UnityEngine.FindObjectsInactive.Include).Select(a=>new{path=UnityEditor.AnimationUtility.CalculateTransformPath(a.transform,null),a.gameObject.activeInHierarchy}).ToArray()},Newtonsoft.Json.Formatting.Indented));
   return new{checks=rows.Count};
  }finally{loader.minimumDuration=original;UnityEngine.Time.timeScale=1;UnityEditor.EditorApplication.isPaused=true;}
 }
}
