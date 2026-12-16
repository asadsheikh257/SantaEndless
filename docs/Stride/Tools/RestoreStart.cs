using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
if(EditorApplication.isPlaying)throw new Exception("Stop Play first");
const string dir="D:/Projects/SantaEndless_Backups/Stride_71a13_20261216";
int count=0;
foreach(var row in JArray.Parse(File.ReadAllText(dir+"/Controllers_Before.json"))){
 var root=AssetDatabase.LoadAssetAtPath<GameObject>((string)row["path"]);string hierarchy=(string)row["hierarchy"];var target=(string.IsNullOrEmpty(hierarchy)?root.transform:root.transform.Find(hierarchy)).GetComponent<D3Controller>();
 if(!JToken.DeepEquals(JObject.Parse((string)row["json"]),JObject.Parse(EditorJsonUtility.ToJson(target))))throw new Exception("Unexpected cache difference: "+(string)row["path"]);if((bool)row["dirty"])EditorUtility.SetDirty(target);else EditorUtility.ClearDirty(target);count++;
}
string start=(string)JObject.Parse(File.ReadAllText(dir+"/PlayStart_Before.json"))["path"];EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(start)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(start);
