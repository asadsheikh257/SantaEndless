using System;using System.IO;using System.Globalization;using UnityEditor;using UnityEngine;
if(EditorApplication.isPlaying)throw new Exception("Stop before this native prefab-duration trial");
string path="Assets/SantaUI/Prefabs/InitialLoadingPanel.prefab";float value=float.Parse(File.ReadAllText("Temp/SantaUI_initial_minimum.txt"),CultureInfo.InvariantCulture);
var root=PrefabUtility.LoadPrefabContents(path);try{root.GetComponent<SantaEndless.UI.SantaLoader>().minimumDuration=value;PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}return new{path,minimum=value};
