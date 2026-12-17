using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
public static class RHWeights {
 static readonly Dictionary<Mesh,BoneWeight[]> cache=new Dictionary<Mesh,BoneWeight[]>();
 static string PathFor(Mesh m)=>"Temp/RH/weights-"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(m))+".bin";
 public static void Write(Mesh m){
  // Editor inspection can read imported mesh weights without changing import flags.
  var weights=m.boneWeights;
  using(var w=new BinaryWriter(File.Create(PathFor(m)))){w.Write(weights.Length);foreach(var b in weights){w.Write(b.boneIndex0);w.Write(b.weight0);w.Write(b.boneIndex1);w.Write(b.weight1);w.Write(b.boneIndex2);w.Write(b.weight2);w.Write(b.boneIndex3);w.Write(b.weight3);}}
 }
 public static BoneWeight[] Get(Mesh m){
  if(cache.TryGetValue(m,out var a))return a;
  using(var r=new BinaryReader(File.OpenRead(PathFor(m)))){a=new BoneWeight[r.ReadInt32()];for(int i=0;i<a.Length;i++)a[i]=new BoneWeight{boneIndex0=r.ReadInt32(),weight0=r.ReadSingle(),boneIndex1=r.ReadInt32(),weight1=r.ReadSingle(),boneIndex2=r.ReadInt32(),weight2=r.ReadSingle(),boneIndex3=r.ReadInt32(),weight3=r.ReadSingle()};}
  if(a.Length!=m.vertexCount)throw new System.Exception("Topology mismatch");return cache[m]=a;
 }
}
