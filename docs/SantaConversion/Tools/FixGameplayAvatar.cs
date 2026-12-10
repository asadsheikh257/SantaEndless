using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
const string oldPath="Assets/Runner/Characters/Santa/SantaPlayer.prefab",path="Assets/Runner/Characters/Santa/Player(1).prefab",avatarPath="Assets/Runner/Characters/Santa/SantaGameplayAvatar.asset";
if(AssetDatabase.LoadAssetAtPath<GameObject>(oldPath)){string error=AssetDatabase.MoveAsset(oldPath,path);if(error!="")throw new Exception(error);}
var root=PrefabUtility.LoadPrefabContents(path);
try{
root.name="Player(1)";var animator=root.GetComponent<Animator>();var importer=(ModelImporter)AssetImporter.GetAtPath("Assets/Ergin3d/Santa Claus/Mesh/SantaClaus.FBX");var description=importer.humanDescription;
description.skeleton=root.GetComponentsInChildren<Transform>(true).Select(t=>new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray();
var avatar=AvatarBuilder.BuildHumanAvatar(root,description);avatar.name="SantaGameplayAvatar";if(!avatar.isValid||!avatar.isHuman)throw new Exception("Root-specific Santa Avatar rejected");
if(AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath))throw new Exception("Never overwrite a previous Avatar blindly");
AssetDatabase.CreateAsset(avatar,avatarPath);animator.avatar=avatar;animator.applyRootMotion=false;root.GetComponent<D3AnimationManager>().m_Animator=animator;PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();
var result=new{path,avatarPath,avatar.isValid,avatar.isHuman,mappingSource=AssetDatabase.GetAssetPath(importer),mappedBones=description.human.Length,referenceSkeleton=description.skeleton.Select(b=>new{b.name,position=b.position.ToString("F5"),rotation=b.rotation.ToString("F5"),scale=b.scale.ToString("F5")}).ToArray(),animator.humanScale,rootName=root.name,reason="Build Santa's own mapping against the retained gameplay Animator hierarchy so FBX unit conversion is represented correctly; preserve the neutral upgrade-save prefix."};
File.WriteAllText("docs/SantaConversion/Evidence/Avatar_Correction.json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{path,avatarPath,avatar.isValid,avatar.isHuman,animator.humanScale};
}finally{PrefabUtility.UnloadPrefabContents(root);}
