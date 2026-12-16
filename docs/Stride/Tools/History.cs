using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditorInternal;using UnityEditor.Profiling;using Newtonsoft.Json;
public class History {
 public static object Read(){
 var series=new SortedDictionary<string,Dictionary<string,double>>();
 foreach(var path in Directory.GetFiles("Temp/StrideHistory","*.data").OrderBy(x=>x)){
  if(!ProfilerDriver.LoadProfile(Path.GetFullPath(path),false))throw new Exception(path);
  var values=new Dictionary<string,double>();
  using(var raw=ProfilerDriver.GetRawFrameDataView(ProfilerDriver.lastFrameIndex,0)){
   var markers=new List<FrameDataView.MarkerInfo>();raw.GetMarkers(markers);
   foreach(var m in markers.Where(x=>(x.flags&Unity.Profiling.LowLevel.MarkerFlags.Counter)!=0&&(raw.GetCategoryInfo(x.category).name=="Memory"||x.name.Contains("Memory")))){
    var data=new List<double>();
    for(int i=ProfilerDriver.firstFrameIndex+1;i<=ProfilerDriver.lastFrameIndex;i++)using(var f=ProfilerDriver.GetRawFrameDataView(i,0)){if(f.valid)data.Add(f.GetCounterValueAsDouble(m.id));}
    data.Sort();if(data.Count>0)values[m.name]=data[(data.Count-1)/2];
   }
  }
  series[Path.GetFileName(path)]=values;
 }
 File.WriteAllText("docs/Stride/Evidence/HistoricalMemory.json",JsonConvert.SerializeObject(series,Formatting.Indented));
 return series.Count;
 }
}
