using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class SharedCalibration {
 public static object Read(){
  var rows=new List<object>();
  for(int id=0;id<8;id++){
   string path=id==0?"Assets/Runner/Characters/Santa/Player(1).prefab":$"Assets/3D Runner Engine/Prefabs/Character/Player({id+1}).prefab";
   var go=PrefabUtility.LoadPrefabContents(path);
   try{
    var a=go.GetComponent<D3AnimationManager>().m_Animator;
    var skin=go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s=>s.sharedMesh).OrderByDescending(s=>s.sharedMesh.vertexCount).First();
    var hips=a.GetBoneTransform(HumanBodyBones.Hips);
    var head=a.GetBoneTransform(HumanBodyBones.Head);
    var pos=skin.sharedMesh.vertices.Select(v=>go.transform.InverseTransformPoint(skin.transform.TransformPoint(v))).ToArray();
    var weights=skin.sharedMesh.boneWeights;var feet=new List<object>();
    var bind=skin.sharedMesh.bindposes;var bones=skin.bones;
    Matrix4x4 Bind(Transform bone)=>go.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix*bind[Array.IndexOf(bones,bone)].inverse;
    for(int j=0;j<2;j++){
     var ankle=a.GetBoneTransform(j==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
     var toe=a.GetBoneTransform(j==0?HumanBodyBones.LeftToes:HumanBodyBones.RightToes);
     var knee=a.GetBoneTransform(j==0?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);
     var hip=a.GetBoneTransform(j==0?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);
     bool IsFoot(int b)=>skin.bones[b]&&skin.bones[b].IsChildOf(ankle);
     var indices=Enumerable.Range(0,weights.Length).Where(i=>{var w=weights[i];return (IsFoot(w.boneIndex0)?w.weight0:0)+(IsFoot(w.boneIndex1)?w.weight1:0)+(IsFoot(w.boneIndex2)?w.weight2:0)+(IsFoot(w.boneIndex3)?w.weight3:0)>.5f;}).ToArray();
     if(indices.Length==0)throw new Exception("Missing skinned boot "+path);
     float low=indices.Min(i=>pos[i].y),high=indices.Max(i=>pos[i].y);
     var sole=indices.Where(i=>pos[i].y<=low+Mathf.Max(.018f,(high-low)*.15f)).ToArray();
     int heel=sole.OrderBy(i=>pos[i].z).First(),tip=sole.OrderByDescending(i=>pos[i].z).First();
     var footBind=Bind(ankle);var kneeBind=Bind(knee);var hipBind=Bind(hip);
     var footUp=Quaternion.Inverse(footBind.rotation)*Vector3.up;
     feet.Add(new{side=j,indices,sole,heel,tip,bindMin=low,bindMax=high,footUp=new[]{footUp.x,footUp.y,footUp.z},ankle=((Vector3)footBind.GetColumn(3)).ToString("F6"),leg=Vector3.Distance(hipBind.GetColumn(3),kneeBind.GetColumn(3))+Vector3.Distance(kneeBind.GetColumn(3),footBind.GetColumn(3)),width=indices.Max(i=>pos[i].x)-indices.Min(i=>pos[i].x),length=indices.Max(i=>pos[i].z)-indices.Min(i=>pos[i].z)});
    }
    rows.Add(new{id,path,avatar=a.avatar.name,a.humanScale,skin=AssetDatabase.GetAssetPath(skin.sharedMesh),vertexCount=weights.Length,headHeight=go.transform.InverseTransformPoint(head.position).y,hipHeight=go.transform.InverseTransformPoint(hips.position).y,feet});
   }finally{PrefabUtility.UnloadPrefabContents(go);}
  }
  Directory.CreateDirectory("docs/Runner/SharedRunning/UnityVerification");
  File.WriteAllText("docs/Runner/SharedRunning/UnityVerification/RosterCalibration.json",JsonConvert.SerializeObject(rows,Formatting.Indented));
  return rows.Count;
 }
}
