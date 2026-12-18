using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class BindAudit {
 public static object Read(){
  var list=new List<object>();
  for(int id=0;id<8;id++){
   string path=id==0?"Assets/Runner/Characters/Santa/Player(1).prefab":$"Assets/3D Runner Engine/Prefabs/Character/Player({id+1}).prefab";
   var go=PrefabUtility.LoadPrefabContents(path);
   try{
    var a=go.GetComponent<D3AnimationManager>().m_Animator;var skin=go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s=>s.sharedMesh).OrderByDescending(s=>s.sharedMesh.vertexCount).First();
    var mesh=skin.sharedMesh;var bones=skin.bones;var bind=mesh.bindposes;var weights=mesh.boneWeights;var vertices=mesh.vertices.Select(v=>go.transform.InverseTransformPoint(skin.transform.TransformPoint(v))).ToArray();
    var feet=new List<object>();
    Matrix4x4 Matrix(Transform t){int i=Array.IndexOf(bones,t);if(i<0)throw new Exception("No bindpose "+t.name);return go.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix*bind[i].inverse;}
    for(int j=0;j<2;j++){
     var foot=a.GetBoneTransform(j==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
     var toe=a.GetBoneTransform(j==0?HumanBodyBones.LeftToes:HumanBodyBones.RightToes);
     var hip=a.GetBoneTransform(j==0?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);
     var knee=a.GetBoneTransform(j==0?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);
     bool F(int i)=>bones[i]&&bones[i].IsChildOf(foot);
     var ids=Enumerable.Range(0,mesh.vertexCount).Where(i=>{var w=weights[i];return (F(w.boneIndex0)?w.weight0:0)+(F(w.boneIndex1)?w.weight1:0)+(F(w.boneIndex2)?w.weight2:0)+(F(w.boneIndex3)?w.weight3:0)>.5f;}).ToArray();
     var mf=Matrix(foot);var mt=Matrix(toe);var mh=Matrix(hip);var mk=Matrix(knee);
     Vector3 p=mf.GetColumn(3),q=mt.GetColumn(3);
     var min=ids.Min(i=>vertices[i].y);float back=ids.Min(i=>vertices[i].z),front=ids.Max(i=>vertices[i].z),span=front-back;
     feet.Add(new{j,ankle=p.ToString("F4"),toe=q.ToString("F4"),leg=(Vector3.Distance(mh.GetColumn(3),mk.GetColumn(3))+Vector3.Distance(mk.GetColumn(3),mf.GetColumn(3))),minimum=min,foreAft=span,backY=ids.Where(i=>vertices[i].z<back+span*.20f).Min(i=>vertices[i].y),frontY=ids.Where(i=>vertices[i].z>front-span*.20f).Min(i=>vertices[i].y),toeDir=(q-p).ToString("F4"),restRotation=mf.rotation.ToString("F4")});
    }
    list.Add(new{id,skin=skin.name,feet});
   }finally{PrefabUtility.UnloadPrefabContents(go);}
  }
  File.WriteAllText("docs/Runner/SharedRunning/UnityVerification/BindPoseAudit.json",JsonConvert.SerializeObject(list,Formatting.Indented));return list;
 }
}
