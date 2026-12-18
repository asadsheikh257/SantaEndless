using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// The imported character asset and delivery skin stay intact. This native
// mesh copy changes only residual shin influence in the runner's boot soles.
public static class CalibrateBootSkin
{
    const string Path="Assets/Runner/Characters/Santa/Athletic/SantaRunnerBootSkin.asset";
    const string Prefab="Assets/Runner/Characters/Santa/Player(1).prefab";
    public static object Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit Mode required");
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var a=root.GetComponent<D3AnimationManager>().m_Animator;
            var skin=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(r=>r.sharedMesh.vertexCount).First();
            var source=skin.sharedMesh;
            if(AssetDatabase.GetAssetPath(source)==Path)throw new Exception("Already calibrated; use original mesh for a new authoring pass");
            var copy=Object.Instantiate(source);copy.name="SantaRunnerBootSkin";
            var before=new Mesh();skin.BakeMesh(before,true);
            var world=before.vertices.Select(v=>root.transform.InverseTransformPoint(skin.transform.TransformPoint(v))).ToArray();
            var counts=source.GetBonesPerVertex();var weights=source.GetAllBoneWeights();
            var revised=new List<BoneWeight1>(weights.Length);var newCounts=new byte[source.vertexCount];
            var foot=new[]{a.GetBoneTransform(HumanBodyBones.LeftFoot),a.GetBoneTransform(HumanBodyBones.RightFoot)};
            var toe=new[]{a.GetBoneTransform(HumanBodyBones.LeftToes),a.GetBoneTransform(HumanBodyBones.RightToes)};
            var footIndex=foot.Select(t=>Array.IndexOf(skin.bones,t)).ToArray();
            var toeIndex=toe.Select(t=>Array.IndexOf(skin.bones,t)).ToArray();
            if(footIndex.Concat(toeIndex).Any(i=>i<0))throw new Exception("Missing approved boot skin bones");
            var changed=new int[2];int offset=0;
            var minima=new[]{float.PositiveInfinity,float.PositiveInfinity};
            for(int i=0;i<source.vertexCount;i++)
            {
                var w=Enumerable.Range(offset,counts[i]).Select(j=>weights[j]).OrderByDescending(x=>x.weight).First();
                for(int side=0;side<2;side++)
                    if(skin.bones[w.boneIndex].IsChildOf(foot[side])) minima[side]=Mathf.Min(minima[side],world[i].y);
                offset+=counts[i];
            }
            offset=0;
            string report="docs/Runner/Distance500/UnityVerification/Gait/BootSkinWeights.csv";
            using(var csv=new StreamWriter(report))
            {
                csv.WriteLine("vertex,side,rest_height_m,original_foot_toe_weight,new_foot_toe_weight,sole_fit_weight");
                for(int i=0;i<source.vertexCount;i++)
                {
                    var original=Enumerable.Range(offset,counts[i]).Select(j=>weights[j]).ToList();offset+=counts[i];
                    var strongest=original.OrderByDescending(x=>x.weight).First();
                    int side=Array.FindIndex(foot,b=>skin.bones[strongest.boneIndex].IsChildOf(b));
                    if(side<0)
                    {newCounts[i]=(byte)original.Count;revised.AddRange(original);continue;}
                    float soleHeight=world[i].y-minima[side];
                    float rigid=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.048f,soleHeight));
                    bool Boot(BoneWeight1 w)=>skin.bones[w.boneIndex].IsChildOf(foot[side]);
                    float attached=original.Where(Boot).Sum(w=>w.weight);
                    if(rigid<=0||attached>=.99999f)
                    {newCounts[i]=(byte)original.Count;revised.AddRange(original);continue;}
                    float transfer=(1-attached)*rigid;
                    var modified=original.Select(w=>new BoneWeight1{boneIndex=w.boneIndex,
                        weight=Boot(w)?w.weight*(1+transfer/attached):w.weight*(1-rigid)})
                        .Where(w=>w.weight>0.0000001f).OrderByDescending(w=>w.weight).ToArray();
                    float sum=modified.Sum(w=>w.weight);
                    for(int j=0;j<modified.Length;j++)modified[j].weight/=sum;
                    revised.AddRange(modified);newCounts[i]=(byte)modified.Length;changed[side]++;
                    csv.WriteLine(FormattableString.Invariant($"{i},{side},{soleHeight:F6},{attached:F6},{modified.Where(Boot).Sum(w=>w.weight):F6},{rigid:F6}"));
                }
            }
            using(var n=new NativeArray<byte>(newCounts,Allocator.Temp))
            using(var w=new NativeArray<BoneWeight1>(revised.ToArray(),Allocator.Temp))
                copy.SetBoneWeights(n,w);
            if(copy.vertexCount!=source.vertexCount || copy.subMeshCount!=source.subMeshCount ||
                !copy.vertices.SequenceEqual(source.vertices)||!copy.normals.SequenceEqual(source.normals)||
                !copy.tangents.SequenceEqual(source.tangents)||!copy.uv.SequenceEqual(source.uv)||
                !copy.bindposes.SequenceEqual(source.bindposes)||copy.blendShapeCount!=source.blendShapeCount||
                Enumerable.Range(0,source.subMeshCount).Any(i=>!copy.GetIndices(i).SequenceEqual(source.GetIndices(i))))
                throw new Exception("Unexpected approved mesh geometry change");
            skin.sharedMesh=copy;
            var after=new Mesh();skin.BakeMesh(after,true);
            float max=0;var previous=before.vertices;var next=after.vertices;
            for(int i=0;i<previous.Length;i++)max=Mathf.Max(max,Vector3.Distance(previous[i],next[i]));
            Object.DestroyImmediate(before);Object.DestroyImmediate(after);
            if(max>.0025f)throw new Exception("Boot correction exceeded 2.5 mm on the original rest silhouette: "+max);
            AssetDatabase.CreateAsset(copy,Path);
            PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            var evidence=new{changed=changed,total=source.vertexCount,maxRestMeshDifferenceMm=max*1000,submeshes=source.subMeshCount,
                original=AssetDatabase.GetAssetPath(source),copy=Path,originalInfluences=weights.Length,newInfluences=revised.Count,
                samePositionsUvsNormalsTangentsIndicesBindposes=true};
            File.WriteAllText("docs/Runner/Distance500/UnityVerification/Gait/BootSkinCalibration.json",Newtonsoft.Json.JsonConvert.SerializeObject(evidence,Newtonsoft.Json.Formatting.Indented));
            return evidence;
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
