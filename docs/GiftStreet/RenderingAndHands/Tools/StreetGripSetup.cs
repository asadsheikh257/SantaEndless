#if UNITY_EDITOR
using System;
using UnityEngine;
using SantaEndless.Gifts;

namespace SantaEndless.LocalReview
{
    // Use on a disposable LoadPrefabContents root. This helper never saves, edits
    // a scene, rebuilds the street, changes a source asset or enables a permit.
    public static class StreetGripSetup
    {
        static Transform Bone(GiftActor actor, HumanBodyBones id)
        {
            Transform t = actor.Rig.GetBoneTransform(id);
            if (!t) throw new InvalidOperationException(actor.name + " requires a fitted marker for " + id);
            return t;
        }

        static Transform Marker(GiftActor actor, bool left, Transform supplied)
        {
            Transform wrist = Bone(actor, left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            if (supplied)
            {
                if (supplied.parent != wrist) throw new InvalidOperationException("Palm must be a direct wrist child");
                return supplied;
            }
            Transform index = Bone(actor, left ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal);
            Transform little = Bone(actor, left ? HumanBodyBones.LeftLittleProximal : HumanBodyBones.RightLittleProximal);
            Vector3 knuckles = (index.position + little.position) * .5f;
            Vector3 distal = knuckles - wrist.position;
            Vector3 normal = Vector3.Cross(distal, index.position - little.position) * (left ? -1f : 1f);
            if (distal.magnitude < .025f || normal.sqrMagnitude < 1e-8f)
                throw new InvalidOperationException("Check actual rest pose and finger mapping on " + actor.name);

            // A starting thickness only. Tune to the skinned palm, including the glove.
            float padDepth = Mathf.Clamp(.24f * distal.magnitude, .014f, .032f);
            var pad = new GameObject(left ? "Grip palm L" : "Grip palm R").transform;
            pad.SetParent(wrist, false);
            pad.SetPositionAndRotation(wrist.position + .69f * distal + padDepth * normal.normalized,
                Quaternion.LookRotation(distal, normal));
            return pad;
        }

        static void FitActor(GiftActor a, bool santa)
        {
            a.leftPad = Marker(a, true, a.leftPad);
            a.rightPad = Marker(a, false, a.rightPad);
            // Resolve these world-metre seeds back into each scaled root.
            // Carry rotation is intentionally preserved, including the 180-degree receiver socket.
            var root = a.transform;
            float y = Vector3.Dot(a.carry.position - root.position, root.up);
            a.carry.position = root.position + root.rotation *
                new Vector3(santa ? -.046f : 0f, y, santa ? .344f : .334f);
        }

        public static Bounds LocalBox(GiftParcel p)
        {
            // In the reviewed Village.PresentModel the first direct child is the wrapped model.
            // Verify this mapping on the local asset. Exclude the separate card and token.
            Transform wrap = p.transform.GetChild(0);
            if (wrap == p.santaLeft || wrap == p.santaRight || wrap == p.residentLeft ||
                wrap == p.residentRight || wrap.name == "Gift card" || wrap.name == "Wish")
                throw new InvalidOperationException("Resolve parcel root explicitly for " + p.name);
            var renderers = wrap.GetComponentsInChildren<Renderer>(true);
            bool first = true;
            Bounds b = default;
            foreach (var r in renderers)
            {
                Bounds rb = r.localBounds;
                for (int k = 0; k < 8; ++k)
                {
                    Vector3 corner = rb.center + Vector3.Scale(rb.extents,
                        new Vector3((k & 1)==0 ? -1 : 1, (k & 2)==0 ? -1 : 1, (k & 4)==0 ? -1 : 1));
                    Vector3 v = p.transform.InverseTransformPoint(r.transform.TransformPoint(corner));
                    if (first) { b = new Bounds(v, Vector3.zero); first = false; }
                    else b.Encapsulate(v);
                }
            }
            if (first || b.size.x < .24f || b.size.x > .5f || b.size.y < .15f ||
                b.size.y > .48f || b.size.z < .21f || b.size.z > .32f)
                throw new InvalidOperationException("Inspect wrapped mesh bounds of " + p.name);
            return b;
        }

        static void Socket(GiftParcel p, Transform t, float xSign, float zSign)
        {
            if (!t || t.parent != p.transform) throw new InvalidOperationException("Missing parcel-local socket");
            Bounds b = p.body;
            // Opposite halves of the underside, with hands approaching from outside.
            t.localPosition = new Vector3(b.center.x + xSign * (b.extents.x - .036f),
                b.min.y - .001f, b.center.z + zSign * b.extents.z * .57f);
            t.localRotation = Quaternion.LookRotation(new Vector3(-xSign, 0, -.17f * zSign), Vector3.up);
        }

        public static void Seed(GiftStage s)
        {
            if (Application.isPlaying || !s || s.fittedPalms)
                throw new InvalidOperationException("Use a fresh, unmodified prefab copy in Edit mode");
            if (s.residents.Length != 8 || s.packages.Length != 6)
                throw new InvalidOperationException("Unexpected roster");
            FitActor(s.santa, true);
            foreach (var a in s.residents) FitActor(a, false);
            foreach (var p in s.packages)
            {
                p.body = LocalBox(p);
                Socket(p, p.santaLeft, -1,-1);
                Socket(p, p.santaRight, 1,-1);
                Socket(p, p.residentLeft, 1,1);
                Socket(p, p.residentRight, -1,1);
            }
            s.fittedPalms = true;
        }
    }
}
#endif
