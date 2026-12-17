using UnityEngine;
using SantaEndless.Gifts;
using System;
using System.IO;
using Object=UnityEngine.Object;
public static class FUContactViews {
 public static void Save(GiftStage st,string stem){
  var parcel=st.packages[(int)WishList.At(st.CurrentHouse)];var target=parcel.transform.position;
  var offsets=new[]{new Vector3(-.70f,-.24f,-.45f),new Vector3(.72f,-.16f,-.49f),new Vector3(-.67f,.33f,-.76f),new Vector3(.67f,.33f,-.76f)};
  for(int i=0;i<offsets.Length;i++){
   var c=new GameObject("Diagnostic only").AddComponent<Camera>();c.enabled=false;c.nearClipPlane=.015f;c.farClipPlane=30;c.fieldOfView=48;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.2f,.3f,.4f);c.transform.position=target+offsets[i];c.transform.LookAt(target+Vector3.down*.04f);
   var rt=RenderTexture.GetTemporary(720,540,24);var prev=RenderTexture.active;
   try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var tex=new Texture2D(720,540,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,720,540),0,0);tex.Apply();Directory.CreateDirectory(Path.GetDirectoryName(FU.D+stem));File.WriteAllBytes(FU.D+stem+"-View"+i+".jpg",tex.EncodeToJPG(94));Object.Destroy(tex);}
   finally{c.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(c.gameObject);}
  }
  FU.Save(stem+".json",new{st.CurrentHouse,st.Elapsed,frame=Time.frameCount,inspection_cameras_only=true});
 }
}
