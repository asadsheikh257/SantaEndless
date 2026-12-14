using System;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.InputSystem;using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Prepare before Play");
const string dir="D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z";
var controllers=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).Where(p=>p).SelectMany(p=>p.GetComponentsInChildren<D3Controller>(true)).ToArray();
File.WriteAllText(dir+"/Controllers_Before.json",JsonConvert.SerializeObject(controllers.Select(c=>new{path=AssetDatabase.GetAssetPath(c),hierarchy=AnimationUtility.CalculateTransformPath(c.transform,c.transform.root),json=EditorJsonUtility.ToJson(c),dirty=EditorUtility.IsDirty(c)}),Formatting.Indented));
File.WriteAllText(dir+"/PlayStart_Before.json",JsonConvert.SerializeObject(new{path=AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)}));
// Isolated test cache. Seed upgrade defaults to bypass the shipped LoadData's
// Editor-only SaveAssets/Refresh side effects; this is NOT a first-launch test.
PlayerPrefs.DeleteAll();
foreach(var c in controllers){string name=c.gameObject.name;PlayerPrefs.SetInt(name+"FirstLaunchData",1);
 foreach(string kind in new[]{"Sprint","Special","Multiply","Magnet","Shield"}){
  PlayerPrefs.SetFloat(name+kind+"Time",(float)typeof(D3Controller).GetField("Add"+kind+"Time").GetValue(c));
  PlayerPrefs.SetInt(name+"CurrentPrice"+kind+"Time",(int)typeof(D3Controller).GetField("InitialPrice"+kind+"Time").GetValue(c));
 }}
PlayerPrefs.SetInt("Coin",10000);PlayerPrefs.SetInt("Life",5);PlayerPrefs.SetInt("HoveBoard",3);PlayerPrefs.SetInt("FirstTime",1);PlayerPrefs.SetInt("Santa0",1);PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetInt("BestScore",0);
EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/3D Runner Engine/SceneGame/Menu.unity");
InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
const BindingFlags F=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy;
var asm=typeof(EditorWindow).Assembly;var sizes=asm.GetType("UnityEditor.GameViewSizes");var singleton=sizes.GetProperty("instance",F).GetValue(null);var group=sizes.GetProperty("currentGroup",F).GetValue(singleton);var sizeType=asm.GetType("UnityEditor.GameViewSizeType");var size=Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new object[]{Enum.Parse(sizeType,"FixedResolution"),720,1280,"SantaUI 720x1280"});group.GetType().GetMethod("AddCustomSize",F).Invoke(group,new[]{size});
return new{fixture="Isolated profile: Coin=10000; Life=5; HoveBoard=3; owned Santa ID0; BestScore=0; upgrade defaults seeded to avoid asset-saving first-launch branch",controllers=controllers.Length,startScene="Menu",services="Runtime guard must be installed before entering a title/game scene"};
