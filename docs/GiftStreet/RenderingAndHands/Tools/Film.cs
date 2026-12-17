using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;
using Object=UnityEngine.Object;
using System.Threading.Tasks;
using UnityEngine.Profiling;
using Unity.Profiling;
using Newtonsoft.Json;
using static UnityEngine.Mathf;
using Unity.Collections;
using System.Runtime.InteropServices;
using Process=System.Diagnostics.Process;
using ProcessStartInfo=System.Diagnostics.ProcessStartInfo;
public static class RHFilm {
 static string dir="docs/GiftStreet/RenderingAndHands/";
 static T Find<T>() where T:Object=>Object.FindAnyObjectByType<T>();
 static GiftHome home=>Find<GiftHome>();static SantaMainUI menu=>Find<SantaMainUI>();static SantaGameUI game=>Find<SantaGameUI>();
 static GiftStage stage=>Find<GiftStage>();static GiftProgress progress=>GiftWallet.Book.Read();
 static async Task Frames(int n){for(int i=0;i<n;i++)await Awaitable.NextFrameAsync();}
 static async Task Until(Func<bool> fn,float seconds=40){
    float end=Time.realtimeSinceStartup+seconds;
    while(!fn()){if(Time.realtimeSinceStartup>end)throw new Exception("Timeout at "+Find<SantaScreen>()?.CurrentPanel+" "+progress.Encode());await Awaitable.NextFrameAsync();}
 }
 static void Safe(){
   if(!Application.isPlaying||!GiftWallet.Ready||!File.Exists("Temp/StreetFixture.flag")||!File.Exists("Temp/GiftRestore.json"))
       throw new Exception("Requires isolated fixture with active permit");
 }
 static void Seed(int count,int done=0){
    Safe();int total=Enumerable.Range(0,count).Sum(k=>WishList.Cost(k))*4;
    PlayerPrefs.DeleteKey("Santa.GiftStreet.v1");
    if(count>0){
     new GiftRun().Result(GiftWallet.Book,"Infinity",total,true);
     for(int j=0;j<done;j++)if(!GiftWallet.Book.Confirm(j))throw new Exception("Resume seed");}
    if(progress.Purchased!=count||progress.Delivered!=done)throw new Exception("Fixture failed");PlayerPrefs.Save();
 }
 static async Task SendHome(){
   if(game){game.Command("home");await Until(()=>menu&&menu.Ready&&!SantaFlow.Busy);}
   else if(!menu)await Until(()=>menu&&menu.Ready&&!SantaFlow.Busy);
   await Frames(3);
 }
 static async Task Clear(){
    Safe();await SendHome();
    if(home.Showing)home.skip.onClick.Invoke();
    menu.Command("home");await Frames(5);
 }
 static async Task Deliver(int count,int first=0){
    await Clear();Seed(count,first);menu.Reveal();
    await Until(()=>stage&&home.Showing&&!home.loadingCover.activeSelf);await Frames(1);
 }
 static string F(float n)=>n.ToString("F4",System.Globalization.CultureInfo.InvariantCulture);
 static async Task<string> Take(string name,int fps,int houses,int done,bool fast)
 {
    Safe();await Clear();menu.Command("settings");menu.settings.music.value=.10f;menu.settings.sfx.value=.90f;menu.Command("settingsDone");Seed(houses,done);int w=Screen.width,h=Screen.height;
    if(w!=720||h!=1280)throw new Exception("Use the native 720x1280 view");
    string ff=File.ReadAllText("Temp/GiftEncoder.txt").Trim();
    string tmp="Temp/"+name;
    var start=new ProcessStartInfo(ff,"-v error -y -f rawvideo -pixel_format rgb24 -video_size 720x1280 -framerate "+fps+" -i pipe:0 -an -vf vflip,scale=out_color_matrix=bt709,format=yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 18 -maxrate 3250k -bufsize 5000k -colorspace bt709 -color_trc bt709 -color_primaries bt709 "+tmp+".mp4"){
      UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true};
    int samples=0,frames=0,dropped=0,previous=0;int j=0;float begin=0;
    int[] knock=new int[10];int[] views=new int[10];int[] pics=new int[10];
    var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
    var buffer=new byte[w*h*3];bool switched=false;int switchIndex=0;var switches=new List<object>();
    var old=Time.captureFramerate;bool sound=false;bool wasMuted=EditorUtility.audioMasterMute;
    using(var trace=new StreamWriter(dir+name+".csv"))
    using(var skin=new StreamWriter(dir+name+"Skin.csv"))
    using(var audio=new FileStream(tmp+".f32",FileMode.Create,FileAccess.Write))
    using(var process=Process.Start(start)){
    try{
     Time.captureFramerate=fps;
     trace.WriteLine("output,unityFrame,wallSeconds,unscaledDelta,door,elapsed,shot,santaL,santaR,guestL,guestR,knock,hingeDegrees,hingeClearance,screenXmin,screenXmax,feet,activeListeners");
     menu.Reveal();
     await Until(()=>stage&&home.Showing&&!home.loadingCover.activeSelf);
     var st=stage;var doors=st.doors;var listener=st.listener;var santa=st.santa;
     var cam=st.output;
     var profiles=JsonConvert.DeserializeObject<Dictionary<int,float[]>>(File.ReadAllText(dir+"TorsoProfiles.json")).ToDictionary(p=>p.Key,p=>new Vector3(p.Value[0],p.Value[1],p.Value[2]));
     using var audit=new SantaEndless.LocalReview.StreetTrace(st,skin,profiles,RHFit.Body);
     using var fist=new RHKnockAudit(st,dir+name+"Knock.csv");
     int[] phaseIndex=new int[10];
     if(fast){home.speed.onClick.Invoke();switched=true;}
     // Only change the Editor flag after the offline renderer has taken the mix.
     // No device or operating-system volume changes.
     sound=AudioRenderer.Start();
     if(!sound)throw new InvalidOperationException("Offline renderer unavailable");
     EditorUtility.audioMasterMute=false;
     begin=Time.realtimeSinceStartup;
     while(home&&home.Showing&&frames<fps*245){
       await Awaitable.EndOfFrameAsync();
       if(!st||!home.Showing)break;
       int frame=Time.frameCount;
       if(frame==previous){await Awaitable.NextFrameAsync();continue;}
       if(previous>0)dropped+=frame-previous-1;
       previous=frame;
       if(sound){
         int ns=AudioRenderer.GetSampleCountForCaptureFrame();
         if(ns>=0){using(var data=new NativeArray<float>(ns*2,Allocator.Temp)){
           if(AudioRenderer.Render(data)){var b=data.Reinterpret<byte>(4).ToArray();audio.Write(b,0,b.Length);samples+=ns;}}}
       }
       tex.ReadPixels(new Rect(0,0,w,h),0,0,false);tex.GetRawTextureData<byte>().CopyTo(buffer);
       process.StandardInput.BaseStream.Write(buffer,0,buffer.Length);
       int id=st.CurrentHouse;float t=st.Elapsed;
       if(name=="Switches60"&&!st.Parade){float[] markers={5.3f,6.3f,6.85f,7.2f};if(switchIndex<markers.Length&&t>=markers[switchIndex]){home.speed.onClick.Invoke();switches.Add(new{frame=frames,time=t,label=home.speedLabel.text});switchIndex++;}}
       audit.Frame(frames);
       fist.Frame(frames);
       if(!st.Parade) {
        float[] times={-1f,.73f,1.05f,1.30f,2.1f,5.7f,6.3f,6.87f,8.6f,9.2f,10f,11.6f,12.6f};
        int ix=phaseIndex[id];
        if(ix<times.Length&&t>=times[ix]) {RHFit.Inspect(st,dir+"Inspections/"+name+"/House"+(id+1)+"-Phase"+ix);phaseIndex[id]++;}
       }
       string row=frames+","+frame+","+F(Time.realtimeSinceStartup-begin)+","+F(Time.unscaledDeltaTime)+","+id+","+F(t)+",";
       if(!st.Parade){
         var door=doors[id];var guest=st.residents[door.resident];var pkg=st.packages[(int)WishList.At(id)];
         Vector3 Bone(GiftActor ac,HumanBodyBones b)=>ac.Rig.GetBoneTransform(b).position;
         float Dist(Vector3 a,Transform b)=>Vector3.Distance(a,b.position);
         Vector3 sl=Bone(santa,HumanBodyBones.LeftHand),sr=Bone(santa,HumanBodyBones.RightHand),gl=Bone(guest,HumanBodyBones.LeftHand),gr=Bone(guest,HumanBodyBones.RightHand);
         var a=cam.WorldToViewportPoint(Bone(santa,HumanBodyBones.Head));var b=cam.WorldToViewportPoint(Bone(guest,HumanBodyBones.Head));
         var local=door.hinge.InverseTransformPoint(guest.transform.position);
         float clearance=Vector3.Distance(V(local.x,0,local.z),V(Mathf.Clamp(local.x,0,1.126f),0,0))-.34f;
         var shot=Array.FindIndex(door.views,g=>g.activeSelf);views[id]|=1<<shot;
         row+=shot+","+F(Dist(sl,pkg.santaLeft))+","+F(Dist(sr,pkg.santaRight))+","+F(Dist(gl,pkg.residentLeft))+","+F(Dist(gr,pkg.residentRight))+","+F(Dist(sr,door.knockWrist))+","+F(Mathf.DeltaAngle(0,door.hinge.localEulerAngles.y))+","+F(clearance)+","+F(Min(a.x,b.x))+","+F(Max(a.x,b.x))+","+F(Min(Bone(santa,HumanBodyBones.LeftToes).y,Bone(santa,HumanBodyBones.RightToes).y))+","+(listener.isActiveAndEnabled?1:0);
         if(t>6.38f&&pics[id]==0){pics[id]++;File.WriteAllBytes(dir+name+"-"+(id+1)+".jpg",tex.EncodeToJPG(95));}
         if(fast&&!switched&&t>=.81f){home.speed.onClick.Invoke();switched=true;}
       }else{
         row+="5";if(t>3&&j++==0)File.WriteAllBytes(dir+name+"-Finale.jpg",tex.EncodeToJPG(95));
       }
       trace.WriteLine(row);frames++;
       if(frames%90==0){trace.Flush();File.WriteAllText("Temp/FilmStatus.txt",row);}
       await Awaitable.NextFrameAsync();
     }
    }finally{
      Time.captureFramerate=old;
      if(sound){EditorUtility.audioMasterMute=wasMuted;AudioRenderer.Stop();}
      Object.Destroy(tex);
      process.StandardInput.Close();
      if(!process.WaitForExit(30000)||process.ExitCode!=0)throw new Exception("Encoder did not close");
    }}
    float wall=Time.realtimeSinceStartup-begin;
    var result=new{wasMuted,restored=EditorUtility.audioMasterMute==wasMuted,frames,fps,dropped,seconds=frames/(float)fps,wall,samples,rate=AudioSettings.outputSampleRate,channels=AudioSettings.speakerMode.ToString(),views,state=progress.Encode(),panel=menu.CurrentPanel,switches};
    File.WriteAllText(dir+name+".json",JsonConvert.SerializeObject(result,Formatting.Indented));
    return JsonConvert.SerializeObject(result);
 }
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 public static Task<string> Street()=>Take("TenHomes",30,10,0,false);
 public static Task<string> Close()=>Take("Visit60",60,1,0,false);
 public static Task<string> TwoX()=>Take("TenHomes2x",30,10,0,true);
 public static Task<string> Resume()=>Take("Resume2x",30,8,7,true);
 public static Task<string> Switches()=>Take("Switches60",60,1,0,false);
}
