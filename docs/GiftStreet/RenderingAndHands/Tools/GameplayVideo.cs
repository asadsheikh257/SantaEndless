using UnityEngine;
using UnityEditor;
using Unity.Collections;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
using Process=System.Diagnostics.Process;
using ProcessStartInfo=System.Diagnostics.ProcessStartInfo;
public static class RHGameplay {
 public static async Task<string> Record(){
  RHReview.Safe();await RHReview.Home();PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:10:10:0:0:1");D3GameData.SaveLife(30);
  var screen=RHReview.Find<SantaMainUI>();SantaFlow.Select("Infinity");UnityEngine.Random.InitState(12345);
  var ff=File.ReadAllText("Temp/GiftEncoder.txt").Trim();string name="Gameplay";int fps=30,frames=0,samples=0,previous=0,dropped=0;bool sound=false,mute=EditorUtility.audioMasterMute;int old=Time.captureFramerate;float begin=Time.realtimeSinceStartup;
  var tex=new Texture2D(720,1280,TextureFormat.RGB24,false);var buffer=new byte[720*1280*3];
  var info=new ProcessStartInfo(ff,"-v error -y -f rawvideo -pixel_format rgb24 -video_size 720x1280 -framerate 30 -i pipe:0 -an -vf vflip,scale=out_color_matrix=bt709,format=yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 18 -maxrate 3250k -bufsize 5000k -colorspace bt709 -color_trc bt709 -color_primaries bt709 Temp/Gameplay.mp4"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true};
  int runNumber=0;float pauseAt=-1;bool pauseDone=false,revived=false,retried=false,returned=false;string lastPanel="";float panelAge=0;var events=new System.Collections.Generic.List<object>();
  using(var trace=new StreamWriter(RHReview.D+name+".csv"))using(var pcm=File.Create("Temp/Gameplay.f32"))using(var process=Process.Start(info))
  try{
   Time.captureFramerate=fps;sound=AudioRenderer.Start();if(!sound)throw new Exception("Offline mixer");EditorUtility.audioMasterMute=false;trace.WriteLine("output,unityFrame,panel,distance,gameSpeed,pause,lives");screen.Command("play");
   while(frames<fps*90){
    await Awaitable.EndOfFrameAsync();int now=Time.frameCount;if(now==previous){await RHReview.Frames(1);continue;}if(previous>0)dropped+=now-previous-1;previous=now;
    int ns=AudioRenderer.GetSampleCountForCaptureFrame();if(ns>=0)using(var data=new NativeArray<float>(ns*2,Allocator.Temp)){if(AudioRenderer.Render(data)){var b=data.Reinterpret<byte>(4).ToArray();pcm.Write(b,0,b.Length);samples+=ns;}}
    tex.ReadPixels(new Rect(0,0,720,1280),0,0,false);tex.GetRawTextureData<byte>().CopyTo(buffer);process.StandardInput.BaseStream.Write(buffer,0,buffer.Length);
    var ui=RHReview.Find<SantaScreen>();var g=ui as SantaGameUI;var a=D3GameAttribute.gameAttribute;string panel=ui?.CurrentPanel??"Loading";panelAge=panel==lastPanel?panelAge+1f/fps:0;lastPanel=panel;
    trace.WriteLine(frames+","+now+","+panel+","+(a?a.distance:-1)+","+(a?a.speed:-1)+","+(a&&a.pause)+","+D3GameData.LoadLife());
    void Note(string e){events.Add(new{eventName=e,frame=frames,panel,distance=a?a.distance:-1,life=D3GameData.LoadLife()});}
    if(g&&g.Ready&&!SantaFlow.Busy){
     if(panel=="GameplayHUD"&&!g.gui.AutoRun&&g.readyPrompt.activeSelf){g.Command("start");runNumber++;Note("Start");}
     if(!pauseDone&&panel=="GameplayHUD"&&a.distance>15){g.Command("pause");pauseAt=frames/(float)fps;pauseDone=true;Note("Pause");}
     if(panel=="PausePanel"&&pauseAt>=0&&frames/(float)fps-pauseAt>1.2f){g.Command("resume");pauseAt=-1;Note("Resume");}
     if(panel=="ExistingFeedback"&&panelAge>.65f){g.Command("feedbackDone");Note("Acknowledge native feedback");}
     if(panel=="FailPanel"&&panelAge>.7f){if(!revived){g.Command("revive");revived=true;Note("Revive");}else if(!retried){g.Command("retry");retried=true;Note("Retry");}else{g.Command("home");returned=true;Note("Home");}}
     if(retried&&panel=="GameplayHUD"&&a.distance>45){g.Command("home");returned=true;Note("Home after retry smoke");}
    }
    frames++;if(returned&&ui is SantaMainUI&&!SantaFlow.Busy&&panelAge>1)break;
    await RHReview.Frames(1);
   }
  }finally{Time.captureFramerate=old;if(sound){EditorUtility.audioMasterMute=mute;AudioRenderer.Stop();}Object.Destroy(tex);process.StandardInput.Close();if(!process.WaitForExit(30000)||process.ExitCode!=0)throw new Exception("Encoder");}
  var result=new{frames,fps,dropped,seconds=frames/(float)fps,wall=Time.realtimeSinceStartup-begin,samples,rate=AudioSettings.outputSampleRate,channels="Stereo",revived,retried,returned,pauseDone,events};File.WriteAllText(RHReview.D+name+".json",JsonConvert.SerializeObject(result,Formatting.Indented));return JsonConvert.SerializeObject(result);
 }
}
