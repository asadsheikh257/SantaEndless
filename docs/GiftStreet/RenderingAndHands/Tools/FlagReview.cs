using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class RHFlag {
 public static async Task<string> Check(){
  RHReview.Safe();await RHReview.Home();var ui=RHReview.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");h.backdrop.enabled=false;h.loadingCover.SetActive(false);ui.previewRoot.SetActive(false);PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:7:6:0:0:0");var st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(RHAuthor.Target)).GetComponent<GiftStage>();int old=Time.captureFramerate;
  try{Time.captureFramerate=60;st.Begin(GiftWallet.Book.Read());while(st.Elapsed<8.84f){await RHReview.Frames(1);st.Tick(1/60f);}await Awaitable.EndOfFrameAsync();RHFit.Inspect(st,RHReview.D+"FlagReview/House7-Reaction");var skin=RHFit.Body(st.residents[6]);var mesh=new Mesh();skin.BakeMesh(mesh,true);var p=skin.transform.TransformPoint(mesh.vertices[6189]);Object.Destroy(mesh);var dot=GameObject.CreatePrimitive(PrimitiveType.Sphere);Object.DestroyImmediate(dot.GetComponent<Collider>());dot.transform.position=p;dot.transform.localScale=Vector3.one*.006f;var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.color=Color.red;dot.GetComponent<Renderer>().sharedMaterial=mat;RHFit.Inspect(st,RHReview.D+"FlagReview/House7-VertexMarker");Object.Destroy(dot);Object.Destroy(mat);return "Exact flagged reaction replay captured in both directions. Red sphere is diagnostic only.";
  }finally{Time.captureFramerate=old;st.gameObject.SetActive(false);Object.Destroy(st.gameObject);h.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
