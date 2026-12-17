using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SantaEndless.UI;
using Object=UnityEngine.Object;
public static class FUBakeConsistency {
 public static async Task<string> Run(){FU.Safe();await FU.Enter(18);await FU.Frames(40);var p=D3Controller.instace;var skin=p.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(r=>r.sharedMesh.vertexCount).First();var a=D3GameAttribute.gameAttribute;bool pause=a.pause;float scale=Time.timeScale;var animator=p.GetComponent<Animator>();bool anim=animator.enabled;int layer=skin.gameObject.layer;var cam=new GameObject("Temporary bake validation",typeof(Camera)).GetComponent<Camera>();cam.enabled=false;cam.cullingMask=1<<31;cam.fieldOfView=43;cam.nearClipPlane=.02f;cam.farClipPlane=30;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.04f,.06f,.1f);cam.transform.position=p.transform.position+new Vector3(2.4f,1.1f,2.5f);cam.transform.LookAt(p.transform.position+Vector3.up*.82f);var rt=new RenderTexture(720,720,24);cam.targetTexture=rt;var tex=new Texture2D(720,720,TextureFormat.RGB24,false);var previous=RenderTexture.active;var rawFalse=new Mesh();var rawTrue=new Mesh();GameObject baked=null;
  try{a.pause=true;Time.timeScale=0;animator.enabled=false;skin.gameObject.layer=31;await FU.Frames(2);await Awaitable.EndOfFrameAsync();skin.BakeMesh(rawFalse,false);skin.BakeMesh(rawTrue,true);
   void Capture(string name){cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,720,720),0,0);tex.Apply();Directory.CreateDirectory(FU.D+"Gait/BakeValidation");File.WriteAllBytes(FU.D+"Gait/BakeValidation/"+name+".png",tex.EncodeToPNG());}
   Capture("OriginalSkinned");skin.enabled=false;baked=new GameObject("Temporary baked comparison",typeof(MeshFilter),typeof(MeshRenderer));baked.layer=31;baked.GetComponent<MeshRenderer>().sharedMaterials=skin.sharedMaterials;
   foreach(bool useScale in new[]{false,true})foreach(bool fullMatrix in new[]{false,true}){var tr=baked.transform;if(fullMatrix){tr.SetParent(skin.transform.parent,false);tr.localPosition=skin.transform.localPosition;tr.localRotation=skin.transform.localRotation;tr.localScale=skin.transform.localScale;}else{tr.SetParent(null);tr.SetPositionAndRotation(skin.transform.position,skin.transform.rotation);tr.localScale=Vector3.one;}baked.GetComponent<MeshFilter>().sharedMesh=useScale?rawTrue:rawFalse;Capture("Bake"+useScale+"_FullMatrix"+fullMatrix);}
   FU.Save("Gait/BakeValidation/TRANSFORMS.json",new{local=skin.transform.localScale.ToString("F6"),lossy=skin.transform.lossyScale.ToString("F6"),original=skin.bounds.ToString("F6"),bakeFalse=rawFalse.bounds.ToString("F6"),bakeTrue=rawTrue.bounds.ToString("F6"),note="Unmodified native SkinnedMeshRenderer versus baked MeshRenderer, identical camera/materials/pose. Establish the correct world transform before contact/drift claims."});return "Native skinned/baked transform consistency captures saved";
  }finally{skin.enabled=true;skin.gameObject.layer=layer;animator.enabled=anim;a.pause=pause;Time.timeScale=scale;RenderTexture.active=previous;cam.targetTexture=null;rt.Release();Object.Destroy(rt);Object.Destroy(tex);Object.Destroy(rawFalse);Object.Destroy(rawTrue);if(baked)Object.Destroy(baked);Object.Destroy(cam.gameObject);}
 }
}
