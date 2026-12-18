using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Newtonsoft.Json.Linq;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;
public static partial class RunnerQA {
 static JArray calibration;
 static JArray Calibration()=>calibration??=(JArray.Parse(File.ReadAllText("Temp/FootContactQA/RosterCalibration.json")));
 static Vector3 Vec(JToken a)=>new Vector3((float)a[0],(float)a[1],(float)a[2]);
 static Transform Bone(HumanBodyBones id)=>Anim.GetBoneTransform(id);
 static int CurrentId=>Game.selectPlayer;
 static Vector3 BodyUp=>(Bone(HumanBodyBones.Head).position-Bone(HumanBodyBones.Hips).position).normalized;
 static Vector3 Heading(){
  var right=(Bone(HumanBodyBones.RightUpperArm).position-Bone(HumanBodyBones.LeftUpperArm).position).normalized;
  return Vector3.Cross(right,BodyUp).normalized;
 }
 static float Yaw()=>Mathf.Atan2(Heading().x,Heading().z)*Mathf.Rad2Deg;
 static void View(string name,bool front=false,bool boots=false) {
  // Temporary render-only camera. Original gameplay camera is never altered.
  float h=(float)Calibration()[CurrentId]["headHeight"]+.24f;
  float dist=boots?1.22f:Mathf.Max(1.8f,h*1.45f);
  var target=new Vector3(0,boots?.29f:h*.49f,0);
  var offset=front?new Vector3(0,boots?.37f:h*.60f,dist):new Vector3(dist,boots?.37f:h*.60f,.07f);
  Photo(name,offset,target,600,600,43);
 }
 static void PortraitNow(string name){
  var texture=ScreenCapture.CaptureScreenshotAsTexture();
  try{
   string path=Folder+name+".png";Directory.CreateDirectory(Path.GetDirectoryName(path));
   var bytes=texture.EncodeToPNG();File.WriteAllBytes(path,bytes);
   using(var sha=System.Security.Cryptography.SHA256.Create()) FU.Save(name+".json",new{frame=Time.frameCount,width=Screen.width,height=Screen.height,panel=Panel,state=StateName(Anim),sha256=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant(),camera="Production"});
  }finally{Object.Destroy(texture);}
 }
 static void RearFeet(string name)=>Photo(name,new Vector3(0,.49f,-1.28f),new Vector3(0,.30f,0),600,600,43);
 static async Task SelectCatalog(int id){
  await ToHome();D3GameData.SaveLife(100);D3GameData.SaveCoin(5000);D3GameData.SaveHoveBoard(12);D3GameData.SaveBestScore(999999);
  foreach(var row in M.characters){var item=M.shop.ListItemShop[row.catalogIndex];PlayerPrefs.SetInt(item.Name+item.ID,1);}
  PlayerPrefs.Save();M.Refresh();
  await Tap("characters");int selected=M.shop.selectPlayer;
  for(int i=selected;i!=id;i+=Math.Sign(id-selected))await Tap(id>selected?"nextCharacter":"previousCharacter");
  if(id!=selected)await Tap("confirmCharacter");
  Is(M.shop.selectPlayer==id&&PlayerPrefs.GetInt("SelectPlayer")==id,"Native character selection "+id);
  await Tap("home");await FU.Until(()=>Panel=="HomePanel");
 }
 static bool ReceiptBegun(){
  var run=(GiftRun)typeof(SantaGameUI).GetField("giftRun",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(G);
  return (bool)typeof(GiftRun).GetField("begun",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(run);
 }
 static async Task OpenIntro(float speed,bool tap=true,int seed=12345){
  await ToHome();UnityEngine.Random.InitState(seed);
  if(tap)await Tap("play");else SantaFlow.RequestDistanceLevel(1);
  await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD",55);
  Is(!G.gui.AutoRun&&A.pause&&!A.isPlaying&&A.distance==0&&A.coin==0&&StateName(Anim)=="SantaRunIntro"&&!P.ColActivate&&!ReceiptBegun(),
     "First visible frame is held intro, zero score/collision/receipt",new{pose=PowerState(),yaw=Yaw()});
  Game.speedAddEveryDistance=100000000;A.speed=speed;P.speedMove=speed;
 }
 static async Task IntroProbe(int id,string label,bool input=true){
  await OpenIntro(7);
  var root=P.transform.position;var rot=P.transform.rotation;var owner=P;var start=Time.time;var rows=new List<object>();
  var skin=Skin();var baked=new Mesh();var vertices=new List<Vector3>(skin.sharedMesh.vertexCount);
  var indices=Calibration()[id]["feet"].Select(f=>f["indices"].Select(v=>(int)v).ToArray()).ToArray();
  var heels=Calibration()[id]["feet"].Select(f=>(int)f["heel"]).ToArray();
  float firstSoleL=999,firstSoleR=999;
  int shot=0;bool moved=false,scored=false,earlyEnemy=false,collision=false,receipt=false;float firstYaw=Yaw(),lastYaw=firstYaw;
  try{
  while(!G.gui.AutoRun){
   if(Time.time-start>4)throw new Exception("Turn gate timeout");
   await Awaitable.EndOfFrameAsync();if(G.gui.AutoRun)break;
   var st=Anim.GetCurrentAnimatorStateInfo(0);float p=st.normalizedTime;lastYaw=Yaw();
   moved|=Vector3.Distance(root,P.transform.position)>.0005f||Quaternion.Angle(rot,P.transform.rotation)>.05f;
   scored|=A.distance!=0||A.coin!=0;earlyEnemy|=Game.UseEnemyFollower&&D3EnemyController.instance&&D3EnemyController.instance.gameObject.scene==G.gameObject.scene;
   collision|=P.ColActivate;receipt|=ReceiptBegun();
   skin.BakeMesh(baked,true);baked.GetVertices(vertices);var mat=skin.transform.localToWorldMatrix;
   float soleL=indices[0].Min(v=>mat.MultiplyPoint3x4(vertices[v]).y),soleR=indices[1].Min(v=>mat.MultiplyPoint3x4(vertices[v]).y);
   if(rows.Count==0){firstSoleL=soleL;firstSoleR=soleR;}
   var heelL=mat.MultiplyPoint3x4(vertices[heels[0]]);var heelR=mat.MultiplyPoint3x4(vertices[heels[1]]);
   rows.Add(new{frame=Time.frameCount,time=Time.time-start,phase=p,yaw=lastYaw,bodyUp=BodyUp.y,root=P.transform.position.ToString("F5"),A.distance,A.coin,A.pause,A.isPlaying,auto=G.gui.AutoRun,P.ColActivate,soleL,soleR,heelLX=heelL.x,heelLZ=heelL.z,heelRX=heelR.x,heelRZ=heelR.z});
   if(shot<4&&p>=shot*.31f){View("Roster/"+label+"-"+id+"-Turn"+shot+"-side");if(shot==0||shot==3)View("Roster/"+label+"-"+id+"-Turn"+shot+"-front",true);if(shot==0)PortraitNow("Roster/"+label+"-"+id+"-Entry");shot++;}
   if(input)key=rows.Count==4||rows.Count==5?Key.W:rows.Count==10||rows.Count==11?Key.A:Key.None;
   await FU.Frames(1);
  }
  }finally{Object.Destroy(baked);}
  key=Key.None;
  await FU.Until(()=>G.gui.AutoRun&&!A.pause,4);
  float elapsed=Time.time-start;
  int releaseFrame=Time.frameCount;
  Is(P==owner&&!moved&&!scored&&!earlyEnemy&&!collision&&!receipt&&ReceiptBegun()&&P.ColActivate,
    "Intro gate resolved once with original player and no early movement or pickup",new{id,elapsed,firstYaw,lastYaw,frames=rows.Count,Game.UseEnemyFollower,enemy=D3EnemyController.instance!=null});
  await FU.Until(()=>A.distance>0&&P.transform.position.z>root.z+.001f,3);
  int movementFrame=Time.frameCount;
  Is(Mathf.Abs(firstYaw)>70&&Mathf.Abs(lastYaw)<18&&elapsed>=.85f&&elapsed<1.2f&&firstSoleL<.025f&&firstSoleR<.025f&&movementFrame-releaseFrame<=2,
    "Planted sideways turn ends at forward-facing movement onset",new{id,firstYaw,lastYaw,elapsed,firstSoleL,firstSoleR,releaseFrame,movementFrame,distance=A.distance});
  FU.Save("Roster/"+label+"-"+id+"-Intro.json",new{id,elapsed,firstYaw,lastYaw,moved,scored,earlyEnemy,collision,receipt,releaseFrame,movementFrame,firstSoleL,firstSoleR,rows});
  await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0)&&P.characterController.isGrounded,5);
 }
 static async Task SharedGait(int id,float speed,string label,int frames=120){
  var spec=Calibration()[id];var footInfo=spec["feet"];
  var skin=Skin();if(skin.sharedMesh.vertexCount!=(int)spec["vertexCount"])throw new Exception("Unexpected roster mesh");
  var baked=new Mesh();var vertices=new List<Vector3>(skin.sharedMesh.vertexCount);
  var foot=new[]{Bone(HumanBodyBones.LeftFoot),Bone(HumanBodyBones.RightFoot)};
  var knee=new[]{Bone(HumanBodyBones.LeftLowerLeg),Bone(HumanBodyBones.RightLowerLeg)};
  var hip=new[]{Bone(HumanBodyBones.LeftUpperLeg),Bone(HumanBodyBones.RightUpperLeg)};
  int[][] ids=footInfo.Select(f=>f["indices"].Select(v=>(int)v).ToArray()).ToArray();
  int[] heel=footInfo.Select(f=>(int)f["heel"]).ToArray(),tip=footInfo.Select(f=>(int)f["tip"]).ToArray();
  var up=footInfo.Select(f=>Vec(f["footUp"])).ToArray();
  A.speed=speed;P.speedMove=speed;await FU.Frames(12);
  Directory.CreateDirectory(Folder+"Gait");string tag=label+"-"+id+"-"+KeySpeed(speed);
  try { using(var writer=new StreamWriter(Folder+"Gait/"+tag+".csv")){
   writer.WriteLine("frame,time,phase,speed,root_x,root_y,root_z,grounded,transition,state,side,sole_mm,ankle_y,ankle_z,foot_up_dot,knee_bend,heel_x,heel_y,heel_z,tip_x,tip_y,tip_z,body_yaw");
   bool[] phaseShots=new bool[4];float[] targets=id==0?new[]{.16f,.40f,.67f,.97f}:new[]{.16f,.38f,.67f,.88f};
   for(int n=0;n<frames;n++){
    await Awaitable.EndOfFrameAsync();if(A.life<=0||!P||!G)throw new Exception("Gait lost live world");
    var st=Anim.GetCurrentAnimatorStateInfo(0);var root=P.transform.position;
    skin.BakeMesh(baked,true);baked.GetVertices(vertices);var mat=skin.transform.localToWorldMatrix;
    for(int j=0;j<2;j++){
     float low=ids[j].Min(v=>mat.MultiplyPoint3x4(vertices[v]).y);
     var h=mat.MultiplyPoint3x4(vertices[heel[j]]);var t=mat.MultiplyPoint3x4(vertices[tip[j]]);
     float bend=Vector3.Angle(knee[j].position-hip[j].position,foot[j].position-knee[j].position);
     writer.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.time:F6},{st.normalizedTime:F6},{A.speed:F4},{root.x:F5},{root.y:F5},{root.z:F5},{(P.characterController.isGrounded?1:0)},{(Anim.IsInTransition(0)?1:0)},{StateName(Anim)},{j},{low*1000:F3},{foot[j].position.y:F5},{foot[j].position.z-root.z:F5},{Vector3.Dot(foot[j].TransformDirection(up[j]),Vector3.up):F5},{bend:F3},{h.x:F6},{h.y:F6},{h.z:F6},{t.x:F6},{t.y:F6},{t.z:F6},{Yaw():F2}"));
    }
    if(n==6||n==18||n==30||n==42){View("Gait/"+tag+"-"+n+"-side");if(n==18||n==42)View("Gait/"+tag+"-"+n+"-front",true);if(n==18)View("Gait/"+tag+"-"+n+"-boots",false,true);if(n==42&&speed==18)PortraitNow("Roster/"+label+"-"+id+"-Fast");}
    for(int s=0;s<targets.Length;s++)if(!phaseShots[s]&&Mathf.Abs(Mathf.Repeat(st.normalizedTime-targets[s]+.5f,1f)-.5f)<.024f){
      phaseShots[s]=true;string path="Gait/"+tag+"-Phase"+s;View(path+"-side");if(s==1||s==3){View(path+"-front",true);View(path+"-boots",false,true);RearFeet(path+"-rear");}
    }
    await FU.Frames(1);
   }
  }}
  finally{Object.Destroy(baked);}
  Log("Native skinned mesh stride "+tag,new{id,speed,frames,clip=Anim.GetCurrentAnimatorClipInfo(0).Select(c=>new{c.clip.name,c.weight}).ToArray(),groundProbe="Physical road y=0; test-only collision gate holds clear diagnostic lane"});
 }
 static async Task ProbeRoster(string label,int first,int last,bool bypassContact=false){
  await FU.Resolution(720,1280);await ToHome();SetLevel(0);int old=Time.captureFramerate;
  try{
   for(int id=first;id<=last;id++){
    Time.captureFramerate=60;await SelectCatalog(id);await IntroProbe(id,label);
    Is(Game.selectPlayer==id&&Anim.isHuman&&Anim.avatar.isValid,"Actual selected player's Avatar preserved",new{Anim.avatar.name,controller=Anim.runtimeAnimatorController.name});
    // For close stride sampling only, keep the short lane free of pickups or death.
    bool collision=P.ColActivate;P.ColActivate=false;A.ageless=true;
    var manager=P.GetComponent<D3AnimationManager>();var correction=manager.sharedContact;
    if(bypassContact)manager.sharedContact=null;
    try{Time.captureFramerate=120;foreach(float speed in new[]{7f,12.5f,18f})await SharedGait(id,speed,label,120);}
    finally{manager.sharedContact=correction;P.ColActivate=collision;A.ageless=false;}
    await ToHome();
   }
  }finally{Time.captureFramerate=old;await ToHome();}
 }
 public static Task<string> RawSanta()=>Test("RawSanta",()=>ProbeRoster("Raw",0,0));
 public static Task<string> RawRoster()=>Test("RawRoster",()=>ProbeRoster("Raw",1,7));
 public static Task<string> FinalRoster()=>Test("FinalRoster",()=>ProbeRoster("Final",0,7));
 public static Task<string> CalibratedSanta()=>Test("CalibratedSanta",()=>ProbeRoster("Calibrated",0,0));
 public static Task<string> CalibratedOthers()=>Test("CalibratedOthers",()=>ProbeRoster("Calibrated",1,7));
 public static Task<string> IntroOnlyRoster()=>Test("IntroOnlyRoster",async()=>{
  await FU.Resolution(720,1280);await ToHome();SetLevel(0);int old=Time.captureFramerate;
  try {
   Time.captureFramerate=60;
   for(int id=0;id<8;id++){await SelectCatalog(id);await IntroProbe(id,"Final");await ToHome();}
   await SelectCatalog(0);
  }finally{Time.captureFramerate=old;await ToHome();}
 });
}
