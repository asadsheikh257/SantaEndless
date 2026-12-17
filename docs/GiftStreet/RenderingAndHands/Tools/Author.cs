using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;
using SantaEndless.LocalReview;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class RHAuthor {
 const string Root="Assets/SantaGiftStreet/";
 public const string Target=Root+"Resources/GiftStreet/Street.prefab";
 public const string Copy=Root+"Generated/RHStreet.prefab";
 public static string Camera(){
  if(EditorApplication.isPlaying)throw new Exception("Exit Play");
  var prior=SceneManager.GetActiveScene();var s=EditorSceneManager.OpenScene("Assets/SantaUI/Scenes/MainScene.unity",OpenSceneMode.Additive);
  try{var ui=s.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SantaMainUI>(true)).Single();
   var c=ui.previewRoot.GetComponent<Camera>();if(!c||c.targetTexture)throw new Exception("Expected existing screen owner");
   c.enabled=true;c.cullingMask=0;c.clearFlags=CameraClearFlags.SolidColor;
   EditorUtility.SetDirty(c);EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save");return "Restored existing Main Base camera output, no world layer rendered";
  }finally{SceneManager.SetActiveScene(prior);EditorSceneManager.CloseScene(s,true);}
 }
 public static string Seed(){
  if(EditorApplication.isPlaying||AssetDatabase.LoadAssetAtPath<GameObject>(Copy))throw new Exception("Fresh Edit copy required");
  GiftAuthoring.Disable();if(!AssetDatabase.CopyAsset(Target,Copy))throw new Exception("Copy");
  var go=PrefabUtility.LoadPrefabContents(Copy);
  try{var st=go.GetComponent<GiftStage>();StreetGripSetup.Seed(st);
   st.santa.rightStrikePad=new GameObject("Knuckle contact").transform;st.santa.rightStrikePad.SetParent(st.santa.rightPad.parent,false);st.santa.rightStrikePad.localPosition=st.santa.rightPad.localPosition;st.santa.rightStrikePad.localRotation=st.santa.rightPad.localRotation*Quaternion.Euler(90,0,0);
   var rows=new[]{st.santa}.Concat(st.residents).Select(a=>new {a.name,scale=a.transform.lossyScale.ToString("F4"),avatar=a.Rig.avatar.name,left=a.leftPad.localPosition.ToString("F5"),right=a.rightPad.localPosition.ToString("F5"),skins=a.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r=>new{r.name,r.sharedMesh.vertexCount,readable=r.sharedMesh.isReadable})});
   string issue=st.Problem();if(issue!=null)throw new Exception(issue);
   if(!PrefabUtility.SaveAsPrefabAsset(go,Copy))throw new Exception("Save");
   File.WriteAllText(RHReview.D+"Seed.json",JsonConvert.SerializeObject(rows,Formatting.Indented));return "Fresh copy seeded, production unmodified";
  }finally{PrefabUtility.UnloadPrefabContents(go);}
 }
 public static string Install(){
  if(EditorApplication.isPlaying)throw new Exception("Exit Play");
  var root=PrefabUtility.LoadPrefabContents(Copy);
  try{if(root.GetComponent<GiftStage>().Problem()!=null)throw new Exception("Invalid calibration");if(!PrefabUtility.SaveAsPrefabAsset(root,Target))throw new Exception("Save");}
  finally{PrefabUtility.UnloadPrefabContents(root);}
  return "Installed calibrated copy retaining target GUID";
 }
 public static string Profiles(){
  if(EditorApplication.isPlaying)throw new Exception("Edit mode");
  var root=PrefabUtility.LoadPrefabContents(Copy);
  try{var st=root.GetComponent<GiftStage>();var rows=new System.Collections.Generic.Dictionary<int,Vector3>();int id=-1;
   foreach(var a in new[]{st.santa}.Concat(st.residents)){
    var skin=RHFit.Body(a);RHWeights.Write(skin.sharedMesh);var weights=skin.sharedMesh.boneWeights;
    var hip=a.Rig.GetBoneTransform(HumanBodyBones.Hips);var chest=a.Rig.GetBoneTransform(HumanBodyBones.Chest);var spine=a.Rig.GetBoneTransform(HumanBodyBones.Spine);var upper=a.Rig.GetBoneTransform(HumanBodyBones.UpperChest);
    var mesh=new Mesh();skin.BakeMesh(mesh,true);var pts=mesh.vertices.Select(skin.transform.TransformPoint).ToArray();Object.DestroyImmediate(mesh);
    var body=Enumerable.Range(0,pts.Length).Where(i=>{var t=skin.bones[weights[i].boneIndex0];return t==hip||t==chest||t==spine||t==upper;}).Select(i=>a.transform.InverseTransformPoint(pts[i])).ToArray();
    float scale=a.transform.lossyScale.x;float rx=body.Max(p=>Mathf.Abs(p.x))*scale;float min=body.Min(p=>p.z)*scale,max=body.Max(p=>p.z)*scale;var fit=new Vector3(rx,(max-min)*.5f,(max+min)*.5f);rows[id++]=fit;
   }
   var data=rows.ToDictionary(p=>p.Key,p=>new[]{p.Value.x,p.Value.y,p.Value.z});
   File.WriteAllText(RHReview.D+"TorsoProfiles.json",JsonConvert.SerializeObject(data,Formatting.Indented));return JsonConvert.SerializeObject(data);
  }finally{PrefabUtility.UnloadPrefabContents(root);}
 }
 public static string Calibrate(){
  if(EditorApplication.isPlaying)throw new Exception("Edit mode");
  var root=PrefabUtility.LoadPrefabContents(Copy);var log=new System.Collections.Generic.List<object>();
  try{var st=root.GetComponent<GiftStage>();int role=-1;
   var seeds=Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(RHReview.D+"Seed.json"));
   foreach(var a in new[]{st.santa}.Concat(st.residents)){
    Vector3 Parse(string s){var x=s.Trim('(',')').Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();return new Vector3(x[0],x[1],x[2]);}
    a.leftPad.localPosition=Parse((string)seeds[role+1]["left"]);a.rightPad.localPosition=Parse((string)seeds[role+1]["right"]);
    var skin=RHFit.Body(a);var mesh=new Mesh();skin.BakeMesh(mesh,true);var pts=mesh.vertices.Select(skin.transform.TransformPoint).ToArray();Object.DestroyImmediate(mesh);var weights=skin.sharedMesh.boneWeights;
    foreach(var pad in new[]{a.leftPad,a.rightPad}){
     var wrist=pad.parent;var ids=Enumerable.Range(0,pts.Length).Where(i=>skin.bones[weights[i].boneIndex0].IsChildOf(wrist)).ToArray();
     float margin=pad==a.rightPad?.0125f:role<0?.0015f:.0035f;
     float high=ids.Max(i=>Vector3.Dot(pts[i]-pad.position,pad.up));pad.position+=pad.up*(high+margin);
     log.Add(new {role,hand=pad.name,skinVertices=ids.Length,offset=high+margin});
    }
    float y=role<0?1.37314f:1.149f*a.transform.lossyScale.x+.275f;
    a.carry.SetParent(a.transform,true);
    a.carry.position=a.transform.position+a.transform.rotation*new Vector3(role<0?-.046f:0f,y,role<0?.46f:.42f);
    a.elbowWeight=.75f;a.elbowPole=new Vector3(.30f,-.25f,-.07f);
    a.walkPalmOffset=role<0?new Vector2(.026f,.019f):Vector2.zero;
    role++;
   }
   foreach(var d in st.doors){var p=d.faceDoor.localPosition;p.z=-.74f;d.faceDoor.localPosition=p;var e=d.exchange.localPosition;e.z=-.20f;e.y=Mathf.Max(1.349f+(st.residents[d.resident].transform.localScale.x-1)*.65f,1.20f-st.packages[(int)WishList.At(d.index)].body.min.y);d.exchange.localPosition=e;}
   for(int i=1;i<st.doors.Length;i++){var prior=st.doors[i-1].path.Last();st.doors[i].path[0].position=prior.position;}
   st.knockSupportShift=new Vector3(.075f,0,.055f);
   string issue=st.Problem();if(issue!=null)throw new Exception(issue);if(!PrefabUtility.SaveAsPrefabAsset(root,Copy))throw new Exception("Save");
   File.WriteAllText(RHReview.D+"SurfaceCalibration.json",JsonConvert.SerializeObject(log,Formatting.Indented));return JsonConvert.SerializeObject(log);
  }finally{PrefabUtility.UnloadPrefabContents(root);}
 }
 public static string Fingers(){
  if(EditorApplication.isPlaying)throw new Exception("Edit mode");
  foreach(string p in AssetDatabase.FindAssets("t:AnimationClip",new[]{Root+"Generated"}).Select(AssetDatabase.GUIDToAssetPath)){
   if(!p.EndsWith(".anim"))continue;var c=AssetDatabase.LoadAssetAtPath<AnimationClip>(p);bool knock=c.name=="GS SantaKnock";
   foreach(string side in new[]{"Left","Right"})foreach(string finger in new[]{"Thumb","Index","Middle","Ring","Little"})for(int j=1;j<=3;j++){
    string muscle=side+"Hand."+finger+"."+j+" Stretched";float curl=knock&&side=="Right"?-.82f:(j==1?.35f:.65f);
    AnimationUtility.SetEditorCurve(c,EditorCurveBinding.FloatCurve("",typeof(Animator),muscle),AnimationCurve.Constant(0,c.length,curl));
   }
   EditorUtility.SetDirty(c);AssetDatabase.SaveAssetIfDirty(c);
  }
  return "Editable delivery clips use relaxed support fingers and a closed knock fist";
 }
}
