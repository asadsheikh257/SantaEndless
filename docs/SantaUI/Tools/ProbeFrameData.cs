using System;using System.IO;using System.Linq;using System.Reflection;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using Newtonsoft.Json;
public static class ProbeFrameData {
 public static async Task<object> Run(){
  const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
  var t=typeof(Editor).Assembly.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerUtility");
  var dType=t.Assembly.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerEventData");
  var enabled=t.GetMethod("SetEnabled",F);var get=t.GetMethod("GetFrameEventData",F);
  bool wasPaused=EditorApplication.isPaused;var report=new System.Collections.Generic.List<object>();
  try{
   EditorApplication.isPaused=true;
   var stepped=new TaskCompletionSource<bool>();
   EditorApplication.delayCall+=()=>{try{enabled.Invoke(null,new object[]{true,UnityEditorInternal.ProfilerDriver.connectedProfiler});EditorApplication.Step();EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();stepped.SetResult(true);}catch(Exception e){stepped.SetException(e);}};
   await stepped.Task;
   double end=EditorApplication.timeSinceStartup+8;
   EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
   await Unity.Pipeline.Scripting.Wait.Until(()=>((int)t.GetProperty("count",F).GetValue(null))>0||EditorApplication.timeSinceStartup>end,timeoutMs:10000,pollMs:0);
   var events=(Array)t.GetMethod("GetFrameEvents",F).Invoke(null,null);
   if(events.Length==0){File.WriteAllText("docs/SantaUI/Evidence/FRAME_DATA_PROBE_NO_EVENTS.json","{\"events\":0,\"scope\":\"No rendered frame was available; not a successful data probe\"}");return new{events=0};}
   foreach(int index in new[]{Math.Max(0,events.Length-1),Math.Max(0,events.Length/2)}){
    t.GetProperty("limit",F).SetValue(null,index+1);
    var data=Activator.CreateInstance(dType,true);bool got=false;int polls=0;
    end=EditorApplication.timeSinceStartup+4;
    await Unity.Pipeline.Scripting.Wait.Until(()=>{polls++;UnityEditorInternal.InternalEditorUtility.RepaintAllViews();return (got=(bool)get.Invoke(null,new object[]{index,data}))||EditorApplication.timeSinceStartup>end;},timeoutMs:6000,pollMs:25);
    report.Add(new{index,polls,got,type=events.GetValue(index).GetType().GetField("m_Type",F).GetValue(events.GetValue(index)).ToString(),fields=got?dType.GetFields(F).Where(f=>f.FieldType.IsPrimitive||f.FieldType==typeof(string)).ToDictionary(f=>f.Name,f=>f.GetValue(data)):null});
   }
   File.WriteAllText("docs/SantaUI/Evidence/FRAME_DATA_PROBE.json",JsonConvert.SerializeObject(report,Formatting.Indented));return report;
  }finally{enabled.Invoke(null,new object[]{false,0});EditorApplication.isPaused=wasPaused;}
 }
}
