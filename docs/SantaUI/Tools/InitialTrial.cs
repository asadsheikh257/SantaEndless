public static class InitialTrial
{
 public static async System.Threading.Tasks.Task<object> Run(){
  UnityEditor.EditorApplication.isPaused=false;
  string requested=System.IO.File.ReadAllText("Temp/SantaUI_initial_minimum.txt").Trim();
  if(SantaEndless.UI.SantaFlow.Busy)Harness.Shot("Initial_Loading_Min"+requested);
  await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>().Ready,50);
  await Harness.Delay(5);var ui=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>();
  var result=new{requestedMinimum=requested,log=SantaEndless.UI.SantaFlow.TransitionLog.ToArray(),pass=ui.CurrentPanel=="HomePanel"&&!D3Controller.instace&&UnityEngine.SceneManagement.SceneManager.sceneCount==1,scope="Five actual seconds on Home; no input, player movement or run scoring; native initial loader duration"};
  System.IO.File.WriteAllText(Harness.Doc+"/Evidence/INITIAL_TRIAL_"+requested+".json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));UnityEditor.EditorApplication.isPaused=true;if(!result.pass)throw new System.Exception("Cold Home failed");return result;
 }
}
