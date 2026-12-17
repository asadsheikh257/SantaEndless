using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
public static class FUInspectMotion {
 public static string Run(){
  var clip=AssetDatabase.LoadAllAssetsAtPath("Assets/SantaUI/Animation/Running.fbx").OfType<AnimationClip>().Single(x=>!x.name.StartsWith("__preview__"));
  var rows=AnimationUtility.GetCurveBindings(clip).Select(b=>{var c=AnimationUtility.GetEditorCurve(clip,b);return new{b.path,b.propertyName,type=b.type.Name,lo=c.keys.Min(k=>k.value),hi=c.keys.Max(k=>k.value),n=c.length,samples=Enumerable.Range(0,16).Select(i=>c.Evaluate(clip.length*i/16))};}).ToArray();
  File.WriteAllText("docs/GiftStreet/RunnerAndDeliveryV2/MOTION_SOURCE.json",JsonConvert.SerializeObject(new{clip.name,clip.length,clip.humanMotion,rows},Formatting.Indented));return "Motion source curves recorded";
 }
}
