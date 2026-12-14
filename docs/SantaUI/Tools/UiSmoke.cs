public static class UiSmoke
{
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;
  await Harness.Resolution(720,1280);
  await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindFirstObjectByType<SantaEndless.UI.SantaMainUI>()&&UnityEngine.Object.FindFirstObjectByType<SantaEndless.UI.SantaMainUI>().Ready,45);
  await Harness.Delay(1);
  var ui=UnityEngine.Object.FindFirstObjectByType<SantaEndless.UI.SantaMainUI>();
  return new{state=Harness.Snapshot(),shot=Harness.Shot("After_Home_First"),panels=ui.panels.Select(p=>new{p.id,p.gameObject.activeInHierarchy}).ToArray(),actions=ui.GetComponentsInChildren<SantaEndless.UI.SantaAction>(true).Select(a=>new{a.action,a.argument,active=a.gameObject.activeInHierarchy}).ToArray(),preview=ui.shop.PlayerCam?ui.shop.PlayerCam.name:"missing",scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,log=SantaEndless.UI.SantaFlow.TransitionLog.ToArray()};
 }
}
