using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class PolishDistanceNative
{
    const string Santa = "Assets/Runner/Characters/Santa/Athletic/";
    const string Shared = "Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller";
    const string Evidence = "docs/Runner/Distance500/UnityVerification/Gait/";
    static readonly string[] Names = { "Santa_EasyRun_7", "Santa_CruiseRun_12p5", "Santa_FastRun_18" };

    static Quaternion Segment(Vector3 axis, Vector3 lateral, bool hand)
    {
        axis=axis.normalized;
        Vector3 side=Vector3.ProjectOnPlane(lateral,axis).normalized;
        return hand ? Quaternion.LookRotation(Vector3.Cross(axis,side),side) : Quaternion.LookRotation(side,Vector3.Cross(side,axis));
    }

    static void Arm(Animator animator, Transform root, bool left, float phase, int effort, bool magnet)
    {
        var shoulder=animator.GetBoneTransform(left?HumanBodyBones.LeftUpperArm:HumanBodyBones.RightUpperArm);
        var elbow=animator.GetBoneTransform(left?HumanBodyBones.LeftLowerArm:HumanBodyBones.RightLowerArm);
        var wrist=animator.GetBoneTransform(left?HumanBodyBones.LeftHand:HumanBodyBones.RightHand);
        float side=left?-1:1;
        float angle=magnet ? 23 : -(30+5*effort)*Mathf.Sin((phase-(left?.33f:.83f))*Mathf.PI*2);
        float bend=magnet ? 83 : 82+4*effort;
        Vector3 Upper(float degrees,float outwards)
        {
            float a=degrees*Mathf.Deg2Rad;
            return (root.forward*Mathf.Sin(a)-root.up*Mathf.Cos(a)+root.right*(side*outwards)).normalized;
        }
        // Upper arm follows the sagittal swing; wrist stays on its own side,
        // around the lower rib cage, with the palm facing the torso.
        shoulder.rotation=Segment(-Upper(angle,.22f),-root.right,false);
        elbow.rotation=Segment(-Upper(angle+bend,-.035f),-root.right,false);
        wrist.rotation=Segment(-Upper(angle+bend,-.035f),-side*root.right,true);
    }

    public static object Arms()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Edit Mode required");
        var root=PrefabUtility.LoadPrefabContents("Assets/Runner/Characters/Santa/Player(1).prefab");
        try
        {
            var a=root.GetComponent<D3AnimationManager>().m_Animator;
            using(var handler=new HumanPoseHandler(a.avatar,a.transform))
            using(var writer=new StreamWriter(Evidence+"NativeArmAndSourceSamples.csv"))
            {
                var names=HumanTrait.MuscleName;
                var armIndices=Enumerable.Range(0,names.Length).Where(i=>names[i].Contains(" Arm ")||
                    names[i].Contains(" Forearm ")||names[i].Contains(" Hand ")).ToArray();
                var poseRest=new HumanPose();handler.GetHumanPose(ref poseRest);
                writer.WriteLine("clip,phase,bone,world_x,world_y,world_z");
                var bones=new[]{ HumanBodyBones.Hips,HumanBodyBones.LeftFoot,HumanBodyBones.RightFoot,
                    HumanBodyBones.LeftUpperArm,HumanBodyBones.LeftHand,HumanBodyBones.RightUpperArm,HumanBodyBones.RightHand };
                void Record(string name,float phase)
                {
                    foreach(var bone in bones)
                    {
                        Vector3 p=root.transform.InverseTransformPoint(a.GetBoneTransform(bone).position);
                        writer.WriteLine(FormattableString.Invariant($"{name},{phase:F3},{bone},{p.x:F5},{p.y:F5},{p.z:F5}"));
                    }
                }
                HumanPose At(AnimationClip clip,float phase)
                {
                    var curves=AnimationUtility.GetCurveBindings(clip).ToDictionary(b=>b.propertyName,b=>AnimationUtility.GetEditorCurve(clip,b));
                    float Value(string name,float fallback)=>curves.TryGetValue(name,out var curve)?curve.Evaluate(phase*clip.length):fallback;
                    var pose=new HumanPose {
                        muscles=names.Select((n,i)=>Value(n,poseRest.muscles[i])).ToArray(),
                        bodyPosition=new Vector3(Value("RootT.x",poseRest.bodyPosition.x),Value("RootT.y",poseRest.bodyPosition.y),Value("RootT.z",poseRest.bodyPosition.z)),
                        bodyRotation=new Quaternion(Value("RootQ.x",poseRest.bodyRotation.x),Value("RootQ.y",poseRest.bodyRotation.y),
                            Value("RootQ.z",poseRest.bodyRotation.z),Value("RootQ.w",poseRest.bodyRotation.w))
                    };
                    return pose;
                }
                var imported=AssetDatabase.LoadAllAssetsAtPath("Assets/SantaUI/Animation/Running.fbx").OfType<AnimationClip>().Single(c=>!c.name.StartsWith("__preview__"));
                for(int i=0;i<=24;i++)
                {
                    var pose=At(imported,i/24f);handler.SetHumanPose(ref pose);Record("Imported muscle sample",i/24f);
                }
                for(int effort=0;effort<Names.Length;effort++)
                foreach(bool magnet in new[]{false,true})
                {
                    var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(Santa+Names[effort]+(magnet?"_Magnet":"")+".anim");
                    var values=armIndices.ToDictionary(i=>i,i=>new Keyframe[61]);
                    for(int frame=0;frame<=60;frame++)
                    {
                        float phase=frame==60?0:frame/60f;
                        var pose=At(clip,phase);handler.SetHumanPose(ref pose);
                        if(frame%5==0)Record(clip.name+" before arms",phase);
                        Arm(a,root.transform,true,phase,effort,false);
                        Arm(a,root.transform,false,phase,effort,magnet);
                        handler.GetHumanPose(ref pose);
                        if(frame%5==0)Record(clip.name+" after arms",phase);
                        foreach(int index in armIndices)values[index][frame]=new Keyframe(frame*clip.length/60f,pose.muscles[index]);
                    }
                    foreach(int index in armIndices)
                    {
                        var curve=new AnimationCurve(values[index]){preWrapMode=WrapMode.Loop,postWrapMode=WrapMode.Loop};
                        for(int i=0;i<curve.length;i++)curve.SmoothTangents(i,0);
                        AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("",typeof(Animator),names[index]),curve);
                    }
                    EditorUtility.SetDirty(clip);AssetDatabase.SaveAssetIfDirty(clip);
                }
            }
            return "Existing native runs and magnet runs retain authored leg/body channels with calibrated arm and wrist curves.";
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void Condition(AnimatorStateTransition t,string parameter,AnimatorConditionMode mode)
    {
        if(!t.conditions.Any(c=>c.parameter==parameter)) t.AddCondition(mode,0,parameter);
    }
    public static object Controllers()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Edit Mode required");
        var rows=new List<object>();
        foreach(var path in new[]{Santa+"SantaAthletic.controller",Shared})
        {
            var ac=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            var sm=ac.layers[0].stateMachine;
            var states=sm.states.Select(s=>s.state).ToDictionary(s=>s.name);
            if(!ac.parameters.Any(p=>p.name=="AnimationGrounded"))
                throw new Exception(path+" lacks the established gameplay ground parameter");
            var rideNames=new[]{"HoverLoop","HoverBoardRum","IsSpecialRum","TransitionForRocket","Floating"};
            foreach(var name in rideNames)
            foreach(var transition in states[name].transitions.Where(t=>t.destinationState==states["Rum"]))
            {
                Condition(transition,"AnimationGrounded",AnimatorConditionMode.If);
                transition.hasExitTime=false;
                transition.hasFixedDuration=true;
                transition.duration=.12f;
                foreach(var flag in new[]{"IsDead","IsCatch","isSprint","IsHoverBoard","ForRocket","IsSpecial","GetItemSpecial","IsPause"})
                    Condition(transition,flag,AnimatorConditionMode.IfNot);
                EditorUtility.SetDirty(transition);
                rows.Add(new{path,from=name,to="Rum",transition.duration});
            }
            foreach(var t in sm.anyStateTransitions)
            {
                if(t.destinationState==states["Rum"]) Condition(t,"AnimationGrounded",AnimatorConditionMode.If);
                if(t.destinationState==states["HoverLoop"])
                {
                    t.canTransitionToSelf=false;t.hasExitTime=false;t.hasFixedDuration=true;t.duration=.14f;
                    foreach(var flag in new[]{"ForRocket","IsPause","IsDead","NormalActionActive"})
                        Condition(t,flag,AnimatorConditionMode.IfNot);
                }
                EditorUtility.SetDirty(t);
            }
            // Both states use existing vehicle motion. The mount blends into
            // the real seated pose during ascent instead of playing victory.
            states["TransitionForRocket"].motion=states["HoverLoop"].motion;
            EditorUtility.SetDirty(states["TransitionForRocket"]);
            foreach(var t in states["GetItemSpecial"].transitions.Where(t=>t.destinationState==states["IsSpecialRum"]))
            {
                t.hasExitTime=false;t.hasFixedDuration=true;t.duration=.14f;
                EditorUtility.SetDirty(t);
            }
            EditorUtility.SetDirty(ac);AssetDatabase.SaveAssetIfDirty(ac);
        }
        return rows.ToArray();
    }
}
