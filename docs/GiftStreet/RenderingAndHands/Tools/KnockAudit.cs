using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using SantaEndless.Gifts;
public sealed class RHKnockAudit:IDisposable {
 readonly GiftStage stage;readonly SkinnedMeshRenderer skin;readonly int[] indices;readonly Mesh baked=new Mesh();readonly List<Vector3> vertices=new List<Vector3>();readonly StreamWriter sink;readonly Renderer[] leaves;
 public RHKnockAudit(GiftStage st,string path){stage=st;skin=RHFit.Body(st.santa);var hand=st.santa.Rig.GetBoneTransform(HumanBodyBones.RightHand);var w=RHWeights.Get(skin.sharedMesh);indices=Enumerable.Range(0,w.Length).Where(i=>skin.bones[w[i].boneIndex0].IsChildOf(hand)).ToArray();leaves=st.doors.Select(d=>d.hinge.GetComponentsInChildren<Renderer>().Single(r=>r.name=="WinterLeaf")).ToArray();sink=new StreamWriter(path);sink.WriteLine("output,house,elapsed,closestSkinGapMm");}
 public void Frame(int frame){if(!stage||stage.Parade||stage.Elapsed<.4f||stage.Elapsed>=GiftTiming.Open)return;var d=stage.doors[stage.CurrentHouse];float front=d.transform.InverseTransformPoint(leaves[stage.CurrentHouse].bounds.min).z;skin.BakeMesh(baked,true);baked.GetVertices(vertices);float tip=indices.Max(i=>d.transform.InverseTransformPoint(skin.transform.TransformPoint(vertices[i])).z);sink.WriteLine(FormattableString.Invariant($"{frame},{stage.CurrentHouse+1},{stage.Elapsed:F6},{1000*(front-tip):F4}"));}
 public void Dispose(){sink.Dispose();UnityEngine.Object.DestroyImmediate(baked);}
}
