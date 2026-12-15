using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.U2D;using UnityEngine.U2D;using UnityEditor.SceneManagement;using TMPro;using SantaEndless.UI;
if(EditorApplication.isPlaying)throw new Exception("Native validation requires stopped Editor");
var art=AssetDatabase.LoadAssetAtPath<SantaUIAssets>("Assets/SantaUI/Generated/SantaUIAssets.asset");
var atlases=AssetDatabase.FindAssets("t:SpriteAtlas",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<SpriteAtlas>).Where(a=>a).ToArray();
var csv=new List<string>{"key,path,guid,local_id,atlas,border_LBRT,mode"};
foreach(var e in art.sprites){AssetDatabase.TryGetGUIDAndLocalFileIdentifier(e.sprite,out string guid,out long id);var owners=atlases.Where(a=>a.CanBindTo(e.sprite)).ToArray();if(owners.Length!=1)throw new Exception(e.key+" owner count "+owners.Length);var b=e.sprite.border;csv.Add(string.Join(",",new[]{e.key,"\""+AssetDatabase.GetAssetPath(e.sprite)+"\"",guid,id.ToString(),"\""+AssetDatabase.GetAssetPath(owners[0])+"\"","\""+b.x+";"+b.y+";"+b.z+";"+b.w+"\"",b.sqrMagnitude>0?"Sliced":"Simple"}));}
File.WriteAllLines("docs/SantaUI/CorrectionPass_256a3e9a/ASSET_REUSE.csv",csv);
string required=string.Concat(Enumerable.Range(32,95).Select(c=>(char)c))+"×’–…";
foreach(var f in new[]{art.displayFont,art.bodyFont}){var missing=required.Where(c=>!f.HasCharacter(c)).ToArray();if(missing.Length>0)throw new Exception(f.name+" missing "+new string(missing));if(f.atlasPopulationMode!=AtlasPopulationMode.Static)throw new Exception("Dynamic font "+f.name);}
var panels=new List<string>{"scene,panel,prefab,active_in_saved_scene"};var diagnostics=new List<object>();
string Quote(string value)=>"\""+value.Replace("\"","\"\"")+"\"";
string Hierarchy(Transform t)=>t.parent?Hierarchy(t.parent)+"/"+t.name:t.name;
var controls=new List<string>{"scene,hierarchy,component,action,argument,registration"};
foreach(var path in new[]{"LoadingScene","MainScene","GameScene"}.Select(n=>"Assets/SantaUI/Scenes/"+n+".unity")){
 var scene=EditorSceneManager.OpenPreviewScene(path);try{
  foreach(var root in scene.GetRootGameObjects()){
   foreach(var t in root.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script "+path+"/"+t.name);
   foreach(var p in root.GetComponentsInChildren<SantaPanel>(true))panels.Add("\""+path+"\","+p.id+",\""+PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p)+"\","+p.gameObject.activeSelf);
   foreach(var loader in root.GetComponentsInChildren<SantaLoader>(true))panels.Add("\""+path+"\","+loader.name+",\""+PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(loader)+"\","+loader.gameObject.activeSelf);
   foreach(var action in root.GetComponentsInChildren<SantaAction>(true))controls.Add(string.Join(",",Quote(path),Quote(Hierarchy(action.transform)),"SantaAction",Quote(action.action),action.argument.ToString(),Quote("Awake: Button.onClick.AddListener(Invoke) -> parent SantaScreen.Command; removed OnDestroy")));
   foreach(var settings in root.GetComponentsInChildren<SantaSettings>(true))foreach(var slider in new[]{settings.music,settings.sfx})controls.Add(string.Join(",",Quote(path),Quote(Hierarchy(slider.transform)),"Slider",slider==settings.music?"Music":"Sfx","",Quote("SantaSettings.Awake: onValueChanged -> D3SoundManager; Bind sets without notify; native persistence on Back")));
   foreach(var flow in root.GetComponentsInChildren<SantaFlow>(true))if(!flow.coldEntry){string shared="Assets/SantaUI/Resources/"+flow.transitionLoaderResource+".prefab";if(!AssetDatabase.LoadAssetAtPath<GameObject>(shared))throw new Exception("Shared loader resource missing "+shared);panels.Add(Quote(path)+",TransitionLoadingPanel (resource reference),"+Quote(shared)+",False");}
  }
  var dependencies=AssetDatabase.GetDependencies(path,true);
  if(dependencies.Any(p=>p.EndsWith("SantaUIAssets.asset")))throw new Exception("Authoring catalog retained in "+path);
  if(path.EndsWith("GameScene.unity") && dependencies.Any(p=>p.Contains("Backgrounds/")||p.Contains("portrait_character_")))throw new Exception("Menu art retained by game scene");
  diagnostics.Add(new{path,dependencies=dependencies.Length,rootCount=scene.rootCount});
 }finally{EditorSceneManager.ClosePreviewScene(scene);}
}
File.WriteAllLines("docs/SantaUI/CorrectionPass_256a3e9a/SCENE_PANEL_REGISTER.csv",panels);
File.WriteAllLines("docs/SantaUI/CorrectionPass_256a3e9a/CONTROL_REGISTER.csv",controls);
var loaders=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/SantaUI"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).Where(p=>p&&p.GetComponent<SantaLoader>()).ToArray();if(loaders.Length!=2)throw new Exception("Loader asset count "+loaders.Length);
var report=new{status="PASS",sprites=art.sprites.Length,atlases=atlases.Length,loaders=loaders.Select(p=>new{path=AssetDatabase.GetAssetPath(p),guid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(p)),p.GetComponent<SantaLoader>().minimumDuration}).ToArray(),fonts=new[]{art.displayFont.name,art.bodyFont.name},requiredGlyphs=required.Length,scenes=diagnostics,atlasOwnership=atlases.Select(a=>new{path=AssetDatabase.GetAssetPath(a),a.spriteCount,packables=SpriteAtlasExtensions.GetPackables(a).Select(AssetDatabase.GetAssetPath).ToArray()}).ToArray()};
File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/NATIVE_VALIDATION.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));return new{report.status,report.sprites,report.atlases,loaders=loaders.Length,report.requiredGlyphs};
