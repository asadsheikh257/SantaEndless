using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
public static class FUShortFinal {
 public static async Task<string> Run(){FU.Safe();if(Time.captureFramerate!=0||UnityEditorInternal.ProfilerDriver.enabled)throw new Exception("Real-time non-profiled window required");await FU.Resolution(720,1280);var rows=new List<object>();foreach(float speed in new[]{7f,12.5f,18f}){await FU.Enter(speed);await FU.Frames(40);var ms=new List<double>();var draws=new List<int>();var tri=new List<int>();for(int i=0;i<90;i++){await FU.Frames(1);ms.Add(Time.unscaledDeltaTime*1000);draws.Add(UnityStats.drawCalls);tri.Add(UnityStats.triangles);}rows.Add(new{speed,frames=ms.Count,mean=ms.Average(),p95=ms.OrderBy(x=>x).ElementAt(85),worst=ms.Max(),draws=draws.Average(),triangles=tri.Average()});}await FU.Home();var managerCount=UnityEngine.Object.FindObjectsByType<D3AnimationManager>().Length;FU.Save("Performance/FINAL_SHORT_CHECK.json",new{rows,homeAnimationManagers=managerCount,conditions="Final preview compatibility guard and native layout correction. 40 warm + 90 sampled frames per speed, actual Editor wall clock, no video/mesh probe/Profiler. Short follow-up is not a replacement for the matched 300-second windows; the final guard changes preview teardown/Awake handling, not the running solver or instancing behavior."});return "Final 90-frame-per-speed follow-up and preview animation-manager cleanup count saved";}
}
