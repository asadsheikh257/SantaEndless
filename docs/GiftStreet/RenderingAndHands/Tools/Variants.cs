using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
public static class RHVariants {
 public static async Task<string> Check(){
  var type=typeof(ShaderUtil);var flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
  var count=type.GetMethods(flags).Single(m=>m.Name=="GetVariantCount"&&m.GetParameters().Length==3);
  var rows=new List<object>();
  foreach(var p in AssetDatabase.FindAssets("t:Shader",new[]{"Assets/Runner/Shaders","Assets/3D Runner Engine/CurvedWorld","Assets/SantaGiftStreet"}).Select(AssetDatabase.GUIDToAssetPath)){
   var shader=AssetDatabase.LoadAssetAtPath<Shader>(p);
   foreach(bool sceneOnly in new[]{true,false}){
    object[] args={shader,sceneOnly,0UL};bool ready=false;float until=Time.realtimeSinceStartup+12;
    do{ready=(bool)count.Invoke(null,args);if(!ready)await Task.Delay(100);}while(!ready&&Time.realtimeSinceStartup<until);
    rows.Add(new{path=p,sceneOnly,ready,variants=(ulong)args[2]});
   }
  }
  var data=new{rows,warmedShaders=type.GetMethod("GetCurrentShaderVariantCollectionShaderCount",flags).Invoke(null,null),warmedVariants=type.GetMethod("GetCurrentShaderVariantCollectionVariantCount",flags).Invoke(null,null),note="Unity 6000.6 native three-argument GetVariantCount API. No mass warmup or stripping configuration changed."};
  File.WriteAllText("docs/GiftStreet/RenderingAndHands/SHADER_VARIANTS.json",Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));return Newtonsoft.Json.JsonConvert.SerializeObject(data);
 }
}
