#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using SantaEndless.Gifts;

namespace SantaEndless.LocalReview
{
    // Diagnostic runs only. Sample after animation/IK, once per captured game frame.
    // A negative value means a vertex entered the selected proxy. Units are mm.
    public sealed class StreetSkinProbe : IDisposable
    {
        const int Left=0, Right=1, ArmL=2, ArmR=3, Coat=4, Ignore=5;
        public const string Header = "frame,house,visitSec,role,region,samples,minBoxMm,minBoxVertex,boxInside,minOwnTorsoMm,minOwnTorsoVertex,torsoInside";
        static readonly string[] Region = {"left_hand","right_hand","left_forearm","right_forearm","torso"};
        readonly GiftActor owner;
        readonly SkinnedMeshRenderer skin;
        readonly Transform hip, chest;
        readonly int[] group;
        readonly Mesh baked;
        readonly List<Vector3> points;
        readonly Row[] rows = new Row[Ignore];

        struct Row
        {
            public int count, boxVertex, bodyVertex, insideBox, insideBody;
            public float box, body;
        }
        public StreetSkinProbe(GiftActor actor, SkinnedMeshRenderer surface)
        {
            owner=actor;
            skin=surface;
            if (!skin || !skin.sharedMesh || !skin.transform.IsChildOf(actor.transform))
                throw new InvalidOperationException("Select the dressed skinned body on this actor");
            Transform Bone(HumanBodyBones id) => actor.Rig.GetBoneTransform(id);
            hip=Bone(HumanBodyBones.Hips);
            chest=Bone(HumanBodyBones.Chest);
            if (!chest) chest=Bone(HumanBodyBones.Spine);
            var left=Bone(HumanBodyBones.LeftHand);
            var right=Bone(HumanBodyBones.RightHand);
            var lArm=Bone(HumanBodyBones.LeftLowerArm);
            var rArm=Bone(HumanBodyBones.RightLowerArm);
            var spine=Bone(HumanBodyBones.Spine);
            var top=Bone(HumanBodyBones.UpperChest);
            if (!left || !right || !hip || !chest || !lArm || !rArm)
                throw new InvalidOperationException("Required Humanoid joints missing");
            var bones=skin.bones;
            int Classify(int i)
            {
                if (i<0 || i>=bones.Length || !bones[i]) return Ignore;
                Transform t=bones[i];
                if (t.IsChildOf(left)) return Left;
                if (t.IsChildOf(right)) return Right;
                if (t.IsChildOf(lArm)) return ArmL;
                if (t.IsChildOf(rArm)) return ArmR;
                if (t==hip || t==chest || t==spine || t==top) return Coat;
                return Ignore;
            }
            // Get legacy four largest influences in descending order. Use dominant bone.
            var weights=RHWeights.Get(skin.sharedMesh);
            if (weights.Length==0 || weights.Length!=skin.sharedMesh.vertexCount)
                throw new InvalidOperationException("Read weights from a disposable readable copy with matching topology");
            int[] counts=new int[Ignore+1];
            group=new int[weights.Length];
            for (int v=0; v<group.Length; ++v)
            {
                group[v]=weights[v].weight0 > 0 ? Classify(weights[v].boneIndex0) : Ignore;
                counts[group[v]]++;
            }
            for (int k=0; k<Ignore; ++k)
                if (counts[k]==0) throw new InvalidOperationException("No skinned vertices classified for " + Region[k]);
            points=new List<Vector3>(weights.Length);
            baked=new Mesh { hideFlags=HideFlags.HideAndDontSave };
        }

        // Signed Euclidean distance to an oriented box, in its axis frame.
        public static float Distance(Vector3 local, Vector3 half)
        {
            float x=Mathf.Abs(local.x)-half.x;
            float y=Mathf.Abs(local.y)-half.y;
            float z=Mathf.Abs(local.z)-half.z;
            float inside=Mathf.Min(0, Mathf.Max(x,Mathf.Max(y,z)));
            return inside + new Vector3(Mathf.Max(0,x),Mathf.Max(0,y),Mathf.Max(0,z)).magnitude;
        }

        // torsoRadii are the fitted X/Z radii in metres, and the gap between the
        // hips and chest is the swept axis. The smaller radius sets the vertical cap.
        // For this proxy the reported signed depth is a conservative lower bound.
        public void Sample(TextWriter sink, int frame, int house, float seconds,
            bool santa, GiftParcel parcel, Bounds envelope, Vector2 torsoRadii, float torsoForward)
        {
            if (!owner || !skin || !skin.enabled || !skin.gameObject.activeInHierarchy || !baked || !parcel ||
                !parcel.gameObject.activeInHierarchy || envelope.size.sqrMagnitude<1e-6f ||
                torsoRadii.x<=0 || torsoRadii.y<=0)
                throw new InvalidOperationException("Invalid or inactive diagnostic inputs");
            Transform package=parcel.transform;
            Vector3 scale=package.lossyScale;
            Vector3 half=Vector3.Scale(envelope.extents,
                new Vector3(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z)));
            if (half.x<=0 || half.y<=0 || half.z<=0) throw new InvalidOperationException("Degenerate box");
            Vector3 origin=package.TransformPoint(envelope.center);
            Quaternion inverse=Quaternion.Inverse(package.rotation);
            Vector3 a=hip.position + owner.transform.forward*torsoForward;
            Vector3 axis=chest.position-hip.position;
            Vector3 right=Vector3.ProjectOnPlane(owner.transform.right,axis).normalized;
            Vector3 forward=Vector3.Cross(right,axis.normalized).normalized;
            if (axis.sqrMagnitude<1e-5f || forward.sqrMagnitude<.5f)
                throw new InvalidOperationException("Degenerate torso frame");
            float cap=Mathf.Min(torsoRadii.x,torsoRadii.y);
            for (int k=0;k<Ignore;++k)
                rows[k]=new Row{box=float.PositiveInfinity,body=float.PositiveInfinity,boxVertex=-1,bodyVertex=-1};
            skin.BakeMesh(baked,true); // Unity 6000.6 applies renderer scale when false. TransformPoint applies it once.
            baked.GetVertices(points);
            if (points.Count!=group.Length) throw new InvalidOperationException("Skin topology changed");
            Matrix4x4 toWorld=skin.transform.localToWorldMatrix;
            for (int v=0; v<points.Count; ++v)
            {
                int k=group[v];
                if (k==Ignore) continue;
                Vector3 world=toWorld.MultiplyPoint3x4(points[v]);
                float box=Distance(inverse*(world-origin), half);
                if (float.IsNaN(box) || float.IsInfinity(box)) throw new InvalidOperationException("Invalid skin position");
                ref Row row=ref rows[k];
                ++row.count;
                if (box<row.box) { row.box=box; row.boxVertex=v; }
                if (box<0) ++row.insideBox;
                if (k==Coat) continue;
                Vector3 d=world-a;
                d-=axis*Mathf.Clamp01(Vector3.Dot(d,axis)/axis.sqrMagnitude);
                Vector3 ell=new Vector3(Vector3.Dot(d,right)/torsoRadii.x,
                    Vector3.Dot(d,forward)/torsoRadii.y,Vector3.Dot(d,axis.normalized)/cap);
                float body=(ell.magnitude-1f)*cap;
                if (body<row.body) { row.body=body; row.bodyVertex=v; }
                if (body<0) ++row.insideBody;
            }
            for (int k=0;k<Ignore;++k)
            {
                Row r=rows[k];
                string actor=santa ? "santa" : "resident";
                string tail=k==Coat ? ",," : FormattableString.Invariant($"{1000*r.body:F3},{r.bodyVertex},{r.insideBody}");
                sink.WriteLine(FormattableString.Invariant($"{frame},{house},{seconds:F5},{actor},{Region[k]},{r.count},{1000*r.box:F3},{r.boxVertex},{r.insideBox},{tail}"));
            }
        }

        public void Dispose()
        {
            if (!baked) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(baked);
            else UnityEngine.Object.DestroyImmediate(baked);
        }
    }
}
#endif
