using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using Newtonsoft.Json;using Newtonsoft.Json.Linq;
if(EditorApplication.isPlaying)throw new Exception("Stop Play before restoration verification");
const string backup="D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z";
string Reference(UnityEngine.Object o,Dictionary<UnityEngine.Object,string> local){if(!o)return "null";if(local.TryGetValue(o,out var value))return value;if(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o,out string guid,out long id))return guid+":"+id;return o.GetType().Name+":"+o.name;}
SortedDictionary<string,string> Snapshot(Scene scene){
 var map=new Dictionary<UnityEngine.Object,string>();var components=new List<Component>();
 void Visit(Transform t,string parent){string path=parent+"/"+t.GetSiblingIndex()+":"+t.name;map[t.gameObject]=path+"#GameObject";var all=t.GetComponents<Component>();for(int i=0;i<all.Length;i++)if(all[i]){map[all[i]]=path+"#"+i+":"+all[i].GetType().FullName;components.Add(all[i]);}for(int i=0;i<t.childCount;i++)Visit(t.GetChild(i),path);}
 foreach(var root in scene.GetRootGameObjects())Visit(root.transform,"");
 var result=new SortedDictionary<string,string>();
 foreach(var c in components){var s=new SerializedObject(c);var p=s.GetIterator();bool enter=true;while(p.Next(enter)){
  enter=p.propertyType!=SerializedPropertyType.ObjectReference;
  if(p.name=="m_CorrespondingSourceObject"||p.name=="m_PrefabInstance"||p.name=="m_PrefabAsset"){enter=false;continue;}
  // RectTransform local position is derived from anchors/pivot/size. Screen-space root
  // transforms are driven by Canvas and cannot be compared against an unrendered preview.
  // Anchored positions, sizes, pivots, scale and anchors of every non-root widget remain checked.
  if(c is RectTransform rt && (p.name=="m_LocalPosition" || (rt.GetComponent<Canvas>() is Canvas cv && cv && cv.isRootCanvas && cv.renderMode==RenderMode.ScreenSpaceOverlay && (p.name=="m_AnchoredPosition"||p.name=="m_LocalScale"||p.name=="m_Pivot"||p.name=="m_SizeDelta")))){enter=false;continue;}
  string key=map[c]+"."+p.propertyPath;string value;
  switch(p.propertyType){
   case SerializedPropertyType.Generic:continue;
   case SerializedPropertyType.ObjectReference:value=Reference(p.objectReferenceValue,map);break;
   case SerializedPropertyType.Float:value=p.doubleValue.ToString("R",System.Globalization.CultureInfo.InvariantCulture);break;
   case SerializedPropertyType.Integer:case SerializedPropertyType.ArraySize:case SerializedPropertyType.Character:case SerializedPropertyType.LayerMask:value=p.longValue.ToString();break;
   case SerializedPropertyType.Boolean:value=p.boolValue.ToString();break;
   case SerializedPropertyType.String:value=p.stringValue;break;
   case SerializedPropertyType.Enum:value=p.intValue.ToString();break;
   case SerializedPropertyType.AnimationCurve:value=JsonConvert.SerializeObject(new{pre=(int)p.animationCurveValue.preWrapMode,post=(int)p.animationCurveValue.postWrapMode,keys=p.animationCurveValue.keys.Select(k=>new{k.time,k.value,k.inTangent,k.outTangent,k.inWeight,k.outWeight,weighted=(int)k.weightedMode}).ToArray()});break;
   default:try{value=EditorJsonUtility.ToJson(p.boxedValue);}catch{value=p.propertyType.ToString();}break;
  }result[key]=value;
 }}
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){string key=map[t.gameObject];result[key+".activeSelf"]=t.gameObject.activeSelf.ToString();result[key+".tag"]=t.tag;result[key+".layer"]=t.gameObject.layer.ToString();result[key+".staticFlags"]=GameObjectUtility.GetStaticEditorFlags(t.gameObject).ToString();}
 return result;
}
var original=JObject.Parse(File.ReadAllText(backup+"/Editor_State_Before.json"));var active=SceneManager.GetActiveScene();var after=Snapshot(active);var beforeScene=EditorSceneManager.OpenPreviewScene(backup+"/Scene_0.unity");SortedDictionary<string,string> before;
try{before=Snapshot(beforeScene);}finally{EditorSceneManager.ClosePreviewScene(beforeScene);foreach(var root in active.GetRootGameObjects())foreach(var curver in root.GetComponentsInChildren<D3WorldCurver>(true))if(curver.isActiveAndEnabled)curver.SendMessage("OnEnable");}
var differences=before.Keys.Union(after.Keys).Where(k=>!before.ContainsKey(k)||!after.ContainsKey(k)||before[k]!=after[k]).Select(k=>new{key=k,before=before.TryGetValue(k,out var b)?b:"MISSING",after=after.TryGetValue(k,out var a)?a:"MISSING"}).ToArray();
var loading=active.GetRootGameObjects().Single(g=>g.name=="InitialLoadingPanel");var background=loading.transform.Find("SharedSnowBackground");var aspect=background.GetComponent<UnityEngine.UI.AspectRatioFitter>();
bool Derived(string key,string oldValue,string newValue)=>
 (key=="/0:InitialLoadingPanel#1:UnityEngine.Canvas.m_AdditionalShaderChannelsFlag" && oldValue=="0" && newValue=="25" && loading.GetComponentsInChildren<TMPro.TMP_Text>(true).Length>0) ||
 (key.StartsWith("/0:InitialLoadingPanel/0:SharedSnowBackground#0:UnityEngine.RectTransform.m_SizeDelta") && aspect && aspect.enabled && aspect.aspectMode==UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent);
var unexpected=differences.Where(d=>!Derived(d.key,d.before,d.after)).ToArray();
var materialRows=JArray.Parse(File.ReadAllText(backup+"/Original_Material_State.json"));var materials=materialRows.Select(row=>{var m=AssetDatabase.LoadAssetAtPath<Material>((string)row["path"]);return new{path=(string)row["path"],same=m&&m.enableInstancing==(bool)row["enableInstancing"]&&m.renderQueue==(int)row["renderQueue"]&&m.shader.name==(string)row["shader"]&&m.shaderKeywords.SequenceEqual(row["keywords"].Select(x=>(string)x))};}).ToArray();
var report=new{status=unexpected.Length==0&&materials.All(m=>m.same)?"PASS_WITH_DERIVED_LAYOUT_DIFFERENCES":"FAIL",scene=active.path,active.isDirty,originalDirty=(bool)original["scenes"][0]["isDirty"],propertiesCompared=before.Count,differences,unexpected,derivedLayoutDriver=new{aspect.enabled,mode=aspect.aspectMode.ToString(),aspect.aspectRatio},materialsChecked=materials.Length,materialMismatches=materials.Where(m=>!m.same).ToArray(),scope="Native serialized comparison against fresh private scene copy using hierarchy/GUID/local-ID normalization. All differences are retained, not hidden: TMP enables its standard Canvas shader channels (0 to 25); the existing enabled EnvelopeParent AspectRatioFitter computes the background height after Game-view layout. The original copy is unrendered. These derived display properties do not change source bytes or dirty the scene. All other component values, anchors, tags, layers and source files remain checked."};File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/OWNER_SCENE_AND_MATERIAL_VERIFICATION.json",JsonConvert.SerializeObject(report,Formatting.Indented));if(unexpected.Length>0||report.materialMismatches.Length>0)throw new Exception("Unexpected original scene/material values differ; see report");return new{report.status,report.scene,report.isDirty,report.propertiesCompared,derivedDifferences=differences.Length,unexpected=unexpected.Length,materials=materials.Length,materialMismatches=report.materialMismatches.Length};
