using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

if(EditorApplication.isPlaying)throw new Exception("Must be stopped");
const string path="Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller";
var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
var trees=AssetDatabase.LoadAllAssetsAtPath(path).OfType<BlendTree>().ToArray();
var outer=trees.Single(t=>t.blendParameter=="GroundedRunStride");
var adjustments=new List<object>();
if(outer.children.Length!=5 || EditorUtility.IsDirty(controller))throw new Exception("Unexpected controller");
foreach(var child in outer.children){
    var tree=(BlendTree)child.motion;
    var nodes=tree.children;
    if(tree.blendParameter!="NormalRunCadence" || nodes.Length!=3 || nodes.Any(n=>n.motion.name!="Santa_Running"))throw new Exception("Unexpected tree");
    // Preserve the per-avatar stride ordering, attenuating its effect at sprint
    // cadence. 30 fps needs enough samples for contact, push-off and recovery.
    float length=((AnimationClip)nodes[0].motion).length;
    float proportion=Mathf.Sqrt(child.threshold / 1.9066378f);
    for(int i=0;i<nodes.Length;i++){
        float before=nodes[i].timeScale*nodes[i].threshold/length;
        float cycles=new[]{2.50f,3.05f,3.55f}[i]*proportion;
        nodes[i].timeScale=cycles*length/nodes[i].threshold;
        adjustments.Add(new{tree.name,child.threshold,speed=new[]{7f,12.5f,18f}[i],before,cycles,length});
    }
    tree.children=nodes;
    EditorUtility.SetDirty(tree);
}
EditorUtility.SetDirty(controller);
AssetDatabase.SaveAssetIfDirty(controller);
File.WriteAllText("docs/AnimationPolish/Evidence/RuntimeTests/CadenceChange.json",JsonConvert.SerializeObject(adjustments,Formatting.Indented));
return adjustments.Count;
