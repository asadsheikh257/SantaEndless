using UnityEngine;
using UnityEditor;
using Unity.Collections;
using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using Process=System.Diagnostics.Process;
using ProcessStartInfo=System.Diagnostics.ProcessStartInfo;
public sealed class FUMovie : IDisposable {
 readonly string name,temp;
 readonly int old;
 readonly bool wasMute,sound;
 readonly Process process;
 readonly FileStream pcm;
 readonly Texture2D texture;
 readonly byte[] pixels;
 readonly SHA256 sha=SHA256.Create();
 readonly HashSet<string> hashes=new HashSet<string>();
 readonly double wall;
 int previous,samples;
 public readonly int Fps;
 public int Frames{get;private set;}
 public int Dropped{get;private set;}
 public string RawHash{get;private set;}
 public double Seconds=>Frames/(double)Fps;
 public FUMovie(string id,int fps){
  FU.Safe();if(Screen.width!=720||Screen.height!=1280||Time.captureFramerate!=0)throw new Exception("Fresh portrait capture clock required");name=id;Fps=fps;old=Time.captureFramerate;wasMute=EditorUtility.audioMasterMute;temp="Temp/SharedRunningQA/"+name;Directory.CreateDirectory(FU.D+"Videos");
  string ff=File.ReadAllText("Temp/SharedRunningQA/Encoder.txt").Trim();process=Process.Start(new ProcessStartInfo(ff,"-v error -y -f rawvideo -pixel_format rgb24 -video_size 720x1280 -framerate "+fps+" -i pipe:0 -an -vf vflip,scale=out_color_matrix=bt709,format=yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 19 -maxrate 2500k -bufsize 4000k -colorspace bt709 -color_trc bt709 -color_primaries bt709 "+temp+".mp4"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
  pcm=File.Create(temp+".f32");texture=new Texture2D(720,1280,TextureFormat.RGB24,false);pixels=new byte[720*1280*3];Time.captureFramerate=fps;wall=Time.realtimeSinceStartupAsDouble;sound=AudioRenderer.Start();if(!sound){Dispose();throw new Exception("Native mixer capture unavailable");}EditorUtility.audioMasterMute=false;
 }
 public bool Capture(){
  int frame=Time.frameCount;if(frame==previous)return false;if(previous>0)Dropped+=frame-previous-1;previous=frame;
  int count=AudioRenderer.GetSampleCountForCaptureFrame();if(count>=0)using(var data=new NativeArray<float>(count*2,Allocator.Temp)){if(AudioRenderer.Render(data)){byte[] bytes=data.Reinterpret<byte>(4).ToArray();pcm.Write(bytes,0,bytes.Length);samples+=count;}}
  texture.ReadPixels(new Rect(0,0,720,1280),0,0,false);texture.GetRawTextureData<byte>().CopyTo(pixels);
  RawHash="";if(Frames%Fps==0||Frames==30){RawHash=BitConverter.ToString(sha.ComputeHash(pixels)).Replace("-","").ToLowerInvariant();hashes.Add(RawHash);}
  process.StandardInput.BaseStream.Write(pixels,0,pixels.Length);Frames++;
  if(Frames==31)Photo(name+"-NativeFrame30.png");return true;
 }
 public void Photo(string filename){File.WriteAllBytes(FU.D+"Videos/"+filename,texture.EncodeToPNG());}
 public void Save(object observations){FU.Save("Videos/"+name+".json",new{name,fps=Fps,frames=Frames,dropped=Dropped,seconds=Seconds,wall=Time.realtimeSinceStartupAsDouble-wall,hashIntervalFrames=Fps,alsoHashFrame30=true,observedDistinctSampleHashes=hashes.Count,samples,rate=AudioSettings.outputSampleRate,channels="Stereo",wasMute,fixedCaptureClock=true,method="Native Unity backbuffer and offline mixer, one encoded frame per unique Unity frame. No interpolation or frame multiplication. Not a real-time performance test.",observations});}
 public void Dispose(){Time.captureFramerate=old;if(sound){EditorUtility.audioMasterMute=wasMute;AudioRenderer.Stop();}pcm?.Dispose();sha.Dispose();if(texture)UnityEngine.Object.Destroy(texture);if(process!=null){process.StandardInput.Close();if(!process.WaitForExit(30000)||process.ExitCode!=0)throw new Exception("Native encoder did not close cleanly");process.Dispose();}}
}



