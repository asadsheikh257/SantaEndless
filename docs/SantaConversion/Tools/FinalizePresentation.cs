using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.UI;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using Object=UnityEngine.Object;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
var portrait=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runner/Characters/Santa/SantaPortrait.png");if(!portrait)throw new Exception("Native Santa portrait missing");
var runtimeScenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToHashSet();var changes=new List<object>();
foreach(string path in AssetDatabase.FindAssets("t:Scene").Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.StartsWith("Assets/"))){var existing=SceneManager.GetSceneByPath(path);bool added=!existing.IsValid()||!existing.isLoaded;var scene=added?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):existing;int changed=0;
try{var gos=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject).ToArray();
foreach(var shop in gos.Select(g=>g.GetComponent<D3ShopCharacter>()).Where(s=>s))foreach(var item in shop.ListItemShop.Where(i=>i.TypeItem==D3ItemShop.TypeItemShop.Character&&i.ID==0)){item.Image=portrait;EditorUtility.SetDirty(shop);changed++;}
foreach(var image in gos.SelectMany(g=>g.GetComponents<Image>()).Where(i=>i.sprite&&AssetDatabase.GetAssetPath(i.sprite)=="Assets/3D Runner Engine/Demo Assets/New Gui/Player(1).png")){image.sprite=portrait;EditorUtility.SetDirty(image);changed++;}
if(runtimeScenes.Contains(path))foreach(var canvas in gos.SelectMany(g=>g.GetComponents<Canvas>()).Where(c=>c.isRootCanvas)){
if(canvas.transform.Find("TopReservedContent90"))continue;
var children=canvas.transform.Cast<Transform>().ToArray();var safe=new GameObject("TopReservedContent90",typeof(RectTransform)).GetComponent<RectTransform>();safe.SetParent(canvas.transform,false);safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=Vector2.zero;safe.offsetMax=new Vector2(0,-90);safe.SetAsLastSibling();
var panels=new List<string>();var backgrounds=new List<string>();
foreach(var child in children){var rect=child as RectTransform;if(!rect)continue;if(new[]{"BG","Background","Loading","PanelFade"}.Contains(child.name))continue;var min=rect.anchorMin;var max=rect.anchorMax;var pivot=rect.pivot;var size=rect.sizeDelta;var position=rect.anchoredPosition3D;var rotation=rect.localRotation;var scale=rect.localScale;rect.SetParent(safe,false);rect.anchorMin=min;rect.anchorMax=max;rect.pivot=pivot;rect.sizeDelta=size;rect.anchoredPosition3D=position;rect.localRotation=rotation;rect.localScale=scale;panels.Add(rect.name);
foreach(var bg in rect.Cast<Transform>().OfType<RectTransform>().Where(t=>(t.name=="BG"||t.name=="Background")&&t.GetComponent<Graphic>()&&t.anchorMin==Vector2.zero&&t.anchorMax==Vector2.one)){var offset=bg.offsetMax;offset.y+=90;bg.offsetMax=offset;backgrounds.Add(AnimationUtility.CalculateTransformPath(bg,canvas.transform));}
}
changes.Add(new{operation="topReservation",path,canvas=AnimationUtility.CalculateTransformPath(canvas.transform,null),reference=canvas.GetComponent<CanvasScaler>()?.referenceResolution.ToString(),reservedUnits=90,panels,backgroundsExpanded=backgrounds,fullCanvasLayers=new[]{"BG","Background","Loading","PanelFade"}});changed++;
}
if(changed>0){EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}changes.Add(new{operation="scenePortraitsAndLayout",path,changed});
}finally{if(added)EditorSceneManager.CloseScene(scene,true);}}
AssetDatabase.SaveAssets();File.WriteAllText("docs/SantaConversion/Evidence/Presentation_Changes.json",JsonConvert.SerializeObject(changes,Formatting.Indented));return changes;
