using System;using System.IO;using System.Linq;using System.Text.RegularExpressions;using UnityEngine;using UnityEditor;using Microsoft.Win32;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
if(EditorApplication.isPlaying)throw new Exception("Stop before swapping profile");
const string backup="D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z";
if(!File.Exists(backup+"/Saves_Before.json")||!File.Exists(backup+"/Project_Before_UI.zip"))throw new Exception("Verified owner checkpoint missing");
var names=new System.Collections.Generic.List<string>();using(var key=Registry.CurrentUser.OpenSubKey(@"Software\Unity\UnityEditor\"+PlayerSettings.companyName+@"\"+PlayerSettings.productName)){foreach(var name in key.GetValueNames())names.Add(Regex.Replace(name,@"_h\d+$",""));}
if(names.Count==0)throw new Exception("Refuse empty/incorrect owner registry context");
// Isolated key-set swap inside the already-backed-up game profile. No application
// identity/settings change and no Unity-global EditorPrefs deletion. Do not seed keys.
foreach(string name in names)PlayerPrefs.DeleteKey(name);PlayerPrefs.Save();
if(names.Any(PlayerPrefs.HasKey))throw new Exception("Fresh key-set not empty");
var result=new{status="PREPARED",clearedProjectValues=names.Count,upgradeKeysSeeded=0,walletSeeded=false,company=PlayerSettings.companyName,product=PlayerSettings.productName,method="Temporarily empty only this game's backed-up PlayerPrefs key set through native typed cache. Same Editor, no global DeleteAll or identity change. Exact original types/raw bytes restored at task end.",protectedOriginalValues=JObject.Parse(File.ReadAllText(backup+"/Saves_Before.json"))["values"].Count()};
File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/FRESH_PROFILE_PREPARATION.json",JsonConvert.SerializeObject(result,Formatting.Indented));return result;
