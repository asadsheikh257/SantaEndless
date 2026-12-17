using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
public static class FULaneViewAudit {
 public static object Run(){
  const string p="Assets/SantaGiftStreet/Resources/GiftStreet/LanternLane.prefab";var go=PrefabUtility.LoadPrefabContents(p);
  try{var stage=go.GetComponent<GiftStage>();var blocks=go.transform.Cast<Transform>().Where(t=>t.name.StartsWith("East block")).ToArray();var rows=stage.doors.SelectMany(d=>d.views.Select((v,i)=>{var target=d.faceDoor.position+Vector3.up*1.25f;var ray=new Ray(v.transform.position,(target-v.transform.position).normalized);float length=Vector3.Distance(v.transform.position,target);return new{house=d.index+1,shot=i,position=v.transform.position.ToString("F4"),target=target.ToString("F4"),occluders=blocks.SelectMany(b=>b.GetComponentsInChildren<Renderer>(true)).Where(r=>r.bounds.Contains(v.transform.position)||r.bounds.IntersectRay(ray,out float hit)&&hit>0&&hit<length-.5f).Select(r=>r.name).ToArray()};})).ToArray();
   var result=new{blocks=blocks.Select(b=>new{b.name,position=b.position.ToString("F4"),rotation=b.eulerAngles.ToString("F3"),renderers=b.GetComponentsInChildren<Renderer>(true).Select(r=>new{r.name,center=r.bounds.center.ToString("F4"),size=r.bounds.size.ToString("F4")})}),shots=rows,note="Native static broad-phase AABB diagnostics, not a substitute for actual rendered visibility. Walking follow cameras are updated by the production stage at runtime."};Directory.CreateDirectory("docs/GiftStreet/RunnerAndDeliveryV2/Tuning");File.WriteAllText("docs/GiftStreet/RunnerAndDeliveryV2/Tuning/LaneViewAudit.json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{blocks=result.blocks,occluded=rows.Where(r=>r.occluders.Length>0)};
  }finally{PrefabUtility.UnloadPrefabContents(go);}
 }
}
