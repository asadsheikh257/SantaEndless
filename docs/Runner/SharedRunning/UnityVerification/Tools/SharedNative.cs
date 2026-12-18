using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Newtonsoft.Json;
public static class SharedNative {
 const string Root="docs/Runner/SharedRunning/UnityVerification/";
 public static object Inspect(){
  Directory.CreateDirectory(Root);
  string[] controllers={"Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller","Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller"};
  var graphs=controllers.Select(path=>{
   var c=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
   return new{path,guid=AssetDatabase.AssetPathToGUID(path),present=c!=null,layers=c?.layers.Select(l=>new{l.name,machine=l.stateMachine.name,states=l.stateMachine.states.Select(s=>new{s.state.name,s.state.speed,s.state.speedParameter,s.state.speedParameterActive,s.state.iKOnFeet,motion=s.state.motion?.name,blend=s.state.motion is BlendTree b?b.children.Select(ch=>new{ch.threshold,ch.timeScale,motion=ch.motion.name,path=AssetDatabase.GetAssetPath(ch.motion)}).ToArray():null,transitions=s.state.transitions.Select(t=>new{to=t.destinationState?.name,t.hasExitTime,t.duration,t.hasFixedDuration,conditions=t.conditions.Select(q=>new{q.parameter,mode=q.mode.ToString(),q.threshold})})})}),parameters=c?.parameters.Select(p=>new{p.name,type=p.type.ToString()})};
  }).ToArray();
  var clips=Directory.GetFiles("Assets/Runner/Characters/SharedMotion","*.fbx").Select(p=>{
   var path=p.Replace('\\','/');var i=AssetImporter.GetAtPath(path) as ModelImporter;
   var assets=AssetDatabase.LoadAllAssetsAtPath(path);
   return new{path,guid=AssetDatabase.AssetPathToGUID(path),importer=i!=null,type=i?.animationType.ToString(),setup=i?.avatarSetup.ToString(),clips=assets.OfType<AnimationClip>().Select(c=>new{c.name,c.length,c.frameRate,c.humanMotion,c.isLooping,averageSpeed=c.averageSpeed.ToString("F5")}),avatars=assets.OfType<Avatar>().Select(a=>new{a.name,a.isValid,a.isHuman,bones=a.humanDescription.human.Length}),config=i?.clipAnimations.Select(c=>new{c.name,c.firstFrame,c.lastFrame,c.loopTime,c.loopPose,c.lockRootRotation,c.lockRootHeightY,c.lockRootPositionXZ,c.keepOriginalOrientation,c.keepOriginalPositionY,c.keepOriginalPositionXZ,c.rotationOffset,c.heightOffset})};
  }).ToArray();
  File.WriteAllText(Root+"NativeImport.json",JsonConvert.SerializeObject(new{unity=Application.unityVersion,graphs,clips},Formatting.Indented));
  return new{graphs=graphs.Select(g=>new{g.path,g.present,layers=g.layers?.Select(l=>new{l.name,l.machine,states=l.states.Count(),run=l.states.FirstOrDefault(s=>s.name=="Rum")})}),clips};
 }
}
