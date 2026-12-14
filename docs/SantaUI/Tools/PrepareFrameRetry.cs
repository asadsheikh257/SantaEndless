using System;using System.Linq;using System.Reflection;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.InputSystem;
if(EditorApplication.isPlaying)throw new Exception("Prepare before Play");
// Reuse the original durable backup. Never overwrite the original controller/preferences snapshots.
PlayerPrefs.DeleteAll();
var controllers=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).Where(p=>p).SelectMany(p=>p.GetComponentsInChildren<D3Controller>(true)).ToArray();
foreach(var c in controllers){PlayerPrefs.SetInt(c.name+"FirstLaunchData",1);foreach(string kind in new[]{"Sprint","Special","Multiply","Magnet","Shield"}){PlayerPrefs.SetFloat(c.name+kind+"Time",(float)typeof(D3Controller).GetField("Add"+kind+"Time").GetValue(c));PlayerPrefs.SetInt(c.name+"CurrentPrice"+kind+"Time",(int)typeof(D3Controller).GetField("InitialPrice"+kind+"Time").GetValue(c));}}
PlayerPrefs.SetInt("Coin",10000);PlayerPrefs.SetInt("Life",5);PlayerPrefs.SetInt("HoveBoard",3);PlayerPrefs.SetInt("FirstTime",1);PlayerPrefs.SetInt("Santa0",1);PlayerPrefs.SetInt("SelectPlayer",0);
EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/SantaUI/Scenes/LoadingScene.unity");
InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
const BindingFlags F=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy;var asm=typeof(EditorWindow).Assembly;
var type=asm.GetType("UnityEditor.GameViewSizes");var singleton=type.GetProperty("instance",F).GetValue(null);var group=type.GetProperty("currentGroup",F).GetValue(singleton);
var size=Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new object[]{Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),720,1280,"SantaUI 720x1280"});group.GetType().GetMethod("AddCustomSize",F).Invoke(group,new[]{size});
var gv=asm.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();gv.GetField("m_Stats",F).SetValue(view,false);
return new{fixture="Isolated, original backup retained; local UI entry; no services",controllers=controllers.Length};
