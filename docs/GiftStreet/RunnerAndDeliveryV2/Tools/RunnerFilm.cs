using UnityEngine;
using UnityEditor;
using Unity.Collections;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using SantaEndless.UI;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
using Process=System.Diagnostics.Process;
using ProcessStartInfo=System.Diagnostics.ProcessStartInfo;
public static class FURunnerFilm {
 static Key key;
 static void Input(){if(InputState.currentUpdateType==InputUpdateType.Dynamic&&Keyboard.current!=null)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));}
 public static Task<string> Before()=>Take("Before_Run_18_60",18,60);
 public static async Task<string> Six(){foreach(float s in new[]{7f,12.5f,18f})foreach(int f in new[]{30,60})await Take("Run_"+(s==12.5f?"12p5":s.ToString(System.Globalization.CultureInfo.InvariantCulture))+"_"+f,s,f);return "Six fresh native runs encoded";}
 static async Task<string> Take(string name,float speed,int fps){
  FU.Safe();await FU.Enter(speed);if(Screen.width!=720||Screen.height!=1280)throw new Exception("Portrait viewport required");
  var drive=(Func<Key>)Delegate.CreateDelegate(typeof(Func<Key>),typeof(FUPerformance).GetMethod("Drive",BindingFlags.Static|BindingFlags.NonPublic));
  string dir=FU.D+"Videos/";Directory.CreateDirectory(dir);string ff=File.ReadAllText("Temp/FullUpdate/Encoder.txt").Trim();string temp="Temp/FullUpdate/"+name;
  var proc=new ProcessStartInfo(ff,"-v error -y -f rawvideo -pixel_format rgb24 -video_size 720x1280 -framerate "+fps+" -i pipe:0 -an -vf vflip,scale=out_color_matrix=bt709,format=yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 18 -maxrate 3250k -bufsize 5000k -colorspace bt709 -color_trc bt709 -color_primaries bt709 "+temp+".mp4"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true};
  var tex=new Texture2D(720,1280,TextureFormat.RGB24,false);var buffer=new byte[720*1280*3];int old=Time.captureFramerate;bool wasMute=EditorUtility.audioMasterMute,sound=false;int frames=0,samples=0,dropped=0,previous=0,action=0;var keys=new List<string>();var a=D3GameAttribute.gameAttribute;var p=D3Controller.instace;var ui=FU.Find<SantaGameUI>();bool failed=false;double wall=Time.realtimeSinceStartupAsDouble;
  using(var process=Process.Start(proc))using(var pcm=File.Create(temp+".f32"))using(var csv=new StreamWriter(dir+name+".csv"))
  try{
   Time.captureFramerate=fps;sound=AudioRenderer.Start();if(!sound)throw new Exception("Native mixer capture unavailable");EditorUtility.audioMasterMute=false;InputSystem.onAfterUpdate+=Input;
   csv.WriteLine("output,unityFrame,seconds,speed,controllerSpeed,x,y,z,distance,state,phase,grounded,roll,key,life,pause,board,bike,jetpack,chaserCount");
   while(frames<fps*22){
    float t=frames/(float)fps;float[] when={.22f,.71f,1.18f,1.62f,1.82f,2.08f,2.74f,4.02f};Key[] which={Key.A,Key.D,Key.D,Key.A,Key.D,Key.A,Key.W,Key.S};
    key=t<2.34f?(action<6&&t>=when[action]?which[action++]:Key.None):drive();
    if(action==6&&t>=2.74f){key=Key.W;action++;}if(action==7&&t>=4.02f){key=Key.S;action++;}
    if(key!=Key.None)keys.Add(frames+":"+key);
    await Awaitable.EndOfFrameAsync();int now=Time.frameCount;if(now==previous){await FU.Frames(1);continue;}if(previous>0)dropped+=now-previous-1;previous=now;
    int ns=AudioRenderer.GetSampleCountForCaptureFrame();if(ns>=0)using(var data=new NativeArray<float>(ns*2,Allocator.Temp)){if(AudioRenderer.Render(data)){var b=data.Reinterpret<byte>(4).ToArray();pcm.Write(b,0,b.Length);samples+=ns;}}
    tex.ReadPixels(new Rect(0,0,720,1280),0,0,false);tex.GetRawTextureData<byte>().CopyTo(buffer);process.StandardInput.BaseStream.Write(buffer,0,buffer.Length);
    var pos=p.transform.position;var state=p.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
    csv.WriteLine(FormattableString.Invariant($"{frames},{now},{t:F6},{a.speed:F4},{p.speedMove:F4},{pos.x:F5},{pos.y:F5},{pos.z:F5},{a.distance:F4},{state.shortNameHash},{state.normalizedTime:F6},{p.characterController.isGrounded},{p.isRoll},{key},{a.life},{a.pause},{p.IsHoverboard},{p.isSprint},{p.IsSpecial},{Object.FindObjectsByType<D3EnemyController>().Length}"));frames++;
    if(a.life<=0||a.pause||!ui.gui.AutoRun){failed=true;break;}await FU.Frames(1);
   }
  }finally{key=Key.None;InputSystem.onAfterUpdate-=Input;if(Keyboard.current!=null)InputState.Change(Keyboard.current,new KeyboardState());Time.captureFramerate=old;if(sound){EditorUtility.audioMasterMute=wasMute;AudioRenderer.Stop();}Object.Destroy(tex);process.StandardInput.Close();if(!process.WaitForExit(30000)||process.ExitCode!=0)throw new Exception("Native video encoder failed");}
  var result=new{name,speed,fps,frames,dropped,seconds=frames/(double)fps,wall=Time.realtimeSinceStartupAsDouble-wall,samples,rate=AudioSettings.outputSampleRate,channels="Stereo",failed,keys,fixedCaptureClock=true,wasMute,restoredMute=EditorUtility.audioMasterMute==wasMute};FU.Save("Videos/"+name+".json",result);
  if(failed||frames<fps*20)throw new Exception("Uninterrupted 20s take not obtained: "+JsonConvert.SerializeObject(result));return name;
 }
}
