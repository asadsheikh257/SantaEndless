using System; using System.Linq; using System.Reflection; using UnityEngine; using UnityEditor; using UnityEditor.SceneManagement;
if(EditorApplication.isPlaying)throw new Exception("Stop before setting test entry");
PlayerPrefs.SetInt("Coin",30000);PlayerPrefs.SetInt("Life",30);PlayerPrefs.SetInt("HoveBoard",20);PlayerPrefs.SetInt("BestScore",0);PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetInt("Santa0",1);PlayerPrefs.SetInt("FirstTime",1);
EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/SantaUI/Scenes/LoadingScene.unity");
const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.FlattenHierarchy;
var asm=typeof(EditorWindow).Assembly;var t=asm.GetType("UnityEditor.GameViewSizes");var singleton=t.GetProperty("instance",F).GetValue(null);var group=t.GetProperty("currentGroup",F).GetValue(singleton);var type=asm.GetType("UnityEditor.GameViewSizeType");
foreach(var size in new[]{new[]{768,1024},new[]{1080,2400}}){var item=Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new object[]{Enum.Parse(type,"FixedResolution"),size[0],size[1],"SantaUI "+size[0]+"x"+size[1]});group.GetType().GetMethod("AddCustomSize",F).Invoke(group,new[]{item});}
return new{start="LoadingScene",fixture="Isolated test wallet:30000 coins,30 Life,20 board uses; original owner progress separately backed up"};
