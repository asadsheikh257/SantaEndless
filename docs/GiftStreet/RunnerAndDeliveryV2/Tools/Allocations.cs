using UnityEngine;
using UnityEngine.Profiling;
using UnityEditor;
using UnityEditorInternal;
using UnityEditor.Profiling;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
public static class FUAllocations {
 static object Analyze(){
  var stacks=new Dictionary<string,object>();var direct=new Dictionary<string,long>();var counters=new List<object>();
  for(int f=ProfilerDriver.firstFrameIndex+1;f<=ProfilerDriver.lastFrameIndex;f++)using(var raw=ProfilerDriver.GetRawFrameDataView(f,0)){
   if(!raw.valid)continue;var parents=new List<(string name,int remaining)>();
   for(int s=0;s<raw.sampleCount;s++){
    while(parents.Count>0&&parents[parents.Count-1].remaining<=0)parents.RemoveAt(parents.Count-1);
    string name=raw.GetMarkerName(raw.GetSampleMarkerId(s));string path=string.Join("/",parents.Select(p=>p.name));
    if(name=="GC.Alloc"&&raw.GetSampleMetadataCount(s)>0){long bytes=raw.GetSampleMetadataAsLong(s,0);direct.TryGetValue(path,out long old);direct[path]=old+bytes;
     if(!stacks.ContainsKey(path)){var addresses=new List<ulong>();raw.GetSampleCallstack(s,addresses);var methods=new List<object>();foreach(ulong address in addresses){object method=raw.ResolveMethodInfo(address);var type=method.GetType();methods.Add(type.GetFields().ToDictionary(x=>x.Name,x=>{var value=x.GetValue(method)?.ToString();return x.Name.IndexOf("file",StringComparison.OrdinalIgnoreCase)>=0?Path.GetFileName(value):value;}));}stacks[path]=new{bytes,addresses=addresses.Select(x=>x.ToString("X")),methods};}
    }
    if(parents.Count>0){var p=parents[parents.Count-1];parents[parents.Count-1]=(p.name,p.remaining-1);}parents.Add((name,raw.GetSampleChildrenCount(s)));
   }
   double Counter(string name){int id=raw.GetMarkerId(name);return id<0?double.NaN:raw.GetCounterValueAsDouble(id);}
   counters.Add(new{frame=f,raw.frameTimeMs,main=Counter("CPU Main Thread Active Time"),render=Counter("CPU Render Thread Active Time"),draws=Counter("Draw Calls Count"),batches=Counter("Batches Count"),gc=Counter("GC Allocated In Frame")});
  }
  return new{first=ProfilerDriver.firstFrameIndex,last=ProfilerDriver.lastFrameIndex,direct=direct.OrderByDescending(p=>p.Value).ToDictionary(p=>p.Key,p=>p.Value),stacks,counters};
 }
 public static async Task<string> Run(){
  FU.Safe();if(Time.captureDeltaTime>0)throw new Exception("No capture clock");bool active=ProfilerDriver.enabled,editor=ProfilerDriver.profileEditor,alloc=Profiler.enableAllocationCallstacks,paused=EditorApplication.isPaused;
  try{ProfilerDriver.enabled=false;ProfilerDriver.profileEditor=false;Profiler.enableAllocationCallstacks=true;
   foreach(bool running in new[]{false,true}){
    if(running)await FU.Enter(7);else await FU.Home();await FU.Frames(40);ProfilerDriver.ClearAllFrames();ProfilerDriver.enabled=true;await FU.Frames(120);ProfilerDriver.enabled=false;ProfilerDriver.SaveProfile(Path.GetFullPath("Temp/FullUpdate/"+(running?"Running":"Home")+"CPU.data"));EditorApplication.isPaused=true;
    FU.Save("Performance/"+(running?"Running":"Home")+"-NativeAllocations.json",Analyze());EditorApplication.isPaused=false;
   }return "Native CPU samples, actual allocation call stacks and counters exported; recording overhead excluded from long benchmarks";
  }finally{ProfilerDriver.enabled=false;ProfilerDriver.ClearAllFrames();Profiler.enableAllocationCallstacks=alloc;ProfilerDriver.profileEditor=editor;ProfilerDriver.enabled=active;EditorApplication.isPaused=paused;}
 }
}
