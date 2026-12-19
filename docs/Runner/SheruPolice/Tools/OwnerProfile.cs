using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SheruOwnerProfile
{
    const string Root="D:/Projects/SheruKiAseiTesi/SourceArt/SheruPolice_20261219/Profile/";
    const string Active="Temp/SheruPoliceQA/OwnerProfile.active";
    const string RegistryPath=@"Software\Unity\UnityEditor\DefaultCompany\Santa Endless Runner";
    static bool IsOwner=>Application.dataPath=="D:/Projects/SheruKiAseiTesi/Assets"&&Application.productName=="Santa Endless Runner";
    static string ID(string raw)=>Regex.Replace(raw,@"_h\d+$","");
    static bool IsGame(string raw)=>!raw.StartsWith("unity",StringComparison.OrdinalIgnoreCase);
    static bool Float(string k)=>k=="SFXVolume"||k=="musicVolume"||Regex.IsMatch(k,@"^Player\(\d+\)(SprintTime|SpecialTime|MultiplyTime|MagnetTime|ShieldTime)$");
    static JArray Live(){using var key=Registry.CurrentUser.OpenSubKey(RegistryPath);return JArray.FromObject(key.GetValueNames().Where(IsGame).OrderBy(n=>n).Select(name=>{object value=key.GetValue(name);return new{name,kind=(int)key.GetValueKind(name),binary=value is byte[],value=value is byte[] b?(object)BitConverter.ToString(b).Replace("-","").ToLowerInvariant():value};}));}
    static JArray Prior()=>JArray.Parse(File.ReadAllText(Root+"Raw.json"));
    static JArray Typed()=>JArray.Parse(File.ReadAllText(Root+"Typed.json"));
    static string[] Keys()=>Prior().Select(v=>ID((string)v["name"])).ToArray();
    static string[] Errors(){var live=Live().ToDictionary(x=>(string)x["name"]);var prior=Prior().ToDictionary(x=>(string)x["name"]);return live.Keys.Union(prior.Keys).Where(k=>!live.ContainsKey(k)||!prior.ContainsKey(k)||!JToken.DeepEquals(live[k],prior[k])).Select(ID).ToArray();}
    static EditorWindow View(){var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");return Resources.FindObjectsOfTypeAll(type).Cast<EditorWindow>().First();}
    static PropertyInfo Size(EditorWindow view)=>view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
    public static object Snapshot()
    {
        if(!IsOwner||EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(Active)||File.Exists(Root+"Raw.json"))throw new Exception("Stopped owner Editor and new backup required");
        PlayerPrefs.Save();Directory.CreateDirectory(Root);var raw=Live();var data=new JArray();
        foreach(var row in raw){string k=ID((string)row["name"]);if(!PlayerPrefs.HasKey(k))throw new Exception("Unknown key "+k);var typed=new JObject{{"k",k}};
            if(Float(k)){float v=PlayerPrefs.GetFloat(k,float.NaN);if(float.IsNaN(v))throw new Exception("Float mismatch "+k);typed["f"]=BitConverter.ToInt32(BitConverter.GetBytes(v),0);}
            else if((bool)row["binary"]){string v=PlayerPrefs.GetString(k,"~absent");if(v=="~absent")throw new Exception("String mismatch "+k);typed["s"]=v;}
            else{int v=PlayerPrefs.GetInt(k,int.MinValue);if(v==int.MinValue)throw new Exception("Int mismatch "+k);typed["i"]=v;}data.Add(typed);}
        File.WriteAllText(Root+"Raw.json",raw.ToString());File.WriteAllText(Root+"Typed.json",data.ToString());
        var view=View();File.WriteAllText(Root+"Settings.json",JsonConvert.SerializeObject(new{gameViewIndex=(int)Size(view).GetValue(view),audioMute=EditorUtility.audioMasterMute,Application.targetFrameRate,Application.runInBackground,Time.captureFramerate,Time.timeScale,QualitySettings.vSyncCount,selection=Selection.activeObject?GlobalObjectId.GetGlobalObjectIdSlow(Selection.activeObject).ToString():""}));
        if(Errors().Length!=0||!Keys().Contains("Coin")||!Keys().Contains("Life"))throw new Exception("Backup failed");
        return new{count=data.Count,floats=data.Count(v=>v["f"]!=null),strings=data.Count(v=>v["s"]!=null),ints=data.Count(v=>v["i"]!=null),verified=true};
    }
    public static object Begin()
    {
        if(!IsOwner||EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(Active)||Errors().Length!=0)throw new Exception("Unchanged stopped owner backup required");
        var scene=SceneManager.GetActiveScene();if(!scene.path.StartsWith("Assets/SantaUI/Scenes/"))throw new Exception("Expected saved production scene; do not switch an unsaved scene");
        File.WriteAllText(Root+"Scene.json",JsonConvert.SerializeObject(new{scene=scene.path,dirty=scene.isDirty}));
        Directory.CreateDirectory(Path.GetDirectoryName(Active));File.WriteAllText(Active,"Owner profile isolated");foreach(string k in Keys())PlayerPrefs.DeleteKey(k);PlayerPrefs.Save();
        return new{isolated=Keys().All(k=>!PlayerPrefs.HasKey(k)),count=Keys().Length,scene=scene.path,dirty=scene.isDirty};
    }
    public static object Inspect(){if(!IsOwner||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Active))throw new Exception("Isolated Edit Mode required");return new{extra=Live().Select(v=>ID((string)v["name"])).Except(Keys()).ToArray()};}
    public static object Restore()
    {
        if(!IsOwner||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Active))throw new Exception("Isolated Edit Mode required");
        var extra=Live().Select(v=>ID((string)v["name"])).Except(Keys()).ToArray();var allow=File.ReadAllLines(Root+"Extra.txt");if(extra.Except(allow).Any())throw new Exception("Unexpected test keys");
        foreach(string k in extra)PlayerPrefs.DeleteKey(k);
        var typed=Typed();foreach(var row in typed){string k=(string)row["k"];if(row["f"]!=null)PlayerPrefs.SetFloat(k,BitConverter.ToSingle(BitConverter.GetBytes((int)row["f"]),0));else if(row["s"]!=null)PlayerPrefs.SetString(k,(string)row["s"]);else PlayerPrefs.SetInt(k,(int)row["i"]);}
        PlayerPrefs.Save();var settings=JObject.Parse(File.ReadAllText(Root+"Settings.json"));var view=View();Size(view).SetValue(view,(int)settings["gameViewIndex"]);view.Repaint();
        EditorUtility.audioMasterMute=(bool)settings["audioMute"];Application.targetFrameRate=(int)settings["targetFrameRate"];Application.runInBackground=(bool)settings["runInBackground"];Time.captureFramerate=(int)settings["captureFramerate"];Time.timeScale=(float)settings["timeScale"];QualitySettings.vSyncCount=(int)settings["vSyncCount"];
        string selection=(string)settings["selection"];Selection.activeObject=GlobalObjectId.TryParse(selection,out var selected)?GlobalObjectId.GlobalObjectIdentifierToObjectSlow(selected):null;
        var errors=Errors();if(errors.Length!=0)throw new Exception("Raw preference mismatch: "+string.Join(",",errors));
        var scene=SceneManager.GetActiveScene();var before=JObject.Parse(File.ReadAllText(Root+"Scene.json"));
        var result=new{restored=typed.Count,testOnlyRemoved=extra.Length,rawKeyTypeValueDifferences=0,scene=scene.path,sceneDirty=scene.isDirty,sceneMatched=scene.path==(string)before["scene"],dirtyMatched=scene.isDirty==(bool)before["dirty"],playing=EditorApplication.isPlaying,utc=DateTime.UtcNow};
        string destination="docs/Runner/SheruPolice/Evidence/OwnerRestoration.json";Directory.CreateDirectory(Path.GetDirectoryName(destination));File.WriteAllText(destination,JsonConvert.SerializeObject(result,Formatting.Indented));
        File.Move(Active,Root+"Fixture-"+DateTime.UtcNow.Ticks+".closed");return result;
    }
}
