using System;using System.IO;using System.Linq;using System.Globalization;using System.Text.RegularExpressions;using UnityEngine;using UnityEditor;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using Object=UnityEngine.Object;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
float[] Numbers(string text)=>Regex.Matches(text,@"[-+]?(?:\d+\.?\d*|\.\d+)(?:[Ee][-+]?\d+)?").Cast<Match>().Select(m=>float.Parse(m.Value,CultureInfo.InvariantCulture)).ToArray();
Vector3 V(string text){var n=Numbers(text);return new Vector3(n[0],n[1],n[2]);}Quaternion Q(string text){var n=Numbers(text);return new Quaternion(n[0],n[1],n[2],n[3]);}
const string path="Assets/Runner/Characters/Santa/Player(1).prefab",avatarPath="Assets/Runner/Characters/Santa/SantaGameplayAvatar.asset";
var root=PrefabUtility.LoadPrefabContents(path);var rows=new System.Collections.Generic.List<object>();
try{var visual=root.transform.Find("SantaVisual");var animator=root.GetComponent<Animator>();var importer=(ModelImporter)AssetImporter.GetAtPath("Assets/Ergin3d/Santa Claus/Mesh/SantaClaus.FBX");var description=importer.humanDescription;
var source=JObject.Parse(File.ReadAllText("docs/SantaConversion/BASELINE_INVENTORY.json"))["models"][0]["importer"]["skeleton"].ToDictionary(b=>(string)b["name"]);
var transforms=visual.GetComponentsInChildren<Transform>(true);var rest=transforms.Select(t=>new{t,t.localPosition,t.localRotation,t.localScale}).ToArray();
foreach(var t in transforms){if(!source.TryGetValue(t.name,out var bone))continue;var old=t.localRotation;t.localPosition=V((string)bone["position"])*importer.globalScale;t.localRotation=Q((string)bone["rotation"]);t.localScale=V((string)bone["scale"]);rows.Add(new{t.name,rotationChange=Quaternion.Angle(old,t.localRotation)});}
description.skeleton=root.GetComponentsInChildren<Transform>(true).Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();
var built=AvatarBuilder.BuildHumanAvatar(root,description);if(!built.isValid||!built.isHuman)throw new Exception("Santa source T-reference Avatar is invalid");built.name="SantaGameplayAvatar";var existing=AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath);EditorUtility.CopySerialized(built,existing);Object.DestroyImmediate(built);EditorUtility.SetDirty(existing);
foreach(var r in rest){r.t.localPosition=r.localPosition;r.t.localRotation=r.localRotation;r.t.localScale=r.localScale;r.t.gameObject.layer=10;}
animator.avatar=existing;animator.applyRootMotion=false;PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();
var result=new{avatarPath,existing.isValid,existing.isHuman,animator.humanScale,productionVisualLayer=10,source="Santa's supplied configured Humanoid T-reference, uniformly scaled for the retained gameplay root; original mesh bind pose and weights retained",corrections=rows};File.WriteAllText("docs/SantaConversion/Evidence/Reference_Pose_Correction.json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{existing.isValid,existing.isHuman,animator.humanScale,mapped=description.human.Length};
}finally{PrefabUtility.UnloadPrefabContents(root);}
