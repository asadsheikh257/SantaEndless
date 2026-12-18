using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object = UnityEngine.Object;

// Native authoring utility. Run from Edit Mode against the existing Santa prefab.
// It samples the actual rig and writes only generated locomotion clips/controllers.
public static class AuthorDistanceGait
{
    const string Folder = "Assets/Runner/Characters/Santa/Athletic";
    const string Prefab = "Assets/Runner/Characters/Santa/Player(1).prefab";
    const string Evidence = "docs/Runner/Distance500/UnityVerification/Gait/";
    static readonly float[] Speeds = { 7, 12.5f, 18 };
    static readonly float[] Cycles = { 2.5f, 3.4f, 4.2f };
    static readonly string[] Names = { "Santa_EasyRun_7", "Santa_CruiseRun_12p5", "Santa_FastRun_18" };
    static readonly int Samples = 100;
    
    sealed class Boot
    {
        public Transform thigh, calf, ankle, toe;
        public Quaternion ankleRest, toeRest;
        public Vector3 ankleLocalToe;
        public Vector3[] footSole, toeSole;
        public float Lane, upperLength, lowerLength;
        public Boot(Animator a, Transform root, SkinnedMeshRenderer skin, Vector3[] vertices, bool left)
        {
            thigh = a.GetBoneTransform(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg);
            calf = a.GetBoneTransform(left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
            ankle = a.GetBoneTransform(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
            toe = a.GetBoneTransform(left ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes);
            ankleRest = Quaternion.Inverse(root.rotation) * ankle.rotation;
            toeRest = Quaternion.Inverse(root.rotation) * toe.rotation;
            ankleLocalToe = ankle.InverseTransformPoint(toe.position);
            Lane = root.InverseTransformPoint(ankle.position).x;
            upperLength = Vector3.Distance(thigh.position, calf.position);
            lowerLength = Vector3.Distance(calf.position, ankle.position);
            var f = new List<Vector3>(); var t = new List<Vector3>();
            var weights = skin.sharedMesh.boneWeights;
            for (int i = 0; i < vertices.Length; ++i)
            {
                var w = weights[i]; int bone = w.boneIndex0; float max = w.weight0;
                if (w.weight1 > max) { bone = w.boneIndex1; max = w.weight1; }
                if (w.weight2 > max) { bone = w.boneIndex2; max = w.weight2; }
                if (w.weight3 > max) { bone = w.boneIndex3; }
                var b = skin.bones[bone]; if (!b || !b.IsChildOf(ankle)) continue;
                var v = skin.transform.TransformPoint(vertices[i]);
                if (b.IsChildOf(toe)) t.Add(toe.InverseTransformPoint(v));
                else f.Add(ankle.InverseTransformPoint(v));
            }
            if (f.Count == 0 || t.Count == 0) throw new Exception("Missing dressed boot mesh support points");
            footSole = f.Where(v => v.x < f.Min(p => p.x) + .025f).ToArray();
            toeSole = t.Where(v => v.y < t.Min(p => p.y) + .025f).ToArray();
        }
        Quaternion Segment(Vector3 from, Vector3 to, Vector3 lateral)
        {
            Vector3 x = (from - to).normalized;
            Vector3 z = Vector3.ProjectOnPlane(lateral, x).normalized;
            return Quaternion.LookRotation(z, Vector3.Cross(z, x));
        }
        public void Apply(Transform root, float phase, int effort, bool left)
        {
            float p = Mathf.Repeat(phase - (left ? .33f : .83f) + .5f, 1f) - .5f;
            float travel = Speeds[effort] / Cycles[effort];
            float reach = .235f + .0125f * effort;
            float half = reach / travel;
            float z, lift, pitch;
            if (Mathf.Abs(p) <= half)
            {
                z = -p * travel;
                float contact = (p + half) / (2 * half);
                lift = 0;
                pitch = -10f * (1f - Mathf.SmoothStep(0, 1, contact * 3f)) +
                        25f * Mathf.SmoothStep(0, 1, (contact - .62f) / .38f);
            }
            else
            {
                float q = p < 0 ? p + 1 : p;
                float t = Mathf.InverseLerp(half, 1 - half, q);
                z = Mathf.Lerp(-reach, reach, Mathf.SmoothStep(0, 1, t)) - .05f * Mathf.Sin(2 * Mathf.PI * t);
                lift = (.17f + effort * .028f) * Mathf.Pow(Mathf.Sin(Mathf.PI * t), 1.25f);
                pitch = Mathf.Lerp(25f, -10f, Mathf.SmoothStep(0, 1, t)) + 28f * Mathf.Sin(2 * Mathf.PI * t);
            }
            var turn = Quaternion.AngleAxis(pitch, Vector3.right);
            var ankleRotation = root.rotation * turn * ankleRest;
            var toeRotation = root.rotation * turn * toeRest;
            var toeOffset = ankleRotation * ankleLocalToe;
            float low = footSole.Min(v => (ankleRotation * v).y);
            low = Mathf.Min(low, toeSole.Min(v => (toeOffset + toeRotation * v).y));
            var target = root.TransformPoint(new Vector3(Lane, -.026f - low + lift, z));
            Vector3 h = thigh.position;
            Vector3 d = target - h;
            float min = Mathf.Abs(upperLength - lowerLength) + .003f;
            float max = (upperLength + lowerLength) * .994f;
            float distance = Mathf.Clamp(d.magnitude, min, max);
            Vector3 axis = d.normalized;
            Vector3 pole = Vector3.ProjectOnPlane(root.forward + (left ? -.07f : .07f) * root.right, axis).normalized;
            float along = (upperLength * upperLength - lowerLength * lowerLength + distance * distance) / (2 * distance);
            Vector3 k = h + axis * along + pole * Mathf.Sqrt(Mathf.Max(0, upperLength * upperLength - along * along));
            thigh.rotation = Segment(h, k, root.right);
            calf.rotation = Segment(calf.position, h + axis * distance, root.right);
            ankle.rotation = ankleRotation;
            toe.rotation = toeRotation;
        }
    }

    static AnimationClip Imported(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
        .Single(c => !c.name.StartsWith("__preview__"));
    static EditorCurveBinding Bind(string name) => EditorCurveBinding.FloatCurve("", typeof(Animator), name);
    static void Curve(AnimationClip c, string name, float[] values)
    {
        var keys = values.Select((v, i) => new Keyframe(i * c.length / Samples, v)).ToArray();
        var curve = new AnimationCurve(keys) { preWrapMode = WrapMode.Loop, postWrapMode = WrapMode.Loop };
        for (int i = 0; i < curve.length; ++i) curve.SmoothTangents(i, 0);
        AnimationUtility.SetEditorCurve(c, Bind(name), curve);
    }
    static AnimationClip Save(AnimationClip clip, string name)
    {
        clip.name = name;
        var path = Folder + "/" + name + ".anim";
        var previous = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (previous)
        {
            EditorUtility.CopySerialized(clip, previous);
            Object.DestroyImmediate(clip);
            EditorUtility.SetDirty(previous); AssetDatabase.SaveAssetIfDirty(previous);
            return previous;
        }
        AssetDatabase.CreateAsset(clip, path); return clip;
    }
    
    public static object CalibrateContacts()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Edit Mode required");
        var root = PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var a = root.GetComponent<D3AnimationManager>().m_Animator;
            var skin = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(s => s.sharedMesh.vertexCount).First();
            var mesh = new Mesh(); skin.BakeMesh(mesh, true);
            var boots = new[] { new Boot(a, root.transform, skin, mesh.vertices, true),
                new Boot(a, root.transform, skin, mesh.vertices, false) };
            Object.DestroyImmediate(mesh);
            var component = root.GetComponent<SantaEndlessRunner.SantaAthleticRun>();
            var serialized = new SerializedObject(component);
            for (int i = 0; i < 2; ++i)
            {
                string side = i == 0 ? "left" : "right"; var b = boots[i];
                serialized.FindProperty(side + "FootRest").quaternionValue = b.ankleRest;
                serialized.FindProperty(side + "ToeRest").quaternionValue = b.toeRest;
                serialized.FindProperty(side + "Lane").floatValue = b.Lane;
                void Points(string key, Vector3[] points)
                {
                    var property = serialized.FindProperty(side + key);
                    property.arraySize = points.Length;
                    for (int j = 0; j < points.Length; ++j) property.GetArrayElementAtIndex(j).vector3Value = points[j];
                }
                Points("HeelSole", b.footSole); Points("ToeSole", b.toeSole);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, Prefab);
            return new { prefab = Prefab, bootSamples = boots.Select(b => b.footSole.Length + b.toeSole.Length).ToArray() };
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
    
    public static object Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Edit Mode required");
        Directory.CreateDirectory(Evidence);
        var root = PrefabUtility.LoadPrefabContents(Prefab);
        var source = Imported("Assets/SantaUI/Animation/Running.fbx");
        var a = root.GetComponent<D3AnimationManager>().m_Animator;
        var ac = (AnimatorController)a.runtimeAnimatorController;
        var run = ac.layers[0].stateMachine.states.Single(s => s.state.name == "Rum").state;
        var outer = (BlendTree)run.motion;
        var strideTree = (BlendTree)outer.children[0].motion;
        var magnet = outer.children[1].motion as AnimationClip;
        if (!magnet) magnet = ((BlendTree)outer.children[1].motion).children[0].motion as AnimationClip;
        if (!magnet) throw new Exception("Magnet clip missing");
        var skin = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(s => s.sharedMesh.vertexCount).First();
        var baked = new Mesh(); skin.BakeMesh(baked, true);
        var boots = new[] { new Boot(a, root.transform, skin, baked.vertices, true), new Boot(a, root.transform, skin, baked.vertices, false) };
        Object.DestroyImmediate(baked);
        var hip = a.GetBoneTransform(HumanBodyBones.Hips);
        var old = Names.Select(n => AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "/" + n + ".anim")).ToArray();
        var graph = PlayableGraph.Create("Santa gait native author");
        graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        var output = AnimationPlayableOutput.Create(graph, "Santa actual rig", a);
        var clips = new AnimationClip[3]; var magnetClips = new AnimationClip[3];
        try
        {
            a.runtimeAnimatorController = null; a.applyRootMotion = false; a.Rebind();
            using (var handler = new HumanPoseHandler(a.avatar, a.transform))
            using (var writer = new StreamWriter(Evidence + "NativeAuthorSamples.csv"))
            {
                writer.WriteLine("source,speed,phase,hip_y,l_foot_up,r_foot_up,l_toe_up,r_toe_up,l_ankle_y,r_ankle_y,body_y");
                void Row(string label, float speed, float phase, HumanPose pose)
                {
                    writer.WriteLine(FormattableString.Invariant($"{label},{speed},{phase:F4},{hip.position.y:F5},{boots[0].ankle.right.y:F5},{boots[1].ankle.right.y:F5},{boots[0].toe.up.y:F5},{boots[1].toe.up.y:F5},{boots[0].ankle.position.y:F5},{boots[1].ankle.position.y:F5},{pose.bodyPosition.y:F5}"));
                }
                AnimationClipPlayable Prepare(AnimationClip clip)
                {
                    var p = AnimationClipPlayable.Create(graph, clip);
                    p.SetApplyFootIK(false); p.SetApplyPlayableIK(false); p.SetSpeed(0);
                    output.SetSourcePlayable(p); graph.Play(); return p;
                }
                var imported = Prepare(source);
                for (int i = 0; i <= 20; ++i)
                {
                    imported.SetTime(source.length * i / 20); graph.Evaluate(0);
                    var p = new HumanPose(); handler.GetHumanPose(ref p); Row("original-import", 0, i / 20f, p);
                }
                graph.DestroyPlayable(imported);
                for (int speed = 0; speed < 3; ++speed)
                {
                    var previous = old[speed];
                    var next = Object.Instantiate(previous);
                    // Native Humanoid muscle channels are the sole animation input.
                    var channels = AnimationUtility.GetCurveBindings(next)
                        .Where(b => b.propertyName.StartsWith("LeftFoot") || b.propertyName.StartsWith("RightFoot")).ToArray();
                    foreach (var b in channels) AnimationUtility.SetEditorCurve(next, b, null);
                    var player = Prepare(previous);
                    var muscleNames = HumanTrait.MuscleName;
                    var indices = Enumerable.Range(0, muscleNames.Length)
                        .Where(i => muscleNames[i].Contains(" Leg ") || muscleNames[i].Contains(" Foot ") || muscleNames[i].Contains(" Toes ")).ToArray();
                    var values = indices.ToDictionary(i => i, i => new float[Samples + 1]);
                    var body = new float[Samples + 1];
                    for (int frame = 0; frame <= Samples; ++frame)
                    {
                        float phase = frame == Samples ? 0 : (float)frame / Samples;
                        player.SetTime(previous.length * phase); graph.Evaluate(0);
                        var pose = new HumanPose(); handler.GetHumanPose(ref pose);
                        Row("previous-muscles", Speeds[speed], phase, pose);
                        float y = .462f - .009f * speed + .014f * (1 - Mathf.Cos(4 * Mathf.PI * (phase - .33f)));
                        pose.bodyPosition += Vector3.up * ((y - root.transform.InverseTransformPoint(hip.position).y) / a.humanScale);
                        handler.SetHumanPose(ref pose);
                        for (int j = 0; j < boots.Length; ++j) boots[j].Apply(root.transform, phase, speed, j == 0);
                        handler.GetHumanPose(ref pose);
                        foreach (int index in indices) values[index][frame] = pose.muscles[index];
                        body[frame] = pose.bodyPosition.y;
                        Row("authored-rig", Speeds[speed], phase, pose);
                    }
                    graph.DestroyPlayable(player);
                    foreach (int index in indices) Curve(next, muscleNames[index], values[index]);
                    Curve(next, "RootT.y", body);
                    next.EnsureQuaternionContinuity();
                    clips[speed] = Save(next, Names[speed]);
                    var m = Object.Instantiate(clips[speed]);
                    foreach (var b in AnimationUtility.GetCurveBindings(magnet))
                    {
                        string prop = b.propertyName;
                        if (!(prop.StartsWith("Right Arm") || prop.StartsWith("Right Forearm") ||
                              prop.StartsWith("Right Hand") || prop.StartsWith("RightHand.") ||
                              prop.StartsWith("Right Shoulder"))) continue;
                        var c = AnimationUtility.GetEditorCurve(magnet, b);
                        Curve(m, prop, Enumerable.Range(0, Samples + 1).Select(i => c.Evaluate(magnet.length * i / Samples)).ToArray());
                    }
                    magnetClips[speed] = Save(m, Names[speed] + "_Magnet");
                }
            }
            run.iKOnFeet = false; EditorUtility.SetDirty(run);
            var normal = strideTree.children;
            for (int i = 0; i < normal.Length; ++i) normal[i].motion = clips[i];
            strideTree.children = normal; EditorUtility.SetDirty(strideTree);
            var children = outer.children;
            var magnetTree = children[1].motion as BlendTree;
            if (!magnetTree)
            {
                magnetTree = new BlendTree { name = "Santa Magnet Speeds", blendType = BlendTreeType.Simple1D,
                    blendParameter = "SantaRunSpeed", useAutomaticThresholds = false };
                AssetDatabase.AddObjectToAsset(magnetTree, ac);
            }
            magnetTree.children = normal.Select((c, i) => new ChildMotion {
                motion = magnetClips[i], threshold = c.threshold, timeScale = c.timeScale,
                cycleOffset = c.cycleOffset, mirror = c.mirror }).ToArray();
            children[1].motion = magnetTree; outer.children = children;
            EditorUtility.SetDirty(magnetTree); EditorUtility.SetDirty(outer); EditorUtility.SetDirty(ac); AssetDatabase.SaveAssetIfDirty(ac);
            return new { clips = clips.Select(c => c.name).ToArray(), magnet = magnetClips.Select(c => c.name).ToArray(),
                soleSamples = boots.Select(b => b.footSole.Length + b.toeSole.Length).ToArray(), source = source.name, muscleSamples = Samples + 1, footIK = run.iKOnFeet };
        }
        finally
        {
            graph.Destroy();
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
