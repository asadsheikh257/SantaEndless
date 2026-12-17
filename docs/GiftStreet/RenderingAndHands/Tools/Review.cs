using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine.Rendering;
using UnityEngine.Profiling;
using Unity.Profiling;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.LocalReview;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class RHReview {
 public const string D="docs/GiftStreet/RenderingAndHands/";
 public static T Find<T>() where T:Object=>Object.FindAnyObjectByType<T>();
 public static async Task Frames(int n){for(int i=0;i<n;i++)await Awaitable.NextFrameAsync();}
 public static async Task Until(Func<bool> p){float end=Time.realtimeSinceStartup+60;while(!p()){if(Time.realtimeSinceStartup>end)throw new TimeoutException(Find<SantaScreen>()?.CurrentPanel);await Frames(1);}}
 public static void Safe(){if(!Application.isPlaying||!File.Exists("Temp/StreetFixture.flag")||!File.Exists("Temp/GiftRestore.json"))throw new Exception("Disposable profile required");}
 public static async Task Capture(string name){await Frames(3);await Awaitable.EndOfFrameAsync();var pic=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(D+name+".png",pic.EncodeToPNG());Object.Destroy(pic);using(var w=new StreamWriter(D+name+".tsv"))StreetRenderState.Write(w);}
 public static Task HomeBefore()=>Capture("BeforeHomeNative");
 public static async Task<string> Home(){Safe();var g=Find<SantaGameUI>();if(g)g.Command("home");await Until(()=>Find<SantaMainUI>()?.Ready==true&&!SantaFlow.Busy);var h=Find<GiftHome>();if(h.Showing)h.skip.onClick.Invoke();Find<SantaMainUI>().Command("home");await Frames(5);return "Home";}
 public static async Task<string> BeforeRun(){Safe();await Home();SantaFlow.Select("NoEnemy");UnityEngine.Random.InitState(12345);Find<SantaMainUI>().Command("play");await Until(()=>Find<SantaGameUI>()?.Ready==true&&!SantaFlow.Busy);Find<SantaGameUI>().Command("start");await Until(()=>D3GameAttribute.gameAttribute.distance>=11);await Capture("BeforeNoEnemy11m");Find<SantaGameUI>().Command("pause");return D3GameAttribute.gameAttribute.distance.ToString();}
}
