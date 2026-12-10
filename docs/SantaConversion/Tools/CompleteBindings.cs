using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Newtonsoft.Json;using Object=UnityEngine.Object;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
AssetDatabase.ImportAsset("Assets/Runner/Shaders/CurvedCharacterTransparent.shader",ImportAssetOptions.ForceSynchronousImport);
var hair=AssetDatabase.LoadAssetAtPath<Material>("Assets/Ergin3d/Santa Claus/Materials/Santa Beard and Eyes.mat");hair.shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Runner/Shaders/CurvedCharacterTransparent.shader");hair.renderQueue=3000;EditorUtility.SetDirty(hair);
var santa=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runner/Characters/Santa/SantaPlayer.prefab").GetComponent<D3Controller>();
var rows=new System.Collections.Generic.List<object>();
foreach(string path in AssetDatabase.FindAssets("t:Scene").Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.StartsWith("Assets/"))){var current=SceneManager.GetSceneByPath(path);bool added=!current.IsValid()||!current.isLoaded;var scene=added?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):current;int changed=0;
try{var gos=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject).ToArray();
foreach(var game in gos.Select(g=>g.GetComponent<D3GameController>()).Where(g=>g)){if(game.playerPref.Count>0&&game.playerPref[0]!=santa){game.playerPref[0]=santa;EditorUtility.SetDirty(game);changed++;}}
foreach(var shop in gos.Select(g=>g.GetComponent<D3ShopCharacter>()).Where(s=>s)){foreach(var item in shop.ListItemShop.Where(i=>i.TypeItem==D3ItemShop.TypeItemShop.Character&&i.ID==0)){item.OnlyForCharacterTypeAddPrefab=santa;item.Name="Santa";EditorUtility.SetDirty(shop);changed++;}}
if(changed>0){EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}rows.Add(new{path,bindingsChanged=changed});
}finally{if(added)EditorSceneManager.CloseScene(scene,true);}}
AssetDatabase.SaveAssets();File.WriteAllText("docs/SantaConversion/Evidence/Scene_Bindings.json",JsonConvert.SerializeObject(rows,Formatting.Indented));return rows;
