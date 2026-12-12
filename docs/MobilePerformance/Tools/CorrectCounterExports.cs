using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditorInternal;using UnityEditor.Profiling;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
public static class CorrectCounterExports {
 public static object Run(string prefix="before_"){
  var results=new List<object>();foreach(string path in Directory.GetFiles("docs/MobilePerformance/Evidence",prefix+"*_NativeAnalysis.json")){
   var d=JObject.Parse(File.ReadAllText(path));string capture=(string)d["path"];if(!ProfilerDriver.LoadProfile(Path.GetFullPath(capture),false))throw new Exception("Cannot reload "+capture);int last=ProfilerDriver.lastFrameIndex;var ids=new Dictionary<string,int>();var categories=new Dictionary<string,string>();
   var metricNames=((JObject)d["metrics"]).Properties().Where(p=>!p.Name.StartsWith("SelfMs/")&&!p.Name.StartsWith("TotalMs/")&&p.Name!="EditorFrameMs"&&p.Name!="GPUAlignedMs").Select(p=>p.Name).ToHashSet();
   using(var raw=ProfilerDriver.GetRawFrameDataView(last,0)){var markers=new List<FrameDataView.MarkerInfo>();raw.GetMarkers(markers);foreach(var m in markers){if((m.flags&Unity.Profiling.LowLevel.MarkerFlags.Counter)==0||!metricNames.Contains(m.name))continue;string cat=raw.GetCategoryInfo(m.category).name;if(!ids.ContainsKey(m.name)||cat=="Render"||cat=="Memory"||cat=="Physics"){ids[m.name]=m.id;categories[m.name]=cat;}}}
   var values=ids.Keys.ToDictionary(k=>k,k=>new List<double>());foreach(var frame in d["frames"]){int f=(int)frame["frame"];using(var raw=ProfilerDriver.GetRawFrameDataView(f,0)){foreach(var kv in ids){double value=raw.GetCounterValueAsDouble(kv.Value)*(kv.Key.EndsWith(" Time")?.000001:1);frame["metrics"][kv.Key]=value;values[kv.Key].Add(value);}}}
   foreach(var kv in values)d["metrics"][kv.Key]=JToken.FromObject(NativeAnalysis.Stats(kv.Value));d["counterCategories"]=JToken.FromObject(categories);d["counterCorrection"]="Re-read actual saved capture using final-frame counter catalog, category-specific ID and GetCounterValueAsDouble. Earlier name-only integer read returned an incorrect zero for Vertices Count. No sampling/timing changes.";File.WriteAllText(path,d.ToString(Formatting.None));results.Add(new{path,frames=d["analyzed"],vertices=d["metrics"]["Vertices Count"]});
  }return new{corrected=results.Count,results};
 }
}
