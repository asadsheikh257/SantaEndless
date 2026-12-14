public static class DiagnoseTransition
{
 public static async System.Threading.Tasks.Task<object> Run(){
  UnityEditor.EditorApplication.isPaused=false;
  var main=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>();main.Command("feedbackDone");main.Command("home");
  main.Command("play");
  await Harness.Until(()=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>().World,15);
  await Harness.Frames(5);UnityEditor.EditorApplication.isPaused=true;
  var game=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>();var pref=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/SantaUI/Resources/Routes/Infinity.prefab");
  return new{prefabActive=pref.activeSelf,game.Ready,world=game.World.name,game.World.activeSelf,game.World.activeInHierarchy,gui=UnityEngine.Resources.FindObjectsOfTypeAll<D3GUIManager>().Where(g=>g.gameObject.scene.IsValid()).Select(g=>new{scene=g.gameObject.scene.name,g.name,modern=g.santaUI?g.santaUI.name:"none",same=g==game.gui,g.enabled,g.gameObject.activeInHierarchy}).ToArray(),controllers=UnityEngine.Object.FindObjectsByType<D3GameController>(UnityEngine.FindObjectsInactive.Include).Select(c=>new{c.enabled,c.gameObject.activeInHierarchy,player=c.Player?c.Player.name:"none",pattern=c.patSysm?c.patSysm.loadingComplete:false,c.selectPlayer}).ToArray(),patterns=UnityEngine.Object.FindObjectsByType<D3PatternSystem>(UnityEngine.FindObjectsInactive.Include).Select(p=>new{p.enabled,p.gameObject.activeInHierarchy,p.loadingComplete,p.loadingPercent,floors=p.queneFloor.Count}).ToArray(),screens=UnityEngine.Resources.FindObjectsOfTypeAll<SantaEndless.UI.SantaScreen>().Where(g=>g.gameObject.scene.IsValid()).Select(g=>new{scene=g.gameObject.scene.name,g.name,g.Ready,g.CurrentPanel}).ToArray()};
 }
}
