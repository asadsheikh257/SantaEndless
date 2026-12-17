using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class RHRender {
 public static async Task<string> Routes(){
  RHReview.Safe();await RHReview.Home();var menu=RHReview.Find<SantaMainUI>();await RHReview.Capture("FinalHome");await RHDraws.Capture();
  menu.Command("characters");await RHReview.Capture("FinalSelectionSanta");menu.Command("browse",1);await RHReview.Capture("FinalSelectionSecond");menu.Command("browse",0);menu.Command("home");
  foreach(string route in new[]{"NoEnemy","Infinity","Levels1","Levels2","Levels3"}){
   await RHReview.Home();if(route.StartsWith("Levels"))D3LevelSystemManager.Instance.CurrentLevel=int.Parse(route.Substring(6))-1;SantaFlow.Select(route);UnityEngine.Random.InitState(12345);RHReview.Find<SantaMainUI>().Command("play");await RHReview.Until(()=>RHReview.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);RHReview.Find<SantaGameUI>().Command("start");await RHReview.Until(()=>D3GameAttribute.gameAttribute.distance>=11);RHReview.Find<SantaGameUI>().Refresh();await RHReview.Capture("Final"+route+"11m");await RHDraws.Capture();RHReview.Find<SantaGameUI>().Command("resume");await RHReview.Frames(12);
  }
  await RHReview.Home();return "Home, two previews and all five routes captured with native frame draw events";
 }
 public static string Shaders(){
  var shaders=AssetDatabase.FindAssets("t:Shader",new[]{"Assets/Runner/Shaders","Assets/3D Runner Engine/CurvedWorld","Assets/SantaGiftStreet"}).Select(AssetDatabase.GUIDToAssetPath).Select(p=>new{path=p,shader=AssetDatabase.LoadAssetAtPath<Shader>(p)}).ToArray();
  var count=typeof(ShaderUtil).GetMethod("GetVariantCount",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{typeof(Shader),typeof(bool)},null);
  var rows=shaders.Select(x=>new{x.path,x.shader.name,x.shader.isSupported,variants=count?.Invoke(null,new object[]{x.shader,true}),messages=ShaderUtil.GetShaderMessages(x.shader).Select(m=>new{m.message,m.file,m.line,severity=m.severity.ToString()}).ToArray()}).ToArray();
  File.WriteAllText(RHReview.D+"FinalShaderImport.json",JsonConvert.SerializeObject(rows,Formatting.Indented));return "Shaders with errors "+rows.Count(x=>x.messages.Any(m=>m.severity=="Error"));
 }
}
