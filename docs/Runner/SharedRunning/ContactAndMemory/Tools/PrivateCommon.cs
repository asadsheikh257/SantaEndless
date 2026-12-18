using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Security.Cryptography;
using Object=UnityEngine.Object;
public static class FU {
 public static readonly string D=File.ReadAllText("AgentQA/EvidencePath.txt").Trim().TrimEnd('/')+"/";
 public static T Find<T>()where T:Object=>Object.FindAnyObjectByType<T>();
 public static async Task Frames(int n){for(int i=0;i<n;i++)await Awaitable.NextFrameAsync();}
 public static void Safe(){if(!Application.isPlaying||Application.companyName!="SantaEndless Isolated Editor QA"||Application.productName!="Santa Foot Contact QA 20261218"||!Application.dataPath.Contains("/SantaFootContactQA/Assets")||!File.Exists("AgentQA/IsolatedProfile.active"))throw new Exception("Isolated profile required");}
 public static async Task Until(Func<bool> f,double timeout=100){double until=Time.realtimeSinceStartupAsDouble+timeout;while(!f()){if(Time.realtimeSinceStartupAsDouble>until)throw new Exception("Timeout at "+Find<SantaScreen>()?.CurrentPanel);await Frames(1);}}
 public static async Task Home(){Safe();if(Find<SantaGameUI>())Find<SantaGameUI>().Command("home");await Until(()=>Find<SantaMainUI>()?.Ready==true&&!SantaFlow.Busy);var h=Find<GiftHome>();if(h&&h.Showing)h.skip.onClick.Invoke();Find<SantaMainUI>().Command("home");await Frames(6);}
 public static async Task Enter(float speed=0,string route="Infinity"){
  await Home();UnityEngine.Random.InitState(12345);SantaFlow.RequestGame(route=="Infinity"?"Distance1":route);await Until(()=>Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);var ui=Find<SantaGameUI>();await Frames(8);
  if(speed>0){D3GameController.instace.speedAddEveryDistance=100000000;D3GameAttribute.gameAttribute.speed=speed;D3Controller.instace.speedMove=speed;}
  await Until(()=>ui.gui.AutoRun&&!D3GameAttribute.gameAttribute.pause);if(speed>0){D3GameAttribute.gameAttribute.speed=speed;D3Controller.instace.speedMove=speed;}
 }
 public static void Save(string path,object data){Directory.CreateDirectory(Path.GetDirectoryName(D+path));File.WriteAllText(D+path,JsonConvert.SerializeObject(data,Formatting.Indented));}
 public static async Task Shot(string file){await Frames(3);await Awaitable.EndOfFrameAsync();var t=ScreenCapture.CaptureScreenshotAsTexture();Directory.CreateDirectory(Path.GetDirectoryName(D+file));var bytes=t.EncodeToPNG();File.WriteAllBytes(D+file,bytes);using(var sha=SHA256.Create())Save(file+".capture.json",new{frame=Time.frameCount,utc=DateTime.UtcNow,width=Screen.width,height=Screen.height,panel=Find<SantaScreen>()?.CurrentPanel,Time.captureFramerate,safeArea=Screen.safeArea.ToString(),sha256=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant(),scope="Native completed-render readback; metadata is sampled in the capture frame, not the earlier assertion frame."});Object.Destroy(t);}
 public static async Task Resolution(int w,int h){
  var f=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var asm=typeof(EditorWindow).Assembly;var gv=asm.GetType("UnityEditor.GameView");var sizes=asm.GetType("UnityEditor.GameViewSizes");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var singleton=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);var group=sizes.GetProperty("currentGroup",f).GetValue(singleton);var gt=group.GetType();int count=(int)gt.GetMethod("GetTotalCount",f).Invoke(group,null),chosen=-1;
  for(int i=0;i<count;i++){var s=gt.GetMethod("GetGameViewSize",f).Invoke(group,new object[]{i});if((int)s.GetType().GetProperty("width",f).GetValue(s)==w&&(int)s.GetType().GetProperty("height",f).GetValue(s)==h){chosen=i;break;}}
  if(chosen<0){var sizeType=asm.GetType("UnityEditor.GameViewSize");var mode=asm.GetType("UnityEditor.GameViewSizeType");var ctor=sizeType.GetConstructors(f).Single(c=>c.GetParameters().Length==4);var custom=ctor.Invoke(new object[]{Enum.ToObject(mode,1),w,h,"FullUpdate-"+w+"x"+h});gt.GetMethod("AddCustomSize",f).Invoke(group,new[]{custom});chosen=count;}
  gv.GetProperty("selectedSizeIndex",f).SetValue(view,chosen);view.Repaint();await Until(()=>Screen.width==w&&Screen.height==h);
 }
}
