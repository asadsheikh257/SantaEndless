using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using Object=UnityEngine.Object;
public static partial class RunnerQA {
 static async Task<object> JumpProbe(string label,string expected,bool pause=false){
  await FU.Until(()=>P&&P.characterController.isGrounded&&StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
  var root=P.transform.position;float start=Time.time,minUp=1,maxHeight=0,minMesh=999,minGroundMesh=999,firstGroundLow=999,groundPhase=0,groundTime=0,phaseMax=0;bool air=false,seen=false;int frameCount=0,photo=0;
  var player=P;var skin=Skin();var mesh=new Mesh();var vertices=new List<Vector3>(skin.sharedMesh.vertexCount);var rows=new List<object>();
  key=Key.W;
  await FU.Frames(2);
  try{
   while(Time.time-start<3){
    await Awaitable.EndOfFrameAsync();key=Key.None;if(A.life<=0||P!=player)throw new Exception("Jump lost player");
    var st=Anim.GetCurrentAnimatorStateInfo(0);
    string state=StateName(Anim),next=NextName(Anim);bool grounded=P.characterController.isGrounded;air|=!grounded;
    bool active=state==expected||next==expected;seen|=active;
    float phase=state==expected?st.normalizedTime:next==expected?Anim.GetNextAnimatorStateInfo(0).normalizedTime:0;
    float bodyUp=BodyUp.y;minUp=Mathf.Min(minUp,bodyUp);phaseMax=Mathf.Max(phaseMax,phase);
    maxHeight=Mathf.Max(maxHeight,P.transform.position.y-root.y);
    skin.BakeMesh(mesh,true);mesh.GetVertices(vertices);var mat=skin.transform.localToWorldMatrix;float low=vertices.Min(v=>mat.MultiplyPoint3x4(v).y);
    if(!grounded)minMesh=Mathf.Min(minMesh,low);
    else if(air){
     minGroundMesh=Mathf.Min(minGroundMesh,low);
     if(firstGroundLow==999){
      firstGroundLow=low;groundPhase=phase;groundTime=Time.time-start;
      View("Jumps/"+label+"-Touchdown-side");View("Jumps/"+label+"-Touchdown-front",true);
     }
    }
    rows.Add(new{f=Time.frameCount,t=Time.time-start,phase,state,next,grounded,bodyUp,y=P.transform.position.y,rootZ=P.transform.position.z-root.z,low,yaw=Yaw()});
    if(active&&photo<6&&phase>=photo*.17f){View("Jumps/"+label+"-"+photo+"-side");if(photo==1||photo==3||photo==5)View("Jumps/"+label+"-"+photo+"-front",true);photo++;}
    if(pause&&active&&phase>.36f&&phase<.62f){
     pause=false;await FU.Frames(1);await Press(Key.Escape);await FU.Until(()=>Panel=="PausePanel");
     var pos=P.transform.position;float time=Anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
     await FU.Frames(30);Is(Vector3.Distance(pos,P.transform.position)<.001f&&Mathf.Abs(time-Anim.GetCurrentAnimatorStateInfo(0).normalizedTime)<.001f,"Actual flip pause preserves root and phase");
     await Press(Key.Escape);await FU.Until(()=>Panel=="GameplayHUD");
    }
    frameCount++;
    if(air&&grounded&&state=="Rum"&&!Anim.IsInTransition(0)){View("Jumps/"+label+"-Recovered-side");break;}
    await FU.Frames(1);
   }
  }finally{Object.Destroy(mesh);key=Key.None;}
  var result=new{label,expected,seen,air,grounded=P.characterController.isGrounded,landed=StateName(Anim),maxHeight,minUp,minMesh,minGroundMesh,firstGroundLow,groundPhase,groundTime,phaseMax,elapsed=Time.time-start,horizontal=P.transform.position.z-root.z,frames=frameCount};
  FU.Save("Jumps/"+label+".json",new{result,rows});
  Is(seen&&air&&P.characterController.isGrounded&&StateName(Anim)=="Rum"&&minMesh>=-.005f&&minGroundMesh>=-.005f&&firstGroundLow<.04f&&
      (expected!="SantaRunningFlip"||minUp<-.9f),"Native "+label+" completes, contacts road and returns to Rum",result);
  return result;
 }
 static async Task JumpRoster(string label,int first,int last){
  await FU.Resolution(720,1280);await ToHome();SetLevel(0);int old=Time.captureFramerate;
  try{
   for(int id=first;id<=last;id++){
    Time.captureFramerate=60;await ToHome();if(M.shop.selectPlayer!=id)await SelectCatalog(id);
    D3GameData.SaveLife(100);await OpenIntro(7);await FU.Until(()=>G.gui.AutoRun&&!A.pause,5);
    P.ColActivate=false;A.ageless=true;
    Time.captureFramerate=120;
    await JumpProbe(label+"-"+id+"-Normal","Jump");await JumpProbe(label+"-"+id+"-Flip","SantaRunningFlip");await JumpProbe(label+"-"+id+"-NormalAgain","Jump");
    P.ColActivate=true;A.ageless=false;await ToHome();
   }
  }finally{Time.captureFramerate=old;await ToHome();}
 }
 public static Task<string> RawJumps()=>Test("RawJumps",()=>JumpRoster("Raw",0,0));
 public static Task<string> CalibratedJumps()=>Test("CalibratedJumps",()=>JumpRoster("Calibrated",0,0));
 public static Task<string> FinalSanta()=>Test("FinalSanta",async()=>{
  await ProbeRoster("MatchedBefore",0,0,true);
  await ProbeRoster("Final",0,0);
  await JumpRoster("Final",0,0);
 });
 public static Task<string> FinalOthers()=>Test("FinalOthers",async()=>{
  await ProbeRoster("Final",1,7);
  await JumpRoster("Final",1,7);
 });
 public static Task<string> RetestSanta()=>Test("RetestSanta",async()=>{
  await ProbeRoster("Final",0,0);
  await JumpRoster("Final",0,0);
 });
 public static Task<string> FinalJumps()=>Test("FinalJumps",()=>JumpRoster("Final",0,7));
}
