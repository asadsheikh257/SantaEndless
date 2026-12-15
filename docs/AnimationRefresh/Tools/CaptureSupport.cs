public static class CaptureSupport
{
 public static SantaEndless.UI.SantaScreen Screen=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>();
 public static async System.Threading.Tasks.Task Stable(string panel=null){await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Screen&&Screen.Ready&&(panel==null||Screen.CurrentPanel==panel),100);}
 public static async System.Threading.Tasks.Task<object> Shot(string label,string expected,bool assertLayout=false)
 {
  bool priorPause=UnityEditor.EditorApplication.isPaused;UnityEditor.EditorApplication.isPaused=false;
  try{
   await Stable(expected);
   foreach(var text in Screen.GetComponentsInChildren<TMPro.TMP_Text>(false))text.ForceMeshUpdate();UnityEngine.Canvas.ForceUpdateCanvases();
   int requestedFrame=UnityEngine.Time.frameCount,requestedRender=UnityEngine.Time.renderedFrameCount;
   await Harness.Until(()=>Screen&&Screen.CurrentPanel==expected&&UnityEngine.Time.frameCount>=requestedFrame+3&&UnityEngine.Time.renderedFrameCount>=requestedRender+2,20);
   // Pause only AFTER actual completed renders. The native Game-view read then has
   // stable pixels; no end-of-frame await is attempted while the Editor is paused.
   UnityEditor.EditorApplication.isPaused=true;
   var settled=new System.Threading.Tasks.TaskCompletionSource<bool>();UnityEditor.EditorApplication.delayCall+=()=>settled.SetResult(true);await settled.Task;
   if(!Screen||Screen.CurrentPanel!=expected)throw new System.Exception("Capture state changed");
   var screen=Screen;int frame=UnityEngine.Time.frameCount,render=UnityEngine.Time.renderedFrameCount;
   var safe=screen.GetComponent<SantaEndless.UI.SantaSafeArea>();var corners=new UnityEngine.Vector3[4];safe.contentRoot.GetWorldCorners(corners);
   string image=Harness.RawNativeShot(label);string full=Harness.Doc+"/"+image;byte[] bytes=System.IO.File.ReadAllBytes(full);string sha=System.BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
   var report=new{label,expectedPanel=expected,actualPanel=screen.CurrentPanel,scene=screen.gameObject.scene.path,route=screen is SantaEndless.UI.SantaGameUI game?game.Route:"Home",requestedFrame,requestedRender,frame,renderedFrame=render,time=UnityEngine.Time.time,frameAfter=UnityEngine.Time.frameCount,renderAfter=UnityEngine.Time.renderedFrameCount,width=UnityEngine.Screen.width,height=UnityEngine.Screen.height,safeArea=new{x=UnityEngine.Screen.safeArea.x,y=UnityEngine.Screen.safeArea.y,width=UnityEngine.Screen.safeArea.width,height=UnityEngine.Screen.safeArea.height},safeAreaFixture=!safe.enabled?"Explicit runtime RectTransform fixture; native Screen.safeArea unchanged":"Native Screen.safeArea",reservedReferenceUnits=safe.reservedTop,contentTop=corners.Max(p=>p.y),safeAnchorMin=safe.safeAreaRoot.anchorMin.ToString(),safeAnchorMax=safe.safeAreaRoot.anchorMax.ToString(),clock=new{timeScale=UnityEngine.Time.timeScale,editorPaused=UnityEditor.EditorApplication.isPaused,gamePaused=D3GameAttribute.gameAttribute?D3GameAttribute.gameAttribute.pause:(bool?)null},foregroundPanels=screen.panels.Count(p=>p.gameObject.activeInHierarchy),image,sha256=sha,bytes=bytes.Length,method="Wait expected panel + TMP/layout + >=3 PlayerLoop and >=2 rendered frames, then freeze and read the native Game-view render target. No generated/cropped/recolored pixels."};
   System.IO.File.WriteAllText(Harness.Doc+"/Evidence/"+label+".capture.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
   if(report.actualPanel!=expected||report.foregroundPanels!=1||report.frameAfter!=frame||report.renderAfter!=render||bytes.Length<1000)throw new System.Exception("Capture output/frame/state invalid: "+label);
   return report;
  }finally{UnityEditor.EditorApplication.isPaused=priorPause;}
 }
 public static async System.Threading.Tasks.Task Click(string action,int arg=0){var a=Screen.GetComponentsInChildren<SantaEndless.UI.SantaAction>(true).First(x=>x.action==action&&x.argument==arg&&x.gameObject.activeInHierarchy);await Harness.Click(a.GetComponent<UnityEngine.UI.Button>());}
}
