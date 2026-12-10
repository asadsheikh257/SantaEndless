using System;using System.IO;using System.Linq;using UnityEditor;using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
var roots=new[]{"Assets/SheruBhai","Assets/SheruSupplied"};var all=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")).ToArray();var doomed=all.Where(p=>roots.Any(r=>p==r||p.StartsWith(r+"/"))).ToArray();var set=doomed.ToHashSet();
var consumers=all.Where(p=>!set.Contains(p)&&!AssetDatabase.IsValidFolder(p)).Select(p=>new{path=p,references=AssetDatabase.GetDependencies(p,false).Where(set.Contains).ToArray()}).Where(v=>v.references.Length>0).ToArray();
if(consumers.Length>0){File.WriteAllText("docs/SantaConversion/Evidence/Removal_Blocked_Consumers.json",JsonConvert.SerializeObject(consumers,Formatting.Indented));throw new Exception("Rebind remaining obsolete consumers before deletion: "+consumers.Length);}
var rows=doomed.Select(p=>new{path=p,guid=AssetDatabase.AssetPathToGUID(p),action="deleted",reason="Obsolete replaced character content",reverseConsumers=0}).ToArray();File.WriteAllText("docs/SantaConversion/Evidence/Deleted_Assets.json",JsonConvert.SerializeObject(rows,Formatting.Indented));
foreach(string root in roots)if(AssetDatabase.IsValidFolder(root)&&!AssetDatabase.DeleteAsset(root))throw new Exception("Delete failed: "+root);
AssetDatabase.SaveAssets();return new{deletedPaths=rows.Length,unreboundConsumers=consumers.Length,roots};
