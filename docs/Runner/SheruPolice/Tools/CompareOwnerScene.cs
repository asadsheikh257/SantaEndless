using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// Read-only native comparison of the open scene and a temporary preview
// of its saved version. References to matching scene objects are normalized.
public static class SheruOwnerSceneComparison
{
    static Dictionary<Object,string> Objects(Scene scene)
    {
        var map=new Dictionary<Object,string>();
        void Visit(Transform t,string path)
        {
            map.Add(t.gameObject,path);
            var components=t.GetComponents<Component>();
            for(int i=0;i<components.Length;i++)
                if(components[i])map.Add(components[i],path+"/"+i+":"+components[i].GetType().FullName);
            for(int i=0;i<t.childCount;i++)Visit(t.GetChild(i),path+"/"+i+":"+t.GetChild(i).name);
        }
        var roots=scene.GetRootGameObjects();
        for(int i=0;i<roots.Length;i++)Visit(roots[i].transform,i+":"+roots[i].name);
        return map;
    }
    static string Reference(Object value,Dictionary<Object,string> map)
    {
        if(!value)return "null";
        if(map.TryGetValue(value,out string path))return "scene:"+path;
        if(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(value,out string guid,out long local))
            return "asset:"+guid+":"+local;
        return "other:"+value.GetType().FullName+":"+value.name;
    }
    public static object Compare()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stopped Editor required.");
        var live=SceneManager.GetActiveScene();
        if(live.path!="Assets/SantaUI/Scenes/LoadingScene.unity"||SceneManager.sceneCount!=1)
            throw new Exception("Unexpected owner scene.");
        var saved=EditorSceneManager.OpenPreviewScene(live.path);
        try
        {
            var current=Objects(live);var original=Objects(saved);
            var a=current.ToDictionary(pair=>pair.Value,pair=>pair.Key);
            var b=original.ToDictionary(pair=>pair.Value,pair=>pair.Key);
            var differences=new List<string>();
            int properties=0;
            foreach(string path in a.Keys.Union(b.Keys))
            {
                if(!a.ContainsKey(path)||!b.ContainsKey(path)){differences.Add(path+" (object)");continue;}
                using var left=new SerializedObject(a[path]);
                using var right=new SerializedObject(b[path]);
                var cursor=left.GetIterator();
                bool child=true;
                while(cursor.Next(child))
                {
                    child=cursor.propertyType==SerializedPropertyType.Generic||cursor.propertyType==SerializedPropertyType.ManagedReference;
                    var other=right.FindProperty(cursor.propertyPath);
                    string key=path+"."+cursor.propertyPath;
                    if(other==null||other.propertyType!=cursor.propertyType){differences.Add(key);continue;}
                    properties++;
                    if(child)continue;
                    bool same=cursor.propertyType==SerializedPropertyType.ObjectReference?
                        Reference(cursor.objectReferenceValue,current)==Reference(other.objectReferenceValue,original):
                        SerializedProperty.DataEquals(cursor,other);
                    if(!same)differences.Add(key);
                }
            }
            var result=new {scene=live.path,dirty=live.isDirty,currentObjects=a.Count,savedObjects=b.Count,
                properties,exact=differences.Count==0,differences};
            File.WriteAllText("docs/Runner/SheruPolice/Evidence/OwnerSceneComparison.json",JsonConvert.SerializeObject(result,Formatting.Indented));
            return new {result.scene,result.dirty,result.currentObjects,result.savedObjects,result.properties,result.exact,
                differences=differences.Take(20).ToArray(),count=differences.Count};
        }
        finally{EditorSceneManager.ClosePreviewScene(saved);}
    }
}
