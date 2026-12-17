using UnityEngine;
using UnityEditor;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Linq;
if(EditorApplication.isPlaying)throw new System.Exception("Stop Play");
var path="Temp/GiftRestore.json";
if(!File.Exists(path)||!File.Exists("Temp/StreetFixture.flag"))throw new System.Exception("Original snapshot required");
var rows=JArray.Parse(File.ReadAllText(path));
if(rows.Count<30)throw new System.Exception("Incomplete original save snapshot");
var keys=File.ReadAllLines("Temp/GiftTestKeys.txt");
foreach(string key in keys)PlayerPrefs.DeleteKey(key);
foreach(var r in rows){
 string key=(string)r["k"],type=(string)r["type"];
 if(type=="i")PlayerPrefs.SetInt(key,(int)r["v"]);
 else if(type=="f")PlayerPrefs.SetFloat(key,(float)r["v"]);
 else if(type=="s")PlayerPrefs.SetString(key,(string)r["v"]);
 else throw new System.Exception("Unknown type "+type);
}
PlayerPrefs.Save();
Selection.activeObject=null;
EditorApplication.isPaused=false;
return new{restored=rows.Count,removed=keys.Length,scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,dirty=UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty};
