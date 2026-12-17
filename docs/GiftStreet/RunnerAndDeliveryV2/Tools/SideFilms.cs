using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SantaEndless.UI;
using SantaEndlessRunner;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUSideFilms {
 static Key key;
 static void Input(){if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));}
 public static async Task<string> Run(){foreach(float s in new[]{7f,12.5f,18f})await Take(s,false);await Take(18,true);return "Native side-view motion, plus matched protected-controller comparison at 18, recorded";}
 static async Task Take(float speed,bool before){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);await FU.Enter(speed);var p=D3Controller.instace;var ui=FU.Find<SantaGameUI>();var a=D3GameAttribute.gameAttribute;var animator=p.GetComponent<D3AnimationManager>().m_Animator;var athlete=p.GetComponent<SantaAthleticRun>();var controller=animator.runtimeAnimatorController;
  if(before){athlete.enabled=false;animator.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller");animator.SetFloat("NormalRunCadence",D3AnimationManager.EvaluateNormalRunCadence(speed,7,18));animator.SetFloat("GroundedRunStride",p.GetComponent<D3AnimationManager>().normalRunStrideScale);animator.SetBool("AnimationGrounded",true);animator.Play("Rum",0,0);}
  var original=Camera.main;bool enabled=original.enabled,canvas=ui.canvas.enabled;original.enabled=false;ui.canvas.enabled=false;var camera=new GameObject("Temporary side-view inspection").AddComponent<Camera>();camera.fieldOfView=48;camera.nearClipPlane=.03f;camera.farClipPlane=160;camera.clearFlags=original.clearFlags;camera.backgroundColor=original.backgroundColor;string name=(before?"Before":"After")+"_Side_"+(speed==12.5f?"12p5":speed.ToString(System.Globalization.CultureInfo.InvariantCulture))+"_60";var drive=(Func<Key>)Delegate.CreateDelegate(typeof(Func<Key>),typeof(FUPerformance).GetMethod("Drive",BindingFlags.Static|BindingFlags.NonPublic));InputSystem.onAfterUpdate+=Input;
  try{using(var trace=new StreamWriter(FU.D+"Videos/"+name+".csv"))using(var movie=new FUMovie(name,60)){trace.WriteLine("output,unityFrame,seconds,speed,x,y,z,state,phase,rawSha256");int action=0;while(movie.Frames<480){float t=movie.Frames/60f;float[] times={.22f,.71f,1.18f,1.62f,1.82f,2.08f,2.74f,4.02f};Key[] actions={Key.A,Key.D,Key.D,Key.A,Key.D,Key.A,Key.W,Key.S};key=t<2.34f?(action<6&&t>=times[action]?actions[action++]:Key.None):drive();if(action==6&&t>=2.74f){key=Key.W;action++;}if(action==7&&t>=4.02f){key=Key.S;action++;}camera.transform.position=new Vector3(p.transform.position.x+4.5f,1.5f,p.transform.position.z+.1f);camera.transform.LookAt(new Vector3(p.transform.position.x,1.5f,p.transform.position.z));await Awaitable.EndOfFrameAsync();if(movie.Capture()){var pos=p.transform.position;var st=animator.GetCurrentAnimatorStateInfo(0);trace.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/60.0:F6},{a.speed:F4},{pos.x:F5},{pos.y:F5},{pos.z:F5},{st.shortNameHash},{st.normalizedTime:F6},{movie.RawHash}"));}if(a.life<=0)throw new Exception("Diagnostic take ended in failure");await FU.Frames(1);}movie.Save(new{speed,before,diagnosticCameraOnly=true,productionCameraTransformUnchanged=true,method="Temporary side camera, UI hidden only for inspection; controller, collisions, input and world preserved. Restored in finally."});if(movie.Dropped!=0)throw new Exception("Missing side-view frames");}}
  finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());if(camera)Object.Destroy(camera.gameObject);if(original)original.enabled=enabled;if(ui)ui.canvas.enabled=canvas;if(animator)animator.runtimeAnimatorController=controller;if(athlete)athlete.enabled=true;}
 }
}
