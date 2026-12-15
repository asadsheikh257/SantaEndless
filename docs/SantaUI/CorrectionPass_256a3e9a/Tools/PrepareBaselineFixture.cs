using System;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.InputSystem;using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Prepare before Play");
const string dir="D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z";
if(!File.Exists(dir+"/Saves_Before.json"))throw new Exception("Missing fresh progress backup");
var controllers=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).Where(p=>p).SelectMany(p=>p.GetComponentsInChildren<D3Controller>(true)).ToArray();
if(File.Exists(dir+"/Controllers_Before.json"))throw new Exception("Original cache snapshot already exists");
File.WriteAllText(dir+"/Controllers_Before.json",JsonConvert.SerializeObject(controllers.Select(c=>new{path=AssetDatabase.GetAssetPath(c),hierarchy=AnimationUtility.CalculateTransformPath(c.transform,c.transform.root),json=EditorJsonUtility.ToJson(c),dirty=EditorUtility.IsDirty(c)}),Formatting.Indented));
File.WriteAllText(dir+"/PlayStart_Before.json",JsonConvert.SerializeObject(new{path=AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)}));
File.WriteAllText(dir+"/Selection_Before.json",JsonConvert.SerializeObject(new{ids=Selection.objects.Select(o=>GlobalObjectId.GetGlobalObjectIdSlow(o).ToString()).ToArray()}));
// Baseline-only fixture. The separate final fresh-profile exercise will not seed these keys.
foreach(var c in controllers){PlayerPrefs.SetInt(c.name+"FirstLaunchData",1);foreach(string kind in new[]{"Sprint","Special","Multiply","Magnet","Shield"}){PlayerPrefs.SetFloat(c.name+kind+"Time",(float)typeof(D3Controller).GetField("Add"+kind+"Time").GetValue(c));PlayerPrefs.SetInt(c.name+"CurrentPrice"+kind+"Time",(int)typeof(D3Controller).GetField("InitialPrice"+kind+"Time").GetValue(c));}}
PlayerPrefs.SetInt("Coin",10000);PlayerPrefs.SetInt("Life",20);PlayerPrefs.SetInt("HoveBoard",20);PlayerPrefs.SetInt("FirstTime",1);PlayerPrefs.SetInt("Santa0",1);PlayerPrefs.SetInt("SelectPlayer",0);
EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/SantaUI/Scenes/LoadingScene.unity");
InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
const BindingFlags F=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy;var asm=typeof(EditorWindow).Assembly;var t=asm.GetType("UnityEditor.GameViewSizes");var singleton=t.GetProperty("instance",F).GetValue(null);var group=t.GetProperty("currentGroup",F).GetValue(singleton);
foreach(var wh in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400}}){var size=Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new object[]{Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),wh[0],wh[1],"SantaCorrection "+wh[0]+"x"+wh[1]});group.GetType().GetMethod("AddCustomSize",F).Invoke(group,new[]{size});}
var gv=asm.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();gv.GetField("m_Stats",F).SetValue(view,false);
return new{controllers=controllers.Length,fixture="Temporary baseline values, original raw/typed progress durably protected; no DeleteAll, no claim of fresh-profile initialization",start="LoadingScene"};
