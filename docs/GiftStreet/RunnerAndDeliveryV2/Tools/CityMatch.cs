using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUCityMatch {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();bool backdropWasEnabled=home.backdrop.enabled;bool previewWasActive=ui.previewRoot.activeSelf;int old=Time.captureFramerate;GiftStage stage=null;
  FU.Save("CityMatch/Conditions.json",new{copy=File.Exists("COPY_MANIFEST.json"),editor=Application.unityVersion,target=EditorUserBuildSettings.activeBuildTarget.ToString(),quality=QualitySettings.names[QualitySettings.GetQualityLevel()],pipeline=GraphicsSettings.currentRenderPipeline.name,api=SystemInfo.graphicsDeviceType.ToString(),color=QualitySettings.activeColorSpace.ToString(),ambient=new[]{RenderSettings.ambientLight.r,RenderSettings.ambientLight.g,RenderSettings.ambientLight.b},RenderSettings.ambientIntensity,RenderSettings.fog,RenderSettings.fogDensity,width=Screen.width,height=Screen.height});
  try{Time.captureFramerate=60;ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);typeof(GiftHome).GetMethod("MutePreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(home,null);home.backdrop.enabled=false;
   foreach(int street in new[]{0,1}){FUProfile.Full(street,6);UnityEngine.Random.InitState(23456);stage=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/"+WishList.Street(street).Resource+".prefab")).GetComponent<GiftStage>();foreach(var p in stage.GetComponentsInChildren<ParticleSystem>(true)){p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);p.useAutoRandomSeed=false;p.randomSeed=23456;p.Play();}stage.Begin(GiftWallet.Book.Read());stage.FitPortrait(720f/1280);while(stage.Elapsed<6.35f-.00001f){await FU.Frames(1);stage.Tick(Mathf.Min(1/60f,6.35f-stage.Elapsed));}await FU.Frames(2);await Awaitable.EndOfFrameAsync();var c=stage.output;var rt=RenderTexture.GetTemporary(720,1280,24);var original=c.targetTexture;var active=RenderTexture.active;try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var tex=new Texture2D(720,1280,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,720,1280),0,0);tex.Apply();Directory.CreateDirectory(FU.D+"CityMatch");File.WriteAllBytes(FU.D+"CityMatch/Street"+street+".png",tex.EncodeToPNG());Object.Destroy(tex);}finally{c.targetTexture=original;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);}FU.Save("CityMatch/Street"+street+".json",new{stage.streetId,house=stage.CurrentHouse+1,stage.Elapsed,frame=Time.frameCount,cameraPosition=c.transform.position.ToString("F6"),cameraRotation=c.transform.rotation.ToString("F6"),c.fieldOfView,c.nearClipPlane,c.farClipPlane,particles="All existing emitters given the same fixed test seed before Begin; no new effects",nativeView="Actual production stage output camera rendered directly into matching 720x1280 target, without UI or recolouring"});stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);stage=null;await FU.Frames(3);}
  }finally{Time.captureFramerate=old;if(stage){stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);}home.SendMessage("Close");home.backdrop.enabled=backdropWasEnabled;ui.previewRoot.SetActive(previewWasActive);await FU.Home();}return "Two native matched city-independence views and complete capture conditions saved";
 }
}
