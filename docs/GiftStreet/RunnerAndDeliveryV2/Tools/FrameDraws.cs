using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using Newtonsoft.Json;
public static class FUFrameDraws {
 public static async Task<string> Capture(){
  FU.Safe();await FU.Enter(18);await FU.Frames(90);
  var renderers=UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Where(r=>r.gameObject.scene.IsValid()).Select(r=>{var mf=r.GetComponent<MeshFilter>();var mesh=r is SkinnedMeshRenderer skin?skin.sharedMesh:mf?mf.sharedMesh:null;return new{path=r.transform.root.name+"/"+r.name,r.enabled,active=r.gameObject.activeInHierarchy,r.isVisible,shadow=r.shadowCastingMode.ToString(),mesh=mesh?mesh.name:null,meshPath=mesh?AssetDatabase.GetAssetPath(mesh):null,submeshes=mesh?Enumerable.Range(0,mesh.subMeshCount).Select(i=>new{slot=i,indices=mesh.GetIndexCount(i),topology=mesh.GetTopology(i).ToString()}).ToArray():null,materials=r.sharedMaterials.Select(m=>new{name=m?m.name:null,path=m?AssetDatabase.GetAssetPath(m):null,shader=m&&m.shader?m.shader.name:null,instancing=m&&m.enableInstancing})};}).ToArray();FU.Save("Performance/FRAME_RENDERER_CATALOG.json",new{frame=Time.frameCount,draws=UnityEditor.UnityStats.drawCalls,triangles=UnityEditor.UnityStats.triangles,renderers});
  var flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
  Type type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerUtility")).First(t=>t!=null);
  var set=type.GetMethod("SetEnabled",flags);object[] args={true,0};
  Type wt=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.FrameDebuggerWindow")).First(t=>t!=null);
  EditorWindow window=null;
  bool paused=EditorApplication.isPaused;
  try{window=(EditorWindow)wt.GetMethod("OpenWindow",flags).Invoke(null,null);window.Show();window.Repaint();
   wt.GetMethod("EnableFrameDebugger",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(window,null);
   await Task.Delay(1500);
   var events=(Array)type.GetMethod("GetFrameEvents",flags).Invoke(null,null);
   Type dt=type.Assembly.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerEventData");
   var get=type.GetMethod("GetFrameEventData",flags);var names=dt.GetFields(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance);
   var rows=new System.Collections.Generic.List<object>();
   for(int i=0;i<events.Length;i++){
    wt.GetMethod("ChangeFrameEventLimit",BindingFlags.Instance|BindingFlags.NonPublic,null,new[]{typeof(int)},null).Invoke(window,new object[]{i+1});
    wt.GetMethod("RepaintOnLimitChange",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(window,null);window.Repaint();await Task.Delay(150);
    var d=Activator.CreateInstance(dt);bool valid=(bool)get.Invoke(null,new[]{(object)i,d});
    rows.Add(new{index=i,name=(string)type.GetMethod("GetFrameEventInfoName",flags).Invoke(null,new object[]{i}),valid,data=valid?names.Where(f=>f.Name.IndexOf("shader",StringComparison.OrdinalIgnoreCase)>=0||f.Name.IndexOf("pass",StringComparison.OrdinalIgnoreCase)>=0||f.Name.IndexOf("count",StringComparison.OrdinalIgnoreCase)>=0||f.Name.IndexOf("batch",StringComparison.OrdinalIgnoreCase)>=0||f.Name.IndexOf("mesh",StringComparison.OrdinalIgnoreCase)>=0||f.Name.IndexOf("material",StringComparison.OrdinalIgnoreCase)>=0||f.Name.IndexOf("gameobject",StringComparison.OrdinalIgnoreCase)>=0).ToDictionary(f=>f.Name,f=>f.GetValue(d)?.ToString()):null});
   }
   string panel=FU.Find<SantaEndless.UI.SantaScreen>()?.CurrentPanel;string route=FU.Find<SantaEndless.UI.SantaGameUI>()?.Route??"Home";
   File.WriteAllText(FU.D+"Performance/FrameDraws-"+route+"-"+panel+".json",JsonConvert.SerializeObject(rows,Formatting.Indented));return rows.Count+" native frame events; locally supported "+type.GetProperty("locallySupported",flags).GetValue(null);
  }finally{if(window){wt.GetMethod("DisableFrameDebugger",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(window,null);window.Close();}EditorApplication.isPaused=paused;}
 }
}
