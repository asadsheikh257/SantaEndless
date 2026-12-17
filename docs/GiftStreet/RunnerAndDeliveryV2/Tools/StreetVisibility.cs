using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUStreetVisibility {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();bool back=home.backdrop.enabled,preview=ui.previewRoot.activeSelf;int clock=Time.captureFramerate;GiftStage stage=null;var rows=new List<object>();var problems=new List<string>();
  try{Time.captureFramerate=60;ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);typeof(GiftHome).GetMethod("MutePreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(home,null);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);
   for(int street=0;street<2;street++){
    FUProfile.Full(street);stage=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/"+WishList.Street(street).Resource+".prefab")).GetComponent<GiftStage>();stage.Begin(GiftWallet.Book.Read());stage.FitPortrait(720f/1280);
    var blocks=stage.transform.Cast<Transform>().Where(t=>t.name.StartsWith("East block")).SelectMany(t=>t.GetComponentsInChildren<MeshFilter>(true)).Select(f=>{var mesh=FUMeshCache.Get(f.sharedMesh);var v=mesh.vertices.Select(f.transform.TransformPoint).ToArray();return new FUGeometry.Surface(f.name,Enumerable.Range(0,mesh.triangles.Length/3).Select(i=>{int a=mesh.triangles[3*i],b=mesh.triangles[3*i+1],c=mesh.triangles[3*i+2];return new FUGeometry.Tri(v[a],v[b],v[c],a,b,c,i);}));}).ToArray();
    for(int h=0;h<10;h++){
     while(stage.CurrentHouse<h){stage.Tick(.1f);await FU.Frames(1);}
     int phase=0;foreach(float t in new[]{-.7f,.71f,3.67f,6.35f,6.85f,8.85f,12.5f}){
      while(stage.Elapsed<t-.0001f){stage.Tick(Mathf.Min(.1f,t-stage.Elapsed));await FU.Frames(1);}home.heading.text=stage.doors[h].family;home.detail.text=(h+1)+" / 10  VISIBILITY CHECK";await FU.Frames(3);await Awaitable.EndOfFrameAsync();
      var targets=new[]{HumanBodyBones.Head,HumanBodyBones.Spine,HumanBodyBones.LeftHand,HumanBodyBones.RightHand}.Select(b=>new{label="Santa/"+b,pos=stage.santa.Rig.GetBoneTransform(b).position}).ToArray();var hits=new List<string>();
      foreach(var p in targets){var from=stage.output.transform.position;var delta=p.pos-from;var bound=new Bounds(from,Vector3.zero);bound.Encapsulate(p.pos);foreach(var block in blocks)if(block.Near(bound).Any(tri=>FUGeometry.RayTriangle(from,delta,tri,out float hit)&&hit>.001f&&hit<.98f))hits.Add(p.label+" blocked by "+block.name);}
      string file="Visibility/Street"+street+"-H"+(h+1)+"-P"+phase+".png";await FU.Shot(file);rows.Add(new{street,house=h+1,phase,visit=stage.Elapsed,shot=Array.FindIndex(stage.doors[h].views,v=>v.activeSelf),camera=stage.output.transform.position.ToString("F4"),hits,image=file});if(hits.Count>0)problems.Add(file+" "+string.Join(";",hits));phase++;
     }
    }
    stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);stage=null;await FU.Frames(3);
   }
   FU.Save("STREET_VISIBILITY.json",new{rows,problems,note="Actual production shot/backbuffer captures of every address; seven phases cover all five roles. Static baked-block triangle segment tests to Santa head/spine/hands detect the reproduced foreground obstruction; they do not infer complete visual quality or test every possible occluder."});if(problems.Count>0)throw new Exception(problems.Count+" baked-block visibility failures");return "140 native street/house/phase views and actual baked-block occlusion segments checked";
  }finally{Time.captureFramerate=clock;if(stage){stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);}home.SendMessage("Close");home.backdrop.enabled=back;ui.previewRoot.SetActive(preview);await FU.Home();}
 }
}
