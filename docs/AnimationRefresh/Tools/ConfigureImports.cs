using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using Newtonsoft.Json;
if(EditorApplication.isPlaying)throw new Exception("Save native import changes before Play");var report=new System.Collections.Generic.List<object>();
foreach(string file in new[]{"Happy Idle","Running","Walking","Running Jump","Running Slide","Running Forward Flip"}){
 string path="Assets/SantaUI/Animation/"+file+".fbx",guid=AssetDatabase.AssetPathToGUID(path);var importer=(ModelImporter)AssetImporter.GetAtPath(path);var clip=importer.defaultClipAnimations.Single();bool loop=file=="Happy Idle"||file=="Running"||file=="Walking";bool aerial=file=="Running Jump"||file=="Running Forward Flip";
 clip.name="Santa_"+file.Replace(" ","_");clip.loopTime=loop;clip.loopPose=loop;clip.cycleOffset=0;
 // Idle has no meaningful travel; locomotion/actions extract their XZ trajectory,
 // which the script-authoritative Animator deliberately does not apply.
 clip.lockRootPositionXZ=file=="Happy Idle";clip.keepOriginalPositionXZ=false;
 clip.lockRootRotation=true;clip.keepOriginalOrientation=true;clip.rotationOffset=0;
 // Keep natural grounded bob/crouching in the pose. Airborne clips extract the
 // mass-centre arc, independently of XZ, so physics supplies the sole jump arc.
 clip.lockRootHeightY=!aerial;clip.keepOriginalPositionY=true;clip.heightFromFeet=false;clip.heightOffset=0;
 importer.clipAnimations=new[]{clip};importer.animationCompression=ModelImporterAnimationCompression.Off;importer.SaveAndReimport();
 var avatars=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().ToArray();var imported=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Single(c=>!c.name.StartsWith("__preview__"));if(avatars.Any(a=>!a.isHuman||!a.isValid)||guid!=AssetDatabase.AssetPathToGUID(path))throw new Exception("Avatar/GUID changed unexpectedly "+path);
 report.Add(new{path,guid,imported.name,imported.length,imported.humanMotion,loop,clip.loopPose,clip.lockRootRotation,clip.keepOriginalOrientation,clip.lockRootPositionXZ,clip.lockRootHeightY,clip.keepOriginalPositionY,clip.heightFromFeet,compression=importer.animationCompression.ToString(),averageSpeed=new{x=imported.averageSpeed.x,y=imported.averageSpeed.y,z=imported.averageSpeed.z},scope="Native importer settings only; original FBX bytes and generated source-rig Avatar ownership retained. Compression off during full-motion review."});
}
File.WriteAllText("docs/AnimationRefresh/Evidence/IMPORT_CONFIGURATION_TRIAL1.json",JsonConvert.SerializeObject(report,Formatting.Indented));return new{clips=report.Count};
