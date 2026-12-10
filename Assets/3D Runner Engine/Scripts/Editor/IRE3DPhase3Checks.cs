using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Explicit, isolated fixtures only. No automatic test runs or runtime hooks.
    public static class IRE3DPhase3Checks
    {
        private static readonly List<string> results = new List<string>();
        private static readonly List<string> measurements = new List<string>();
        private const string Prefix = "Assets/3D Runner Engine/Scripts/Editor/IRE3DPhase3Fixture";
        private static void Check(bool ok, string label)
        {
            results.Add((ok ? "PASS " : "FAIL ") + label);
            if (!ok) throw new InvalidOperationException(label);
        }
        private static IRE3DRepairPlan Plan(params Component[] owners)
        {
            var plan = IRE3DRepairPlan.Create(owners);
            foreach (var action in plan.Actions) action.Selected = true;
            return plan;
        }
        public static void RunBatch()
        {
            if (!Application.isBatchMode || !File.Exists(".ire3d-phase1-isolated"))
                throw new InvalidOperationException("Use only the marked isolated test project.");
            IRE3DPhase2Checks.RunBatch();
            results.Clear(); measurements.Clear();
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var first = new GameObject("Animation A").AddComponent<D3AnimationManager>();
                var second = new GameObject("Animation B inactive").AddComponent<D3AnimationManager>(); second.gameObject.SetActive(false);
                var initial = EditorJsonUtility.ToJson(first);
                var plan = IRE3DRepairPlan.Create(new[] {first, second});
                Check(plan.Actions.Count == 2 && plan.Actions.All(a => a.CreateAnimator && !a.Selected), "Preview creates no components and defaults to unselected operations");
                Check(initial == EditorJsonUtility.ToJson(first) && !first.GetComponent<Animator>(), "Preview preserves serialized data");
                Check(!plan.Apply() && !first.m_Animator && !second.m_Animator, "Cancel/no selection applies nothing");
                plan.Actions[0].Selected = true;
                Check(plan.Apply() && first.m_Animator && !second.m_Animator, "Individual create-assign-validate chain");
                Undo.PerformUndo();
                Check(!first.m_Animator && !first.GetComponent<Animator>() && initial == EditorJsonUtility.ToJson(first), "Individual Undo restores exact data and removes added component");
                Undo.PerformRedo(); Check(first.m_Animator && first.GetComponent<Animator>(), "Individual Redo restores dependency chain");
                Check(Plan(first).Actions.Count == 0, "Valid references are excluded");
                Undo.PerformUndo();
                var batch = Plan(first, second);
                Check(batch.Apply() && first.m_Animator && second.m_Animator, "Batch applies selected active and inactive owners");
                Undo.PerformUndo(); Check(!first.m_Animator && !second.m_Animator, "One Undo reverts whole batch");
                Undo.PerformRedo(); Check(first.m_Animator && second.m_Animator, "One Redo restores whole batch");
                Undo.PerformUndo();
                var stale = Plan(first); first.timesliding += 1;
                Check(!stale.Apply() && !first.GetComponent<Animator>(), "Changed serialized context blocks stale preview");
                first.timesliding -= 1;
                var rollback = Plan(first, second);
                Check(!rollback.Apply(i => { throw new InvalidOperationException("Injected operation failure"); }), "Operation failure is reported");
                Check(!first.GetComponent<Animator>() && !second.GetComponent<Animator>() && rollback.Summary.Contains("reverted and verified"), "Failed batch rolls back without silent partial changes");
                var title = new GameObject("Title context").AddComponent<D3TitleCharacter>();
                var levels = new GameObject("Levels A").AddComponent<D3LevelSystemManager>(); levels.transform.SetParent(title.transform);
                var structural = Plan(title);
                Check(structural.Actions.Any(a => a.Property == "LevelSystemManager" && a.Candidate == levels), "Unique Phase 1 structural candidate reused");
                var duplicate = new GameObject("Levels B").AddComponent<D3LevelSystemManager>(); duplicate.transform.SetParent(title.transform);
                Check(!structural.Apply() && !title.LevelSystemManager, "New ambiguous manager blocks stale assignment");
                Check(!Plan(title).Actions.Any(a => a.Property == "LevelSystemManager"), "Ambiguous references excluded from preview");
                Object.DestroyImmediate(duplicate.gameObject);
                Check(Plan(title).Apply() && title.LevelSystemManager == levels, "Existing component assignment succeeds");
                Undo.PerformUndo(); Check(!title.LevelSystemManager, "Structural assignment Undo");
                var disappearing = new GameObject("Deleted owner").AddComponent<D3AnimationManager>();
                var disappearedPlan = Plan(disappearing); Object.DestroyImmediate(disappearing.gameObject);
                Check(!disappearedPlan.Apply(), "Destroyed owner rejected");
                EditorSceneManager.SaveScene(scene, Prefix + "A.unity");
                var additive = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                var remote = new GameObject("Additive owner").AddComponent<D3AnimationManager>();
                EditorSceneManager.SaveScene(additive, Prefix + "B.unity"); SceneManager.SetActiveScene(scene);
                Check(Plan(remote).Apply() && additive.isDirty && !scene.isDirty, "Only the actual additive owner scene is marked dirty");
                Undo.PerformUndo();
                var prefabRoot = new GameObject("Isolated prefab"); prefabRoot.AddComponent<D3AnimationManager>();
                var prefab = PrefabUtility.SaveAsPrefabAsset(prefabRoot, Prefix + ".prefab"); Object.DestroyImmediate(prefabRoot);
                Check(Plan(prefab.GetComponent<D3AnimationManager>()).Actions.Count == 0, "Persistent prefab asset excluded from direct correction");
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, additive);
                var instanceAnimation = instance.GetComponent<D3AnimationManager>();
                Check(Plan(instanceAnimation).Apply(), "Prefab instance chain applies");
                Check(PrefabUtility.GetPropertyModifications(instance).Any(p => p.propertyPath == "m_Animator") && PrefabUtility.GetAddedComponents(instance).Count > 0, "Prefab reference and added-component overrides recorded");
                Undo.PerformUndo(); Check(!instanceAnimation.m_Animator && !instance.GetComponent<Animator>(), "Prefab overrides Undo");
                Undo.PerformRedo(); Check(instanceAnimation.m_Animator, "Prefab overrides Redo");
                var closedFixture = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                new GameObject("Closed preview fixture").AddComponent<D3SoundManager>();
                EditorSceneManager.SaveScene(closedFixture, Prefix + "C.unity"); EditorSceneManager.CloseScene(closedFixture, true);
                SceneManager.SetActiveScene(scene);
                int previews = EditorSceneManager.previewSceneCount, scenes = SceneManager.sceneCount;
                var active = SceneManager.GetActiveScene(); string snapshot = Snapshot(scene, additive);
                int pulses = 0; bool cancelled = false;
                try { IRE3DDiagnostics.Analyze(null, AssetDatabase.LoadAssetAtPath<SceneAsset>(Prefix + "C.unity"), default, false, null, (m,p) => ++pulses >= 2); }
                catch (OperationCanceledException) { cancelled = true; }
                Check(cancelled && Snapshot(scene, additive) == snapshot && SceneManager.GetActiveScene() == active && SceneManager.sceneCount == scenes && EditorSceneManager.previewSceneCount == previews, "Cancelled analysis preserves scenes and serialized values");
                ReviewScenes();
                UnityEngine.Debug.Log("[IRE3D Phase3] " + results.Count + " checks passed.");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                foreach (var suffix in new[] {"A.unity", "B.unity", "C.unity", ".prefab"})
                    if (AssetDatabase.LoadMainAssetAtPath(Prefix + suffix)) AssetDatabase.DeleteAsset(Prefix + suffix);
                Directory.CreateDirectory("Logs");
                File.WriteAllLines("Logs/IRE3D-Phase3-Checks.txt", results);
                File.WriteAllLines("Logs/IRE3D-Phase3-Measurements.txt", measurements);
            }
        }
        private static void ReviewScenes()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            Check(scenes.Length == 9, "Nine enabled scenes available for static review");
            var details = new List<string>(); bool measured = false;
            foreach (var entry in scenes)
            {
                string before = Hash(entry.path); var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.path);
                int open = SceneManager.sceneCount, previews = EditorSceneManager.previewSceneCount; var active = SceneManager.GetActiveScene();
                var timer = Stopwatch.StartNew();
                var health = IRE3DDiagnostics.Analyze(null, asset, default, false, null);
                var catalog = IRE3DDiagnostics.Analyze(null, asset, default, true, null);
                timer.Stop();
                details.Add(entry.path + " | health errors=" + health.Findings.Count(f => f.Severity == MessageType.Error) + " warnings=" + health.Findings.Count(f => f.Severity == MessageType.Warning) +
                    " | catalog errors=" + catalog.Findings.Count(f => f.Severity == MessageType.Error) + " | analysis ms=" + timer.Elapsed.TotalMilliseconds.ToString("F2"));
                foreach (var finding in health.Findings.Concat(catalog.Findings).Where(f => f.Severity != MessageType.Info))
                    details.Add(finding.Severity + " | " + finding.Location + " | " + finding.Property + " | " + finding.Message);
                Check(before == Hash(entry.path) && SceneManager.sceneCount == open && EditorSceneManager.previewSceneCount == previews && SceneManager.GetActiveScene() == active, "Static read-only review: " + Path.GetFileNameWithoutExtension(entry.path));
                if (!measured && catalog.Findings.Count > 500) { Benchmark(catalog, entry.path); measured = true; }
            }
            if (!measured) Benchmark(IRE3DDiagnostics.Analyze(null, AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes.Last().path), default, true, null), scenes.Last().path);
            File.WriteAllLines("Logs/IRE3D-Phase3-NineScenes.txt", details);
        }
        private static void Benchmark(IRE3DDiagnosticReport report, string context)
        {
            const int repetitions = 200; const string query = "resource";
            Func<IRE3DFinding[]> baseline = () => report.Findings.Where(f => (f.Message + " " + f.Property + " " + f.Location).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            var cache = new IRE3DFindingCache(); var expected = baseline();
            Check(cache.Get(report, query, 0, null).SequenceEqual(expected), "Cached filtering preserves previous results");
            long checksum = 0; var timer = Stopwatch.StartNew();
            for (int i = 0; i < repetitions; i++) checksum += baseline().Length + report.Findings.Count(f => f.Severity == MessageType.Error) + report.Findings.Count(f => f.Severity == MessageType.Warning);
            timer.Stop(); double before = timer.Elapsed.TotalMilliseconds;
            timer.Restart();
            for (int i = 0; i < repetitions; i++) checksum += cache.Get(report, query, 0, null).Length + cache.Errors + cache.Warnings;
            timer.Stop(); double after = timer.Elapsed.TotalMilliseconds;
            Check(cache.Rebuilds == 1, "Repeated unchanged requests reuse cached lists");
            cache.Clear(); cache.Get(report, query, 0, null); Check(cache.Rebuilds == 2, "Invalidation rebuilds cached index");
            measurements.Add("Context: " + context + "; observations=" + report.Findings.Count + "; iterations=" + repetitions + "; checksum=" + checksum);
            measurements.Add("Previous Phase 2 filtering/counting expression: " + before.ToString("F4") + " ms; warmed cached path: " + after.ToString("F4") + " ms.");
            measurements.Add("Same report/query, same process. CPU filtering microbenchmark only; excludes rendering, initial index construction and full scene loading. Not an FPS or overall Editor speed claim.");
        }
        private static string Hash(string path) { using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
        private static string Snapshot(params Scene[] scenes) => string.Join("\n", scenes.SelectMany(s => new[] {s.path + s.isDirty}.Concat(s.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)).Where(c => c).Select(c => EditorJsonUtility.ToJson(c)))));
    }
}
