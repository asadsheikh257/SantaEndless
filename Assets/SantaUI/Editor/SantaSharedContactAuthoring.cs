using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SantaEndlessRunner;

namespace SantaEndless.Editor
{
    // Build the small support envelopes in the actual dressed shoe's bone
    // space. No model, Avatar, mesh weights or prefab-rest transforms are changed.
    internal static class SantaSharedContactAuthoring
    {
        internal static void CalibratePlayers()
        {
            for(int id=0;id<8;id++)
            {
                string path=id==0?"Assets/Runner/Characters/Santa/Player(1).prefab":
                    $"Assets/3D Runner Engine/Prefabs/Character/Player({id+1}).prefab";
                SharedRunningContact contact;
                var sampleRoot=PrefabUtility.LoadPrefabContents(path);
                try { contact=Measure(sampleRoot,id); }
                finally { PrefabUtility.UnloadPrefabContents(sampleRoot); }

                // Open the original prefab again to write only its calibration.
                var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    root.GetComponent<D3AnimationManager>().sharedContact=contact;
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
        }

        static SharedRunningContact Measure(GameObject root,int id)
        {
            Animator animator=root.GetComponent<D3AnimationManager>().m_Animator;
            if(!animator || !animator.isHuman || !animator.avatar.isValid)
                throw new InvalidOperationException("Expected valid playable Humanoid: "+root.name);
            var skin=root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .Where(s=>s.sharedMesh).OrderByDescending(s=>s.sharedMesh.vertexCount).First();
            // The mesh bind matrices provide the actual flat-foot stance.
            // Some roster prefabs are stored in a running pose, and the
            // zero-muscle Humanoid pose pitches Santa's boot down about 50°.
            Vector3[] positions=skin.sharedMesh.vertices.Select(v=>skin.transform.TransformPoint(v)).ToArray();
            BoneWeight[] weights=skin.sharedMesh.boneWeights;
            var result=new SharedRunningContact();
            result.left=MeasureLeg(root.transform,animator,skin,positions,weights,id,true,out var lengthL);
            result.right=MeasureLeg(root.transform,animator,skin,positions,weights,id,false,out var lengthR);
            result.cadenceScale=Mathf.Clamp(Mathf.Sqrt(.50f/((lengthL+lengthR)*.5f)),.97f,1.12f);
            return result;
        }

        static float BoneWeightFor(BoneWeight weight, Transform[] bones,Transform root)
        {
            bool Descendant(int index)=>bones[index]&&bones[index].IsChildOf(root);
            return (Descendant(weight.boneIndex0)?weight.weight0:0)+
                   (Descendant(weight.boneIndex1)?weight.weight1:0)+
                   (Descendant(weight.boneIndex2)?weight.weight2:0)+
                   (Descendant(weight.boneIndex3)?weight.weight3:0);
        }

        static SharedRunningContact.Leg MeasureLeg(Transform root,Animator animator,SkinnedMeshRenderer skin,
            Vector3[] positions,BoneWeight[] weights,int id,bool left,out float length)
        {
            Transform hip=animator.GetBoneTransform(left?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);
            Transform knee=animator.GetBoneTransform(left?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);
            Transform foot=animator.GetBoneTransform(left?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
            Transform toe=animator.GetBoneTransform(left?HumanBodyBones.LeftToes:HumanBodyBones.RightToes);
            if(!hip||!knee||!foot||!toe) throw new InvalidOperationException("Incomplete leg map: "+root.name);
            Transform[] bones=skin.bones;
            Matrix4x4[] bindposes=skin.sharedMesh.bindposes;
            Matrix4x4 Bind(Transform bone)
            {
                int index=Array.IndexOf(bones,bone);
                if(index<0) throw new InvalidOperationException("No skin bind matrix: "+bone.name);
                return skin.transform.localToWorldMatrix*bindposes[index].inverse;
            }
            var h=Bind(hip);var k=Bind(knee);var f=Bind(foot);var t=Bind(toe);
            Vector3 hipPosition=h.GetColumn(3),kneePosition=k.GetColumn(3),footPosition=f.GetColumn(3),toePosition=t.GetColumn(3);
            length=Vector3.Distance(hipPosition,kneePosition)+Vector3.Distance(kneePosition,footPosition);
            var vertices=Enumerable.Range(0,weights.Length).Where(i=>BoneWeightFor(weights[i],bones,foot)>.5f).ToArray();
            if(vertices.Length==0) throw new InvalidOperationException("No dressed shoe vertices: "+root.name);
            var heel=vertices.Where(i=>BoneWeightFor(weights[i],bones,toe)<=.5f).ToArray();
            var toes=vertices.Where(i=>BoneWeightFor(weights[i],bones,toe)>.5f).ToArray();
            // Some kit shoes are weighted almost entirely to the ankle. In that
            // case the ankle's full foot hull is sufficient; the toe pivot adds
            // a conservative support point without moving any skin weights.
            var profile=new SharedRunningContact.Leg
            {
                phase=id==0?(left?.40f:.97f):(left?.38f:.88f),
                lane=root.InverseTransformPoint(footPosition).x,
                contactCenter=id==0?(left?-.015f:.02f):(left?-.015f:.035f),
                reach=Mathf.Clamp(length*.40f,.16f,.215f),
                upperAlignment=Quaternion.Inverse(SharedRunningContact.SegmentBasis(kneePosition-hipPosition,root.right))*h.rotation,
                lowerAlignment=Quaternion.Inverse(SharedRunningContact.SegmentBasis(footPosition-kneePosition,root.right))*k.rotation,
                footRest=Quaternion.Inverse(root.rotation)*f.rotation,
                toeRest=Quaternion.Inverse(root.rotation)*t.rotation,
                heelEnvelope=Envelope(root,footPosition,f.rotation,positions,heel.Length>0?heel:vertices),
                toeEnvelope=toes.Length>0?Envelope(root,toePosition,t.rotation,positions,toes):new[]{Vector3.zero}
            };
            return profile;
        }

        static Vector3[] Envelope(Transform root,Vector3 bonePosition,Quaternion boneRotation,Vector3[] positions,int[] indices)
        {
            // Pitch-only support can use the lowest surface point in each
            // longitudinal bin. This approximates the sole with up to 18 points,
            // rather than traversing the full skinned mesh on every game frame.
            var local=indices.Select(i=>root.InverseTransformPoint(positions[i])).ToArray();
            float min=local.Min(p=>p.z),max=local.Max(p=>p.z);
            var chosen=new List<Vector3>();
            for(int bin=0;bin<18;bin++)
            {
                var candidates=Enumerable.Range(0,local.Length).Where(i=>
                    Mathf.Min(17,Mathf.FloorToInt(Mathf.InverseLerp(min,max,local[i].z)*18))==bin).ToArray();
                if(candidates.Length==0) continue;
                int best=candidates.OrderBy(i=>local[i].y).First();
                chosen.Add(Quaternion.Inverse(boneRotation)*(positions[indices[best]]-bonePosition));
            }
            return chosen.ToArray();
        }
    }
}
