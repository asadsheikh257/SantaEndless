using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
if(EditorApplication.isPlaying)throw new Exception("Stop Play first");
const string dir="D:/Projects/SantaEndless_Backups/BeforeSmoothAnimation_20261215_1226Z";
int count=0;
foreach(var row in JArray.Parse(File.ReadAllText(dir+"/Controllers_Before.json"))){
 var root=AssetDatabase.LoadAssetAtPath<GameObject>((string)row["path"]);string hierarchy=(string)row["hierarchy"];var target=(string.IsNullOrEmpty(hierarchy)?root.transform:root.transform.Find(hierarchy)).GetComponent<D3Controller>();
 if(!JToken.DeepEquals(JObject.Parse((string)row["json"]),JObject.Parse(EditorJsonUtility.ToJson(target))))throw new Exception("Unexpected cache difference: "+(string)row["path"]);if((bool)row["dirty"])EditorUtility.SetDirty(target);else EditorUtility.ClearDirty(target);count++;
}
string start=(string)JObject.Parse(File.ReadAllText(dir+"/PlayStart_Before.json"))["path"];EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(start)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(start);
var original=JArray.Parse(File.ReadAllText(dir+"/Project_Inputs_Before.json")).Select(x=>(string)x["path"]).ToHashSet();
string[] sdk={"Assets/Resources/GDKEditionAutoGen.meta","Assets/Resources/GDKEditionAutoGen/GDKEdition.asset","Assets/Resources/GDKEditionAutoGen/GDKEdition.asset.meta"};
if(sdk.Any(p=>original.Contains(p)))throw new Exception("Expected SDK paths absent in fresh baseline");
if(!Path.GetFullPath("Assets/Resources/GDKEditionAutoGen").StartsWith(Path.GetFullPath(Application.dataPath)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new Exception("SDK cleanup path outside Assets");
bool deleted=!AssetDatabase.IsValidFolder("Assets/Resources/GDKEditionAutoGen")||AssetDatabase.DeleteAsset("Assets/Resources/GDKEditionAutoGen");
var result=new{controllerCachesVerifiedUnchanged=count,playStartScene=AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene),sdkGeneratedFolderRemoved=deleted,scope="Restore only UI fixture caches and the three automatically generated SDK paths absent in the fresh baseline; no game asset saved"};
File.WriteAllText("docs/AnimationRefresh/Evidence/EXTRA_STATE_RESTORATION.json",JsonConvert.SerializeObject(result,Formatting.Indented));return result;
