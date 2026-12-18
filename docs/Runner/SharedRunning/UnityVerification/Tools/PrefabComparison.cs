using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class PrefabComparison {
 static string Relative(Transform t,Transform root){
  if(t==root)return "$";
  return Relative(t.parent,root)+"/"+t.GetSiblingIndex()+":"+t.name;
 }
 static string Ref(Object obj,Transform root){
  if(!obj)return "null";
  var t=(obj as Component)?.transform ?? (obj as GameObject)?.transform;
  if(t&&t.IsChildOf(root)){
   if(obj is Component c)return Relative(t,root)+":"+c.GetType().FullName+":"+Array.IndexOf(t.GetComponents<Component>(),c);
   return Relative(t,root)+":GameObject";
  }
  if(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj,out string guid,out long id))
   return guid+":"+id+":"+obj.name;
  return obj.GetType().FullName+":"+obj.name;
 }
 static string Value(SerializedProperty p,Transform root){
  switch(p.propertyType){
   case SerializedPropertyType.Integer:return p.longValue.ToString();
   case SerializedPropertyType.Boolean:return p.boolValue.ToString();
   case SerializedPropertyType.Float:return p.doubleValue.ToString("G10",System.Globalization.CultureInfo.InvariantCulture);
   case SerializedPropertyType.String:return p.stringValue;
   case SerializedPropertyType.Color:return p.colorValue.ToString("F6");
   case SerializedPropertyType.ObjectReference:return Ref(p.objectReferenceValue,root);
   case SerializedPropertyType.LayerMask:return p.intValue.ToString();
   case SerializedPropertyType.Enum:return p.intValue.ToString();
   case SerializedPropertyType.Vector2:return p.vector2Value.ToString("F6");
   case SerializedPropertyType.Vector3:return p.vector3Value.ToString("F6");
   case SerializedPropertyType.Vector4:return p.vector4Value.ToString("F6");
   case SerializedPropertyType.Quaternion:return p.quaternionValue.ToString("F6");
   case SerializedPropertyType.Rect:return p.rectValue.ToString();
   case SerializedPropertyType.Bounds:return p.boundsValue.ToString("F6");
   case SerializedPropertyType.ArraySize:return p.intValue.ToString();
   case SerializedPropertyType.Character:return p.intValue.ToString();
   case SerializedPropertyType.AnimationCurve:return string.Join("|",p.animationCurveValue.keys.Select(k=>$"{k.time:R},{k.value:R},{k.inTangent:R},{k.outTangent:R}"));
   default:return p.propertyType.ToString();
  }
 }
 static Dictionary<string,string> Read(GameObject go){
  var result=new Dictionary<string,string>();var root=go.transform;
  foreach(var t in root.GetComponentsInChildren<Transform>(true)){
   var path=Relative(t,root);result[path+"/active"]=t.gameObject.activeSelf.ToString();result[path+"/layer"]=t.gameObject.layer.ToString();result[path+"/tag"]=t.gameObject.tag;
   var components=t.GetComponents<Component>();
   for(int i=0;i<components.Length;i++){
    var c=components[i];string prefix=path+"/component:"+i;
    result[prefix]=c?c.GetType().FullName:"MissingScript";if(!c)continue;
    var serialized=new SerializedObject(c);var p=serialized.GetIterator();bool enter=true;
    while(p.Next(enter)){
     enter=true;
     if(p.propertyPath=="sharedContact"||p.propertyPath=="m_ObjectHideFlags"||p.propertyPath=="m_CorrespondingSourceObject"||
        p.propertyPath=="m_PrefabInstance"||p.propertyPath=="m_PrefabAsset"||p.propertyPath=="m_GameObject"||p.propertyPath=="m_EditorClassIdentifier"){
        enter=false;continue;
     }
     if(p.propertyType!=SerializedPropertyType.Generic&&p.propertyType!=SerializedPropertyType.ManagedReference)
      result[prefix+"/"+p.propertyPath]=Value(p,root);
    }
   }
  }
  return result;
 }
 public static object Run(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit Mode required");
  const string temp="Assets/__SharedRunningVerificationTemporary";
  if(AssetDatabase.IsValidFolder(temp)||Directory.Exists(temp))throw new Exception("Temporary comparison path already exists");
  AssetDatabase.CreateFolder("Assets","__SharedRunningVerificationTemporary");var report=new List<object>();
  try{
   for(int i=0;i<8;i++){
    string source=$"{temp}/Player{i}.prefab";
    string actual=i==0?"Assets/Runner/Characters/Santa/Player(1).prefab":$"Assets/3D Runner Engine/Prefabs/Character/Player({i+1}).prefab";
    File.Copy($"Temp/SharedRunningQA/CompareSource/Player{i}.prefab",source);
    AssetDatabase.ImportAsset(source,ImportAssetOptions.ForceSynchronousImport);
    var a=PrefabUtility.LoadPrefabContents(source);var b=PrefabUtility.LoadPrefabContents(actual);
    try{
     var before=Read(a);var after=Read(b);
     var all=before.Keys.Union(after.Keys);
     var differences=all.Where(k=>!before.ContainsKey(k)||!after.ContainsKey(k)||before[k]!=after[k])
      .Select(k=>new{property=k,before=before.TryGetValue(k,out var l)?l:null,after=after.TryGetValue(k,out var r)?r:null}).ToArray();
     var manager=b.GetComponent<D3AnimationManager>();var capsule=b.GetComponent<CharacterController>();
     report.Add(new{id=i,actual,beforeProperties=before.Count,afterProperties=after.Count,differences,
       avatar=AssetDatabase.GetAssetPath(manager.m_Animator.avatar),controller=AssetDatabase.GetAssetPath(manager.m_Animator.runtimeAnimatorController),
       characterController=new{capsule.height,capsule.radius,center=capsule.center.ToString("F5"),capsule.skinWidth},calibration=new{
        manager.sharedContact.cadenceScale,leftPoints=manager.sharedContact.left.heelEnvelope.Length+manager.sharedContact.left.toeEnvelope.Length,
        rightPoints=manager.sharedContact.right.heelEnvelope.Length+manager.sharedContact.right.toeEnvelope.Length,
        leftPhase=manager.sharedContact.left.phase,rightPhase=manager.sharedContact.right.phase}});
    }finally{PrefabUtility.UnloadPrefabContents(a);PrefabUtility.UnloadPrefabContents(b);}
   }
  }finally{AssetDatabase.DeleteAsset(temp);}
  File.WriteAllText("docs/Runner/SharedRunning/UnityVerification/PrefabComparison.json",JsonConvert.SerializeObject(report,Formatting.Indented));
  return report;
 }
}
