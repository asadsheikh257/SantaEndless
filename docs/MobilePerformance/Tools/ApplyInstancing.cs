using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
if(EditorApplication.isPlaying)throw new Exception("Stop the owned Play session before editing material assets");
var experiment=JObject.Parse(File.ReadAllText("docs/MobilePerformance/Evidence/AB_instancing_ab.json"));var paths=experiment["materials"].Select(x=>(string)x["path"]).Distinct().ToArray();
if(paths.Length!=20)throw new Exception("Approval covers exactly twenty measured material paths");
var before=paths.Select(path=>{var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(!material||material.shader.name!="DenvzlaEstudio/Curved/CurvedSurface")throw new Exception("Unexpected measured material "+path);return new{path,guid=AssetDatabase.AssetPathToGUID(path),material,wasEnabled=material.enableInstancing};}).ToArray();
Undo.RecordObjects(before.Select(x=>(UnityEngine.Object)x.material).ToArray(),"Enable approved curved material instancing");
foreach(var row in before){row.material.enableInstancing=true;EditorUtility.SetDirty(row.material);AssetDatabase.SaveAssetIfDirty(row.material);}
var result=new{approvedBy="Owner explicitly approved the twenty material instancing flags in this chat",utc=DateTime.UtcNow.ToString("o"),changed=before.Count(x=>!x.wasEnabled),materials=before.Select(x=>new{x.path,x.guid,x.wasEnabled,enabled=x.material.enableInstancing,guidPreserved=x.guid==AssetDatabase.AssetPathToGUID(x.path)}),scope="Only Material.enableInstancing on the twenty measured paths. No shader, texture, mesh, camera, lighting or ProjectSettings serialization."};
File.WriteAllText("docs/MobilePerformance/Evidence/INSTANCING_APPLIED.json",JsonConvert.SerializeObject(result,Formatting.Indented));return result;
