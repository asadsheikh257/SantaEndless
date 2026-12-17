using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine.Rendering;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUFirstPlay {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();if(!home.Bound||!GiftWallet.Ready)throw new Exception("Saved front end or local stage unready");await FU.Frames(600);if(home.Showing||ui.CurrentPanel!="HomePanel")throw new Exception("Home auto-dispatched");await FU.Shot("After/Home.png");home.Open();await FU.Shot("After/Progress720.png");await FU.Resolution(768,1024);await FU.Shot("After/Progress768.png");await FU.Resolution(1080,2400);await FU.Shot("After/Progress1080.png");home.Later();await FU.Resolution(720,1280);
  await FU.Enter(18);await FU.Frames(90);var a=D3GameAttribute.gameAttribute;var animator=D3Controller.instace.GetComponent<Animator>();var particles=Object.FindObjectsByType<ParticleSystem>().Where(p=>p.isPlaying).ToArray();foreach(var p in particles)p.Pause();bool paused=a.pause;float scale=Time.timeScale;bool batch=GraphicsSettings.useScriptableRenderPipelineBatching;var anims=Object.FindObjectsByType<Animator>().Where(x=>x.enabled).ToArray();
  try{a.pause=true;Time.timeScale=0;foreach(var x in anims)x.enabled=false;await FU.Frames(10);var results=new List<object>();byte[] first=null;
   foreach(bool enabled in new[]{true,false,true}){GraphicsSettings.useScriptableRenderPipelineBatching=enabled;await FU.Frames(15);var draws=new List<int>();var tris=new List<int>();for(int i=0;i<60;i++){await FU.Frames(1);draws.Add(UnityStats.drawCalls);tris.Add(UnityStats.triangles);}await Awaitable.EndOfFrameAsync();var t=ScreenCapture.CaptureScreenshotAsTexture();var pixels=t.GetRawTextureData<byte>().ToArray();File.WriteAllBytes(FU.D+"After/Batcher"+enabled+".png",t.EncodeToPNG());Object.Destroy(t);int delta=first==null?0:pixels.Zip(first,(x,y)=>x==y?0:1).Sum();first=first??pixels;results.Add(new{enabled,draws=draws.Average(),triangles=tris.Average(),changedBytes=delta});}
   FU.Save("Performance/SRPBatcherTrial.json",new{results,restores=batch,activeRendererMaterials=Object.FindObjectsByType<MeshRenderer>().Where(r=>r.isVisible&&r.gameObject.scene.IsValid()).SelectMany(r=>r.sharedMaterials).Where(m=>m).GroupBy(m=>m.shader.name+" / instancing="+m.enableInstancing).Select(g=>new{g.Key,count=g.Count()})});
  }finally{GraphicsSettings.useScriptableRenderPipelineBatching=batch;Time.timeScale=scale;a.pause=paused;foreach(var x in anims)if(x)x.enabled=true;foreach(var p in particles)if(p)p.Play();}
  await FU.Home();return "Saved manual entry and three UI sizes checked; frozen temporary batching A/B restored";
 }
}
