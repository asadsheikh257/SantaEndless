using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using AnimatorController=UnityEditor.Animations.AnimatorController;
using BlendTree=UnityEditor.Animations.BlendTree;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
public static class FUMeshCache {
 const string Folder="D:/Projects/SantaEndless_Backups/FullUpdate_29e7fb9_20261217/MeshCache/";
 static string PathFor(Mesh m){AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m,out string g,out long id);return Folder+g+"_"+id+".bin";}
 public sealed class Data {public Vector3[] vertices;public int[] triangles;public BoneWeight[] weights;}
 static readonly Dictionary<Mesh,Data> cache=new Dictionary<Mesh,Data>();
 static void Write(Mesh m){
  var v=m.vertices;var t=m.triangles;var weights=m.boneWeights;
  using(var w=new BinaryWriter(File.Create(PathFor(m)))){w.Write(v.Length);foreach(var p in v){w.Write(p.x);w.Write(p.y);w.Write(p.z);}w.Write(t.Length);foreach(int i in t)w.Write(i);w.Write(weights.Length);foreach(var b in weights){w.Write(b.boneIndex0);w.Write(b.weight0);w.Write(b.boneIndex1);w.Write(b.weight1);w.Write(b.boneIndex2);w.Write(b.weight2);w.Write(b.boneIndex3);w.Write(b.weight3);}}
 }
 public static Data Get(Mesh m){
  if(cache.TryGetValue(m,out var d))return d;
  using(var r=new BinaryReader(File.OpenRead(PathFor(m)))){
   d=new Data{vertices=new Vector3[r.ReadInt32()]};for(int i=0;i<d.vertices.Length;i++)d.vertices[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());d.triangles=new int[r.ReadInt32()];for(int i=0;i<d.triangles.Length;i++)d.triangles[i]=r.ReadInt32();d.weights=new BoneWeight[r.ReadInt32()];for(int i=0;i<d.weights.Length;i++)d.weights[i]=new BoneWeight{boneIndex0=r.ReadInt32(),weight0=r.ReadSingle(),boneIndex1=r.ReadInt32(),weight1=r.ReadSingle(),boneIndex2=r.ReadInt32(),weight2=r.ReadSingle(),boneIndex3=r.ReadInt32(),weight3=r.ReadSingle()};}
  if(d.vertices.Length!=m.vertexCount)throw new Exception("Source topology changed "+m.name);cache[m]=d;return d;
 }
 public static string Prepare(){
  if(EditorApplication.isPlaying)throw new Exception("Read original mesh buffers in Edit Mode only");Directory.CreateDirectory(Folder);
  var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab");var stage=root.GetComponent<GiftStage>();
  var meshes=root.GetComponentsInChildren<MeshFilter>(true).Where(f=>f.sharedMesh).Select(f=>f.sharedMesh).Concat(root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r=>r.sharedMesh)).Where(m=>m).Distinct().ToArray();
  foreach(var m in meshes)Write(m);
  FU.Save("MeshCacheReceipt.json",new{meshCount=meshes.Length,privateCache=true,originalImportReadabilityPreserved=true,meshes=meshes.Select(m=>new{m.name,m.vertexCount,m.isReadable,path=AssetDatabase.GetAssetPath(m)}),stage.fittedPalms,knockSupportShift=new[]{stage.knockSupportShift.x,stage.knockSupportShift.y,stage.knockSupportShift.z},knocks=new[]{stage.contacts.x,stage.contacts.y,stage.contacts.z}});
  var managers=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Runner"}).Select(AssetDatabase.GUIDToAssetPath).Select(p=>new{p,go=AssetDatabase.LoadAssetAtPath<GameObject>(p)}).Where(x=>x.go&&x.go.GetComponent<D3AnimationManager>()).ToArray();
  var rows=new List<object>();
  foreach(var x in managers){var a=x.go.GetComponent<D3AnimationManager>();var animator=a.m_Animator;if(!animator)continue;var controller=animator.runtimeAnimatorController as AnimatorController;
   object Motion(Motion m){if(m is AnimationClip c)return new{kind="clip",c.name,c.length,path=AssetDatabase.GetAssetPath(c)};if(m is BlendTree b)return new{kind="tree",b.name,b.blendParameter,children=b.children.Select(c=>new{c.threshold,c.timeScale,motion=Motion(c.motion)})};return null;}
   rows.Add(new{x.p,avatar=AssetDatabase.GetAssetPath(animator.avatar),controller=AssetDatabase.GetAssetPath(controller),a.normalRunStrideScale,states=controller==null?null:controller.layers[0].stateMachine.states.Select(s=>new{s.state.name,s.state.speed,s.state.speedParameter,s.state.speedParameterActive,motion=Motion(s.state.motion)})});
  }
  FU.Save("BASELINE_ANIMATORS.json",rows);
  var city="Assets/RequiredAssets/Environment City/";var dependencies=AssetDatabase.GetDependencies("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab",true).Where(p=>p.StartsWith(city,StringComparison.Ordinal)).ToArray();FU.Save("CITY_BASELINE_DEPENDENCIES.json",dependencies);
  return meshes.Length+" original mesh buffers cached privately. Import flags unchanged.";
 }
}
