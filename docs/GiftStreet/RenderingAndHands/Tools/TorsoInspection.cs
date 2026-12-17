using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class RHTorso {
 public static async Task<string> Check(){
  RHReview.Safe();await RHReview.Home();var ui=RHReview.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();
  ui.Show("GiftStreetPanel");h.backdrop.enabled=false;h.loadingCover.SetActive(false);ui.previewRoot.SetActive(false);
  PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:2:1:0:0:0");
  var st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(RHAuthor.Target)).GetComponent<GiftStage>();
  int old=Time.captureFramerate;
  try{Time.captureFramerate=60;st.Begin(GiftWallet.Book.Read());int capture=0;
   while(st.Elapsed<2.44f){await RHReview.Frames(1);st.Tick(1/60f);await Awaitable.EndOfFrameAsync();
    if(capture<3&&st.Elapsed>=2.37f+capture*.033f){Snapshot(st,capture++);}
   }
   return "Native isolated dressed-mesh inspection of worst conservative torso-proxy flag and neighbouring poses. Red 6mm sphere marks vertex 359.";
  } finally {Time.captureFramerate=old;st.gameObject.SetActive(false);Object.Destroy(st.gameObject);h.backdrop.enabled=true;ui.Show("HomePanel");}
 }
 static void Snapshot(GiftStage st,int n){
  var skin=RHFit.Body(st.santa);var mesh=new Mesh();skin.BakeMesh(mesh,true);var p=skin.transform.TransformPoint(mesh.vertices[359]);Object.Destroy(mesh);
  var dot=GameObject.CreatePrimitive(PrimitiveType.Sphere);Object.DestroyImmediate(dot.GetComponent<Collider>());dot.transform.position=p;dot.transform.localScale=Vector3.one*.006f;
  var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.color=Color.red;dot.GetComponent<Renderer>().sharedMaterial=mat;
  var transforms=st.santa.GetComponentsInChildren<Transform>(true).Concat(st.packages[(int)WishList.At(st.CurrentHouse)].GetComponentsInChildren<Transform>(true)).Append(dot.transform).Distinct().ToArray();
  var layers=transforms.Select(t=>t.gameObject.layer).ToArray();foreach(var t in transforms)t.gameObject.layer=31;
  try{foreach(int side in new[]{-1,1}){
   var c=new GameObject("Inspection isolated mesh only").AddComponent<Camera>();c.enabled=false;c.nearClipPlane=.02f;c.farClipPlane=20;c.fieldOfView=42;c.cullingMask=1<<31;c.backgroundColor=new Color(.2f,.3f,.4f);c.clearFlags=CameraClearFlags.SolidColor;
   var target=st.santa.transform.position+Vector3.up*1.14f;c.transform.position=target+st.santa.transform.rotation*new Vector3(side*1.1f,.30f,1.6f);c.transform.LookAt(target);
   var rt=RenderTexture.GetTemporary(720,720,24);var prev=RenderTexture.active;
   try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var tex=new Texture2D(720,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,720,720),0,0);tex.Apply();File.WriteAllBytes(RHReview.D+"FlagReview/TorsoVertex359-"+n+"Side"+side+".jpg",tex.EncodeToJPG(95));Object.Destroy(tex);}
   finally{RenderTexture.active=prev;c.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(c.gameObject);}
  }}finally{for(int i=0;i<transforms.Length;i++)transforms[i].gameObject.layer=layers[i];Object.Destroy(dot);Object.Destroy(mat);}
  File.WriteAllText(RHReview.D+"FlagReview/TorsoVertex359-"+n+".json",Newtonsoft.Json.JsonConvert.SerializeObject(new{st.Elapsed,Time.frameCount,diagnostic="Actual dressed Santa isolated from porch for conservative torso-proxy inspection",vertex=359}));
 }
}
