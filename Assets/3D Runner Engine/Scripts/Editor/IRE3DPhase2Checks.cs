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
    // Explicit checks, restricted to the isolated validation project. Never runs on import.
    public static class IRE3DPhase2Checks
    {
        private static readonly List<string> results = new List<string>();
        private static void Check(bool condition, string name)
        {
            results.Add((condition ? "PASS " : "FAIL ") + name);
            if (!condition) throw new InvalidOperationException(name);
        }
        public static void RunBatch()
        {
            if (!Application.isBatchMode || !File.Exists(".ire3d-phase1-isolated"))
                throw new InvalidOperationException("Only run in the marked isolated validation copy.");
            IRE3DPhase1Checks.RunBatch();
            results.Clear();
            const string fixture = "Assets/3D Runner Engine/Scripts/Editor/IRE3DPhase2Temporary.unity";
            IRE3DSceneHealthWindow healthWindow = null;
            IRE3DCatalogLinksWindow catalogWindow = null;
            try
            {
                var first = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject("System A");
                var sound = root.AddComponent<D3SoundManager>();
                var inactive = new GameObject("Inactive audio"); inactive.transform.SetParent(root.transform);
                inactive.AddComponent<D3SoundManager>(); inactive.SetActive(false);
                var shop = root.AddComponent<D3ShopCharacter>();
                shop.ListItemShop = new List<D3ItemShop> {
                    new D3ItemShop { Name = "One", ProductCode = "duplicate", ProductType = D3ItemShop.D3ProductType.RealMoneyConsumable, TypeItem = D3ItemShop.TypeItemShop.Character, ID = 15 },
                    new D3ItemShop { Name = "Two", ProductCode = "duplicate", ProductType = D3ItemShop.D3ProductType.RealMoneyNoADS },
                    new D3ItemShop { Name = "Virtual", ProductCode = "", ProductType = D3ItemShop.D3ProductType.VirtualMoney }
                };
                var title = root.AddComponent<D3TitleCharacter>(); title.EnabledLevelSystem = false; title.EnableRewardedWindow = false;
                var game = root.AddComponent<D3GameController>();
                var pattern = root.AddComponent<D3PatternSystem>();
                pattern.item_Pref.Clear(); pattern.item_Pref.Add(null);
                pattern.patternItem[0].itemType_Left[0] = new Vector2(-1, 0);
                EditorSceneManager.SaveScene(first, fixture.Replace("Temporary", "ContextA"));
                EditorSceneManager.MarkSceneDirty(first);
                var second = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                var other = new GameObject("System B"); other.AddComponent<D3SoundManager>();
                EditorSceneManager.SaveScene(second, fixture.Replace("Temporary", "ContextB"));
                EditorSceneManager.MarkSceneDirty(second);
                SceneManager.SetActiveScene(first);
                var before = Snapshot(first, second);
                var report = IRE3DDiagnostics.Analyze(root, null, default, false, null);
                Check(report.Findings.Any(f => f.Owner == inactive.GetComponent<D3SoundManager>()), "Inactive managers included");
                Check(report.Findings.Count(f => f.Message.Contains("Multiple candidates") && f.Owner is D3SoundManager) == 2, "Duplicate managers reported without auto-selection");
                Check(!report.Findings.Any(f => f.Owner == other.GetComponent<D3SoundManager>()), "Root scope excludes additive scene managers");
                Check(report.Findings.Any(f => f.Owner == title && f.Property == "LevelSystemManager" && f.Severity == MessageType.Info), "Disabled optional feature is not an error");
                Check(report.Findings.Any(f => f.Property.Contains("OnlyForCharacterTypeAddPrefab") && f.Owner == shop), "Nested missing reference points to correct source");
                Check(report.Findings.Any(f => f.Owner == pattern && f.Property.Contains("itemType_Left")), "Invalid pattern index diagnosed");
                var catalog = IRE3DDiagnostics.Analyze(root, null, default, true, game);
                Check(catalog.Findings.Count(f => f.Property.EndsWith(".ProductCode") && f.Severity == MessageType.Error) == 2, "Duplicate real-money codes; virtual code not misclassified");
                Check(catalog.Findings.Any(f => f.Property.EndsWith(".ID") && f.Message.Contains("outside")), "Persisted character ID checked against explicit game catalog");
                Check(catalog.Findings.Any(f => f.Property == "playerPref"), "Empty player list diagnosed");
                Check(catalog.Coverage.Any(c => c.StartsWith("Excluded:")), "Coverage exclusions documented");
                Check(before == Snapshot(first, second), "Both analyses preserve serialized objects and scene dirty flags");
                Check(report.Findings.First(f => f.Owner == shop).ResolveOwner() == shop, "Navigation resolves the actual source component");
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3D Runner Engine/Prefabs/Character/Player(1).prefab");
                var player = prefab.GetComponent<D3Controller>();
                var assetBefore = EditorJsonUtility.ToJson(player);
                game.playerPref.Add(player);
                shop.ListItemShop.Add(new D3ItemShop { Name = "Linked character", ID = 0, TypeItem = D3ItemShop.TypeItemShop.Character, OnlyForCharacterTypeAddPrefab = player });
                var linked = IRE3DDiagnostics.Analyze(root, null, default, true, game);
                Check(linked.Findings.Any(f => f.Owner == game && f.Resource == player) && linked.Findings.Any(f => f.Owner == shop && f.Resource == player), "Character where-used links include shop and game origins");
                Check(linked.Coverage.Any(c => c.Contains("Character / hoverboard catalog")), "Referenced character catalogs included in coverage");
                Check(assetBefore == EditorJsonUtility.ToJson(player), "Referenced character prefab is unchanged");
                var settingsBefore = string.Join("|", EditorBuildSettings.scenes.Select(s => s.path + s.enabled));
                IRE3DDiagnostics.SceneDestination(title, "GameScene", "__IRE3D_MISSING_SCENE__", true, report);
                Check(report.Findings.Last().Severity == MessageType.Error, "Missing enabled scene destination diagnosed");
                Check(settingsBefore == string.Join("|", EditorBuildSettings.scenes.Select(s => s.path + s.enabled)), "Enabled scene configuration unchanged");
                healthWindow = ScriptableObject.CreateInstance<IRE3DSceneHealthWindow>();
                catalogWindow = ScriptableObject.CreateInstance<IRE3DCatalogLinksWindow>();
                healthWindow.SetContext(root); healthWindow.AnalyzeNow(); catalogWindow.SetContext(root); catalogWindow.AnalyzeNow();
                Check(!healthWindow.IsStale && !catalogWindow.IsStale, "Explicit analysis refreshes both windows");
                Selection.activeGameObject = other;
                Check(healthWindow.Report.Findings.Any(f => f.Owner == shop), "Changing selection does not retarget analysis");
                Undo.RecordObject(shop, "Test catalog change"); shop.ListItemShop[0].Name = "Changed"; Undo.FlushUndoRecordObjects();
                Undo.PerformUndo();
                Check(healthWindow.IsStale && catalogWindow.IsStale, "Undo marks both reports pending refresh");
                Undo.PerformRedo();
                Check(healthWindow.IsStale && catalogWindow.IsStale, "Redo retains pending refresh");
                var temporary = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                var savedRoot = new GameObject("Saved scene root");
                savedRoot.AddComponent<D3SoundManager>();
                EditorSceneManager.SaveScene(temporary, fixture);
                EditorSceneManager.CloseScene(temporary, true);
                SceneManager.SetActiveScene(first);
                var setupBefore = Snapshot(first, second);
                int count = SceneManager.sceneCount, previews = EditorSceneManager.previewSceneCount;
                var savedAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(fixture);
                var closedReport = IRE3DDiagnostics.Analyze(null, savedAsset, default, false, null);
                Check(SceneManager.sceneCount == count && EditorSceneManager.previewSceneCount == previews && SceneManager.GetActiveScene() == first, "Closed scene preview preserves open and active scenes and closes preview");
                Check(setupBefore == Snapshot(first, second), "Closed scene analysis preserves unsaved data");
                var closedFinding = closedReport.Findings.First(f => f.Location.Contains("D3SoundManager"));
                Check(closedFinding.ResolveOwner() == savedAsset, "Closed scene navigation safely selects scene asset");
                var reopened = EditorSceneManager.OpenScene(fixture, OpenSceneMode.Additive);
                Check(closedFinding.ResolveOwner() is D3SoundManager, "Stable source ID resolves original component after explicit scene opening");
                EditorSceneManager.CloseScene(reopened, true);
                SceneManager.SetActiveScene(first);
                healthWindow.SetContext(other); Object.DestroyImmediate(other); healthWindow.AnalyzeNow();
                Check(healthWindow.IsStale && healthWindow.Report.Findings.Any(f => f.Message.Contains("deleted")), "Deleted context is rejected without fallback");
                Debug.Log("[IRE3D Phase2] " + results.Count + " checks passed.");
            }
            finally
            {
                if (healthWindow) Object.DestroyImmediate(healthWindow);
                if (catalogWindow) Object.DestroyImmediate(catalogWindow);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(fixture)) AssetDatabase.DeleteAsset(fixture);
                foreach (var suffix in new[] { "ContextA", "ContextB" })
                    if (AssetDatabase.LoadAssetAtPath<SceneAsset>(fixture.Replace("Temporary", suffix))) AssetDatabase.DeleteAsset(fixture.Replace("Temporary", suffix));
                Directory.CreateDirectory("Logs"); File.WriteAllLines("Logs/IRE3D-Phase2-Checks.txt", results);
            }
        }
        private static string Snapshot(params Scene[] scenes)
        {
            var values = new List<string>();
            foreach (var scene in scenes)
            {
                values.Add(scene.handle + ":" + scene.isDirty);
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                    {
                        values.Add(EditorJsonUtility.ToJson(transform.gameObject));
                        foreach (var component in transform.GetComponents<Component>())
                            if (component) values.Add(EditorJsonUtility.ToJson(component));
                    }
            }
            return string.Join("\n", values);
        }
    }
}
