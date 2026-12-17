using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using Unity.Cinemachine;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
public static class FUFinaleInspect {
 public static string Run(){var go=PrefabUtility.LoadPrefabContents("Assets/SantaGiftStreet/Resources/GiftStreet/LanternLane.prefab");try{var s=go.GetComponent<GiftStage>();var tree=go.transform.Find("Community tree");var data=new{grounds=go.transform.Cast<Transform>().Where(t=>t.name.Contains("road")||t.name.Contains("Pavement")||t.name.Contains("Snow bank")||t.name=="Lantern square").Select(t=>new{t.name,position=t.position.ToString("F4"),scale=t.localScale.ToString("F4"),renderers=t.GetComponentsInChildren<MeshRenderer>(true).Select(r=>new{r.name,center=r.bounds.center.ToString("F4"),size=r.bounds.size.ToString("F4")})}),tree=tree.GetComponentsInChildren<MeshRenderer>(true).Select(r=>new{r.name,center=r.bounds.center.ToString("F4"),size=r.bounds.size.ToString("F4")}),camera=new{position=s.panorama.transform.position.ToString("F4"),rotation=s.panorama.transform.eulerAngles.ToString("F4"),fov=s.panorama.GetComponent<CinemachineCamera>().Lens.FieldOfView}};File.WriteAllText("docs/GiftStreet/RunnerAndDeliveryV2/Tuning/FinaleBeforeFit.json",JsonConvert.SerializeObject(data,Formatting.Indented));return "Native ground/tree bounds and finale camera exported";}finally{PrefabUtility.UnloadPrefabContents(go);}}
}
