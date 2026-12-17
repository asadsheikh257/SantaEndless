using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SantaEndless.Gifts.Editor
{
    // Pass actual local humanoid clips, including the authored action clips.
    // Existing controller paths are intentionally protected on reruns.
    public static class GiftControllerBuilder
    {
        public static AnimatorController Create(string output, bool santa, IDictionary<string,AnimationClip> clips)
        {
            if (!output.StartsWith("Assets/SantaGiftStreet/",StringComparison.Ordinal) ||
                output.Contains("..") || output.Contains("\\") || !output.EndsWith(".controller",StringComparison.Ordinal))
                throw new ArgumentException("Use a fresh .controller path within Assets/SantaGiftStreet");
            if (File.Exists(output) || AssetDatabase.LoadMainAssetAtPath(output))
                throw new IOException("Controller already exists. Reuse it or update via SerializedObject.");
            string[] names=santa ? new[]{"Idle","Walk","Knock","Give","Wave"} :
                new[]{"Idle","Step","Receive","Delight","Nod","Surprise","Happy","ThankYou","Back"};
            foreach (var key in names)
                if (!clips.TryGetValue(key,out var c) || !c || !c.humanMotion || c.length<=0 || !AssetDatabase.Contains(c))
                    throw new ArgumentException("Missing saved Humanoid motion "+key);
            var controller=AnimatorController.CreateAnimatorControllerAtPath(output);
            if (!controller) throw new IOException("Create the destination folder first.");
            var layers=controller.layers;
            layers[0].name="Base Layer";
            layers[0].iKPass=true;
            controller.layers=layers;
            var sm=controller.layers[0].stateMachine;
            for (int i=0;i<names.Length;i++)
            {
                var state=sm.AddState(names[i],new Vector3(260+240*(i%3),i/3*100+50,0));
                state.motion=clips[names[i]];
                if(i==0) sm.defaultState=state;
                EditorUtility.SetDirty(state);
            }
            EditorUtility.SetDirty(sm);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssetIfDirty(controller);
            return controller;
        }
    }
}
