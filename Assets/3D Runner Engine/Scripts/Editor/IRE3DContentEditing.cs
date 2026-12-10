using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // No saved preferences, scene loading, catalogue normalization or asset creation.
    internal static class IRE3DContentEditing
    {
        internal static readonly string[] Modes = { "Default items", "Rocket items", "Special items", "Default buildings", "Special buildings", "Instantiated items" };
        internal static readonly string[] Lists = { "patternItem", "patternItemRocket", "patternItemSpecial", "patternBuilding", "patternBuildingSpecial", "ListItemsToInstantiate" };
        internal static bool Buildings(int mode) => mode == 3 || mode == 4;
        internal static string Library(int mode) => Buildings(mode) ? "building_Pref" : mode == 5 ? "ObjectToInstantiateObject" : "item_Pref";
        internal static string Lane(int mode, int patternIndex, int lane)
        {
            string side = lane == 0 ? "Left" : lane == 1 ? "Middle" : "Right";
            return Lists[mode] + ".Array.data[" + patternIndex + "]." + (mode == 5 ? "patternItemToInstantiate." : "") + (Buildings(mode) ? "stateBuilding_" : "itemType_") + side;
        }
        internal static string Snapshot(UnityEngine.Object owner) => owner ? EditorJsonUtility.ToJson(owner) : null;
        internal static bool Editable(UnityEngine.Object owner)
        {
            var component = owner as Component;
            return component && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorUtility.IsPersistent(owner)
                && component.gameObject.scene.IsValid() && component.gameObject.scene.isLoaded
                && UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(component.gameObject) == null;
        }
        internal static bool Current(UnityEngine.Object owner, string snapshot) => owner && snapshot != null && Snapshot(owner) == snapshot;

        internal static bool ApplyCell(D3PatternSystem owner, int mode, string path, string snapshot, int proposed, out string result)
        {
            result = "Context changed or unavailable. Select the cell again to refresh the proposal.";
            if (!Editable(owner) || mode < 0 || mode >= Lists.Length || !Current(owner, snapshot)) return false;
            string suffix = mode == 5 ? @"\.patternItemToInstantiate" : "";
            string member = Buildings(mode) ? "stateBuilding_(Left|Right)" : "itemType_(Left|Middle|Right)";
            if (path == null || !Regex.IsMatch(path, "^" + Lists[mode] + @"\.Array\.data\[\d+\]" + suffix + @"\." + member + @"\.Array\.data\[\d+\]$")) return false;
            using (var data = new SerializedObject(owner))
            {
                var cell = data.FindProperty(path);
                var lane = data.FindProperty(path.Substring(0, path.LastIndexOf(".Array.data[", StringComparison.Ordinal)));
                var library = data.FindProperty(Library(mode));
                if (cell == null || lane == null || lane.arraySize != (Buildings(mode) ? 4 : 31) || library == null || proposed < 0 || proposed > library.arraySize)
                { result = "Invalid cell dimensions or proposed index. Nothing changed."; return false; }
                if (proposed > 0)
                {
                    var resource = library.GetArrayElementAtIndex(proposed - 1).objectReferenceValue as GameObject;
                    if (!resource || (Buildings(mode) ? !resource.GetComponent<D3Building>() : !resource.GetComponent<D3Item>()))
                    { result = "The selected library entry is missing its resource or required component."; return false; }
                }
                if (Buildings(mode)) cell.intValue = proposed;
                else { var value = cell.vector2Value; value.x = proposed; cell.vector2Value = value; }
                if (!data.ApplyModifiedProperties()) { result = "The selected cell already has this index."; return false; }
                IRE3DEditorSafety.Changed(owner);
                result = "Applied to " + path + ". Other cells, Vector2.y and shared positions were preserved. No save performed.";
                return true;
            }
        }
        internal static bool CanPrice(D3ItemShop item) => item != null && item.ProductType == D3ItemShop.D3ProductType.VirtualMoney
            && (item.TypeItem == D3ItemShop.TypeItemShop.Character || item.TypeItem == D3ItemShop.TypeItemShop.HoverBoard || item.TypeItem == D3ItemShop.TypeItemShop.Life || item.TypeItem == D3ItemShop.TypeItemShop.HoverboardKeyUse);
        internal static bool CanQuantity(D3ItemShop item) => item != null
            && (item.ProductType == D3ItemShop.D3ProductType.VirtualMoney || item.ProductType == D3ItemShop.D3ProductType.RealMoneyConsumable)
            && (item.TypeItem == D3ItemShop.TypeItemShop.Life || item.TypeItem == D3ItemShop.TypeItemShop.HoverboardKeyUse);
        internal static bool ApplyShop(D3ShopCharacter owner, int index, string field, string snapshot, float price, int quantity, out string result)
        {
            result = "Context changed or field is not applicable. Select the entry again; no changes applied.";
            if (!Editable(owner) || !Current(owner, snapshot) || owner.ListItemShop == null || index < 0 || index >= owner.ListItemShop.Count) return false;
            var item = owner.ListItemShop[index];
            if (field == "Price" ? !CanPrice(item) || float.IsNaN(price) || float.IsInfinity(price) : field != "Cant" || !CanQuantity(item)) return false;
            using (var data = new SerializedObject(owner))
            {
                var property = data.FindProperty("ListItemShop.Array.data[" + index + "]." + field);
                if (property == null) return false;
                if (field == "Price") property.floatValue = price; else property.intValue = quantity;
                if (!data.ApplyModifiedProperties()) { result = "Value unchanged."; return false; }
                IRE3DEditorSafety.Changed(owner);
            }
            result = "Applied only " + field + " on stored entry " + index + ". No purchase, normalization or save performed.";
            return true;
        }
        internal static List<int> FilterLibrary(IList<GameObject> entries, string query, int state, string type)
        {
            var indices = new List<int>();
            if (entries == null) return indices;
            for (int i = 0; i < entries.Count; i++)
            {
                var go = entries[i];
                if (state == 1 && !go || state == 2 && go) continue;
                if (!string.IsNullOrWhiteSpace(query) && (!go || go.name.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                if (!string.IsNullOrEmpty(type))
                {
                    var item = go ? go.GetComponent<D3Item>() : null;
                    if (!item || item.typeItem.ToString() != type) continue;
                }
                indices.Add(i);
            }
            return indices;
        }
    }
}
