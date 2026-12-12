public static class RenderExperiments {
 public static async Task<object> Run(string label,string experiment){
  ProfileScenarios.StopAllPilots();EditorApplication.isPaused=true;
  var camera=Object.FindObjectsByType<Camera>().Single(c=>c.targetTexture&&c.targetTexture.name=="PlayerView");
  bool cameraEnabled=camera.enabled;int cascades=QualitySettings.shadowCascades;float distance=QualitySettings.shadowDistance;var shadows=QualitySettings.shadows;
  var materials=Object.FindObjectsByType<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m&&m.shader.name=="DenvzlaEstudio/Curved/CurvedSurface").Distinct().ToArray();
  var flags=materials.Select(m=>new{material=m,enabled=m.enableInstancing,dirty=EditorUtility.IsDirty(m)}).ToArray();
  var consumers=Object.FindObjectsByType<UnityEngine.UI.RawImage>(FindObjectsInactive.Include).Where(i=>i.texture==camera.targetTexture).Select(i=>new{path=AnimationUtility.CalculateTransformPath(i.transform,null),i.isActiveAndEnabled,active=i.gameObject.activeInHierarchy,alpha=i.canvasRenderer.GetAlpha(),canvas=i.canvas?i.canvas.enabled:false}).ToArray();
  var initial=Harness.Snapshot();string before=Harness.Shot(label+"_before");object beforeStats=new{UnityStats.drawCalls,UnityStats.setPassCalls,UnityStats.triangles,UnityStats.vertices};
  try{
   if(experiment=="preview")camera.enabled=false;
   else if(experiment=="instancing")foreach(var f in flags)f.material.enableInstancing=true;
   else if(experiment=="oneCascade")QualitySettings.shadowCascades=0;
   else if(experiment=="shadow60")QualitySettings.shadowDistance=60;
   else if(experiment=="noShadows")QualitySettings.shadows=ShadowQuality.Disable;
   else throw new Exception("Unknown bounded experiment "+experiment);
   // Warm native rendering/shader variants with the simulation paused. These frames are not timings.
   for(int i=0;i<6;i++){EditorApplication.QueuePlayerLoopUpdate();foreach(var v in Resources.FindObjectsOfTypeAll(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Cast<EditorWindow>())v.Repaint();await Task.Delay(40);}
   string after=Harness.Shot(label+"_after");object afterStats=new{UnityStats.drawCalls,UnityStats.setPassCalls,UnityStats.triangles,UnityStats.vertices};
   var fd=await MobileFrameDebug.Capture(label,32);
   var result=new{label,experiment,initial,final=Harness.Snapshot(),before,after,beforeStats,afterStats,consumers,materials=flags.Select(f=>new{path=AssetDatabase.GetAssetPath(f.material),f.enabled}),fd,method="Bounded live-only native rendering A/B in a frozen simulation. No steady timing inferred. All camera/quality/material flags restored in finally; no asset saved."};
   File.WriteAllText(Harness.Doc+"/Evidence/AB_"+label+".json",JsonConvert.SerializeObject(result,Formatting.Indented));return result;
  }finally{camera.enabled=cameraEnabled;QualitySettings.shadowCascades=cascades;QualitySettings.shadowDistance=distance;QualitySettings.shadows=shadows;foreach(var f in flags){f.material.enableInstancing=f.enabled;if(!f.dirty)EditorUtility.ClearDirty(f.material);}EditorApplication.isPaused=true;}
 }
}
