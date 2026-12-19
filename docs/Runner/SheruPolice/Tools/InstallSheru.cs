using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using SantaEndlessRunner;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object=UnityEngine.Object;

// Native, explicitly invoked asset authoring. The original chaser prefab
// and its root gameplay components remain the reference used by all routes.
public static class InstallSheruPolice
{
    const string Folder="Assets/Runner/Characters/SheruPolice/";
    const string Source="SourceArt/SheruPolice_20261219/RigShoulderFix/";
    const string Evidence="docs/Runner/SheruPolice/Evidence/";
    const string Prefab="Assets/3D Runner Engine/Prefabs/Character/PoliceStartEnemy.prefab";
    const string Model=Folder+"SheruPolice_Rig.fbx";
    const string Texture=Folder+"SheruPolice_Albedo.png";
    const string MaterialPath=Folder+"SheruPolice.mat";
    const string ControllerPath=Folder+"SheruPursuit.controller";
    const string RunPath=Folder+"SheruRun.anim";
    const string SharedMotion="Assets/Runner/Characters/SharedMotion/";
    const string Motion="Assets/3D Runner Engine/Model/Animations/";

    static void Guard()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Editing requires stopped Unity.");
    }
    static object V(Vector3 value)=>new {x=value.x,y=value.y,z=value.z};
    static void Save(string file,object value)=>File.WriteAllText(Evidence+file,JsonConvert.SerializeObject(value,Formatting.Indented));
    public static object ImportModel()
    {
        Guard();
        if(!AssetDatabase.IsValidFolder(Folder.TrimEnd('/')))
            AssetDatabase.CreateFolder("Assets/Runner/Characters","SheruPolice");
        foreach(string file in new[]{"SheruPolice_Rig.fbx","SheruPolice_Albedo.png"})
        {
            string destination=Folder+file;
            if(!File.Exists(destination)) File.Copy(Source+file,destination,false);
            else if(!File.ReadAllBytes(destination).SequenceEqual(File.ReadAllBytes(Source+file)))
                throw new Exception("Existing model differs. Inspect before overwriting "+destination);
            AssetDatabase.ImportAsset(destination,ImportAssetOptions.ForceSynchronousImport);
        }
        var texture=(TextureImporter)AssetImporter.GetAtPath(Texture);
        texture.textureType=TextureImporterType.Default;
        texture.sRGBTexture=true;
        texture.alphaSource=TextureImporterAlphaSource.None;
        texture.mipmapEnabled=true;
        texture.maxTextureSize=1024;
        texture.textureCompression=TextureImporterCompression.CompressedHQ;
        texture.filterMode=FilterMode.Trilinear;
        texture.anisoLevel=2;
        texture.isReadable=false;
        texture.SaveAndReimport();
        var model=(ModelImporter)AssetImporter.GetAtPath(Model);
        model.animationType=ModelImporterAnimationType.Human;
        model.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        model.importAnimation=false;
        model.importCameras=false;
        model.importLights=false;
        model.optimizeGameObjects=false;
        model.materialImportMode=ModelImporterMaterialImportMode.None;
        model.isReadable=true; // Until the boot-contact calibration is authored.
        model.SaveAndReimport();
        model=(ModelImporter)AssetImporter.GetAtPath(Model);
        var hd=model.humanDescription;
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        var names=asset.GetComponentsInChildren<Transform>(true).Select(t=>t.name).ToHashSet();
        var map=HumanTrait.BoneName.Select(name=>new {humanName=name,boneName=name.Replace(" ","")})
            .Where(row=>names.Contains(row.boneName)).Select(row=>new HumanBone
            {
                humanName=row.humanName,boneName=row.boneName,limit=new HumanLimit {useDefaultValues=true}
            }).ToArray();
        hd.human=map;
        hd.upperArmTwist=.5f;hd.lowerArmTwist=.5f;hd.upperLegTwist=.5f;hd.lowerLegTwist=.5f;
        hd.armStretch=.025f;hd.legStretch=.025f;hd.feetSpacing=0;
        model.humanDescription=hd;
        model.SaveAndReimport();
        asset=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        var avatar=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<Avatar>().FirstOrDefault();
        var skin=asset.GetComponentInChildren<SkinnedMeshRenderer>(true);
        var existing=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        var result=new
        {
            model=Model,avatar=avatar?avatar.name:"",human=avatar&&avatar.isHuman,valid=avatar&&avatar.isValid,
            mappedBones=map.Select(m=>new {m.humanName,m.boneName}).ToArray(),skin=skin?skin.name:"",
            modelChildren=asset.transform.Cast<Transform>().Select(t=>new {t.name,position=V(t.localPosition),
                rotation=V(t.localEulerAngles),scale=V(t.localScale)}).ToArray(),
            modelScale=V(asset.transform.localScale),
            meshVertices=skin?skin.sharedMesh.vertexCount:0,meshTriangles=skin?skin.sharedMesh.triangles.Length/3:0,
            bounds=skin?V(skin.sharedMesh.bounds.size):null,
            originalChildren=existing.transform.Cast<Transform>().Select(t=>new {t.name,
                components=t.GetComponentsInChildren<Component>(true).Where(c=>c is not Transform).Select(c=>c.GetType().Name).Distinct().ToArray()}).ToArray()
        };
        Save("ImportedRig.json",result);
        if(!avatar||!avatar.isHuman||!avatar.isValid||!skin)throw new Exception("Native Humanoid import invalid; inspect ImportedRig.json.");
        return new {result.human,result.valid,mapped=map.Length,result.modelChildren,result.modelScale,result.meshVertices,result.meshTriangles,result.bounds,result.originalChildren};
    }

    static AnimationClip Clip(string path,string name)
    {
        var clip=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c=>c.name==name);
        if(!clip||!clip.humanMotion)throw new Exception("Missing Humanoid motion "+name);
        return clip;
    }
    static AnimationClip RunClip()
    {
        var existing=AssetDatabase.LoadAssetAtPath<AnimationClip>(RunPath);
        if(existing)return existing;
        var source=Clip(SharedMotion+"Shared_Run_InPlace.fbx","Shared_Run");
        var run=Object.Instantiate(source);
        run.name="SheruRun";
        // The shared source has extended fingers and out-of-range thumb
        // muscle curves. Give the officer a relaxed sprint grip on his
        // own clip, leaving the player's shared motion completely intact.
        foreach(var binding in AnimationUtility.GetCurveBindings(source))
        {
            string name=binding.propertyName;
            if(!name.Contains("Hand.")||(!name.Contains("Stretched")&&!name.Contains("Spread")))continue;
            bool thumb=name.Contains("Thumb");
            float target=name.Contains("Spread")?(thumb?-.08f:0f):
                thumb?(name.Contains(".1 ")?-.35f:name.Contains(".2 ")?-.25f:.05f):
                name.Contains(".1 ")?-.28f:name.Contains(".2 ")?-.43f:-.21f;
            var keys=AnimationUtility.GetEditorCurve(source,binding).keys;
            for(int i=0;i<keys.Length;i++)
            {
                var key=keys[i];
                key.value=target+.10f*Mathf.Clamp(key.value,-1f,1f);
                key.inTangent*=.1f;key.outTangent*=.1f;
                keys[i]=key;
            }
            AnimationUtility.SetEditorCurve(run,binding,new AnimationCurve(keys));
        }
        AssetDatabase.CreateAsset(run,RunPath);
        if(!run.humanMotion||!run.isLooping)throw new Exception("Sheru sprint clip lost Humanoid or loop data.");
        return run;
    }
    static AnimationClip InPlaceAction(string filename,AnimationClip source,bool lift)
    {
        string path=Folder+filename+".anim";
        var existing=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if(existing)return existing;
        var action=Object.Instantiate(source);
        action.name=filename;
        // The pursuit root already advances toward Santa. Strip the source
        // forward travel (up to six normalized body units in the slide).
        // Keep the gesture, crouch, rotation and authored jump elevation.
        foreach(var binding in AnimationUtility.GetCurveBindings(source))
        {
            if(binding.propertyName!="RootT.z")continue;
            float first=AnimationUtility.GetEditorCurve(source,binding).Evaluate(0);
            AnimationUtility.SetEditorCurve(action,binding,AnimationCurve.Constant(0,source.length,first));
        }
        var settings=AnimationUtility.GetAnimationClipSettings(action);
        settings.loopTime=false;
        settings.loopBlendPositionXZ=true;
        settings.keepOriginalPositionXZ=true;
        if(lift)
        {
            settings.loopBlendPositionY=true;
            settings.keepOriginalPositionY=true;
        }
        AnimationUtility.SetAnimationClipSettings(action,settings);
        AssetDatabase.CreateAsset(action,path);
        if(!action.humanMotion)throw new Exception("Humanoid action clip invalid: "+filename);
        return action;
    }
    static AnimatorController Controller()
    {
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if(controller)return controller;
        controller=AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("IsCatch",AnimatorControllerParameterType.Bool);
        controller.AddParameter(new AnimatorControllerParameter {name="PursuitCadence",type=AnimatorControllerParameterType.Float,defaultFloat=1f});
        var graph=controller.layers[0].stateMachine;
        AnimatorState State(string name,AnimationClip clip,float speed,Vector3 position)
        {
            var state=graph.AddState(name,position);
            state.motion=clip;state.speed=speed;state.iKOnFeet=false;state.writeDefaultValues=true;
            return state;
        }
        var run=State("Run",RunClip(),1.5f,new Vector3(260,80));
        run.speedParameter="PursuitCadence";run.speedParameterActive=true;
        var idle=State("Idle",Clip(Motion+"Police/PoliceIdle.FBX","Police-Idle"),1f,new Vector3(260,240));
        var left=State("Left",Clip(Motion+"Max/MaxFree.FBX","MaxFree-Left"),1f,new Vector3(10,240));
        var right=State("Right",Clip(Motion+"Max/MaxFree.FBX","MaxFree-Right"),1f,new Vector3(500,240));
        var jump=State("Jump",InPlaceAction("SheruJump",Clip("Assets/SantaUI/Animation/Running Jump.fbx","Santa_Running_Jump"),true),1.38f,new Vector3(10,80));
        var slide=State("Sliding",InPlaceAction("SheruSlide",Clip("Assets/SantaUI/Animation/Running Slide.fbx","Santa_Running_Slide"),true),2.18f,new Vector3(500,80));
        State("IsCatch",InPlaceAction("SheruArrest",Clip(Motion+"Police/PoliceArrest.FBX","Police-Arrest"),true),1f,new Vector3(260,400));
        Transition(jump,run,.9f);Transition(slide,run,.9f);
        Transition(left,idle,.9f);Transition(right,idle,.9f);
        graph.defaultState=run;
        AssetDatabase.SaveAssetIfDirty(controller);
        return controller;
    }
    static void Transition(AnimatorState from,AnimatorState to,float exit)
    {
        var transition=from.AddTransition(to);
        transition.hasExitTime=true;transition.exitTime=exit;transition.hasFixedDuration=true;
        transition.duration=.075f;transition.hasExitTime=true;
    }
    static Material Surface()
    {
        var material=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if(material)return material;
        var shader=Shader.Find("Runner/Curved Character");
        if(!shader||!shader.isSupported)throw new Exception("Existing curved character shader unavailable.");
        material=new Material(shader){name="SheruPolice"};
        material.SetTexture("_MainTex",AssetDatabase.LoadAssetAtPath<Texture2D>(Texture));
        material.SetColor("_Color",Color.white);
        material.SetFloat("_Metallic",0f);
        material.SetFloat("_Glossiness",.48f);
        AssetDatabase.CreateAsset(material,MaterialPath);
        return material;
    }
    static float Weight(BoneWeight weight,Transform[] bones,Transform limb)
    {
        bool Child(int i)=>i>=0&&i<bones.Length&&bones[i]&&bones[i].IsChildOf(limb);
        return (Child(weight.boneIndex0)?weight.weight0:0)+(Child(weight.boneIndex1)?weight.weight1:0)+
               (Child(weight.boneIndex2)?weight.weight2:0)+(Child(weight.boneIndex3)?weight.weight3:0);
    }
    static Vector3[] Envelope(Transform root,Matrix4x4 bind,Vector3[] positions,int[] indices)
    {
        if(indices.Length==0)throw new Exception("No shoe support vertices.");
        var local=indices.Select(i=>root.InverseTransformPoint(positions[i])).ToArray();
        float min=local.Min(p=>p.z),max=local.Max(p=>p.z);
        var result=new List<Vector3>();
        for(int bin=0;bin<18;bin++)
        {
            var candidates=Enumerable.Range(0,local.Length).Where(i=>Mathf.Min(17,Mathf.FloorToInt(Mathf.InverseLerp(min,max,local[i].z)*18))==bin).ToArray();
            if(candidates.Length==0)continue;
            int best=candidates.OrderBy(i=>local[i].y).First();
            result.Add(Quaternion.Inverse(bind.rotation)*(positions[indices[best]]-(Vector3)bind.GetColumn(3)));
        }
        return result.ToArray();
    }
    static SharedRunningContact.Leg Leg(Transform root,Animator animator,SkinnedMeshRenderer skin,bool left,out float length)
    {
        var bones=skin.bones;
        var bindposes=skin.sharedMesh.bindposes;
        var weights=skin.sharedMesh.boneWeights;
        var positions=skin.sharedMesh.vertices.Select(v=>skin.transform.TransformPoint(v)).ToArray();
        Transform hip=animator.GetBoneTransform(left?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);
        Transform knee=animator.GetBoneTransform(left?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);
        Transform foot=animator.GetBoneTransform(left?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
        Transform toe=animator.GetBoneTransform(left?HumanBodyBones.LeftToes:HumanBodyBones.RightToes);
        Matrix4x4 Bind(Transform bone)
        {
            int i=Array.IndexOf(bones,bone);
            if(i<0)throw new Exception("Missing bone bind for "+bone?.name);
            return skin.transform.localToWorldMatrix*bindposes[i].inverse;
        }
        Matrix4x4 h=Bind(hip),k=Bind(knee),f=Bind(foot),t=Bind(toe);
        Vector3 hp=h.GetColumn(3),kp=k.GetColumn(3),fp=f.GetColumn(3),tp=t.GetColumn(3);
        length=Vector3.Distance(hp,kp)+Vector3.Distance(kp,fp);
        int[] vertices=Enumerable.Range(0,weights.Length).Where(i=>Weight(weights[i],bones,foot)>.5f).ToArray();
        var heel=vertices.Where(i=>Weight(weights[i],bones,toe)<=.5f).ToArray();
        var toes=vertices.Where(i=>Weight(weights[i],bones,toe)>.5f).ToArray();
        return new SharedRunningContact.Leg
        {
            phase=left?.39f:.91f,
            lane=root.InverseTransformPoint(fp).x,
            contactCenter=left?-.015f:.02f,
            reach=Mathf.Clamp(length*.40f,.16f,.26f),
            upperAlignment=Quaternion.Inverse(SharedRunningContact.SegmentBasis(kp-hp,root.right))*h.rotation,
            lowerAlignment=Quaternion.Inverse(SharedRunningContact.SegmentBasis(fp-kp,root.right))*k.rotation,
            footRest=Quaternion.Inverse(root.rotation)*f.rotation,
            toeRest=Quaternion.Inverse(root.rotation)*t.rotation,
            heelEnvelope=Envelope(root,f,positions,heel),
            toeEnvelope=Envelope(root,t,positions,toes)
        };
    }

    public static object Replace()
    {
        Guard();
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        var avatar=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<Avatar>().First(a=>a.isHuman&&a.isValid);
        var material=Surface();
        var controller=Controller();
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var enemy=root.GetComponent<D3EnemyController>();
            var animator=root.GetComponent<Animator>();
            var capsule=root.GetComponent<CapsuleCollider>();
            // The original prefab has only the rig and model as children.
            // Retain the root and all gameplay components/serialized identities.
            foreach(var child in root.transform.Cast<Transform>().ToArray())
            {
                if(child.GetComponentsInChildren<MonoBehaviour>(true).Any())
                    throw new Exception("Unexpected gameplay component in old visual "+child.name);
                Object.DestroyImmediate(child.gameObject);
            }
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(model,root.scene);
            PrefabUtility.UnpackPrefabInstance(instance,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
            instance.transform.SetParent(root.transform,false);
            instance.transform.localPosition=Vector3.zero;
            instance.transform.localRotation=Quaternion.identity;
            instance.transform.localScale=Vector3.one;
            var importedAnimator=instance.GetComponent<Animator>();
            if(importedAnimator)Object.DestroyImmediate(importedAnimator);
            foreach(var child in instance.transform.Cast<Transform>().ToArray()) child.SetParent(root.transform,true);
            Object.DestroyImmediate(instance);
            var skin=root.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if(!skin||root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length!=1)throw new Exception("Expected one Sheru skin.");
            skin.sharedMaterials=new[]{material};
            skin.updateWhenOffscreen=false;
            skin.quality=SkinQuality.Bone4;
            // The imported bind bounds describe a T pose. Conservative in-motion
            // bounds prevent clipping as arms and legs swing or the officer jumps.
            var bounds=new Bounds(skin.transform.InverseTransformPoint(root.transform.position+Vector3.up*.95f),Vector3.zero);
            for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)
                bounds.Encapsulate(skin.transform.InverseTransformPoint(root.transform.position+new Vector3(x*1.05f,.95f+y*1.2f,z*1.05f)));
            skin.localBounds=bounds;
            animator.avatar=avatar;
            animator.runtimeAnimatorController=controller;
            animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            animator.Rebind();
            if(!animator.isHuman||!animator.avatar.isValid||!animator.GetBoneTransform(HumanBodyBones.LeftFoot)||
               !animator.GetBoneTransform(HumanBodyBones.RightFoot)||!animator.GetBoneTransform(HumanBodyBones.Head))
                throw new Exception("The root controller did not bind the imported Humanoid hierarchy.");
            var contact=new SharedRunningContact();
            contact.left=Leg(root.transform,animator,skin,true,out float leftLength);
            contact.right=Leg(root.transform,animator,skin,false,out float rightLength);
            contact.cadenceScale=1;
            typeof(D3EnemyController).GetField("runContact",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(enemy,contact);
            enemy.DistanceEnemy=1.85f;enemy.FirsHitPlayerDistanceEnemy=1.5f;
            enemy.SecondHitPlayerDistanceEnemy=.95f;enemy.ThirdHitPlayerDistanceEnemy=.6f;
            enemy.NearSeconds=2f;enemy.RegroupSeconds=4f;enemy.RetreatRate=1.6f;enemy.SurgeRate=3.2f;
            enemy.mesh=true;enemy.statusPlay=true;
            PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            var result=new
            {
                prefab=Prefab,guid=AssetDatabase.AssetPathToGUID(Prefab),controller=ControllerPath,
                avatar=avatar.name, valid=avatar.isValid,human=avatar.isHuman,rootMotion=animator.applyRootMotion,
                renderer=skin.name,material=MaterialPath,shader=material.shader.name,
                vertices=skin.sharedMesh.vertexCount,triangles=skin.sharedMesh.triangles.Length/3,
                bones=skin.bones.Length,footCalibration=new {leftLength,rightLength,
                    leftPhase=contact.left.phase,rightPhase=contact.right.phase,
                    leftLane=contact.left.lane,rightLane=contact.right.lane,
                    leftReach=contact.left.reach,rightReach=contact.right.reach,
                    leftSolePoints=contact.left.heelEnvelope.Length+contact.left.toeEnvelope.Length,
                    rightSolePoints=contact.right.heelEnvelope.Length+contact.right.toeEnvelope.Length},
                collider=new {capsule.radius,capsule.height,center=V(capsule.center),capsule.isTrigger},
                enemy.decreaseLife,enemy.DistanceEnemy,enemy.FirsHitPlayerDistanceEnemy,enemy.SecondHitPlayerDistanceEnemy,enemy.ThirdHitPlayerDistanceEnemy
            };
            Save("InstalledSheru.json",result);
            AssetDatabase.SaveAssets();
            return new {result.prefab,result.guid,result.avatar,result.valid,result.human,result.vertices,result.triangles,result.bones,
                leftLength,rightLength,result.collider};
        }
        finally {PrefabUtility.UnloadPrefabContents(root);}
    }

    public static object FinalizeImport()
    {
        Guard();
        var importer=(ModelImporter)AssetImporter.GetAtPath(Model);
        importer.isReadable=false;
        importer.SaveAndReimport();
        var root=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        var skin=root.GetComponentInChildren<SkinnedMeshRenderer>(true);
        var animator=root.GetComponent<Animator>();
        return new {readable=skin.sharedMesh.isReadable,animator.isHuman,valid=animator.avatar.isValid,
            material=skin.sharedMaterial.name,mesh=skin.sharedMesh.name,bones=skin.bones.Length};
    }

    public static object ReimportRefinedSkin()
    {
        Guard();
        const string first="SourceArt/SheruPolice_20261219/Rig/SheruPolice_Rig.fbx";
        if(!File.ReadAllBytes(Model).SequenceEqual(File.ReadAllBytes(first)))
            throw new Exception("Current model is not the inspected first skin.");
        if(!File.ReadAllBytes(Texture).SequenceEqual(File.ReadAllBytes(Source+"SheruPolice_Albedo.png")))
            throw new Exception("Albedo has changed unexpectedly.");
        string guid=AssetDatabase.AssetPathToGUID(Model);
        File.Copy(Source+"SheruPolice_Rig.fbx",Model,true);
        AssetDatabase.ImportAsset(Model,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        var importer=(ModelImporter)AssetImporter.GetAtPath(Model);
        importer.isReadable=true;
        importer.SaveAndReimport();
        if(AssetDatabase.AssetPathToGUID(Model)!=guid)throw new Exception("Model GUID changed.");
        return Replace();
    }

    public static object AdjustFraming()
    {
        Guard();
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var enemy=root.GetComponent<D3EnemyController>();
            enemy.DistanceEnemy=1.85f;
            PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            return new {enemy.DistanceEnemy, enemy.NearSeconds, enemy.RegroupSeconds, enemy.SurgeRate};
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }

    public static object PolishMotion()
    {
        Guard();
        var controller=Controller();
        var states=controller.layers[0].stateMachine.states.ToDictionary(s=>s.state.name,s=>s.state);
        states["Run"].motion=RunClip();
        states["Jump"].motion=InPlaceAction("SheruJump",Clip("Assets/SantaUI/Animation/Running Jump.fbx","Santa_Running_Jump"),true);
        states["Sliding"].motion=InPlaceAction("SheruSlide",Clip("Assets/SantaUI/Animation/Running Slide.fbx","Santa_Running_Slide"),true);
        states["Sliding"].speed=2.18f;
        states["IsCatch"].motion=InPlaceAction("SheruArrest",Clip(Motion+"Police/PoliceArrest.FBX","Police-Arrest"),true);
        foreach(var name in new[]{"Run","Jump","Sliding","IsCatch"})EditorUtility.SetDirty(states[name]);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssetIfDirty(controller);
        return new {run=states["Run"].motion.name,jump=states["Jump"].motion.name,slide=states["Sliding"].motion.name,
            arrest=states["IsCatch"].motion.name,slideSpeed=states["Sliding"].speed};
    }

    public static object ValidateFinal()
    {
        Guard();
        var root=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        var controller=root.GetComponent<D3EnemyController>();
        var animator=root.GetComponent<Animator>();
        var skin=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
        var collider=root.GetComponent<CapsuleCollider>();
        var states=((AnimatorController)animator.runtimeAnimatorController).layers[0].stateMachine.states
            .Select(state=>new {state=state.state.name,clip=state.state.motion.name,asset=AssetDatabase.GetAssetPath(state.state.motion),
                speed=state.state.speed,cadenceParameter=state.state.speedParameterActive}).ToArray();
        var routes=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/SantaUI/Resources/Routes"})
            .Select(AssetDatabase.GUIDToAssetPath).Select(path=>
            {
                var route=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentInChildren<D3GameController>(true);
                return new {path,route.UseEnemyFollower,enemy=AssetDatabase.GetAssetPath(route.Enemy),route.speedMax,
                    cameraDistance=route.cameraFol.distance};
            }).ToArray();
        if(routes.Any(route=>route.enemy!=Prefab)||!animator.isHuman||!animator.avatar.isValid||
            skin.sharedMesh.isReadable||skin.sharedMaterial.shader.name!="Runner/Curved Character")
            throw new Exception("Final native dependency validation failed.");
        var result=new {prefab=Prefab,guid=AssetDatabase.AssetPathToGUID(Prefab),model=Model,
            modelGuid=AssetDatabase.AssetPathToGUID(Model),avatar=animator.avatar.name,animator.isHuman,valid=animator.avatar.isValid,
            animator.applyRootMotion,vertices=skin.sharedMesh.vertexCount,bones=skin.bones.Length,readable=skin.sharedMesh.isReadable,
            material=skin.sharedMaterial.name,shader=skin.sharedMaterial.shader.name,
            collider=new {collider.radius,collider.height,center=V(collider.center),collider.isTrigger},
            controller.decreaseLife,controller.DistanceEnemy,controller.FirsHitPlayerDistanceEnemy,
            controller.SecondHitPlayerDistanceEnemy,controller.ThirdHitPlayerDistanceEnemy,
            controller.NearSeconds,controller.RegroupSeconds,controller.RetreatRate,controller.SurgeRate,states,routes};
        Save("FinalNativeAssets.json",result);
        return new {result.guid,result.modelGuid,result.avatar,result.valid,result.vertices,result.bones,result.readable,result.states,result.routes};
    }
}
