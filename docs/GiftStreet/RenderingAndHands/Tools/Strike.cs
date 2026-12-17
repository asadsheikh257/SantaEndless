using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;
using Object=UnityEngine.Object;
public static class RHStrike {
 public static string Prepare(){
  if(EditorApplication.isPlaying)throw new Exception("Edit mode");GiftAuthoring.Disable();var root=PrefabUtility.LoadPrefabContents(RHAuthor.Copy);
  try{var st=root.GetComponent<GiftStage>();var a=st.santa;
   if(!a.rightStrikePad){a.rightStrikePad=new GameObject("Knuckle contact").transform;a.rightStrikePad.SetParent(a.rightPad.parent,false);}
   a.rightStrikePad.localPosition=a.rightPad.localPosition;
   a.rightStrikePad.localRotation=a.rightPad.localRotation*Quaternion.Euler(90,0,0);
   st.waveHand.localRotation=Quaternion.LookRotation(Vector3.up,Vector3.forward);
   foreach(var d in st.doors){var leaf=d.hinge.GetComponentsInChildren<Renderer>().Single(r=>r.name=="WinterLeaf");var p=d.knockWrist.localPosition;p.z=d.transform.InverseTransformPoint(leaf.bounds.min).z;d.knockWrist.localPosition=p;d.knockWrist.localRotation=Quaternion.LookRotation(Vector3.down,Vector3.forward);}
   if(File.Exists("Temp/RH/Strike.json")){var v=JsonConvert.DeserializeObject<float[]>(File.ReadAllText("Temp/RH/Strike.json"));a.rightStrikePad.localPosition=new Vector3(v[0],v[1],v[2]);}
   if(!PrefabUtility.SaveAsPrefabAsset(root,RHAuthor.Copy))throw new Exception("Save");return "Fist and wave contacts authored on copy";
  }finally{PrefabUtility.UnloadPrefabContents(root);}
 }
 public static async Task<string> Measure(){
  RHReview.Safe();await RHReview.Home();var root=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(RHAuthor.Copy));
  try{var st=root.GetComponent<GiftStage>();st.output.enabled=false;st.listener.enabled=false;var a=st.santa;a.gameObject.SetActive(true);a.Initialize();a.Pose(null,0,null,0,Vector3.zero);a.Rig.Play("Base Layer.Knock",0,.3f);a.Rig.Update(0);await RHReview.Frames(2);
   var skin=RHFit.Body(a);var mesh=new Mesh();skin.BakeMesh(mesh,true);var weights=RHWeights.Get(skin.sharedMesh);var hand=a.Rig.GetBoneTransform(HumanBodyBones.RightHand);var q=a.rightStrikePad.localRotation;var points=mesh.vertices.Select(skin.transform.TransformPoint).Select(hand.InverseTransformPoint).Select(p=>Quaternion.Inverse(q)*p).ToArray();Object.Destroy(mesh);
   var candidates=Enumerable.Range(0,points.Length).Where(i=>skin.bones[weights[i].boneIndex0].IsChildOf(hand)).Select(i=>points[i]).ToArray();float front=candidates.Max(p=>p.y);var bearing=candidates.Where(p=>p.y>=front-.003f).ToArray();var v=q*new Vector3(bearing.Average(p=>p.x),front+.0015f,bearing.Average(p=>p.z));
   File.WriteAllText("Temp/RH/Strike.json",JsonConvert.SerializeObject(new[]{v.x,v.y,v.z}));return "Measured "+candidates.Length+" dressed fist vertices, surface "+v.ToString("F6");
  }finally{root.SetActive(false);Object.Destroy(root);}
 }
}
