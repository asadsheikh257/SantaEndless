using UnityEngine;
using UnityEditor;
using SantaEndlessRunner;
using System;
using System.Linq;
using Object=UnityEngine.Object;
public static class FUFitSoles {
 public static string Run(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit required");const string p="Assets/Runner/Characters/Santa/Player(1).prefab";var go=PrefabUtility.LoadPrefabContents(p);var transforms=go.GetComponentsInChildren<Transform>(true);var original=transforms.Select(t=>(t,t.localPosition,t.localRotation,t.localScale)).ToArray();
  try{var m=go.GetComponent<SantaAthleticRun>();var a=go.GetComponent<D3AnimationManager>().m_Animator;a.Rebind();a.Update(0);var skin=go.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(s=>s.sharedMesh.vertexCount).First();var data=FUMeshCache.Get(skin.sharedMesh);var mesh=new Mesh();skin.BakeMesh(mesh,true);var v=mesh.vertices.Select(skin.transform.TransformPoint).ToArray();Object.DestroyImmediate(mesh);
   Vector3[] Points(HumanBodyBones id){var bone=a.GetBoneTransform(id);var points=Enumerable.Range(0,v.Length).Where(i=>{var w=data.weights[i];int j=w.boneIndex0;float top=w.weight0;if(w.weight1>top){j=w.boneIndex1;top=w.weight1;}if(w.weight2>top){j=w.boneIndex2;top=w.weight2;}if(w.weight3>top)j=w.boneIndex3;return skin.bones[j]==bone;}).Select(i=>v[i]).ToArray();if(points.Length==0)return new Vector3[0];float low=points.Min(q=>q.y);var sole=points.Where(q=>q.y<low+.035f).ToArray();return new[]{sole.OrderBy(q=>q.x).First(),sole.OrderByDescending(q=>q.x).First(),sole.OrderBy(q=>q.z).First(),sole.OrderByDescending(q=>q.z).First(),sole.OrderBy(q=>q.y).First()}.Distinct().Select(bone.InverseTransformPoint).ToArray();}
   m.leftHeelSole=Points(HumanBodyBones.LeftFoot);m.rightHeelSole=Points(HumanBodyBones.RightFoot);m.leftToeSole=Points(HumanBodyBones.LeftToes);m.rightToeSole=Points(HumanBodyBones.RightToes);
   foreach(var s in original){s.t.localPosition=s.localPosition;s.t.localRotation=s.localRotation;s.t.localScale=s.localScale;}PrefabUtility.SaveAsPrefabAsset(go,p);return "Fitted actual sole support envelopes; original skeleton transforms restored";
  }finally{PrefabUtility.UnloadPrefabContents(go);}
 }
}
