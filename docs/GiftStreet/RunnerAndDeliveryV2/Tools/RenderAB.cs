using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditorInternal;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FURenderAB {
 public static async Task<string> Run(){
  FU.Safe();await FU.Enter(18);await FU.Frames(90);var a=D3GameAttribute.gameAttribute;bool pause=a.pause;float scale=Time.timeScale;const string include="Assets/Runner/Shaders/SantaCurvedURP.hlsl";string final=File.ReadAllText(include),original=File.ReadAllText("Temp/FullUpdate/OriginalCurvedURP.hlsl");var animators=Object.FindObjectsByType<Animator>().Where(x=>x.enabled).ToArray();var particles=Object.FindObjectsByType<ParticleSystem>().Where(x=>x.isPlaying).ToArray();var meshes=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(r=>r.gameObject.scene.IsValid()).ToArray();var blocks=new Dictionary<MeshRenderer,MaterialPropertyBlock>();foreach(var r in meshes){var b=new MaterialPropertyBlock();r.GetPropertyBlock(b);blocks.Add(r,b);}var rows=new List<object>();byte[] reference=null;
  try{a.pause=true;Time.timeScale=0;foreach(var p in particles)p.Pause();foreach(var an in animators)an.enabled=false;
   foreach(int variant in new[]{0,1,2}){bool after=variant>0;bool optIn=variant==1;
    File.WriteAllText(include,after?final:original);AssetDatabase.ImportAsset(include,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
    foreach(var r in meshes)if(r&&blocks[r].HasFloat(Shader.PropertyToID("_SantaRouteInstanceOffset")))r.SetPropertyBlock(optIn?blocks[r]:null);await FU.Frames(120);await Awaitable.EndOfFrameAsync();
    var draws=new List<int>();var tris=new List<int>();var passes=new List<int>();for(int i=0;i<60;i++){await FU.Frames(1);draws.Add(UnityStats.drawCalls);tris.Add(UnityStats.triangles);passes.Add(UnityStats.setPassCalls);}await Awaitable.EndOfFrameAsync();var t=ScreenCapture.CaptureScreenshotAsTexture();byte[] rgba=t.GetRawTextureData<byte>().ToArray();int changed=reference==null?0:rgba.Zip(reference,(x,y)=>x==y?0:1).Sum();File.WriteAllBytes(FU.D+"After/Instancing"+(after?optIn?"After":"NoBlocks":"Before")+".png",t.EncodeToPNG());Object.Destroy(t);reference=reference??rgba;rows.Add(new{after,optIn,meanDraws=draws.Average(),triangles=tris.Average(),setPass=passes.Average(),changedBytes=changed,GraphicsSettings.useScriptableRenderPipelineBatching,width=Screen.width,height=Screen.height,quality=QualitySettings.names[QualitySettings.GetQualityLevel()],source=after?"Final route instancing opt-in":"Protected baseline include and original empty per-renderer blocks"});
   }FU.Save("Performance/InstancingNativeAB.json",new{rows,method="Same frozen production frame, camera, transforms, LOD, material bytes and native readback. Old/new shared include compiled in place; final source restored in finally. Not a timing benchmark."});return "Frozen baseline/final shader-instancing A/B captured";
  }finally{if(File.ReadAllText(include)!=final){File.WriteAllText(include,final);AssetDatabase.ImportAsset(include,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);}foreach(var r in meshes)if(r)r.SetPropertyBlock(blocks[r]);a.pause=pause;Time.timeScale=scale;foreach(var an in animators)if(an)an.enabled=true;foreach(var p in particles)if(p)p.Play();}
 }
}
