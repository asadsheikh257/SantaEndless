using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.LocalReview;
using Object=UnityEngine.Object;
using Newtonsoft.Json;
public static class RHFit {
 public static SkinnedMeshRenderer Body(GiftActor a)=>a.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(s=>s.sharedMesh.vertexCount).First();
 public static void Inspect(GiftStage st,string path){
  Directory.CreateDirectory(Path.GetDirectoryName(path));var parcel=st.packages[(int)WishList.At(st.CurrentHouse)];var target=parcel.transform.position;
  foreach(int side in new[]{-1,1}){
   var c=new GameObject("Inspection only").AddComponent<Camera>();c.enabled=false;c.nearClipPlane=.02f;c.farClipPlane=30;c.fieldOfView=45;c.backgroundColor=new Color(.35f,.45f,.65f);c.clearFlags=CameraClearFlags.SolidColor;
   // Keep late inspection cameras inside the porch opening as its leaf closes.
   // This camera exists only for inspection. Production shot transforms are untouched.
   bool closing=st.Elapsed>=11f;
   c.transform.position=target+new Vector3(side*(closing?.28f:.72f),.37f,closing?-1.15f:-.8f);c.transform.LookAt(target+Vector3.up*.10f);var rt=RenderTexture.GetTemporary(720,540,24);var prev=RenderTexture.active;
   try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var tex=new Texture2D(720,540,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,720,540),0,0);tex.Apply();File.WriteAllBytes(path+"Side"+side+".jpg",tex.EncodeToJPG(93));Object.Destroy(tex);}
   finally{RenderTexture.active=prev;c.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(c.gameObject);}
  }
  File.WriteAllText(path+".json",JsonConvert.SerializeObject(new{st.CurrentHouse,st.Elapsed,frame=Time.frameCount,recording=GiftTiming.Recording}));
 }
 static void CheckBake(GiftStage st){
  var data=new List<object>();var c=st.output;var target=c.targetTexture;var active=RenderTexture.active;var rt=RenderTexture.GetTemporary(720,1280,24);c.targetTexture=rt;
  byte[] Pixels(){c.Render();RenderTexture.active=rt;var tex=new Texture2D(720,1280,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,720,1280),0,0);tex.Apply();var bytes=tex.GetRawTextureData<byte>().ToArray();Object.Destroy(tex);return bytes;}
  try{foreach(var a in new[]{st.santa,st.residents[0]}){
   var r=Body(a);var before=Pixels();foreach(bool scale in new[]{false,true}){
    var mesh=new Mesh();r.BakeMesh(mesh,scale);var go=new GameObject("Static bake validation");go.transform.SetParent(r.transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterials=r.sharedMaterials;r.enabled=false;var after=Pixels();r.enabled=true;
    long diff=0;int pixels=0;for(int i=0;i<before.Length;i++){diff+=Math.Abs((int)before[i]-after[i]);if(i%3==0&&(before[i]!=after[i]||before[i+1]!=after[i+1]||before[i+2]!=after[i+2]))pixels++;}
    data.Add(new{a.name,scale,transformScale=r.transform.lossyScale.ToString("F4"),pixels,diff});Object.DestroyImmediate(go);Object.DestroyImmediate(mesh);
   }
  }}finally{c.targetTexture=target;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);}
  File.WriteAllText(RHReview.D+"MeshBakeValidation.json",JsonConvert.SerializeObject(data,Formatting.Indented));
 }
 public static async Task<string> Pilot(){
  RHReview.Safe();await RHReview.Home();var ui=RHReview.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();
  PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:1:0:0:0:0");
  ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);
  var st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(RHAuthor.Copy)).GetComponent<GiftStage>();
  int old=Time.captureFramerate;var times=new[]{-2f,-.1f,.72f,1.08f,1.43f,3.2f,5.5f,6.25f,6.56f,6.88f,7.25f,8.8f,10.6f,11.8f,12.7f};int k=0;int f=0;
  var profiles=JsonConvert.DeserializeObject<Dictionary<int,float[]>>(File.ReadAllText(RHReview.D+"TorsoProfiles.json")).ToDictionary(p=>p.Key,p=>new Vector3(p.Value[0],p.Value[1],p.Value[2]));
  using(var sink=new StreamWriter("Temp/RH/PilotSkin.csv"))using(var audit=new StreetTrace(st,sink,profiles,Body))
  try{Time.captureFramerate=60;st.Begin(GiftWallet.Book.Read());
   while(!st.Complete&&f++<1600){await Awaitable.NextFrameAsync();st.Tick(1/60f);await Awaitable.EndOfFrameAsync();
    audit.Frame(f);
    if(st.Elapsed>.4f&&st.Elapsed<2.8f){
     var sk=Body(st.santa);var bm=new Mesh();sk.BakeMesh(bm,true);var wt=RHWeights.Get(sk.sharedMesh);var hand=st.santa.Rig.GetBoneTransform(HumanBodyBones.RightHand);var door=st.doors[0];
     var leaf=door.hinge.GetComponentsInChildren<Renderer>().Single(r=>r.name=="WinterLeaf");
     float plane=door.transform.InverseTransformPoint(leaf.bounds.min).z;
     float tip=Enumerable.Range(0,wt.Length).Where(i=>sk.bones[wt[i].boneIndex0].IsChildOf(hand)).Max(i=>door.transform.InverseTransformPoint(sk.transform.TransformPoint(bm.vertices[i])).z);
     File.AppendAllText("Temp/RH/KnockSkin.csv",st.Elapsed.ToString(System.Globalization.CultureInfo.InvariantCulture)+","+((plane-tip)*1000).ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n");Object.Destroy(bm);
    }
    if(k<times.Length&&st.Elapsed>=times[k]){
     var pic=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes("Temp/RH/Pilot"+k+".png",pic.EncodeToPNG());Object.Destroy(pic);
     foreach(int side in new[]{-1,1}){
      var gift=st.packages[0];var target=gift.transform.position;var c=new GameObject("Inspection").AddComponent<Camera>();c.enabled=false;c.nearClipPlane=.02f;c.farClipPlane=30;c.fieldOfView=43;c.backgroundColor=new Color(.35f,.45f,.65f);c.clearFlags=CameraClearFlags.SolidColor;
      c.transform.position=target+new Vector3(side*1.1f,.35f,-.35f);c.transform.LookAt(target+Vector3.up*.12f);var rt=RenderTexture.GetTemporary(960,720,24);c.targetTexture=rt;c.Render();var prev=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(960,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,960,720),0,0);tex.Apply();File.WriteAllBytes("Temp/RH/Pilot"+k+"Side"+side+".jpg",tex.EncodeToJPG(95));RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);Object.Destroy(c.gameObject);Object.Destroy(tex);
     }
     if(k==7)CheckBake(st);
     var acs=new[]{st.santa,st.residents[0]};var data=acs.Select(a=>new {a.name,carry=a.carry.position.ToString("F4"),pads=new[]{a.leftPad,a.rightPad}.Select(t=>new{p=t.position.ToString("F4"),up=t.up.ToString("F3"),forward=t.forward.ToString("F3")}),wrist=new[]{HumanBodyBones.LeftHand,HumanBodyBones.RightHand}.Select(b=>a.Rig.GetBoneTransform(b).position.ToString("F4"))});
     File.AppendAllText("Temp/RH/Pilot.jsonl",JsonConvert.SerializeObject(new{k,st.Elapsed,data})+"\n");k++;
    }
   }
   return "First visit "+f+" frames, "+k+" phase samples";
  }finally{Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}if(home)home.backdrop.enabled=true;if(ui)ui.Show("HomePanel");}
 }
}
