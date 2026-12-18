using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// Follow the real pants/coat UV seam without splitting shared-position
// vertices. Only the generated runner mesh copy is affected.
public static class CalibrateCoatHem
{
    const string Prefab="Assets/Runner/Characters/Santa/Player(1).prefab";
    const string MeshPath="Assets/Runner/Characters/Santa/Athletic/SantaRunnerBootSkin.asset";

    public static object Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit Mode required");
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var skin=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(r=>r.sharedMesh.vertexCount).First();
            var source=skin.sharedMesh;
            if(AssetDatabase.GetAssetPath(source)!=MeshPath)throw new Exception("Expected native runner mesh copy");
            var before=new Mesh();skin.BakeMesh(before,true);
            var rest=before.vertices.Select(v=>root.transform.InverseTransformPoint(skin.transform.TransformPoint(v))).ToArray();
            var uv=source.uv;
            var parent=Enumerable.Range(0,rest.Length).ToArray();
            int Find(int i){while(parent[i]!=i){parent[i]=parent[parent[i]];i=parent[i];}return i;}
            void Join(int a,int b){int i=Find(a),j=Find(b);if(i!=j)parent[j]=i;}
            Vector3Int Point(int i)=>Vector3Int.RoundToInt(rest[i]*100000);
            var weld=new Dictionary<string,int>();
            for(int i=0;i<rest.Length;i++)
            {
                string key=Point(i).ToString()+"/"+Vector2Int.RoundToInt(uv[i]*100000);
                if(weld.TryGetValue(key,out int previous))Join(i,previous);else weld.Add(key,i);
            }
            for(int s=0;s<source.subMeshCount;s++)
            {
                var indices=source.GetIndices(s);
                for(int i=0;i<indices.Length;i+=3){Join(indices[i],indices[i+1]);Join(indices[i],indices[i+2]);}
            }
            var coat=Enumerable.Range(0,rest.Length).GroupBy(Find)
                .Where(g=>g.Count()>100&&g.Min(i=>rest[i].y)>.50f&&g.Min(i=>rest[i].y)<.55f&&
                    g.Max(i=>rest[i].y)>1f&&g.Min(i=>rest[i].x)<-.12f&&g.Max(i=>rest[i].x)>.12f).ToArray();
            if(coat.Length!=2)throw new Exception("Expected two measured front/back coat UV islands");
            var hem=coat.SelectMany(g=>g).Where(i=>rest[i].y<.600f).GroupBy(Point)
                .ToDictionary(g=>g.Key,g=>g.First());
            var counts=source.GetBonesPerVertex();var weights=source.GetAllBoneWeights();
            var all=new BoneWeight1[source.vertexCount][];int offset=0;
            for(int i=0;i<all.Length;i++){all[i]=Enumerable.Range(offset,counts[i]).Select(j=>weights[j]).ToArray();offset+=counts[i];}
            var rig=root.GetComponent<D3AnimationManager>().m_Animator;
            int l=Array.IndexOf(skin.bones,rig.GetBoneTransform(HumanBodyBones.LeftUpperLeg));
            int r=Array.IndexOf(skin.bones,rig.GetBoneTransform(HumanBodyBones.RightUpperLeg));
            bool Thigh(BoneWeight1 w)=>w.boneIndex==l||w.boneIndex==r;
            var corrected=new Dictionary<Vector3Int,BoneWeight1[]>();
            var info=new Dictionary<Vector3Int,float[]>();
            foreach(var row in hem)
            {
                int vertex=row.Value;var pos=rest[vertex];var original=all[vertex];float thigh=original.Where(Thigh).Sum(w=>w.weight);
                if(thigh<=.0001f||thigh>=.9999f)continue;
                float height=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.523f,.600f,pos.y));
                float side=Mathf.Lerp(.35f,1,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.015f,.115f,Mathf.Abs(pos.x))));
                float front=Mathf.Lerp(.42f,.75f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.045f,.10f,pos.z)));
                float follow=height*side*front;
                float transfer=follow*(1-thigh);
                var fitted=original.Select(w=>new BoneWeight1{boneIndex=w.boneIndex,
                    weight=Thigh(w)?w.weight*(1+transfer/thigh):w.weight*(1-follow)})
                    .Where(w=>w.weight>.0000001f).OrderByDescending(w=>w.weight).ToArray();
                float sum=fitted.Sum(w=>w.weight);
                for(int i=0;i<fitted.Length;i++)fitted[i].weight/=sum;
                corrected.Add(row.Key,fitted);info.Add(row.Key,new[]{thigh,fitted.Where(Thigh).Sum(w=>w.weight),follow});
            }
            int changed=0,shared=0;
            using(var csv=new StreamWriter("docs/Runner/Distance500/UnityVerification/Gait/CoatHemWeights.csv"))
            {
                csv.WriteLine("vertex,rest_x,rest_y,rest_z,shared_pants_seam,original_thigh,new_thigh,blend");
                var coatIds=new HashSet<int>(coat.SelectMany(g=>g));
                for(int i=0;i<all.Length;i++)
                {
                    var point=Point(i);
                    if(!corrected.TryGetValue(point,out var fit))continue;
                    all[i]=fit;changed++;bool pants=!coatIds.Contains(i);if(pants)shared++;
                    float[] values=info[point];var v=rest[i];
                    csv.WriteLine(FormattableString.Invariant($"{i},{v.x:F6},{v.y:F6},{v.z:F6},{pants},{values[0]:F6},{values[1]:F6},{values[2]:F6}"));
                }
            }
            var clone=Object.Instantiate(source);clone.name=source.name;
            using(var n=new NativeArray<byte>(all.Select(w=>(byte)w.Length).ToArray(),Allocator.Temp))
            using(var w=new NativeArray<BoneWeight1>(all.SelectMany(x=>x).ToArray(),Allocator.Temp))
                clone.SetBoneWeights(n,w);
            skin.sharedMesh=clone;
            var after=new Mesh();skin.BakeMesh(after,true);
            float max=before.vertices.Zip(after.vertices,Vector3.Distance).Max();
            bool geometry=source.vertices.SequenceEqual(clone.vertices)&&source.uv.SequenceEqual(clone.uv)&&
                source.normals.SequenceEqual(clone.normals)&&source.tangents.SequenceEqual(clone.tangents)&&
                source.bindposes.SequenceEqual(clone.bindposes)&&source.blendShapeCount==clone.blendShapeCount&&
                Enumerable.Range(0,source.subMeshCount).All(i=>source.GetIndices(i).SequenceEqual(clone.GetIndices(i)));
            Object.DestroyImmediate(before);Object.DestroyImmediate(after);
            if(!geometry||max>.0025f){skin.sharedMesh=source;Object.DestroyImmediate(clone);throw new Exception("Hem fit changed approved rest geometry");}
            EditorUtility.CopySerialized(clone,source);skin.sharedMesh=source;Object.DestroyImmediate(clone);
            EditorUtility.SetDirty(source);AssetDatabase.SaveAssetIfDirty(source);
            var report=new{coatIslands=coat.Select(g=>g.Count()).ToArray(),changed,sharedSeamVertices=shared,
                maxRestSurfaceChangeMm=max*1000,positionsNormalsUvsTangentsBindPosesTrianglesIdentical=geometry,
                source=MeshPath};
            File.WriteAllText("docs/Runner/Distance500/UnityVerification/Gait/CoatHemCalibration.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
            return report;
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
