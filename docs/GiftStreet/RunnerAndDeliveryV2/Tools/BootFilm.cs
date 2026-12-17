using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using SantaEndlessRunner;
using System;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUBootFilm {
 public static async Task<string> Run(){foreach(float s in new[]{7f,12.5f,18f})await Take(s,false);await Take(18,true);return "Four close side inspection takes on actual gameplay road, without hiding world geometry";}
 static async Task Take(float speed,bool before){
  FU.Safe();await FU.Enter(speed);await FU.Resolution(720,1280);var p=D3Controller.instace;var ui=FU.Find<SantaGameUI>();var animator=p.GetComponent<D3AnimationManager>().m_Animator;var athlete=p.GetComponent<SantaAthleticRun>();var controller=animator.runtimeAnimatorController;
  if(before){athlete.enabled=false;animator.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller");animator.SetFloat("NormalRunCadence",D3AnimationManager.EvaluateNormalRunCadence(speed,7,18));animator.SetFloat("GroundedRunStride",p.GetComponent<D3AnimationManager>().normalRunStrideScale);animator.SetBool("AnimationGrounded",true);animator.Play("Rum",0,0);}
  var original=Camera.main;bool enabled=original.enabled,canvas=ui.canvas.enabled;original.enabled=false;ui.canvas.enabled=false;var camera=new GameObject("Temporary close side inspection").AddComponent<Camera>();camera.fieldOfView=65;camera.nearClipPlane=.03f;camera.farClipPlane=160;camera.clearFlags=original.clearFlags;camera.backgroundColor=original.backgroundColor;string name=(before?"Before":"After")+"_BootSide_"+(speed==12.5f?"12p5":speed.ToString(System.Globalization.CultureInfo.InvariantCulture))+"_60";
  try{await FU.Frames(12);using(var trace=new StreamWriter(FU.D+"Videos/"+name+".csv"))using(var movie=new FUMovie(name,60)){trace.WriteLine("output,unityFrame,seconds,speed,x,y,z,state,phase,rawSha256");while(movie.Frames<120){camera.transform.position=new Vector3(p.transform.position.x+2.2f,1.25f,p.transform.position.z+.05f);camera.transform.LookAt(new Vector3(p.transform.position.x,1.25f,p.transform.position.z));await Awaitable.EndOfFrameAsync();if(movie.Capture()){var pos=p.transform.position;var st=animator.GetCurrentAnimatorStateInfo(0);trace.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/60.0:F6},{D3GameAttribute.gameAttribute.speed:F4},{pos.x:F5},{pos.y:F5},{pos.z:F5},{st.shortNameHash},{st.normalizedTime:F6},{movie.RawHash}"));}await FU.Frames(1);}movie.Save(new{speed,before,diagnosticCameraOnly=true,productionCameraTransformUnchanged=true,purpose="Unobstructed straight support/flight cycles; close temporary camera avoids the outer-lane geometry that occludes parts of the longer diagnostic side films. No renderer is hidden."});if(movie.Dropped!=0)throw new Exception("Missing boot inspection frames");}}
  finally{if(camera)Object.Destroy(camera.gameObject);if(original)original.enabled=enabled;if(ui)ui.canvas.enabled=canvas;if(animator)animator.runtimeAnimatorController=controller;if(athlete)athlete.enabled=true;}
 }
}
