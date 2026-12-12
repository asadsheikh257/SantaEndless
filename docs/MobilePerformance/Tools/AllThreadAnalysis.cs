using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditorInternal;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
public static class AllThreadAnalysis {
 sealed class Node{public int index,childrenRemaining;public long ns,childrenNs;public string name;}
 sealed class Aggregate{public string thread,group,name;public long calls;public double selfMs;}
 public static object Analyze(string label){
  if(!EditorApplication.isPaused)throw new Exception("Pause owned Play before raw-data analysis");
  string path="Temp/MobilePerformance/"+label+".data";if(!ProfilerDriver.LoadProfile(Path.GetFullPath(path),false))throw new Exception("Cannot load native profile");
  int first=ProfilerDriver.firstFrameIndex+1,last=ProfilerDriver.lastFrameIndex,count=last-first+1;
  var threads=new List<object>();var totals=new Dictionary<string,Aggregate>();var timeline=new List<object>();
  var prior=JObject.Parse(File.ReadAllText("docs/MobilePerformance/Evidence/"+label+"_NativeAnalysis.json"));int worst=(int)prior["frames"].OrderByDescending(f=>(double?)f["metrics"]["TotalMs/Main Thread/PlayerLoop"]??0).First()["frame"];
  for(int t=0;;t++){
   using(var catalog=ProfilerDriver.GetRawFrameDataView(first,t)){if(catalog==null||!catalog.valid)break;threads.Add(new{index=t,name=catalog.threadName,group=catalog.threadGroupName});}
   for(int f=first;f<=last;f++)using(var raw=ProfilerDriver.GetRawFrameDataView(f,t)){
    if(raw==null||!raw.valid)continue;var stack=new List<Node>();
    void Pop(){var n=stack[stack.Count-1];stack.RemoveAt(stack.Count-1);if(n.index==0)return;double own=Math.Max(0,n.ns-n.childrenNs)*.000001;string key=t+"/"+n.name;if(!totals.TryGetValue(key,out var a))totals[key]=a=new Aggregate{thread=raw.threadName,group=raw.threadGroupName,name=n.name};a.calls++;a.selfMs+=own;if(f==worst&&own>=.02)timeline.Add(new{threadIndex=t,thread=raw.threadName,group=raw.threadGroupName,index=n.index,n.name,startNs=raw.GetSampleStartTimeNs(n.index),durationNs=n.ns,selfMs=own,depth=stack.Count});}
    for(int s=0;s<raw.sampleCount;s++){while(stack.Count>0&&stack[stack.Count-1].childrenRemaining==0)Pop();long ns=(long)raw.GetSampleTimeNs(s);if(stack.Count>0){stack[stack.Count-1].childrenRemaining--;stack[stack.Count-1].childrenNs+=ns;}stack.Add(new Node{index=s,name=raw.GetMarkerName(raw.GetSampleMarkerId(s)),ns=ns,childrenRemaining=raw.GetSampleChildrenCount(s)});}while(stack.Count>0)Pop();
   }
  }
  var rank=totals.Values.OrderByDescending(a=>a.selfMs).Select(a=>new{a.thread,a.group,a.name,a.calls,totalSelfMs=a.selfMs,meanSelfMsPerAnalyzedFrame=a.selfMs/count}).ToArray();
  var result=new{label,path,first,last,analyzedFrames=count,threads,rankedSelf=rank.Take(80),workerSelf=rank.Where(a=>a.thread!="Main Thread"&&a.thread!="Render Thread").Take(60),worstPlayerLoopFrame=worst,worstTimeline=timeline,method="Actual native raw samples across every available Profiler thread. Supported thread enumeration follows installed Pipeline ProfilerCaptureSession.Threads. Self duration subtracts direct children; root excluded. Per-frame means divide by all analyzed frames including absent-marker zeros. Parallel thread times are not wall time or additive frame duration. Worst native PlayerLoop frame includes actual sample start/duration/depth intervals >=0.02 ms self; complete raw data retained separately."};
  File.WriteAllText("docs/MobilePerformance/Evidence/"+label+"_AllThreads.json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{label,threads=threads.Count,frames=count,worst};
 }
 public static object Run(){return new[]{Analyze("before_Ordinary_720"),Analyze("retained60_Ordinary_720")};}
}
