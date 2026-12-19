using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace SantaEndless.CatchPreview
{
    // Isolated preview copies only. The gameplay controller owns arrest outcomes.
    [DefaultExecutionOrder(800)]
    public sealed class FourHitCatch : MonoBehaviour
    {
        public TextAsset motion;
        public SkinnedMeshRenderer sheru, santa;
        public bool playOnStart = true;
        public bool IsPlaying { get; private set; }
        public event Action Finished;
        public event Action<int> Impact;
        static readonly int[] Hits = {42,59,77,97};
        Track officer, runner;
        float clock;
        int next;

        void Start() { if (playOnStart) Play(); }
        public void Play()
        {
            if (officer == null)
            {
                if (!motion || !sheru || !santa || santa == sheru)
                    throw new InvalidOperationException("Assign FourHit.bytes and both distinct preview skins.");
                using (var reader = new BinaryReader(new MemoryStream(motion.bytes)))
                {
                    var a = new Track(reader, sheru, "Hips", "Head", "LeftUpperLeg", "RightUpperLeg");
                    var b = new Track(reader, santa, "Bip001 Pelvis", "Bip001 Head", "Bip001 L Thigh", "Bip001 R Thigh");
                    if (reader.BaseStream.Position != reader.BaseStream.Length) throw new InvalidDataException();
                    officer = a;
                    runner = b;
                }
            }
            clock = 0;
            next = 0;
            IsPlaying = true;
            Sample(0);
        }

        void LateUpdate()
        {
            if (!IsPlaying) return;
            clock = Mathf.Min(144f, clock + Time.deltaTime * 30f);
            Sample(clock);
            while (next < Hits.Length && clock >= Hits[next]) { next++; Impact?.Invoke(next); }
            if (clock >= 144f) { IsPlaying = false; Finished?.Invoke(); }
        }

        void Sample(float frame)
        {
            officer.Apply(transform, frame);
            runner.Apply(transform, frame);
        }

        sealed class Track
        {
            readonly Transform[] bones;
            readonly Quaternion[] basis, rotations;
            readonly Vector3[] positions;
            static Vector3 Read3(BinaryReader r) => new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());

            public Track(BinaryReader r, SkinnedMeshRenderer skin, string hip, string head, string left, string right)
            {
                int count = r.ReadInt32();
                if (count < 1 || count > 256) throw new InvalidDataException();
                string[] names = new string[count];
                for (int i=0;i<count;i++) names[i]=r.ReadString();
                Vector3[] rest = new Vector3[count];
                for (int i=0;i<count;i++) rest[i]=Read3(r);
                var bind = skin.sharedMesh.bindposes;
                var lookup = new Dictionary<string,int>();
                var source = skin.bones;
                for (int i=0;i<source.Length;i++) if (source[i]) lookup[source[i].name]=i;
                Matrix4x4 Bind(string n)
                {
                    if (!lookup.TryGetValue(n,out var j)) throw new InvalidDataException("Missing bind bone "+n);
                    return skin.localToWorldMatrix * bind[j].inverse;
                }
                Vector3 Point(string n) => Bind(n).MultiplyPoint3x4(Vector3.zero);
                var up = Point(head)-Point(hip);
                var across = Point(left)-Point(right);
                var axis = Quaternion.LookRotation(Vector3.Cross(across,up),up);
                var expected = rest[Array.IndexOf(names,head)]-rest[Array.IndexOf(names,hip)];
                var horizontal = rest[Array.IndexOf(names,left)]-rest[Array.IndexOf(names,right)];
                var correction = Quaternion.LookRotation(Vector3.Cross(horizontal,expected),expected) * Quaternion.Inverse(axis);
                bones = new Transform[count];
                basis = new Quaternion[count];
                for (int i=0;i<count;i++)
                {
                    if (!lookup.TryGetValue(names[i],out int j)) continue;
                    bones[i]=source[j];
                    basis[i]=correction * Bind(names[i]).rotation;
                }
                positions=new Vector3[145*count];
                rotations=new Quaternion[positions.Length];
                for (int i=0;i<positions.Length;i++)
                {
                    positions[i]=Read3(r);
                    rotations[i]=new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                }
            }
            public void Apply(Transform stage, float frame)
            {
                int first=Mathf.FloorToInt(frame);
                float t=frame-first;
                int n=bones.Length;
                for(int i=0;i<n;i++)
                {
                    if (!bones[i]) continue;
                    int a=first*n+i, b=Mathf.Min(first+1,144)*n+i;
                    bones[i].SetPositionAndRotation(
                        stage.TransformPoint(Vector3.Lerp(positions[a],positions[b],t)),
                        stage.rotation * Quaternion.Slerp(rotations[a],rotations[b],t) * basis[i]);
                }
            }
        }
    }
}
