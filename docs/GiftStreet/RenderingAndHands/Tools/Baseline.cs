using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
public static class RHBaseline {
 public static async Task<string> Pair(){
  RHReview.Safe();await RHReview.Home();
  var paths=new[]{"CurvedSurface.shader","CurvedSurfaceAdditive.shader","CurvedSurfaceAlpha.shader","CurvedSurfaceUnlitAlpha.shader"}.Select(n=>"Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/"+n).Concat(new[]{"Assets/Runner/Shaders/CurvedCharacter.shader","Assets/Runner/Shaders/CurvedCharacterTransparent.shader"}).ToArray();
  var current=paths.ToDictionary(p=>p,File.ReadAllBytes);var before=new Dictionary<string,byte[]>();
  foreach(var p in paths)before[p]=File.ReadAllBytes("Temp/RH/BeforeShaders/"+Path.GetFileName(p));
  void Apply(Dictionary<string,byte[]> src){foreach(var pair in src){File.WriteAllBytes(pair.Key,pair.Value);AssetDatabase.ImportAsset(pair.Key,ImportAssetOptions.ForceSynchronousImport);}}
  try{foreach(bool corrected in new[]{false,true}){
   await RHReview.Home();Apply(corrected?current:before);await RHReview.Frames(10);await RHReview.Capture(corrected?"MatchedAfterHome":"MatchedBeforeHome");
   SantaFlow.Select("NoEnemy");UnityEngine.Random.InitState(12345);RHReview.Find<SantaMainUI>().Command("play");await RHReview.Until(()=>RHReview.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);RHReview.Find<SantaGameUI>().Command("start");await RHReview.Until(()=>D3GameAttribute.gameAttribute.distance>=11);RHReview.Find<SantaGameUI>().Refresh();await RHReview.Capture(corrected?"MatchedAfterNoEnemy":"MatchedBeforeNoEnemy");
  }}finally{Apply(current);}
  await RHReview.Home();return "Original intake shader bytes versus corrected shaders, same native viewport/quality/seed/test profile";
 }
}
