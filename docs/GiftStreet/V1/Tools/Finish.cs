using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Stopped Editor expected");
var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.LogEntries");
object[] count={0,0,0};type.GetMethod("GetCountsByType",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic).Invoke(null,count);
var gameView=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
var view=Resources.FindObjectsOfTypeAll(gameView).First();
var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
gameView.GetProperty("selectedSizeIndex",flags).SetValue(view,3);
((EditorWindow)view).Repaint();
var result=new {unity=Application.unityVersion,playing=EditorApplication.isPlaying,scene=SceneManager.GetActiveScene().path,dirty=SceneManager.GetActiveScene().isDirty,scenes=SceneManager.sceneCount,
 selected=Selection.activeObject?Selection.activeObject.name:null,
 gameViewSize=gameView.GetProperty("selectedSizeIndex",flags).GetValue(view),
 EditorSettings.serializationMode,Application.targetFrameRate,QualitySettings.vSyncCount,EditorUtility.audioMasterMute,
 errors=(int)count[0],warnings=(int)count[1],logs=(int)count[2],pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?.name};
File.WriteAllText("docs/GiftStreet/V1/FINAL_EDITOR_STATE.json",JsonConvert.SerializeObject(result,Formatting.Indented));
return result;
