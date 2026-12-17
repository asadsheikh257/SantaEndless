using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
public static class RHFinalize {
 public static string Cleanup(){
  if(EditorApplication.isPlaying)throw new Exception("Stop Play before cleanup");
  string[] paths={"Assets/SantaGiftStreet/Generated/RHStreet.prefab","Assets/SantaGiftStreet/Generated/RHOriginal.prefab","Assets/Runner/Shaders/RHGenericCurvedCharacter.shader","Assets/Runner/Shaders/RHGenericCurvedCharacterTransparent.shader"};
  var removed=paths.Where(p=>AssetDatabase.LoadMainAssetAtPath(p)).ToArray();
  foreach(string p in removed)if(!AssetDatabase.DeleteAsset(p))throw new Exception("Delete temporary asset failed "+p);
  AssetDatabase.SaveAssets();
  var data=new{removed,remaining=paths.Where(p=>AssetDatabase.LoadMainAssetAtPath(p)||File.Exists(p)||File.Exists(p+".meta")).ToArray()};
  File.WriteAllText("docs/GiftStreet/RenderingAndHands/TEMP_ASSET_CLEANUP.json",JsonConvert.SerializeObject(data,Formatting.Indented));
  return JsonConvert.SerializeObject(data);
 }
 public static string RestoreLayout(){
  if(EditorApplication.isPlaying)throw new Exception("Stop Play before restoring layout");
  Application.targetFrameRate=-1;Time.captureFramerate=0;Time.timeScale=1;EditorUtility.audioMasterMute=true;EditorApplication.isPaused=false;Selection.activeObject=null;
  var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.WindowLayout");
  var method=type.GetMethods(BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic).Single(x=>x.Name=="LoadWindowLayout"&&x.GetParameters().Length==2);
  var flags=method.GetParameters()[1].ParameterType;
  var ok=method.Invoke(null,new object[]{"Temp/RH/OriginalLayout.dwlt",Enum.Parse(flags,"KeepMainWindow")});
  var game=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
  foreach(var view in Resources.FindObjectsOfTypeAll(game))game.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,3);
  return "Loaded task-intake layout "+ok;
 }
 public static string State(){
  var flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
  var logs=typeof(EditorWindow).Assembly.GetType("UnityEditor.LogEntries");object[] counts={0,0,0};logs.GetMethod("GetCountsByType",flags).Invoke(null,counts);
  var viewType=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(viewType).FirstOrDefault();
  object size=view==null?null:viewType.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)?.GetValue(view);
  var data=new{playing=EditorApplication.isPlaying,paused=EditorApplication.isPaused,compiling=EditorApplication.isCompiling,scenes=Enumerable.Range(0,SceneManager.sceneCount).Select(i=>new{SceneManager.GetSceneAt(i).path,SceneManager.GetSceneAt(i).isDirty}),selected=Selection.activeObject?Selection.activeObject.name:null,Application.targetFrameRate,Time.captureFramerate,Time.timeScale,EditorUtility.audioMasterMute,size,nativeErrors=(int)counts[0],nativeWarnings=(int)counts[1],nativeLogs=(int)counts[2],remainingFixture=File.Exists("Temp/StreetFixture.flag")};
  File.WriteAllText("docs/GiftStreet/RenderingAndHands/FINAL_EDITOR_STATE.json",JsonConvert.SerializeObject(data,Formatting.Indented));return JsonConvert.SerializeObject(data);
 }
}
