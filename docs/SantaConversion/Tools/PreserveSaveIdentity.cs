using System;using UnityEngine;using UnityEditor;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
const string path="Assets/Runner/Characters/Santa/SantaPlayer.prefab";
var root=PrefabUtility.LoadPrefabContents(path);
try{root.name="Player(1)";root.GetComponent<D3Controller>().Name="Santa";PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
AssetDatabase.SaveAssets();return new{path,rootName="Player(1)",reason="The kit derives upgrade save keys from the prefab root name; keep their existing neutral prefix.",selectionId=0};
