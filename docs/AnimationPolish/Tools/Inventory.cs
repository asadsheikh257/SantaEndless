public static class Inventory {
 public static async Task<object> Run(){
   EditorApplication.isPaused=false;
   await CaptureSupport.Stable();
   if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
   await Harness.Resolution(720,1280);
   var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
   ui.shop.selectPlayer=0;PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetInt("Life",20);ui.Show("HomePanel");
   var menu=Snapshot();SantaEndless.UI.SantaFlow.Select("Infinity");UnityEngine.Random.InitState(12345);
   ui.Command("play");await CaptureSupport.Stable("GameplayHUD");await Harness.Frames(8);
   var g=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
   g.Command("start");await Harness.Until(()=>D3GameAttribute.gameAttribute.distance>=8,10);
   EditorApplication.isPaused=true;var game=Snapshot();
   var controller=D3Controller.instace.GetComponent<Animator>().runtimeAnimatorController;
   var links=controller.animationClips.GroupBy(c=>c).Select(grp=>new{grp.Key.name,asset=AssetDatabase.GetAssetPath(grp.Key),references=grp.Count(),bytes=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(grp.Key)}).ToArray();
   var clips=Resources.FindObjectsOfTypeAll<AnimationClip>().Select(c=>new{c.name,c.length,asset=AssetDatabase.GetAssetPath(c),bytes=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c)}).ToArray();
   var paths=AssetDatabase.FindAssets("t:AnimatorController",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).ToArray();
   var deps=paths.Select(path=>new{path,refs=AssetDatabase.GetDependencies(path).Where(x=>x.EndsWith(".anim")||x.ToLower().EndsWith(".fbx")).ToArray()});
   var report=new{menu,game,links,clips,deps};
   File.WriteAllText(Harness.Doc+"/Evidence/RuntimeTests/Ownership.json",JsonConvert.SerializeObject(report,Formatting.Indented));return links.Length;
 }
 static object Snapshot(){
    var c=D3CameraFollow.Instance;var cam=c?c.GetComponent<Camera>():null;
    var planes=cam?GeometryUtility.CalculateFrustumPlanes(cam):null;
    var list=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
    var active=list.Where(r=>r.enabled&&r.gameObject.activeInHierarchy&&(!cam||GeometryUtility.TestPlanesAABB(planes,r.bounds))).ToArray();
    var rows=active.Select(r=>{
       var filter=r.GetComponent<MeshFilter>();
       var mesh=r is SkinnedMeshRenderer skin?skin.sharedMesh:filter?filter.sharedMesh:null;
       var path=AnimationUtility.CalculateTransformPath(r.transform,null);
       long triangles=mesh?Enumerable.Range(0,mesh.subMeshCount).Sum(i=>(long)mesh.GetIndexCount(i)/3):0;
       string category=r.GetComponentInParent<D3Controller>()?"player":r.GetComponentInParent<D3EnemyController>()?"enemy":r.GetComponentInParent<D3Item>()?"items":r is ParticleSystemRenderer?"particles":path.ToLower().Contains("road")?"road":path.ToLower().Contains("build")?"buildings":"other";
       return new{path,category,mesh=mesh?mesh.name:"",triangles,shadow=r.shadowCastingMode.ToString(),materials=r.sharedMaterials.Where(m=>m).Select(m=>new{m.name,m.enableInstancing,m.renderQueue,shader=m.shader.name})};
    }).ToArray();
    return new{frame=Time.frameCount,game=Harness.Snapshot(),active=active.Length,total=list.Length,stats=new{UnityStats.drawCalls,UnityStats.setPassCalls,UnityStats.triangles,UnityStats.vertices},
     logEntries=SantaEndless.UI.SantaFlow.TransitionLog.Count,
     animators=Object.FindObjectsByType<Animator>(FindObjectsInactive.Include).GroupBy(a=>new{a.name,a.isActiveAndEnabled,ctrl=a.runtimeAnimatorController?a.runtimeAnimatorController.name:""}).Select(g=>new{g.Key,count=g.Count()}).ToArray(),
     lights=Object.FindObjectsByType<Light>().Select(l=>new{l.name,l.intensity,l.shadows,l.enabled}).ToArray(),
     canvas=Object.FindObjectsByType<CanvasRenderer>().Length,groups=rows.GroupBy(r=>r.category).Select(g=>new{g.Key,objects=g.Count(),triangles=g.Sum(x=>x.triangles),cast=g.Count(x=>x.shadow!="Off")}),rows};
 }
}
