using System;using System.IO;using UnityEditor;using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;Folder(Path.GetDirectoryName(path).Replace('\\','/'));AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'),Path.GetFileName(path));}
Folder("Assets/Runner/Characters/Santa");Folder("Assets/Runner/Shaders");
var pairs=new[]{new{old="Assets/SheruSupplied/Prefabs/Player(1).prefab",next="Assets/Runner/Characters/Santa/SantaPlayer.prefab"},new{old="Assets/SheruSupplied/Shaders/SheruCurvedAlbedoDoubleSided.shader",next="Assets/Runner/Shaders/CurvedCharacter.shader"}};
var rows=new System.Collections.Generic.List<object>();
foreach(var p in pairs){string guid=AssetDatabase.AssetPathToGUID(p.old);if(string.IsNullOrEmpty(guid))throw new Exception("Missing original: "+p.old);string error=AssetDatabase.MoveAsset(p.old,p.next);if(error!="")throw new Exception(error);rows.Add(new{original=p.old,replacement=p.next,guid,preserved=AssetDatabase.AssetPathToGUID(p.next)==guid});}
AssetDatabase.SaveAssets();File.WriteAllText("docs/SantaConversion/Evidence/Shared_Assets_Moved.json",JsonConvert.SerializeObject(rows,Formatting.Indented));return rows;
