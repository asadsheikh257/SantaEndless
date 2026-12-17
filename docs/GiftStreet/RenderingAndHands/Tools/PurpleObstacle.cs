using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using SantaEndless.UI;
using Object=UnityEngine.Object;
public static class RHPurple {
 public static async Task<string> Check(){
  RHReview.Safe();await RHReview.Home();SantaFlow.Select("Infinity");UnityEngine.Random.InitState(12345);RHReview.Find<SantaMainUI>().Command("play");await RHReview.Until(()=>RHReview.Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);RHReview.Find<SantaGameUI>().Command("start");await RHReview.Until(()=>D3GameAttribute.gameAttribute.distance>=22);await RHReview.Capture("PurpleObstacleCheck");
  var rows=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude).Where(r=>r.isVisible).Select(r=>new{r.name,path=string.Join("/",r.GetComponentsInParent<Transform>().Reverse().Select(t=>t.name)),materials=r.sharedMaterials.Select(m=>new{m.name,shader=m.shader.name,shaderPath=AssetDatabase.GetAssetPath(m.shader),pass=m.GetPassName(0),tint=m.HasProperty("_Color")?m.GetColor("_Color").ToString():"",tex=m.HasProperty("_MainTex")?AssetDatabase.GetAssetPath(m.GetTexture("_MainTex")):""})});File.WriteAllText(RHReview.D+"PurpleObstacleCheck.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));
  RHReview.Find<SantaGameUI>().Command("pause");return "Visible native material survey and actual 22m screenshot captured";
 }
}
