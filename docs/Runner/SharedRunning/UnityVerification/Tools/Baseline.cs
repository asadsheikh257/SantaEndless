using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using SantaEndless.UI;
using Newtonsoft.Json.Linq;
using Object=UnityEngine.Object;
public static partial class RunnerQA
{
 static string KeySpeed(float s)=>s==12.5f?"12p5":s.ToString("0",System.Globalization.CultureInfo.InvariantCulture);
 static SkinnedMeshRenderer Skin()=>P.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r=>r.gameObject.activeInHierarchy&&r.sharedMesh).OrderByDescending(r=>r.sharedMesh.vertexCount).First();
 static Vector3 ParseV(string s){var v=s.Trim('(',')').Split(',').Select(x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();return new Vector3(v[0],v[1],v[2]);}
 static int[][] Boots()
 {
  var rows=(JArray)JObject.Parse(File.ReadAllText("Temp/Distance500QA/Neutral.json"))["feet"];
  return new[]{"L","R"}.Select(side=>rows.Where(x=>(string)x["side"]==side).Select(x=>(int)x["v"]).Distinct().ToArray()).ToArray();
 }
 static void Photo(string stem,Vector3 offset,Vector3 target,int width=640,int height=640,float fov=45)
 {
  var go=new GameObject("Temporary runner inspection camera");var cam=go.AddComponent<Camera>();cam.enabled=false;cam.fieldOfView=fov;cam.nearClipPlane=.015f;cam.farClipPlane=65f;
  cam.transform.position=P.transform.position+offset;cam.transform.LookAt(P.transform.position+target);
  var rt=RenderTexture.GetTemporary(width,height,24);var old=RenderTexture.active;
  var buffer=new Texture2D(width,height,TextureFormat.RGB24,false);
  try{cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;buffer.ReadPixels(new Rect(0,0,width,height),0,0,false);buffer.Apply();
      Directory.CreateDirectory(Path.GetDirectoryName(Folder+stem));File.WriteAllBytes(Folder+stem+".jpg",buffer.EncodeToJPG(94));}
  finally{RenderTexture.active=old;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.Destroy(buffer);Object.Destroy(go);}
 }
 static async Task Gait(string label,float speed,int frames=144)
 {
  await ReadyAt(speed);var skin=Skin();var mesh=new Mesh();var ids=Boots();var vertices=new List<Vector3>(skin.sharedMesh.vertexCount);
  var foot=new[]{Anim.GetBoneTransform(HumanBodyBones.LeftFoot),Anim.GetBoneTransform(HumanBodyBones.RightFoot)};
  var toes=new[]{Anim.GetBoneTransform(HumanBodyBones.LeftToes),Anim.GetBoneTransform(HumanBodyBones.RightToes)};
  var knees=new[]{Anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg),Anim.GetBoneTransform(HumanBodyBones.RightLowerLeg)};
  var hips=new[]{Anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg),Anim.GetBoneTransform(HumanBodyBones.RightUpperLeg)};
  Directory.CreateDirectory(Folder+"Gait");
  var tag=label+"-"+KeySpeed(speed);
  var p=P;float start=A.distance;int clock=Time.captureFramerate;Time.captureFramerate=120;
  try{using(var w=new StreamWriter(Folder+"Gait/"+tag+".csv")){
   w.WriteLine("frame,time,phase,speed,root_x,root_y,root_z,grounded,transition,state,side,sole_mm,ankle_y,ankle_z,toe_y,toe_z,foot_up_dot,toe_up_dot,knee_bend,heel_x,heel_y,heel_z,tip_x,tip_y,tip_z,heel_id,tip_id");
   int[][] marks=null;
   for(int i=0;i<frames;i++){
    await Awaitable.EndOfFrameAsync();if(!P||P!=p||A.life<=0)throw new Exception("Short gait probe lost runner");
    skin.BakeMesh(mesh,true);mesh.GetVertices(vertices);
    var mat=skin.transform.localToWorldMatrix;
    if(marks==null){marks=new int[2][];for(int j=0;j<2;j++){
      float MinLocal(int v)=>foot[j].InverseTransformPoint(mat.MultiplyPoint3x4(vertices[v])).x;
      float low=ids[j].Min(MinLocal);var bottom=ids[j].Where(v=>MinLocal(v)<low+.018f).ToArray();
      marks[j]=new[]{bottom.OrderBy(v=>foot[j].InverseTransformPoint(mat.MultiplyPoint3x4(vertices[v])).y).First(),
      bottom.OrderByDescending(v=>foot[j].InverseTransformPoint(mat.MultiplyPoint3x4(vertices[v])).y).First()};
    }}
    var state=Anim.GetCurrentAnimatorStateInfo(0);var root=p.transform.position;
    for(int j=0;j<2;j++){
     float low=ids[j].Min(v=>mat.MultiplyPoint3x4(vertices[v]).y);
     var heel=mat.MultiplyPoint3x4(vertices[marks[j][0]]);
     var tip=mat.MultiplyPoint3x4(vertices[marks[j][1]]);
     float bend=Vector3.Angle(knees[j].position-hips[j].position,foot[j].position-knees[j].position);
     w.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Time.time:F6},{state.normalizedTime:F6},{A.speed:F4},{root.x:F5},{root.y:F5},{root.z:F5},{(p.characterController.isGrounded?1:0)},{(Anim.IsInTransition(0)?1:0)},{StateName(Anim)},{j},{low*1000:F4},{foot[j].position.y:F5},{foot[j].position.z-root.z:F5},{toes[j].position.y:F5},{toes[j].position.z-root.z:F5},{Vector3.Dot(foot[j].right,Vector3.up):F5},{Vector3.Dot(toes[j].up,Vector3.up):F5},{bend:F3},{heel.x:F6},{heel.y:F6},{heel.z:F6},{tip.x:F6},{tip.y:F6},{tip.z:F6},{marks[j][0]},{marks[j][1]}"));
    }
    if(i==12||i==24||i==36||i==48||i==60||i==72){
     Photo("Gait/"+tag+"-"+i+"-side",new Vector3(1.55f,.64f,0),new Vector3(0,.53f,0));
     if(i==24||i==48)Photo("Gait/"+tag+"-"+i+"-front",new Vector3(0,.67f,1.55f),new Vector3(0,.57f,0));
    }
    await FU.Frames(1);
   }
  }Log("Live gait "+tag,new{speed,start,end=A.distance,frames});}
  finally{Time.captureFramerate=clock;Object.Destroy(mesh);await ToHome();}
 }
 public static Task<string> Baseline()=>Test("Baseline",async()=>{
  await ToHome();D3GameData.SaveCoin(500);D3GameData.SaveLife(100);SetLevel(0);await FU.Resolution(720,1280);
  await FU.Shot("Screens/Before-Home.png");await Tap("levels");await FU.Until(()=>Panel=="LevelSelectionPanel");
  var buttons=M.Panel(Panel).GetComponentsInChildren<SantaAction>(false).Where(a=>a.action=="selectDistanceLevel").ToArray();
  Is(buttons.Length==20,"Source first page initializes twenty visible controls");
  await FU.Shot("Screens/Before-Levels.png");await ToHome();
  foreach(float s in new[]{7f,12.5f,18f})await Gait("Before",s);
 });
 static object PowerState()=>new{frame=Time.frameCount,time=Time.time,health=A.life,A.distance,A.coin,A.speed,root=P.transform.position.ToString("F4"),
  state=StateName(Anim),next=NextName(Anim),P.IsPowerMounting,P.isSprint,P.IsSpecial,P.IsHoverboard,P.timeSprint,P.timeSpecial,P.timeMagnet,P.timeJump,P.timeMultiply,P._ImmortalityTime,
  rocket=P.HoverBike.activeInHierarchy,special=P.SpecialItem.activeInHierarchy,magnet=P.magnetCollider.activeInHierarchy,magnetProp=P.magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.activeInHierarchy,
  sprintParam=Anim.GetBool("isSprint"),magnetParam=Anim.GetFloat("IsMagnet"),P.EnableControl,A.pause,P.characterController.isGrounded};
 public static Task<string> BaselinePowers()=>Test("BaselinePowers",async()=>{
  foreach(var type in new[]{D3Item.TypeItem.ItemSprint,D3Item.TypeItem.ItemSpecial,D3Item.TypeItem.ItemMagnet})
  {
   await ReadyAt(7);A.ageless=true;
   var item=G.World.GetComponentsInChildren<D3Item>(true).First(i=>i.typeItem==type);
   float duration=item.duration;float speed=item.itemEffectValue;float start=Time.time;
   var values=new List<object>();int last=Time.frameCount;
   Log("Source item "+type,new{duration,speed});
   if(type==D3Item.TypeItem.ItemSprint)P.Sprint(speed,duration);
   else if(type==D3Item.TypeItem.ItemSpecial)P.ItemSpecial(speed,duration);
   else P.Magnet(duration);
   float total=duration+3;int clock=Time.captureFramerate;Time.captureFramerate=60;
   bool a=false,b=false,c=false,d=false;
   try{while(Time.time-start<total && A.life>0 && G&&P){
    await Awaitable.EndOfFrameAsync();float elapsed=Time.time-start;values.Add(new{elapsed,pose=PowerState()});
    string tag="Powers/Before-"+type;
    if(!a&&elapsed>=.36f){Photo(tag+"-entry",new Vector3(1.75f,.76f,.5f),new Vector3(0,.58f,0));a=true;}
    if(!b&&elapsed>=1.75f){Photo(tag+"-hold",new Vector3(1.75f,.76f,.5f),new Vector3(0,.58f,0));b=true;}
    if(!c&&elapsed>=duration+.85f){Photo(tag+"-end",new Vector3(1.75f,.76f,.5f),new Vector3(0,.58f,0));c=true;}
    if(!d&&elapsed>=duration+1.5f){Photo(tag+"-recovery",new Vector3(1.75f,.76f,.5f),new Vector3(0,.58f,0));d=true;}
    await FU.Frames(1);
   }}finally{Time.captureFramerate=clock;FU.Save("Powers/Before-"+type+".json",new{duration,speed,visualProbeProtectedFromObstacles=true,values});}
   Log("Observed source power sequence "+type,new{frames=values.Count,final=PowerState()});
   await ToHome();
  }
 });
 public static Task<string> AfterGait()=>Test("AfterGait",async()=>{foreach(float s in new[]{7f,12.5f,18f})await Gait("After",s);});
 public static Task<string> FinalGait()=>Test("FinalGait",async()=>{
    foreach(float s in new[]{7f,12.5f,18f}) await Gait("Final",s);
 });
 public static Task<string> GroundedGait()=>Test("GroundedGait",async()=>{
    foreach(float s in new[]{7f,12.5f,18f}) await Gait("Grounded",s);
 });
 public static Task<string> BootFitGait()=>Test("BootFitGait",async()=>{
    foreach(float s in new[]{7f,12.5f,18f}) await Gait("BootFit",s);
 });
 public static Task<string> FinalSkinGait()=>Test("FinalSkinGait",async()=>{
    foreach(float s in new[]{7f,12.5f,18f}) await Gait("FinalSkin",s);
 });
}
