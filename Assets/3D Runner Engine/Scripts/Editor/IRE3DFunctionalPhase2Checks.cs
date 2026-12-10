using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    public static class IRE3DFunctionalPhase2Checks
    {
        // Command-line entry point for explicit visual review of existing content in the test copy.
        public static void OpenVisualReadOnly()
        {
            if (Application.isBatchMode || !File.Exists(".ire3d-phase1-isolated")) throw new InvalidOperationException("Interactive marked test copy only.");
            var title = EditorSceneManager.OpenScene("Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/TitleScene.unity");
            var game = EditorSceneManager.OpenScene("Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity", OpenSceneMode.Additive);
            var candidates = game.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<D3PatternSystem>(true)).ToArray();
            if (candidates.Length != 1) throw new InvalidOperationException("Choose the visual-test pattern context explicitly.");
            IRE3DPatternLanesWindow.Open(candidates[0]);
            var titles = title.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<D3TitleScene>(true)).ToArray();
            if (titles.Length == 1) Selection.activeObject = titles[0];
        }
        private static readonly List<string> Results = new List<string>();
        private static void Check(bool value, string label)
        {
            Results.Add((value ? "PASS " : "FAIL ") + label);
            if (!value) throw new InvalidOperationException(label);
        }
        public static void RunBatch()
        {
            if (!Application.isBatchMode || !File.Exists(".ire3d-phase1-isolated")) throw new InvalidOperationException("Marked isolated project only.");
            IRE3DFunctionalPhase1Checks.RunBatch();
            Results.Clear();
            const string fixture = "Assets/3D Runner Engine/Scripts/Editor/IRE3DFunctional2Fixture.prefab";
            if (File.Exists(fixture)) throw new InvalidOperationException("Refusing to overwrite fixture.");
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject("Isolated pattern");
                var pattern = root.AddComponent<D3PatternSystem>();
                var item = new GameObject("Alpha"); item.transform.SetParent(root.transform); item.AddComponent<D3Item>();
                var second = new GameObject("Beta"); second.transform.SetParent(root.transform); second.AddComponent<D3Item>();
                var building = new GameObject("Building"); building.transform.SetParent(root.transform); building.AddComponent<D3Building>();
                pattern.item_Pref = new List<GameObject> { item, second, null };
                pattern.ObjectToInstantiateObject = new List<GameObject> { item };
                pattern.building_Pref = new List<GameObject> { building };
                pattern.patternItem = new List<D3PatternSystem.SetItem> { new D3PatternSystem.SetItem() };
                pattern.patternItemRocket = new List<D3PatternSystem.SetItem> { new D3PatternSystem.SetItem() };
                pattern.patternItemSpecial = new List<D3PatternSystem.SetItem> { new D3PatternSystem.SetItem() };
                pattern.patternBuilding = new List<D3PatternSystem.SetBuilding> { new D3PatternSystem.SetBuilding() };
                pattern.patternBuildingSpecial = new List<D3PatternSystem.SetBuilding> { new D3PatternSystem.SetBuilding() };
                pattern.ListItemsToInstantiate = new List<D3PatternSystem.ItemToInstantiate> { new D3PatternSystem.ItemToInstantiate { patternItemToInstantiate = new D3PatternSystem.SetItem() } };
                string before = IRE3DContentEditing.Snapshot(pattern);
                Check(IRE3DContentEditing.FilterLibrary(pattern.item_Pref, "beta", 0, null).SequenceEqual(new[] {1}), "Search retains original index 1");
                Check(IRE3DContentEditing.FilterLibrary(pattern.item_Pref, "", 2, null).SequenceEqual(new[] {2}), "Missing filter retains original index 2");
                Check(IRE3DContentEditing.FilterLibrary(new List<GameObject>(), "", 0, null).Count == 0 && IRE3DContentEditing.FilterLibrary(null, "", 0, null).Count == 0, "Empty and null libraries");
                Check(before == IRE3DContentEditing.Snapshot(pattern), "Filtering / no apply preserves serialized data");
                string result;
                for (int mode = 0; mode < 6; mode++)
                {
                    string path = IRE3DContentEditing.Lane(mode, 0, 0) + ".Array.data[2]";
                    using (var data = new SerializedObject(pattern))
                    {
                        var cell = data.FindProperty(path);
                        if (!IRE3DContentEditing.Buildings(mode)) { cell.vector2Value = new Vector2(-9, 3.75f); data.ApplyModifiedPropertiesWithoutUndo(); }
                    }
                    before = IRE3DContentEditing.Snapshot(pattern);
                    Check(IRE3DContentEditing.ApplyCell(pattern, mode, path, before, 1, out result), "Mode " + mode + " explicit valid resource / invalid index repair");
                    using (var data = new SerializedObject(pattern))
                    {
                        var cell = data.FindProperty(path);
                        Check(IRE3DContentEditing.Buildings(mode) ? cell.intValue == 1 : cell.vector2Value == new Vector2(1, 3.75f), "Mode " + mode + " changes only ID and preserves Vector2.y");
                    }
                    Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                    Check(before == IRE3DContentEditing.Snapshot(pattern), "Mode " + mode + " exact owner Undo");
                    Undo.PerformRedo();
                    Check(before != IRE3DContentEditing.Snapshot(pattern), "Mode " + mode + " Redo");
                }
                string selectedPath = IRE3DContentEditing.Lane(0, 0, 1) + ".Array.data[0]";
                before = IRE3DContentEditing.Snapshot(pattern);
                pattern.item_Pref.Reverse();
                Check(!IRE3DContentEditing.ApplyCell(pattern, 0, selectedPath, before, 1, out result), "Changed catalogue rejects stale proposal");
                pattern.item_Pref.Reverse();
                before = IRE3DContentEditing.Snapshot(pattern);
                Check(!IRE3DContentEditing.ApplyCell(pattern, 0, selectedPath, before, 3, out result), "Missing resource rejected without repair");
                Check(!IRE3DContentEditing.ApplyCell(pattern, 0, selectedPath, before, 100, out result), "Out of range proposal rejected");
                Check(!IRE3DContentEditing.ApplyCell(pattern, 1, selectedPath, before, 1, out result), "Different modality cannot edit old path");
                Check(!IRE3DContentEditing.ApplyCell(pattern, 0, "defaultPosItem_Left.Array.data[0]", before, 1, out result), "Shared positions cannot be edited by cell action");
                Check(before == IRE3DContentEditing.Snapshot(pattern), "Rejected proposals preserve every field");
                var other = new GameObject("Other context").AddComponent<D3PatternSystem>();
                Check(!IRE3DContentEditing.ApplyCell(other, 0, selectedPath, before, 1, out result), "Different manager rejects old proposal");
                var shopTemplate = root.AddComponent<D3ShopCharacter>();
                shopTemplate.ListItemShop = new List<D3ItemShop> { new D3ItemShop { Name = "Prefab key", ID = 5, TypeItem = D3ItemShop.TypeItemShop.Life, Price = 2, Cant = 3 } };
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, fixture);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                var instancePattern = instance.GetComponent<D3PatternSystem>();
                var prefabBefore = IRE3DContentEditing.Snapshot(prefab.GetComponent<D3PatternSystem>());
                var instanceBefore = IRE3DContentEditing.Snapshot(instancePattern);
                Check(IRE3DContentEditing.ApplyCell(instancePattern, 0, selectedPath, IRE3DContentEditing.Snapshot(instancePattern), 2, out result), "Prefab instance cell edit");
                Check(PrefabUtility.GetPropertyModifications(instance).Any(p => p.propertyPath.StartsWith(selectedPath)), "Cell prefab override");
                Check(prefabBefore == IRE3DContentEditing.Snapshot(prefab.GetComponent<D3PatternSystem>()), "Shared prefab not edited");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo(); Check(instanceBefore == IRE3DContentEditing.Snapshot(instancePattern), "Prefab cell exact Undo");
                Undo.PerformRedo(); Check(instancePattern.patternItem[0].itemType_Middle[0].x == 2, "Prefab cell Redo");
                var instanceShop = instance.GetComponent<D3ShopCharacter>();
                var originalShop = prefab.GetComponent<D3ShopCharacter>();
                before = IRE3DContentEditing.Snapshot(instanceShop);
                var sourceShop = IRE3DContentEditing.Snapshot(originalShop);
                Check(IRE3DContentEditing.ApplyShop(instanceShop, 0, "Price", before, 6.25f, 20, out result), "Prefab shop price edit");
                Check(PrefabUtility.GetPropertyModifications(instance).Any(p => p.propertyPath == "ListItemShop.Array.data[0].Price"), "Shop price prefab override");
                Check(sourceShop == IRE3DContentEditing.Snapshot(originalShop), "Shared shop prefab unchanged");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo(); Check(before == IRE3DContentEditing.Snapshot(instanceShop), "Prefab shop exact Undo");
                Undo.PerformRedo(); Check(instanceShop.ListItemShop[0].Price == 6.25f, "Prefab shop Redo");
                Check(!IRE3DContentEditing.ApplyShop(originalShop, 0, "Price", sourceShop, 6, 2, out result), "Persistent prefab edit rejected");
                var shop = new GameObject("Isolated shop").AddComponent<D3ShopCharacter>();
                shop.ListItemShop = new List<D3ItemShop> { new D3ItemShop { Name = "Key", ID = 99, ProductCode = "Code", TypeItem = D3ItemShop.TypeItemShop.Life, Price = 10, Cant = 7 }, new D3ItemShop() };
                before = IRE3DContentEditing.Snapshot(shop);
                Check(IRE3DContentEditing.ApplyShop(shop, 0, "Price", before, 11.5f, 80, out result), "Individual virtual price edit");
                Check(shop.ListItemShop[0].Price == 11.5f && shop.ListItemShop[0].Cant == 7 && shop.ListItemShop[0].ID == 99 && shop.ListItemShop[0].Name == "Key" && shop.ListItemShop[0].ProductCode == "Code", "Price preserves quantity and identity without normalization");
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo(); Check(before == IRE3DContentEditing.Snapshot(shop), "Shop price exact Undo");
                Undo.PerformRedo(); Check(shop.ListItemShop[0].Price == 11.5f, "Shop price Redo");
                before = IRE3DContentEditing.Snapshot(shop);
                Check(IRE3DContentEditing.ApplyShop(shop, 0, "Cant", before, 99, 9, out result) && shop.ListItemShop[0].Price == 11.5f, "Quantity changes only selected field");
                Check(!IRE3DContentEditing.ApplyShop(shop, 0, "Cant", before, 99, 9, out result), "Stale shop proposal rejected");
                before = IRE3DContentEditing.Snapshot(shop);
                Check(!IRE3DContentEditing.ApplyShop(shop, 0, "ID", before, 1, 1, out result), "Identity field rejected");
                shop.ListItemShop[0].ProductType = D3ItemShop.D3ProductType.RealMoneyNoADS;
                before = IRE3DContentEditing.Snapshot(shop);
                Check(!IRE3DContentEditing.ApplyShop(shop, 0, "Price", before, 1, 1, out result) && !IRE3DContentEditing.ApplyShop(shop, 0, "Cant", before, 1, 1, out result), "No-Ads price and quantity protected");
                shop.ListItemShop.Clear();
                Check(!IRE3DContentEditing.ApplyShop(shop, 0, "Price", IRE3DContentEditing.Snapshot(shop), 1, 1, out result), "Deleted entry rejected");
                UnityEngine.Object.DestroyImmediate(other.gameObject);
                Check(!IRE3DContentEditing.ApplyCell(other, 0, selectedPath, before, 1, out result), "Deleted context rejected");
                before = IRE3DContentEditing.Snapshot(pattern);
                UnityEngine.Object.DestroyImmediate(second);
                Check(!IRE3DContentEditing.ApplyCell(pattern, 0, selectedPath, before, 2, out result), "Resource deleted after selection rejected");
                pattern.patternItem[0].itemType_Middle = new Vector2[2];
                before = IRE3DContentEditing.Snapshot(pattern);
                Check(!IRE3DContentEditing.ApplyCell(pattern, 0, selectedPath, before, 1, out result), "Malformed lane dimensions rejected without resizing");
                Check(before == IRE3DContentEditing.Snapshot(pattern), "Malformed lane remains unchanged");
            }
            finally
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                AssetDatabase.DeleteAsset(fixture);
                Directory.CreateDirectory("Logs"); File.WriteAllLines("Logs/IRE3D-FunctionalPhase2-Checks.txt", Results);
            }
        }
    }
}
