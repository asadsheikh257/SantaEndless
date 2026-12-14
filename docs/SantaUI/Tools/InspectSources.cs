using System; using System.Linq; using UnityEngine; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine.U2D; using UnityEditor.U2D;
var scenes=new[]{"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/TitleInfintyRunner.unity","Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity"};
var rows=new System.Collections.Generic.List<object>();
foreach(var p in scenes){var s=EditorSceneManager.OpenPreviewScene(p);try{rows.Add(new{path=p,roots=s.GetRootGameObjects().Select(r=>new{name=r.name,children=r.GetComponentsInChildren<Transform>(true).Select(t=>new{path=t.name,components=t.GetComponents<Component>().Where(c=>c).Select(c=>c.GetType().Name).ToArray()}).ToArray()}).ToArray()});}finally{EditorSceneManager.ClosePreviewScene(s);}}
var atlases=AssetDatabase.FindAssets("t:SpriteAtlas").Select(AssetDatabase.GUIDToAssetPath).Select(p=>{var a=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(p);return new{path=p,packables=a?SpriteAtlasExtensions.GetPackables(a).Select(AssetDatabase.GetAssetPath).ToArray():new string[0]};}).ToArray();
System.IO.File.WriteAllText("docs/SantaUI/Evidence/SOURCE_NATIVE_HIERARCHY.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));
return new{hierarchy="SOURCE_NATIVE_HIERARCHY.json",atlases};

