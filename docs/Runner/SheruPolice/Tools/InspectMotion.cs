using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object=UnityEngine.Object;

// Sample the saved chaser Avatar with its actual seven native state motions.
public static class SheruMotionInspection
{
    const string Prefab="Assets/3D Runner Engine/Prefabs/Character/PoliceStartEnemy.prefab";
    const string Output="docs/Runner/SheruPolice/Evidence/Motion/";
    static object V(Vector3 p)=>new {x=p.x,y=p.y,z=p.z};
    static float Weight(BoneWeight w,Transform[] bones,Transform limb)
    {
        bool Child(int i)=>i>=0&&i<bones.Length&&bones[i]&&bones[i].IsChildOf(limb);
        return (Child(w.boneIndex0)?w.weight0:0)+(Child(w.boneIndex1)?w.weight1:0)+
               (Child(w.boneIndex2)?w.weight2:0)+(Child(w.boneIndex3)?w.weight3:0);
    }
    static float Sole(Transform baked,Vector3[] vertices,int[] indices)
    {
        float result=float.PositiveInfinity;
        foreach(int i in indices)result=Mathf.Min(result,baked.TransformPoint(vertices[i]).y);
        return result;
    }
    static void Capture(PreviewRenderUtility preview,Renderer renderer,string filename,Vector3 direction)
    {
        Vector3 target=renderer.bounds.center;
        preview.camera.transform.position=target+direction*4f;
        preview.camera.transform.rotation=Quaternion.LookRotation(target-preview.camera.transform.position,Vector3.up);
        preview.camera.orthographic=true;
        preview.camera.orthographicSize=1.10f;
        preview.camera.nearClipPlane=.05f;
        preview.camera.farClipPlane=20f;
        preview.camera.clearFlags=CameraClearFlags.Color;
        preview.camera.backgroundColor=new Color(.18f,.21f,.25f);
        preview.BeginStaticPreview(new Rect(0,0,512,640));
        preview.Render(true,false);
        var image=preview.EndStaticPreview();
        try {File.WriteAllBytes(Output+filename+".png",image.EncodeToPNG());}
        finally{Object.DestroyImmediate(image);}
    }
    public static object Inspect()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Inspect saved model in Edit Mode.");
        Directory.CreateDirectory(Output);
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        var preview=new PreviewRenderUtility();
        var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab,preview.camera.gameObject.scene);
        preview.AddSingleGO(root);
        root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
        root.GetComponent<D3EnemyController>().enabled=false;
        root.GetComponent<CapsuleCollider>().enabled=false;
        var animator=root.GetComponent<Animator>();
        var skin=root.GetComponentInChildren<SkinnedMeshRenderer>(true);
        animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        animator.applyRootMotion=false;
        var controller=(AnimatorController)animator.runtimeAnimatorController;
        var states=controller.layers[0].stateMachine.states.Select(s=>s.state).ToArray();
        animator.runtimeAnimatorController=null;
        animator.Rebind();
        skin.updateWhenOffscreen=true;
        preview.lights[0].intensity=1.3f;
        preview.lights[0].transform.rotation=Quaternion.Euler(35f,145f,0f);
        preview.lights[1].intensity=.8f;
        preview.lights[1].transform.rotation=Quaternion.Euler(30f,-70f,0f);
        preview.ambientColor=new Color(.44f,.44f,.44f);
        var mesh=new Mesh();
        // BakeMesh exposes the actual deformed geometry. Render that exact
        // snapshot so native preview culling cannot display a stale skin pose.
        var baked=EditorUtility.CreateGameObjectWithHideFlags("Sheru motion snapshot",HideFlags.HideAndDontSave,
            typeof(MeshFilter),typeof(MeshRenderer));
        preview.AddSingleGO(baked);
        baked.GetComponent<MeshFilter>().sharedMesh=mesh;
        var bakedRenderer=baked.GetComponent<MeshRenderer>();
        bakedRenderer.sharedMaterial=skin.sharedMaterial;
        skin.enabled=false;
        var weights=skin.sharedMesh.boneWeights;
        Transform leftFoot=animator.GetBoneTransform(HumanBodyBones.LeftFoot);
        Transform rightFoot=animator.GetBoneTransform(HumanBodyBones.RightFoot);
        var left=Enumerable.Range(0,weights.Length).Where(i=>Weight(weights[i],skin.bones,leftFoot)>.5f).ToArray();
        var right=Enumerable.Range(0,weights.Length).Where(i=>Weight(weights[i],skin.bones,rightFoot)>.5f).ToArray();
        File.WriteAllText(Output+"ShoeVertexIndices.json",JsonConvert.SerializeObject(new
            {vertices=skin.sharedMesh.vertexCount,left,right}));
        var samples=new List<object>();
        var stateRecords=new List<object>();
        bool asyncBefore=ShaderUtil.allowAsyncCompilation;
        ShaderUtil.allowAsyncCompilation=false;
        try
        {
            foreach(var state in states)
            {
                animator.Rebind();
                var clip=(AnimationClip)state.motion;
                var graph=PlayableGraph.Create("Sheru native sample");
                try
                {
                    graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                    var player=AnimationClipPlayable.Create(graph,clip);
                    var output=AnimationPlayableOutput.Create(graph,"Sheru",animator);
                    output.SetSourcePlayable(player);
                    graph.Play();
                    float minimum=float.PositiveInfinity,highest=float.NegativeInfinity,maxHipDrift=0;
                    int count=state.name=="Run"?60:30;
                    for(int i=0;i<=count;i++)
                    {
                        float phase=Mathf.Min(i/(float)count,.9999f);
                        player.SetTime(clip.length*phase);
                        graph.Evaluate(0f);
                        skin.BakeMesh(mesh,false);
                        // With this FBX the skinned snapshot is returned at
                        // import-unit scale (1.76 m), while the source skin
                        // Transform contains the FBX centimetre factor 100.
                        // Detect that scale through the baked geometry itself.
                        float localExtent=mesh.bounds.size.magnitude;
                        bool alreadyScaled=localExtent>.5f;
                        baked.transform.SetPositionAndRotation(skin.transform.position,skin.transform.rotation);
                        baked.transform.localScale=alreadyScaled?Vector3.one:skin.transform.lossyScale;
                        var vertices=mesh.vertices;
                        float l=Sole(baked.transform,vertices,left),r=Sole(baked.transform,vertices,right);
                        var hips=animator.GetBoneTransform(HumanBodyBones.Hips).position-root.transform.position;
                        maxHipDrift=Mathf.Max(maxHipDrift,new Vector2(hips.x,hips.z).magnitude);
                        minimum=Mathf.Min(minimum,l,r);highest=Mathf.Max(highest,l,r);
                        if(state.name=="Run")samples.Add(new {phase,leftSole=l,rightSole=r,
                            leftFoot=V(leftFoot.position),rightFoot=V(rightFoot.position),
                            hips=V(animator.GetBoneTransform(HumanBodyBones.Hips).position)});
                        // Capture separated portions of the complete sampled motion.
                        if(i==count/6||i==count/2||i==count*5/6)
                        {
                            Capture(preview,bakedRenderer,state.name+"-"+i+"-Front",Vector3.forward);
                            Capture(preview,bakedRenderer,state.name+"-"+i+"-Side",Vector3.right);
                        }
                    }
                    stateRecords.Add(new {state=state.name,clip=clip.name,clip.length,clip.humanMotion,clip.isLooping,
                        samples=count+1,lowestRawSole=minimum,highestRawSole=highest,maxHipDrift});
                }
                finally{graph.Destroy();}
            }
            var result=new {states=stateRecords,runSamples=samples,leftVertices=left.Length,rightVertices=right.Length,
                method="Actual saved Humanoid Avatar and clip PlayableGraph sampling in an isolated native Unity preview. Raw animation before runtime boot-contact correction."};
            File.WriteAllText(Output+"MotionSampling.json",JsonConvert.SerializeObject(result,Formatting.Indented));
            return new {states=stateRecords,runSamples=samples.Count,leftVertices=left.Length,rightVertices=right.Length};
        }
        finally
        {
            ShaderUtil.allowAsyncCompilation=asyncBefore;
            Object.DestroyImmediate(mesh);
            preview.Cleanup();
        }
    }
}
