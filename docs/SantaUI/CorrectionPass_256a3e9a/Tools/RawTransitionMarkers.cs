using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditorInternal;using UnityEditor.Profiling;using Newtonsoft.Json;
string[] keywords={"load","unload","destroy","collect","instantiate","canvas","layout","roslyn","shader","present","garbage","batch"}; var output=new List<object>();foreach(string label in new[]{"after_Transition_HomeToGame","after_Transition_GameToHome"}){
 ProfilerDriver.LoadProfile("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler/"+label+".data",false);var rows=new Dictionary<string,(int calls,double total,double max,int frame,string thread)>();
 for(int frame=ProfilerDriver.firstFrameIndex;frame<=ProfilerDriver.lastFrameIndex;frame++)for(int thread=0;thread<128;thread++)using(var view=ProfilerDriver.GetRawFrameDataView(frame,thread)){
  if(!view.valid)break;for(int i=0;i<view.sampleCount;i++){string name=view.GetSampleName(i);if(string.IsNullOrEmpty(name))continue;bool match=false;foreach(string word in keywords)if(name.IndexOf(word,StringComparison.OrdinalIgnoreCase)>=0){match=true;break;}if(!match)continue;double ms=view.GetSampleTimeMs(i);string key=view.threadName+"/"+name;if(!rows.TryGetValue(key,out var row))row=(0,0,0,frame,view.threadName);rows[key]=(row.calls+1,row.total+ms,Math.Max(row.max,ms),ms>row.max?frame:row.frame,row.thread);}
 }
 output.Add(new{label,markers=rows.OrderByDescending(p=>p.Value.max).Select(p=>new{name=p.Key,calls=p.Value.calls,totalMs=p.Value.total,maxMs=p.Value.max,maxFrame=p.Value.frame,thread=p.Value.thread}).ToArray()});
}
File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler/TRANSITION_RAW_MARKERS.json",JsonConvert.SerializeObject(output,Formatting.Indented));return new{captures=output.Count};
