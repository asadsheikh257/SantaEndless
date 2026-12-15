using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Reflection;using UnityEditor;using UnityEditorInternal;using UnityEditor.Profiling;using Newtonsoft.Json;
ProfilerDriver.LoadProfile("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler/before_Ready_Stacks.data",false);
var output=new List<object>();const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
using(var view=ProfilerDriver.GetRawFrameDataView(9,0)){
 for(int i=0;i<view.sampleCount;i++)if(view.GetSampleName(i).Contains("D3GUIManager.Update")){
  int end=i+view.GetSampleChildrenCountRecursive(i);for(int n=i+1;n<=end;n++)if(view.GetSampleName(n)=="GC.Alloc"){
   var addresses=new List<ulong>();view.GetSampleCallstack(n,addresses);var methods=new List<object>();foreach(var address in addresses){object info=view.ResolveMethodInfo(address);var type=info.GetType();methods.Add(type.GetFields(F).ToDictionary(f=>f.Name,f=>f.GetValue(info)));}
   output.Add(new{parent=i,sample=n,metadata=Enumerable.Range(0,view.GetSampleMetadataCount(n)).Select(k=>view.GetSampleMetadataAsLong(n,k)).ToArray(),methods});
  }
 }
}
File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler/Ready_UI_Raw_Allocation_Stacks.json",JsonConvert.SerializeObject(output,Formatting.Indented));return new{allocations=output.Count};
