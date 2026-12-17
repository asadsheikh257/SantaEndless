using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
public static class FUFrozenTimings {
 public static async Task<string> Run(){
  FU.Safe();if(Time.captureFramerate!=0)throw new Exception("No fixed clock in timing check");await FU.Enter(18);await FU.Resolution(720,1280);await FU.Frames(90);var a=D3GameAttribute.gameAttribute;var animator=D3Controller.instace.GetComponent<D3AnimationManager>().m_Animator;int token=Shader.PropertyToID("_SantaRouteInstanceOffset");var meshes=UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(m=>m.gameObject.scene.IsValid()&&m.HasPropertyBlock()).Select(m=>{var block=new MaterialPropertyBlock();m.GetPropertyBlock(block);return new{mesh=m,block};}).Where(x=>x.block.HasFloat(token)).ToArray();float time=Time.timeScale,animation=animator.speed;bool paused=a.pause;var records=new List<object>();byte[] original=null;var frameFields=typeof(FrameTiming).GetFields();
  try{a.pause=true;Time.timeScale=0;animator.speed=0;int phase=0;foreach(bool opt in new[]{false,true,false}){
    foreach(var m in meshes)m.mesh.SetPropertyBlock(opt?m.block:null);await FU.Frames(60);var samples=new List<object>();var timings=new FrameTiming[1];
    for(int i=0;i<180;i++){FrameTimingManager.CaptureFrameTimings();await FU.Frames(1);uint count=FrameTimingManager.GetLatestTimings(1,timings);samples.Add(new{frame=Time.frameCount,wall=Time.realtimeSinceStartupAsDouble,draws=UnityStats.drawCalls,setpass=UnityStats.setPassCalls,triangles=UnityStats.triangles,count,timing=count>0?frameFields.ToDictionary(f=>f.Name,f=>f.GetValue(timings[0])):null});}
    await Awaitable.EndOfFrameAsync();var texture=ScreenCapture.CaptureScreenshotAsTexture();var bytes=texture.GetRawTextureData<byte>().ToArray();if(original==null)original=bytes;int changed=bytes.Length==original.Length?bytes.Where((v,i)=>v!=original[i]).Count():-1;UnityEngine.Object.Destroy(texture);records.Add(new{phase,optIn=opt,changedBytes=changed,samples});phase++;
   }FU.Save("Performance/FROZEN_NATIVE_TIMINGS.json",new{records,eligibleRenderers=meshes.Length,fields=frameFields.Select(f=>f.Name),method="Same frozen route, root, camera, animator and transforms; real-time Editor frames with fixed capture clock zero. Only task-owned zero-valued property blocks toggled false/true/false and restored. Native FrameTiming fields and timestamps exported without assuming CPU active-time support. This controlled submission check is separate from actual-running benchmarks."});
  }finally{foreach(var m in meshes)if(m.mesh)m.mesh.SetPropertyBlock(m.block);animator.speed=animation;a.pause=paused;Time.timeScale=time;await FU.Home();}return "Three frozen native timestamp/counter windows recorded without any source-asset change";
 }
}
