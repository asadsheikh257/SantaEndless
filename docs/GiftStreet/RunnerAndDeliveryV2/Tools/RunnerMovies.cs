using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using SantaEndless.UI;
using Object=UnityEngine.Object;
public static class FURunnerMovies {
 static Key key;
 static void Input(){if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));}
 public static async Task<string> Six(){foreach(float s in new[]{7f,12.5f,18f})foreach(int f in new[]{30,60})await Take("Run_"+(s==12.5f?"12p5":s.ToString(System.Globalization.CultureInfo.InvariantCulture))+"_"+f,s,f,22);return "Six fresh continuous native portrait runs recorded";}
 public static Task<string> Natural()=>Take("Natural_Acceleration_Chase_60",0,60,150);
 static async Task<string> Take(string name,float speed,int fps,int duration){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);await FU.Enter(speed);var drive=(Func<Key>)Delegate.CreateDelegate(typeof(Func<Key>),typeof(FUPerformance).GetMethod("Drive",BindingFlags.Static|BindingFlags.NonPublic));var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var ui=FU.Find<SantaGameUI>();var animator=p.GetComponent<Animator>();bool failed=false;int action=0;var keys=new List<string>();float maximum=a.speed;key=Key.None;InputSystem.onAfterUpdate+=Input;
  try{using(var csv=new StreamWriter(FU.D+"Videos/"+name+".csv"))using(var movie=new FUMovie(name,fps)){
   csv.WriteLine("output,unityFrame,seconds,speed,controllerSpeed,x,y,z,distance,state,phase,grounded,roll,key,life,pause,board,bike,jetpack,chaserCount,rawSha256");
   while(movie.Frames<fps*duration){float t=movie.Frames/(float)fps;float[] when={.22f,.71f,1.18f,1.62f,1.82f,2.08f,2.74f,4.02f};Key[] which={Key.A,Key.D,Key.D,Key.A,Key.D,Key.A,Key.W,Key.S};key=t<2.34f?(action<6&&t>=when[action]?which[action++]:Key.None):drive();if(action==6&&t>=2.74f){key=Key.W;action++;}if(action==7&&t>=4.02f){key=Key.S;action++;}if(key!=Key.None)keys.Add(movie.Frames+":"+key);
    await Awaitable.EndOfFrameAsync();if(!movie.Capture()){await FU.Frames(1);continue;}maximum=Mathf.Max(maximum,a.speed);var pos=p.transform.position;var state=animator.GetCurrentAnimatorStateInfo(0);csv.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/(double)fps:F6},{a.speed:F4},{p.speedMove:F4},{pos.x:F5},{pos.y:F5},{pos.z:F5},{a.distance:F4},{state.shortNameHash},{state.normalizedTime:F6},{p.characterController.isGrounded},{p.isRoll},{key},{a.life},{a.pause},{p.IsHoverboard},{p.isSprint},{p.IsSpecial},{Object.FindObjectsByType<D3EnemyController>().Length},{movie.RawHash}"));
    if(movie.Frames%120==0){csv.Flush();File.WriteAllText("Temp/FullUpdate/FilmStatus.txt",name+" "+movie.Seconds+"s actual speed "+a.speed);}
    if(a.life<=0||a.pause||!ui.gui.AutoRun){failed=true;break;}await FU.Frames(1);
   }
   movie.Save(new{requestedHold=speed,maximum,duration,failed,keys,route=ui.Route,camera="Existing approved rear gameplay camera",capture="No interpolation or duplicated output frames; actual frame count and raw hashes logged"});
   if(failed||movie.Frames<fps*duration||movie.Dropped!=0||(speed==0&&maximum<=7))throw new Exception("Continuous take or natural acceleration not obtained: "+name);
  }}finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());}
  return name;
 }
}
