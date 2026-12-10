using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Explicit development checks only. No startup callbacks or runtime hooks.
    public static class IRE3DPhase1Checks
    {
        private static readonly List<string> Results = new List<string>();
        private static void Check(bool ok, string name)
        {
            Results.Add((ok ? "PASS " : "FAIL ") + name);
            if (!ok) throw new InvalidOperationException(name);
        }

        public static void RunBatch()
        {
            if (!Application.isBatchMode || !File.Exists(".ire3d-phase1-isolated"))
                throw new InvalidOperationException("Run only in the isolated Phase1-TestProject copy.");
            Results.Clear();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            const string fixture = "Assets/3D Runner Engine/Scripts/Editor/IRE3DPhase1Temporary.prefab";
            try
            {
                var root = new GameObject("Context A");
                var marker = root.AddComponent<D3TitleScene>();
                var audio = new GameObject("Audio A"); audio.transform.SetParent(root.transform);
                var sound = audio.AddComponent<D3SoundManager>();
                var other = new GameObject("Context B");
                var audioB = other.AddComponent<D3SoundManager>();
                Check(IRE3DEditorSafety.Unique<D3SoundManager>(marker) == sound, "Context stays in the owning hierarchy");
                var second = new GameObject("Second Audio A"); second.transform.SetParent(root.transform);
                second.AddComponent<D3SoundManager>();
                Check(IRE3DEditorSafety.Unique<D3SoundManager>(marker) == null, "Ambiguous managers are not selected");
                Object.DestroyImmediate(second);
                var shop = root.AddComponent<D3ShopCharacter>();
                shop.ListItemShop = new List<D3ItemShop>();
                shop.ListItemShop.Add(new D3ItemShop { TypeItem = D3ItemShop.TypeItemShop.Character });
                string before = EditorJsonUtility.ToJson(shop);
                var missing = IRE3DEditorSafety.MissingReferences(shop);
                Check(missing.Any(p => p == "ListItemShop.Array.data[0].OnlyForCharacterTypeAddPrefab"), "Nested shop reference is found");
                Check(before == EditorJsonUtility.ToJson(shop), "Validation leaves serialized data unchanged");
                Check(IRE3DEditorSafety.Candidate(shop, "ListItemShop.Array.data[0].OnlyForCharacterTypeAddPrefab") == null, "No guessed character prefab assignment");
                var playerAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3D Runner Engine/Prefabs/Character/Player(1).prefab");
                var player = (GameObject)PrefabUtility.InstantiatePrefab(playerAsset);
                var controller = player.GetComponent<D3Controller>();
                var animation = player.GetComponent<D3AnimationManager>();
                if (!animation) animation = player.AddComponent<D3AnimationManager>();
                animation.m_Animator = null;
                // Establish an actual missing-reference prefab override before testing its repair.
                IRE3DEditorSafety.Changed(animation);
                int components = player.GetComponents<Component>().Length;
                before = EditorJsonUtility.ToJson(animation);
                var inspector = Editor.CreateEditor(controller);
                Check(components == player.GetComponents<Component>().Length && before == EditorJsonUtility.ToJson(animation), "Opening character inspector does not configure Animator");
                Object.DestroyImmediate(inspector);
                IRE3DEditorSafety.Apply("Test Animator", animation, () => {
                    var animator = player.GetComponent<Animator>();
                    if (!animator) animator = Undo.AddComponent<Animator>(player);
                    animation.m_Animator = animator;
                });
                Undo.FlushUndoRecordObjects();
                Check(animation.m_Animator, "Explicit Animator operation assigns the component");
                Undo.PerformUndo();
                Check(!animation.m_Animator, "Animator assignment Undo");
                Undo.PerformRedo();
                Check(animation.m_Animator, "Animator assignment Redo");
                var pattern = root.AddComponent<D3PatternSystem>();
                pattern.patternItem.Add(new D3PatternSystem.SetItem());
                pattern.patternItem[0].itemType_Left[0] = new Vector2(-1, 0);
                Check(IRE3DPatternSafety.Issues(pattern).Any(p => p.Contains("itemType_Left.Array.data[0]")), "Negative pattern IDs are diagnosed");
                pattern.patternItem[0].itemType_Left[0] = Vector2.zero;
                pattern.item_Pref.Add(null);
                Check(IRE3DPatternSafety.Issues(pattern).Contains("item_Pref.Array.data[0]"), "Missing pattern prefab is diagnosed");
                pattern.item_Pref.Clear();
                // Reset() initializes default lists when Unity adds this component.
                // Model an existing custom list plus one deliberately empty list.
                pattern.defaultPosItem_Left = new List<Vector3> { new Vector3(5, 6, 7) };
                pattern.defaultPosItem_Right.Clear();
                before = EditorJsonUtility.ToJson(pattern);
                IRE3DEditorSafety.Apply("Initialize positions", pattern, pattern.SettingVariableFirst);
                Undo.FlushUndoRecordObjects();
                Check(pattern.defaultPosItem_Left.Count == 1 && pattern.defaultPosItem_Left[0] == new Vector3(5,6,7), "Initialize preserves existing positions");
                Check(pattern.defaultPosItem_Right.Count == 31, "Initialize fills only empty positions");
                Undo.PerformUndo();
                Check(EditorJsonUtility.ToJson(pattern) == before, "Position initialization Undo restores exact data");
                Undo.PerformRedo();
                Check(pattern.defaultPosItem_Right.Count == 31, "Position initialization Redo");
                var patternB = other.AddComponent<D3PatternSystem>();
                Selection.activeGameObject = root;
                var window = ScriptableObject.CreateInstance<D3InstantiateItemsWindowEditor>();
                Selection.activeGameObject = other;
                typeof(D3InstantiateItemsWindowEditor).GetMethod("OnSelectionChange", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(window, null);
                var cached = (SerializedObject)typeof(D3InstantiateItemsWindowEditor).GetField("patternSe", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(window);
                Check(cached.targetObject == patternB, "Pattern selection rebuilds SerializedObject");
                Object.DestroyImmediate(window);
                Selection.activeGameObject = null;
                var positions = ScriptableObject.CreateInstance<WindowEditPositionItems>();
                Check(positions.pattern == null, "Position window opens with no selected system");
                Object.DestroyImmediate(positions);
                var original = new GameObject("Override fixture");
                var asset = PrefabUtility.SaveAsPrefabAsset(original, fixture);
                Object.DestroyImmediate(original);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
                IRE3DEditorSafety.Apply("Test prefab override", instance.transform, () => instance.transform.localPosition = new Vector3(2,3,4));
                Undo.FlushUndoRecordObjects();
                Check(PrefabUtility.GetPropertyModifications(instance).Any(p => p.propertyPath.StartsWith("m_LocalPosition")), "Explicit operation records prefab override");
                Undo.PerformUndo();
                Check(instance.transform.localPosition == Vector3.zero, "Prefab override Undo");
                Undo.PerformRedo();
                Check(instance.transform.localPosition == new Vector3(2,3,4), "Prefab override Redo");
                Check(scene.isDirty, "Explicit operations dirty the actual owner scene");
                Debug.Log("[IRE3D Phase1] " + Results.Count + " checks passed.");
            }
            finally
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(fixture)) AssetDatabase.DeleteAsset(fixture);
                Directory.CreateDirectory("Logs");
                File.WriteAllLines("Logs/IRE3D-Phase1-Checks.txt", Results);
            }
        }

        private static Dictionary<Object, string> observation;
        private static double observationEnd;
        private static bool sceneWasDirty;
        private static Scene observedScene;

        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Validation/Observe read-only editing (20 seconds)")]
        public static void Observe()
        {
            observation = new Dictionary<Object, string>();
            observedScene = SceneManager.GetActiveScene();
            sceneWasDirty = observedScene.isDirty;
            foreach (var root in observedScene.GetRootGameObjects())
            {
                foreach (var component in root.GetComponentsInChildren<Component>(true))
                    if (component) observation[component] = EditorJsonUtility.ToJson(component);
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                    observation[transform.gameObject] = EditorJsonUtility.ToJson(transform.gameObject);
            }
            observationEnd = EditorApplication.timeSinceStartup + 20;
            EditorApplication.update -= FinishObservation;
            EditorApplication.update += FinishObservation;
            Debug.Log("[IRE3D Phase1] Observation started. Select objects, switch tabs and repaint. Do not edit data for 20 seconds.");
        }

        private static void FinishObservation()
        {
            if (EditorApplication.timeSinceStartup < observationEnd) return;
            EditorApplication.update -= FinishObservation;
            var changed = observation.Where(p => !p.Key || p.Value != EditorJsonUtility.ToJson(p.Key)).Select(p => p.Key ? p.Key.name + " (" + p.Key.GetType().Name + ")" : "Destroyed object").ToList();
            if (observedScene.isDirty != sceneWasDirty) changed.Add("Scene dirty flag changed");
            string result = changed.Count == 0 ? "PASS: observed serialized scene objects and dirty state unchanged." : "FAIL: " + string.Join(", ", changed);
            Directory.CreateDirectory("Logs");
            File.AppendAllText("Logs/IRE3D-Phase1-Observation.txt", DateTime.Now.ToString("O") + " " + result + "\n");
            Debug.Log("[IRE3D Phase1] " + result);
            observation = null;
        }
    }
}
