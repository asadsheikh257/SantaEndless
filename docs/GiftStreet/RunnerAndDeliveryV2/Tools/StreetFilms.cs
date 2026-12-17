using UnityEngine;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUStreetFilms {
 static async Task RecordFrames(FUMovie movie,int count,StreamWriter trace,string phase){for(int i=0;i<count;i++){await Awaitable.EndOfFrameAsync();if(movie.Capture())trace.WriteLine((movie.Frames-1)+","+Time.frameCount+","+((movie.Frames-1)/(double)movie.Fps).ToString("F6",System.Globalization.CultureInfo.InvariantCulture)+",-1,0,"+phase+",0,0,0,0,0,0,"+movie.RawHash);await FU.Frames(1);}}
 public static async Task<string> Tours(){foreach(int street in new[]{0,1})foreach(bool fast in new[]{false,true})await Take(street,fast,false);return "Four fresh complete ten-home tours recorded at 1x and 2x";}
 public static Task<string> Focus()=>Take(0,false,true);
 public static Task<string> FirstNormal()=>Take(0,false,false);
 public static Task<string> FirstFast()=>Take(0,true,false);
 public static Task<string> SecondNormal()=>Take(1,false,false);
 public static Task<string> SecondFast()=>Take(1,true,false);
 static async Task<string> Take(int street,bool fast,bool focus){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);FUProfile.Full(street,focus?6:0);var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Refresh();ui.Command("settings");ui.settings.music.value=.10f;ui.settings.sfx.value=.35f;ui.Command("settingsDone");
  string name=focus?"House7_Contact_60":(street==0?"GiftStreet":"LanternLane")+(fast?"_2x":"_1x");int fps=focus?60:30;var seen=new bool[10];var shotMasks=new int[10];var phases=new int[10];int switchIndex=0;var switches=new List<object>();float[] inspect={-1f,.69f,.91f,1.15f,3.67f,5.6f,6.35f,6.85f,7.35f,8.85f,10.1f,11.5f,12.5f};GiftStage stage=null;
  using(var trace=new StreamWriter(FU.D+"Videos/"+name+".csv"))
  using(var contacts=new StreamWriter(FU.D+(focus?"After/House7Contact.csv":"After/"+name+"-CONTACT.csv")))
  using(var movie=new FUMovie(name,fps)){
   trace.WriteLine("output,unityFrame,seconds,house,visitSeconds,phase,shot,delivered,lit,knuckleGap,listenerCount,cameraCount,rawSha256");contacts.WriteLine(FUContact.Header);
   await RecordFrames(movie,fps*3,trace,"pending-Home-idle");if(home.Showing)throw new Exception("Pending gifts auto-started");home.Open();await RecordFrames(movie,fps*2,trace,"progress-before-Send");home.Later();await RecordFrames(movie,fps*2,trace,"Later-Home");home.Open();await RecordFrames(movie,fps,trace,"explicit-Send-next");home.send.onClick.Invoke();
   bool toggled=false;int finalHomeFrames=0;
   while(movie.Seconds<300){
    await Awaitable.EndOfFrameAsync();if(!movie.Capture()){await FU.Frames(1);continue;}stage=Object.FindAnyObjectByType<GiftStage>();
    if(stage&&home.Showing&&!home.loadingCover.activeSelf){
     if(fast&&!toggled){home.speed.onClick.Invoke();toggled=true;}
     int h=stage.CurrentHouse;float t=stage.Elapsed;int shot=5;float gap=0;int lit=stage.doors.Count(d=>d.festive.activeSelf);
     if(!stage.Parade){seen[h]=true;var door=stage.doors[h];shot=Array.FindIndex(door.views,g=>g.activeSelf);if(shot>=0)shotMasks[h]|=1<<shot;gap=Vector3.Distance(stage.santa.rightStrikePad.position,door.knockWrist.position);
      if(phases[h]<inspect.Length&&t>=inspect[phases[h]]){string label=name+"-H"+(h+1)+"-P"+phases[h];FUContact.Measure(stage,contacts,label,stage.streetId);if(h==6||phases[h]==6)FUContactViews.Save(stage,"After/Contacts/"+label);phases[h]++;}
      if(t>=6.35f&&t<6.35f+(focus?2f:1f)/fps*(fast?2:1))movie.Photo(name+"-H"+(h+1)+"-Handoff.png");
      if(focus){float[] markers={5.3f,6.3f,6.85f,7.2f};if(switchIndex<markers.Length&&t>=markers[switchIndex]){home.speed.onClick.Invoke();switches.Add(new{frame=movie.Frames,visit=t,label=home.speedLabel.text});switchIndex++;}}
     }else if(t>2&&t<2+(fast?2f:1f)/fps)movie.Photo(name+"-Finale.png");
     trace.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/(double)fps:F6},{h+1},{t:F6},{(stage.Parade?"celebration":"delivery")},{shot},{GiftWallet.Book.ReadStreet(stage.streetId).Delivered},{lit},{gap:F6},{Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled)},{Camera.allCameras.Length},{movie.RawHash}"));
    }else{
     trace.WriteLine(FormattableString.Invariant($"{movie.Frames-1},{Time.frameCount},{(movie.Frames-1)/(double)fps:F6},-1,0,{ui.CurrentPanel},0,0,0,0,{Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled)},{Camera.allCameras.Length},{movie.RawHash}"));
     if(!home.Showing&&movie.Seconds>8){finalHomeFrames++;if(finalHomeFrames>=fps*2)break;}
    }
    if(movie.Frames%90==0){trace.Flush();File.WriteAllText("Temp/FullUpdate/FilmStatus.txt",name+" "+movie.Seconds+"s house "+(stage?stage.CurrentHouse+1:-1));}await FU.Frames(1);
   }
   if(!focus&&street==0&&!home.Showing){home.Open();await RecordFrames(movie,fps*2,trace,"Lantern-Lane-unlocked");movie.Photo(name+"-Unlock.png");home.Later();await RecordFrames(movie,fps,trace,"final-Home");}
   var p=GiftWallet.Book.ReadStreet(WishList.Street(street).Id);movie.Save(new{street=WishList.Street(street).Id,rate=fast?2:1,focus,seen,shotMasks,phases,switches,state=p.Encode(),completed=p.FinaleSeen,home=ui.CurrentPanel,profile="Isolated paid queue; actual production stage and persistence callbacks perform every delivery"});
   if(movie.Dropped!=0||home.Showing||ui.CurrentPanel!="HomePanel"||GiftWallet.PresentationFailed||(!focus&&(!p.FinaleSeen||seen.Any(x=>!x)||shotMasks.Any(x=>x!=31)))||(focus&&(!seen[6]||shotMasks[6]!=31||phases[6]!=inspect.Length)))throw new Exception("Tour coverage or capture failed: "+name);
  }return name;
 }
}
