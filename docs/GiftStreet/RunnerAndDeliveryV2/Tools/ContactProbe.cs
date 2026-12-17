using UnityEngine;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using static FUGeometry;
using Object=UnityEngine.Object;
public static class FUContact {
 public static SkinnedMeshRenderer Body(GiftActor actor)=>actor.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(r=>r.sharedMesh.vertexCount).First();
 static int Group(Transform bone,Animator rig){
  if(bone.IsChildOf(rig.GetBoneTransform(HumanBodyBones.LeftHand)))return 0;if(bone.IsChildOf(rig.GetBoneTransform(HumanBodyBones.RightHand)))return 1;
  if(bone.IsChildOf(rig.GetBoneTransform(HumanBodyBones.LeftLowerArm)))return 2;if(bone.IsChildOf(rig.GetBoneTransform(HumanBodyBones.RightLowerArm)))return 3;
  if(bone==rig.GetBoneTransform(HumanBodyBones.Hips)||bone==rig.GetBoneTransform(HumanBodyBones.Spine)||bone==rig.GetBoneTransform(HumanBodyBones.Chest)||bone==rig.GetBoneTransform(HumanBodyBones.UpperChest))return 4;return 5;
 }
 sealed class ActorData {
  public Vector3[] points;public int[] group;public Surface[] regions;public Surface torsoCore;
  public ActorData(GiftActor actor){var skin=Body(actor);var original=FUMeshCache.Get(skin.sharedMesh);if(original.weights.Length!=skin.sharedMesh.vertexCount)throw new Exception("Missing dressed weights");var mesh=new Mesh();try{skin.BakeMesh(mesh,true);points=mesh.vertices.Select(skin.transform.TransformPoint).ToArray();}finally{Object.DestroyImmediate(mesh);}group=new int[points.Length];
   for(int i=0;i<group.Length;i++){var b=original.weights[i];int bone=b.boneIndex0;float best=b.weight0;if(b.weight1>best){bone=b.boneIndex1;best=b.weight1;}if(b.weight2>best){bone=b.boneIndex2;best=b.weight2;}if(b.weight3>best)bone=b.boneIndex3;group[i]=Group(skin.bones[bone],actor.Rig);}
   regions=new Surface[5];for(int g=0;g<5;g++){var tris=new List<Tri>();for(int k=0;k<original.triangles.Length;k+=3){int a=original.triangles[k],b=original.triangles[k+1],c=original.triangles[k+2];if(group[a]!=g&&group[b]!=g&&group[c]!=g)continue;tris.Add(new Tri(points[a],points[b],points[c],a,b,c,k/3));}regions[g]=new Surface(actor.name+"/"+g,tris);}
   var core=new List<Tri>();for(int k=0;k<original.triangles.Length;k+=3){int a=original.triangles[k],b=original.triangles[k+1],c=original.triangles[k+2];if(group[a]==4&&group[b]==4&&group[c]==4)core.Add(new Tri(points[a],points[b],points[c],a,b,c,k/3));}torsoCore=new Surface(actor.name+"/torso-interior",core);
  }
 }
 static Surface[] Gift(GiftParcel parcel){var parts=new List<Surface>();foreach(var f in parcel.GetComponentsInChildren<MeshFilter>(false)){var renderer=f.GetComponent<MeshRenderer>();if(!f.sharedMesh||!renderer||!renderer.enabled)continue;var d=FUMeshCache.Get(f.sharedMesh);var v=d.vertices.Select(f.transform.TransformPoint).ToArray();parts.AddRange(Parts(f.name,v,d.triangles));}return parts.ToArray();}
 static int Crosses(Surface a,Surface b,bool same=false){if(!a.bounds.Intersects(b.bounds))return 0;int hits=0;foreach(var t in a.tris)foreach(var q in b.Near(t.bounds))if(Cross(t,q,same))hits++;return hits;}
 static float Box(Vector3 world,GiftParcel p){var v=p.transform.InverseTransformPoint(world)-p.body.center;var q=new Vector3(Mathf.Abs(v.x),Mathf.Abs(v.y),Mathf.Abs(v.z))-p.body.extents;return new Vector3(Mathf.Max(q.x,0),Mathf.Max(q.y,0),Mathf.Max(q.z,0)).magnitude+Mathf.Min(Mathf.Max(q.x,Mathf.Max(q.y,q.z)),0);}
 public static void Measure(GiftStage stage,StreamWriter writer,string label,string street){
  int house=stage.CurrentHouse;var parcel=stage.packages[(int)WishList.At(house)];var actors=new[]{stage.santa,stage.residents[stage.doors[house].resident]};var gift=Gift(parcel);var data=actors.Select(a=>new ActorData(a)).ToArray();string[] names={"left_hand","right_hand","left_forearm","right_forearm","torso"};
  for(int role=0;role<2;role++)for(int g=0;g<5;g++){
   var own=data[role];var other=data[1-role];var ids=Enumerable.Range(0,own.points.Length).Where(i=>own.group[i]==g).ToArray();if(ids.Length==0)throw new Exception("Missing mesh region "+role+" "+g);
   int worstVertex=-1,inside=0;float deepest=0,proxy=float.PositiveInfinity;string solid="";
   foreach(int i in ids){var p=own.points[i];proxy=Mathf.Min(proxy,Box(p,parcel));foreach(var s in gift)if(s.closed&&s.Inside(p)){inside++;float depth=s.Nearest(p);if(depth>deepest){deepest=depth;worstVertex=i;solid=s.name;}}}
   int giftCross=gift.Sum(s=>Crosses(own.regions[g],s));int torso=g<4?Crosses(own.regions[g],own.regions[4],true):0;int otherHands=g<4?Crosses(own.regions[g],other.regions[0])+Crosses(own.regions[g],other.regions[1]):0;
   int ownHands=g==0?Crosses(own.regions[0],own.regions[1],true):g==2?Crosses(own.regions[2],own.regions[3],true):0;
   int coreCross=g<4?Crosses(own.regions[g],own.torsoCore,true):0;
   writer.WriteLine(FormattableString.Invariant($"{label},{street},{house+1},{Time.frameCount},{stage.Elapsed:F6},{(role==0?"santa":"resident")},{names[g]},{ids.Length},{proxy*1000:F4},{inside},{deepest*1000:F4},{worstVertex},{solid},{giftCross},{torso},{otherHands},{gift.Count(s=>s.closed)},{gift.Length},{ownHands},{coreCross}"));
  }writer.Flush();
 }
 public const string Header="label,street,house,unity_frame,visit_seconds,actor,region,vertices,proxy_min_mm,inside_closed_components,max_depth_mm,worst_vertex,closed_solid,proper_gift_triangle_crossings,own_torso_triangle_crossings,other_actor_hand_crossings,closed_gift_parts,gift_parts,own_opposite_hand_or_forearm_crossings,own_torso_interior_crossings";
}
