using UnityEngine;
using UnityEditor;
using System;
using SantaEndlessRunner;
public static class FUAuthorOptimization {
 public static string Run(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit mode required");foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}){string p="Assets/SantaUI/Resources/Routes/"+route+".prefab";var go=PrefabUtility.LoadPrefabContents(p);try{if(!go.GetComponent<SantaRouteInstancing>())go.AddComponent<SantaRouteInstancing>();PrefabUtility.SaveAsPrefabAsset(go,p);}finally{PrefabUtility.UnloadPrefabContents(go);}}return "Saved five route-specific one-shot instancing opt-ins";}
}
