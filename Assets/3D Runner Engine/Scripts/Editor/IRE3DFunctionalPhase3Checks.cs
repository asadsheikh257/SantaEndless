using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    public static class IRE3DFunctionalPhase3Checks
    {
        private static int passed;
        private static void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException("FAIL " + label);
            passed++; Debug.Log("[IRE3D Functional3] PASS " + label);
        }
        private static void Isolated()
        {
            if (!File.Exists(".ire3d-phase1-isolated")) throw new InvalidOperationException("Marked isolated test copy only.");
        }
        public static void RunBatch()
        {
            Isolated();
            if (!Application.isBatchMode) throw new InvalidOperationException("Batchmode only.");
            IRE3DFunctionalPhase2Checks.RunBatch();
            passed = 0;
            const string path = "Assets/3D Runner Engine/Scripts/Editor/IRE3DFunctional3Fixture.prefab";
            const string scenePath = "Assets/3D Runner Engine/Scripts/Editor/IRE3DFunctional3Fixture.unity";
            if (File.Exists(path) || File.Exists(scenePath)) throw new InvalidOperationException("Refusing to overwrite fixture.");
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var source = new GameObject("Source").AddComponent<D3Item>();
                var destination = new GameObject("Destination").AddComponent<D3Item>();
                source.typeItem = destination.typeItem = D3Item.TypeItem.Moving_Obstacle;
                source.decreaseLife = 3; source.speedMove = 9; source.percentPlay = 20;
                destination.decreaseLife = 1; destination.speedMove = 2; destination.percentPlay = 70;
                destination.itemID = 7; destination.itemActive = true; destination.duration = 18;
                string s0 = IRE3DContentEditing.Snapshot(source), d0 = IRE3DContentEditing.Snapshot(destination), message;
                var p = IRE3DSettingsProposal.Compare(source, destination, out message);
                Check(p != null && p.Fields.All(f => !f.Selected), "No initial selection");
                Check(!p.Apply(out message), "Empty selection rejected");
                p = null; // cancel is dropping the presentation-only proposal
                Check(s0 == IRE3DContentEditing.Snapshot(source) && d0 == IRE3DContentEditing.Snapshot(destination), "Compare/cancel no serialized change");
                p = IRE3DSettingsProposal.Compare(source, destination, out message);
                p.Fields.Single(f => f.Path == "speedMove").Selected = true;
                Check(p.Apply(out message) && destination.speedMove == 9, "Single field copied");
                Check(source.speedMove == 9 && s0 == IRE3DContentEditing.Snapshot(source) && destination.decreaseLife == 1 && destination.percentPlay == 70 && destination.itemID == 7 && destination.itemActive && destination.duration == 18, "Source and excluded/unselected fields preserved");
                Check(!p.Apply(out message), "Proposal single use");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                Check(d0 == IRE3DContentEditing.Snapshot(destination), "Exact Undo");
                Undo.PerformRedo(); Check(destination.speedMove == 9, "Redo");
                p = IRE3DSettingsProposal.Compare(source, destination, out message);
                foreach (var f in p.Fields.Where(f => f.Different)) f.Selected = true;
                Check(p.Apply(out message) && destination.decreaseLife == 3 && destination.percentPlay == 20, "Multiple fields one destination");
                p = IRE3DSettingsProposal.Compare(source, destination, out message);
                source.speedMove = 11; Check(!p.Apply(out message), "Changed source rejected");
                p = IRE3DSettingsProposal.Compare(source, destination, out message);
                destination.duration = 19; Check(!p.Apply(out message), "Changed destination rejected");
                destination.typeItem = D3Item.TypeItem.Coin;
                Check(IRE3DSettingsProposal.Compare(source, destination, out message) == null, "Different item types rejected");
                Check(IRE3DSettingsProposal.Compare(source, source, out message) == null, "Same object rejected");
                Check(IRE3DSettingsProposal.Compare(null, destination, out message) == null, "Missing source rejected");
                var camera = CloneCamera("Source camera");
                var target = CloneCamera("Destination camera");
                camera.angle = 20; camera.distance = -8; camera.height = 4;
                target.angle = 1; target.distance = -1; target.height = 1;
                var originalTarget = new GameObject("Unchanged follow target").transform; target.target = originalTarget;
                Check(IRE3DSettingsProposal.Compare(source, target, out message) == null, "Different component types rejected");
                p = IRE3DSettingsProposal.Compare(camera, target, out message);
                Check(p.Fields.Select(f => f.Path).SequenceEqual(new[] {"angle", "distance", "height"}), "Closed camera whitelist");
                foreach (var f in p.Fields) f.Selected = true;
                string cameraBefore = IRE3DContentEditing.Snapshot(camera);
                Check(p.Apply(out message) && target.angle == 20 && target.distance == -8 && target.height == 4 && target.target == originalTarget, "Camera settings copied, follow reference preserved");
                Check(cameraBefore == IRE3DContentEditing.Snapshot(camera), "Camera source preserved");
                foreach (D3Item.TypeItem type in Enum.GetValues(typeof(D3Item.TypeItem)))
                {
                    source.typeItem = destination.typeItem = type;
                    var fields = IRE3DSettingsProposal.Allowed(source);
                    Check(!fields.Intersect(new[] {"typeItem", "itemID", "itemActive", "statusPlay", "useAbsorb", "effectHit", "isEditing", "targetPref", "scenePath"}).Any(), "Excluded fields / " + type);
                }
                source.typeItem = destination.typeItem = D3Item.TypeItem.Coin;
                source.scoreAdd = 15; destination.scoreAdd = 1;
                var prefab = PrefabUtility.SaveAsPrefabAsset(destination.gameObject, path);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                var instanceItem = instance.GetComponent<D3Item>();
                string prefabBefore = IRE3DContentEditing.Snapshot(prefab.GetComponent<D3Item>());
                Check(IRE3DSettingsProposal.Compare(source, prefab.GetComponent<D3Item>(), out message) == null, "Persistent prefab destination rejected");
                Check(IRE3DSettingsProposal.Compare(prefab.GetComponent<D3Item>(), source, out message) != null, "Persistent source allowed as read only");
                string instanceBefore = IRE3DContentEditing.Snapshot(instanceItem);
                p = IRE3DSettingsProposal.Compare(source, instanceItem, out message); p.Fields[0].Selected = true;
                Check(p.Apply(out message) && PrefabUtility.GetPropertyModifications(instance).Any(m => m.propertyPath == "scoreAdd"), "Instance prefab override");
                Check(prefabBefore == IRE3DContentEditing.Snapshot(prefab.GetComponent<D3Item>()), "Shared prefab unchanged");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo(); Check(instanceBefore == IRE3DContentEditing.Snapshot(instanceItem), "Prefab exact Undo");
                Undo.PerformRedo(); Check(instanceItem.scoreAdd == 15, "Prefab Redo");
                p = IRE3DSettingsProposal.Compare(source, destination, out message); p.Fields[0].Selected = true;
                EditorSceneManager.SaveScene(scene, scenePath); // Test fixture only; no production scene is saved.
                var additive = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(destination.gameObject, additive);
                Check(!p.Apply(out message), "Scene context move rejects old preview");
                p = IRE3DSettingsProposal.Compare(source, destination, out message); p.Fields[0].Selected = true;
                Check(p.Apply(out message) && additive.isDirty, "Apply in actual additive destination scene");
                p = IRE3DSettingsProposal.Compare(source, destination, out message);
                UnityEngine.Object.DestroyImmediate(destination.gameObject);
                Check(!p.Apply(out message), "Deleted destination rejected");
                Debug.Log("[IRE3D Functional3] COMPLETE " + passed + " checks passed.");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
                if (File.Exists(scenePath)) AssetDatabase.DeleteAsset(scenePath);
            }
        }

        // Explicit test entry points; never run automatically and never touch production scenes.
        public static void OpenVisual()
        {
            Isolated();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var source = CloneCamera("Comparison source camera");
            var destination = CloneCamera("Comparison destination camera");
            source.angle = 30; source.distance = -8; source.height = 5;
            destination.angle = 15; destination.distance = -4; destination.height = 2.5f;
            IRE3DSettingsComparisonWindow.OpenFor(destination, source);
        }

        private static D3CameraFollow CloneCamera(string name)
        {
            var destination = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var preview = EditorSceneManager.OpenPreviewScene("Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant1.unity");
            try
            {
                var existing = preview.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<D3CameraFollow>(true)).Single();
                var clone = UnityEngine.Object.Instantiate(existing.gameObject);
                clone.name = name;
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(clone, destination);
                return clone.GetComponent<D3CameraFollow>();
            }
            finally { EditorSceneManager.ClosePreviewScene(preview); }
        }
    }
}
