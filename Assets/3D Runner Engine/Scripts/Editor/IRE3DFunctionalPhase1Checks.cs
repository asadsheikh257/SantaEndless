using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Explicit batch-only checks in the marked disposable project, never on source content.
    public static class IRE3DFunctionalPhase1Checks
    {
        private static readonly List<string> Results = new List<string>();
        private static void Check(bool result, string name)
        {
            Results.Add((result ? "PASS " : "FAIL ") + name);
            if (!result) throw new InvalidOperationException(name);
        }
        public static void RunBatch()
        {
            if (!Application.isBatchMode || !File.Exists(".ire3d-phase1-isolated"))
                throw new InvalidOperationException("Use only the marked isolated test project.");
            IRE3DPhase3Checks.RunBatch();
            Results.Clear();
            const string path = "Assets/3D Runner Engine/Scripts/Editor/IRE3DFunctionalFixture.prefab";
            if (File.Exists(path)) throw new InvalidOperationException("Fixture already exists; refusing overwrite.");
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                // D3GUIManager.Reset is a runtime reset routine. Do not invoke it via AddComponent.
                var template = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3D Runner Engine/Resources/Game/GUI_Manager.prefab");
                if (!template) throw new InvalidOperationException("Missing existing GUI fixture template.");
                var go = UnityEngine.Object.Instantiate(template);
                var gui = go.GetComponentInChildren<D3GUIManager>(true);
                var hero = go.AddComponent<D3HeroController>();
                foreach (var owner in new UnityEngine.Object[] { gui, hero })
                {
                    var before = EditorJsonUtility.ToJson(owner);
                    using (var data = new SerializedObject(owner))
                    {
                        Check(data.FindProperty("FinishUpgradeText") != null, owner.GetType().Name + " has existing upgrade text");
                        data.FindProperty("FinishUpgradeText").stringValue = "Complete test";
                        Check(data.ApplyModifiedProperties(), "Explicit text edit applies");
                    }
                    IRE3DEditorSafety.Changed(owner);
                    Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                    Check(EditorJsonUtility.ToJson(owner) == before, owner.GetType().Name + " Undo restores every serialized field");
                    Undo.PerformRedo();
                    using (var data = new SerializedObject(owner)) Check(data.FindProperty("FinishUpgradeText").stringValue == "Complete test", "Redo text");
                }
                using (var data = new SerializedObject(gui))
                    Check(data.FindProperty("CoinT") != null && data.FindProperty("LifeT") != null, "Both currency references are existing serialized fields");
                var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
                UnityEngine.Object.DestroyImmediate(go);
                var source = EditorJsonUtility.ToJson(prefab.GetComponentInChildren<D3GUIManager>(true));
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                gui = instance.GetComponentInChildren<D3GUIManager>(true);
                using (var data = new SerializedObject(gui))
                {
                    data.FindProperty("FinishUpgradeText").stringValue = "Instance only";
                    data.ApplyModifiedProperties();
                }
                IRE3DEditorSafety.Changed(gui);
                Check(PrefabUtility.GetPropertyModifications(instance).Any(p => p.propertyPath == "FinishUpgradeText"), "Text prefab override recorded");
                Check(source == EditorJsonUtility.ToJson(prefab.GetComponentInChildren<D3GUIManager>(true)), "Shared prefab remains unchanged");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                Check(gui.FinishUpgradeText == "Complete test", "Prefab text Undo");
                Undo.PerformRedo(); Check(gui.FinishUpgradeText == "Instance only", "Prefab text Redo");
                var beforeReference = EditorJsonUtility.ToJson(gui);
                var textObject = new GameObject("Isolated coin text", typeof(RectTransform), typeof(UnityEngine.UI.Text));
                var text = textObject.GetComponent<UnityEngine.UI.Text>();
                var priorLife = gui.LifeT;
                using (var data = new SerializedObject(gui))
                {
                    data.FindProperty("CoinT").objectReferenceValue = text;
                    data.ApplyModifiedProperties();
                }
                IRE3DEditorSafety.Changed(gui);
                Check(gui.CoinT == text && gui.LifeT == priorLife, "Coin text reference changes only selected field");
                Check(PrefabUtility.GetPropertyModifications(instance).Any(p => p.propertyPath == "CoinT"), "Coin text reference prefab override");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                Check(EditorJsonUtility.ToJson(gui) == beforeReference, "Reference Undo restores exact serialized owner");
                Undo.PerformRedo(); Check(gui.CoinT == text, "Reference Redo");
                var sound = new GameObject("Isolated audio").AddComponent<D3SoundManager>();
                sound.sound_List.Add(new D3SoundManager.SoundGroup { soundName = "Jump" });
                sound.sound_List.Add(new D3SoundManager.SoundGroup { soundName = "Button" });
                sound.sound_List.Add(new D3SoundManager.SoundGroup { soundName = "Jump" });
                var snapshot = EditorJsonUtility.ToJson(sound);
                Check(IRE3DConfigurationUI.AudioGroup("Jump") == 1 && IRE3DConfigurationUI.AudioGroup("GetItem") == 2 && IRE3DConfigurationUI.AudioGroup("Button") == 3 && IRE3DConfigurationUI.AudioGroup("jump") == 4, "Grouping respects exact runtime names");
                Check(IRE3DConfigurationUI.AudioDescription(sound, 2).Contains("Stored index 2") && IRE3DConfigurationUI.AudioDescription(sound, 0).Contains("Duplicate name"), "Original indices and duplicate explanation");
                for (int i = 0; i < 100; i++) for (int j = 0; j < sound.sound_List.Count; j++) IRE3DConfigurationUI.AudioDescription(sound, j);
                Check(snapshot == EditorJsonUtility.ToJson(sound), "Repeated audio inspection preserves values, names and order");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                AssetDatabase.DeleteAsset(path);
                Directory.CreateDirectory("Logs");
                File.WriteAllLines("Logs/IRE3D-FunctionalPhase1-Checks.txt", Results);
            }
        }
    }
}
