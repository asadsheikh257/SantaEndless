using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Reflection;using UnityEditor;using UnityEditorInternal;using UnityEditor.Profiling;using Newtonsoft.Json;
string label=File.ReadAllText("Temp/SantaCorrection_RawStackLabel.txt").Trim();
ProfilerDriver.LoadProfile("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler/"+label+".data",false);
var parents=new List<object>();var allocations=new List<object>();const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
for(int frame=ProfilerDriver.firstFrameIndex;frame<=ProfilerDriver.lastFrameIndex;frame++)using(var view=ProfilerDriver.GetRawFrameDataView(frame,0)){
 if(!view.valid)continue;for(int i=0;i<view.sampleCount;i++)if(view.GetSampleName(i).Contains("D3GUIManager.Update")||view.GetSampleName(i).Contains("D3Controller.UpdateAction")){
  string parent=view.GetSampleName(i);int end=i+view.GetSampleChildrenCountRecursive(i),count=0;long bytes=0;
  for(int n=i+1;n<=end;n++)if(view.GetSampleName(n)=="GC.Alloc"){
   count++;long size=view.GetSampleMetadataCount(n)>0?view.GetSampleMetadataAsLong(n,0):0;bytes+=size;var addresses=new List<ulong>();view.GetSampleCallstack(n,addresses);var methods=new List<object>();foreach(ulong address in addresses){object info=view.ResolveMethodInfo(address);methods.Add(info.GetType().GetFields(F).ToDictionary(f=>f.Name,f=>f.GetValue(info)));}allocations.Add(new{frame,parent,sample=n,bytes=size,methods});
  }parents.Add(new{frame,parent,allocations=count,bytes});
 }
}
var result=new{label,parentSamples=parents.Count,allocations=allocations.Count,parents,stacks=allocations,scope="Direct native RawFrameDataView, exact GC.Alloc child sample index; avoids Pipeline hierarchy-to-raw sample-ID ambiguity. Call stacks recorded separately from timing windows."};
File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler/"+label+".raw_stacks.json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{label,result.parentSamples,result.allocations};
