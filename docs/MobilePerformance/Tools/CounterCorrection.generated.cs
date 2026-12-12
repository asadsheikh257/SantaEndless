using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditorInternal;using UnityEditor.Profiling;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
public static class NativeAnalysis {
 public static object Stats(IEnumerable<double> values){var a=values.OrderBy(x=>x).ToArray();if(a.Length==0)return null;return new{n=a.Length,min=a[0],median=a[(a.Length-1)/2],p95=a[(int)((a.Length-1)*.95)],max=a[a.Length-1],mean=a.Average()};}
 static readonly string[] CounterNames={"CPU Main Thread Active Time","CPU Render Thread Active Time","GPU Frame Time","Draw Calls Count","SetPass Calls Count","Triangles Count","Vertices Count","Shadow Casters Count","Visible Skinned Meshes Count","GC Allocated In Frame","GC Used Memory","GC Reserved Memory","Total Used Memory","Total Reserved Memory","Texture Memory","Mesh Memory","Material Count","Material Memory","Object Count","Profiler Used Memory","Audio Used Memory","AudioClip Memory","AnimationClip Memory","Physics Used Memory","Static Colliders","Active Dynamic Bodies","Active Kinematic Bodies","Physics Queries","Trigger Overlaps"};
 sealed class Sample{public int remaining,index;public double ns,children,gc;public string name;}
 public static object Analyze(string path,string label){
  if(!ProfilerDriver.LoadProfile(Path.GetFullPath(path),false))throw new Exception("Cannot load "+path);
  int first=ProfilerDriver.firstFrameIndex+(label.Contains("Startup")?0:1),last=ProfilerDriver.lastFrameIndex;
  var resolvedCounters=new Dictionary<string,int>();var counterCategories=new Dictionary<string,string>();
  using(var catalog=ProfilerDriver.GetRawFrameDataView(last,0)){var markers=new List<FrameDataView.MarkerInfo>();catalog.GetMarkers(markers);foreach(var marker in markers){if((marker.flags&Unity.Profiling.LowLevel.MarkerFlags.Counter)==0||!CounterNames.Contains(marker.name))continue;string category=catalog.GetCategoryInfo(marker.category).name;if(!resolvedCounters.ContainsKey(marker.name)||category=="Render"||category=="Memory"||category=="Physics"){resolvedCounters[marker.name]=marker.id;counterCategories[marker.name]=category;}}}
  var frames=new List<object>();var metrics=new Dictionary<string,List<double>>();var calls=new Dictionary<string,long>();var gc=new Dictionary<string,long>();
  void Add(string key,double value){if(!metrics.TryGetValue(key,out var list))metrics[key]=list=new List<double>();list.Add(value);}
  for(int f=first;f<=last;f++){
   var thisFrame=new Dictionary<string,double>();
   using(var raw=ProfilerDriver.GetRawFrameDataView(f,0)){if(!raw.valid)continue;thisFrame["EditorFrameMs"]=raw.frameTimeMs;foreach(var counter in resolvedCounters){double value=raw.GetCounterValueAsDouble(counter.Value);thisFrame[counter.Key]=(counter.Key.EndsWith(" Time")?value*.000001:value);}}
   // The GPU counter is delayed by four native frames. Keep its series separate.
   if(f+4<=last){using(var gpu=ProfilerDriver.GetRawFrameDataView(f+4,0)){int id=gpu.GetMarkerId("GPU Frame Time");if(id>=0)thisFrame["GPUAlignedMs"]=gpu.GetCounterValueAsLong(id)*.000001;}}
   for(int t=0;t<3;t++)using(var raw=ProfilerDriver.GetRawFrameDataView(f,t)){
    if(!raw.valid)continue;string thread=raw.threadName;if(thread!="Main Thread"&&thread!="Render Thread")continue;
    var stack=new List<Sample>();var totals=new Dictionary<string,double>();var self=new Dictionary<string,double>();
    Action pop=()=>{var e=stack[stack.Count-1];stack.RemoveAt(stack.Count-1);if(e.index==0)return;string key=thread+"/"+e.name;bool recursive=stack.Any(s=>s.name==e.name);if(!recursive){totals.TryGetValue(key,out double total);totals[key]=total+e.ns*.000001;}self.TryGetValue(key,out double own);self[key]=own+Math.Max(0,e.ns-e.children)*.000001;calls.TryGetValue(key,out long n);calls[key]=n+1;gc.TryGetValue(key,out long bytes);gc[key]=bytes+(long)e.gc;};
    for(int s=0;s<raw.sampleCount;s++){
     while(stack.Count>0&&stack[stack.Count-1].remaining==0)pop();
     string name=raw.GetMarkerName(raw.GetSampleMarkerId(s));double ns=raw.GetSampleTimeNs(s);
     if(stack.Count>0){var p=stack[stack.Count-1];p.remaining--;p.children+=ns;if(name=="GC.Alloc"&&raw.GetSampleMetadataCount(s)>0)p.gc+=raw.GetSampleMetadataAsLong(s,0);}
     stack.Add(new Sample{index=s,name=name,ns=ns,remaining=raw.GetSampleChildrenCount(s)});
    }while(stack.Count>0)pop();
    foreach(var x in totals)thisFrame["TotalMs/"+x.Key]=x.Value;foreach(var x in self)thisFrame["SelfMs/"+x.Key]=x.Value;
   }
   foreach(var x in thisFrame)Add(x.Key,x.Value);
   frames.Add(new{frame=f,metrics=thisFrame.Where(x=>!x.Key.StartsWith("SelfMs/")&&(!x.Key.StartsWith("TotalMs/")||new[]{"PlayerLoop","EditorLoop","Camera.Render","WaitForTargetFPS","Gfx.WaitForPresentOnGfxThread","Gfx.WaitForGfxCommandsFromMainThread","Profiler.ParseThreadData","MobilePerformance.InputDriver","UpdateScene","Physics.Simulate","Animator.Update","AudioManager.Update"}.Any(n=>x.Key.EndsWith("/"+n)))).ToDictionary(x=>x.Key,x=>x.Value)});
  }
  var result=new{label,path,first,last,analyzed=frames.Count,method="Native ProfilerDriver.LoadProfile / RawFrameDataView. First partial frame excluded. Counter IDs resolved from the final frame with Render/Memory/Physics category preference, numeric values read through GetCounterValueAsDouble. Main and render thread self times subtract direct children; inclusive totals are separate, not added together. GPU aligned +4 frames. Analysis runs after recording with Play paused.",counterCategories,metrics=metrics.ToDictionary(x=>x.Key,x=>Stats(x.Value)),calls,directGcBytes=gc.Where(x=>x.Value>0).ToDictionary(x=>x.Key,x=>x.Value),frames};
  File.WriteAllText("docs/MobilePerformance/Evidence/"+label+"_NativeAnalysis.json",JsonConvert.SerializeObject(result));return new{label,analyzed=frames.Count,summary=result.metrics.Where(x=>!x.Key.StartsWith("SelfMs/")&&!x.Key.StartsWith("TotalMs/")).ToDictionary(x=>x.Key,x=>x.Value)};
 }
 public static object AnalyzeAll(string prefix){var files=Directory.GetFiles("Temp/MobilePerformance",prefix+"*.data").OrderBy(p=>p).ToArray();foreach(var file in files)Analyze(file,Path.GetFileNameWithoutExtension(file));return new{prefix,files=files.Length};}
}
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
