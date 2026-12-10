using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using D3ProductType = D3ItemShop.D3ProductType;

namespace InfiniteRunnerEngine3D.EditorTools
{
    internal static class IRE3DResourceView
    {
        internal static void Preview(UnityEngine.Object value, float height, Action repaint = null)
        {
            if (!value) return;
            var rect = GUILayoutUtility.GetRect(40, height, GUILayout.ExpandWidth(true));
            var texture = AssetPreview.GetAssetPreview(value) ?? AssetPreview.GetMiniThumbnail(value);
            if (texture) GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit);
            if (Event.current.type == EventType.Repaint && AssetPreview.IsLoadingAssetPreview(value.GetEntityId())) repaint?.Invoke();
        }
        internal static void Links(UnityEngine.Object value)
        {
            bool changed = GUI.changed;
            using (new EditorGUI.DisabledScope(!value))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Locate")) EditorGUIUtility.PingObject(value);
                if (GUILayout.Button("Select")) Selection.activeObject = value;
                var go = value as GameObject ?? (value as Component)?.gameObject;
                var path = go ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(go) : AssetDatabase.GetAssetPath(value);
                if (string.IsNullOrEmpty(path)) path = AssetDatabase.GetAssetPath(value);
                using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(path)))
                    if (GUILayout.Button("Open asset")) AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(path));
            }
            GUI.changed = changed;
        }
        internal static void Detail(GameObject go, Action repaint = null, bool thumbnail = true)
        {
            if (!go) { EditorGUILayout.HelpBox("The selected resource is missing. No reference was changed.", MessageType.Warning); return; }
            IRE3DEditorTheme.PanelHeading(go.name);
            EditorGUILayout.LabelField(EditorUtility.IsPersistent(go) ? "Shared asset — read-only detail" : "Scene / Prefab Mode object — read-only detail", EditorStyles.wordWrappedLabel);
            if (thumbnail) Preview(go, 100, repaint);
            var item = go.GetComponent<D3Item>();
            if (item) EditorGUILayout.LabelField("Type: " + item.typeItem + " · Size Z: " + item.distanceZ + " · Duration: " + item.duration, EditorStyles.wordWrappedLabel);
            if (go.GetComponent<D3Building>()) EditorGUILayout.LabelField("Building resource · two side lanes", EditorStyles.wordWrappedLabel);
            var hero = go.GetComponent<D3Controller>();
            if (hero) EditorGUILayout.LabelField("Character key: " + hero.Name + " (read-only)", EditorStyles.wordWrappedLabel);
            Links(go);
            EditorGUILayout.HelpBox("This detail never edits the shared prefab. Open asset uses the existing Prefab Mode workflow; save explicitly there. Selecting or locating does not save anything.", MessageType.None);
        }
    }

    internal sealed class IRE3DLibraryView
    {
        private int view, state, typeIndex, selected = -1;
        private string search = "";
        private UnityEngine.Object context;
        private GameObject selectedObject;
        private IList<GameObject> currentEntries;
        internal IRE3DLibraryView(int initialView = 0) { view = initialView; }
        private readonly List<GameObject> characters = new List<GameObject>();
        private static readonly string[] Views = { "Original controls", "Compact", "Thumbnails" };
        private static readonly string[] States = { "All references", "Assigned", "Missing" };
        private static readonly string[] Types = BuildTypes();
        private static string[] BuildTypes()
        {
            var names = Enum.GetNames(typeof(D3Item.TypeItem));
            var values = new string[names.Length + 1]; values[0] = "All item types"; Array.Copy(names, 0, values, 1, names.Length); return values;
        }
        // Returns true when the original list controls should be drawn, preserving their entry points.
        internal bool DrawCharacters(UnityEngine.Object owner, IList<D3Controller> entries, Action repaint)
        {
            int count = entries?.Count ?? 0;
            while (characters.Count > count) characters.RemoveAt(characters.Count - 1);
            while (characters.Count < count) characters.Add(null);
            for (int i = 0; i < count; i++) characters[i] = entries[i] ? entries[i].gameObject : null;
            return Draw(owner, characters, false, repaint, false);
        }
        internal bool Draw(UnityEngine.Object owner, IList<GameObject> entries, bool items, Action repaint, bool oneBased = true)
        {
            bool changed = GUI.changed;
            if (context != owner || !ReferenceEquals(currentEntries, entries)) { context = owner; currentEntries = entries; selected = -1; selectedObject = null; }
            view = EditorGUILayout.Popup("Library view", view, Views);
            if (view == 0) { GUI.changed = changed; return true; }
            search = EditorGUILayout.TextField("Find resource", search);
            state = EditorGUILayout.Popup("Reference state", state, States);
            if (items) typeIndex = EditorGUILayout.Popup("Item type", typeIndex, Types);
            var indices = IRE3DContentEditing.FilterLibrary(entries, search, state, items && typeIndex > 0 ? Types[typeIndex] : null);
            EditorGUILayout.LabelField(indices.Count + " shown / " + (entries?.Count ?? 0) + " stored · indices are never renumbered", EditorStyles.wordWrappedMiniLabel);
            if (selected < 0 || entries == null || selected >= entries.Count || entries[selected] != selectedObject) { selected = -1; selectedObject = null; }
            foreach (int i in indices)
            {
                var resource = entries[i];
                using (new EditorGUILayout.VerticalScope("GroupBox"))
                {
                    if (view == 2 && resource) IRE3DResourceView.Preview(resource, 80, repaint);
                    if (GUILayout.Button("[" + i + "] " + (resource ? resource.name : "Missing reference") + (selected == i ? " • Selected" : ""))) { selected = i; selectedObject = resource; }
                    EditorGUILayout.LabelField(oneBased ? "Pattern index: " + (i + 1) : "Shop ID / original index: " + i, EditorStyles.miniLabel);
                    if (ReferenceEquals(entries, characters) && resource && resource.GetComponent<D3Controller>() && GUILayout.Button("Edit Character"))
                        IRE3DCharacterCreatorWindow.Edit(resource.GetComponent<D3Controller>(), owner as D3GameController);
                }
            }
            if (indices.Count == 0) EditorGUILayout.HelpBox("No matching entries. The stored library is unchanged.", MessageType.Info);
            if (selected >= 0 && indices.Contains(selected)) IRE3DResourceView.Detail(selectedObject, repaint, view == 2);
            GUI.changed = changed;
            return false;
        }
    }

    internal sealed class IRE3DShopCompactView
    {
        private D3ShopCharacter owner;
        private int selected = -1;
        private string snapshot, result;
        private float price;
        private int quantity;
        internal bool HasProposal => snapshot != null;
        internal int SelectedIndex => selected;
        internal void Discard() { selected = -1; snapshot = null; result = null; }
        internal bool ConfirmDiscard()
        {
            if (!HasProposal) return true;
            if (!EditorUtility.DisplayDialog("Unapplied product proposal", "Discard the current proposal? No values have been applied. Choose Continue editing to keep the current context and product.", "Discard proposal", "Continue editing")) return false;
            Discard(); return true;
        }
        internal static bool Matches(D3ItemShop item, int filter, bool iapEnabled, string search = null)
        {
            if (item == null || (!iapEnabled && item.ProductType != D3ProductType.VirtualMoney)) return false;
            if (!string.IsNullOrWhiteSpace(search)
                && (item.Name == null || item.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                && (item.ProductCode == null || item.ProductCode.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)) return false;
            switch (filter)
            {
                case 1: return item.ProductType == D3ProductType.VirtualMoney;
                case 2: return item.ProductType == D3ProductType.RealMoneyConsumable || item.ProductType == D3ProductType.RealMoneyNoADS;
                case 3: return item.TypeItem == D3ItemShop.TypeItemShop.None;
                default: return true;
            }
        }
        internal void Row(D3ShopCharacter shop, D3ItemShop item, int index)
        {
            if (owner != shop) { owner = shop; Discard(); }
            bool changed = GUI.changed;
            using (new EditorGUILayout.VerticalScope("GroupBox"))
            {
                if (item == null) { EditorGUILayout.LabelField("[" + index + "] Missing entry"); GUI.changed = changed; return; }
                EditorGUILayout.LabelField("[" + index + "] " + item.Name + " · ID " + item.ID, EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField(item.TypeItem + " · " + item.ProductType + " · Code: " + item.ProductCode, EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.LabelField("Stored price: " + item.Price + " · Quantity: " + item.Cant, EditorStyles.wordWrappedLabel);
                if (item.OnlyForCharacterTypeAddPrefab) IRE3DResourceView.Links(item.OnlyForCharacterTypeAddPrefab);
                if (item.TypeItem == D3ItemShop.TypeItemShop.HoverBoard) EditorGUILayout.LabelField("Hoverboard index " + item.ID + " — consult Catalog Links for consumers.", EditorStyles.wordWrappedMiniLabel);
                if (GUILayout.Button(selected == index ? "Refresh selected entry / discard proposal" : "Select for individual edit"))
                { if (ConfirmDiscard()) { selected = index; snapshot = IRE3DContentEditing.Snapshot(shop); price = item.Price; quantity = item.Cant; result = null; } }
                if (selected == index)
                {
                    EditorGUILayout.HelpBox("Only the chosen price or quantity is applied. IDs, keys, codes, product types and other entries remain unchanged. Real-money prices are read-only here.", MessageType.None);
                    if (!IRE3DContentEditing.Editable(shop)) EditorGUILayout.HelpBox("Individual edits require an Edit Mode scene instance. Shared assets and Prefab Mode remain read-only in this compact view.", MessageType.Info);
                    if (snapshot == null) EditorGUILayout.HelpBox("Select or refresh this entry before preparing another change.", MessageType.Info);
                    using (new EditorGUI.DisabledScope(snapshot == null || !IRE3DContentEditing.Editable(shop)))
                    {
                        if (IRE3DContentEditing.CanPrice(item))
                        {
                            price = EditorGUILayout.FloatField("Proposed virtual price", price);
                            EditorGUILayout.LabelField(item.Price + " → " + price, EditorStyles.miniLabel);
                            if (GUILayout.Button("Apply price only")) { IRE3DContentEditing.ApplyShop(shop, index, "Price", snapshot, price, quantity, out result); snapshot = null; }
                        }
                        if (IRE3DContentEditing.CanQuantity(item))
                        {
                            quantity = EditorGUILayout.IntField("Proposed quantity", quantity);
                            EditorGUILayout.LabelField(item.Cant + " → " + quantity, EditorStyles.miniLabel);
                            if (GUILayout.Button("Apply quantity only")) { IRE3DContentEditing.ApplyShop(shop, index, "Cant", snapshot, price, quantity, out result); snapshot = null; }
                        }
                    }
                    if (!string.IsNullOrEmpty(result)) EditorGUILayout.HelpBox(result, MessageType.Info);
                    if (GUILayout.Button("Cancel selection / proposal")) { selected = -1; snapshot = null; }
                }
            }
            GUI.changed = changed;
        }
    }

    internal sealed class IRE3DLevelReadView
    {
        private string search = "";
        private D3LevelSystemManager owner;
        private D3LevelSystem window;
        private D3LevelSystem providedWindow;
        internal void Draw(D3LevelSystemManager manager, D3LevelSystem explicitWindow = null)
        {
            bool changed = GUI.changed;
            if (owner != manager || providedWindow != explicitWindow) { owner = manager; providedWindow = explicitWindow; window = explicitWindow; }
            if (!manager) { EditorGUILayout.HelpBox("Select the level manager for this context.", MessageType.Info); GUI.changed = changed; return; }
            EditorGUILayout.HelpBox("Read-only serialized configuration. In Edit Mode these are the stored initial values, not saved player progress. No PlayerPrefs are read or written. Runtime may replace these values after loading progress.", MessageType.None);
            EditorGUILayout.LabelField("Enabled: " + manager.EnabledLevelSystem + " · Save key (read-only): " + manager.LevelDataKey, EditorStyles.wordWrappedLabel);
            search = EditorGUILayout.TextField("Find ID / scene", search);
            if (manager.LevelSystenData == null || manager.LevelSystenData.Count == 0) EditorGUILayout.HelpBox("No stored levels.", MessageType.Info);
            else for (int i = 0; i < manager.LevelSystenData.Count; i++)
            {
                var entry = manager.LevelSystenData[i];
                if (entry == null) { EditorGUILayout.LabelField("[" + i + "] Missing entry"); continue; }
                string label = "[" + i + "] ID " + entry.IDLevel + " · " + entry.LevelScene;
                if (!string.IsNullOrEmpty(search) && label.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0) continue;
                using (new EditorGUILayout.VerticalScope("GroupBox"))
                {
                    EditorGUILayout.LabelField(label, EditorStyles.wordWrappedLabel);
                    EditorGUILayout.LabelField("Stored initial locked: " + entry.LevelLocked + " · Rating: " + entry.LevelRating, EditorStyles.wordWrappedMiniLabel);
                    using (new EditorGUI.DisabledScope(!entry.Scene)) if (GUILayout.Button("Locate scene asset (do not load)")) EditorGUIUtility.PingObject(entry.Scene);
                }
            }
            window = EditorGUILayout.ObjectField("Related Level Window", window, typeof(D3LevelSystem), true) as D3LevelSystem;
            if (window && window.gameObject.scene == manager.gameObject.scene)
            {
                EditorGUILayout.HelpBox("Explicit Level Window context. Select it to edit template references in its existing inspector.", MessageType.None);
                IRE3DResourceView.Links(window);
                if (window.TemplateLevelPrefab) { EditorGUILayout.LabelField("Template: " + window.TemplateLevelPrefab.name); IRE3DResourceView.Links(window.TemplateLevelPrefab); }
                else EditorGUILayout.HelpBox("This Level Window has no template assigned.", MessageType.Info);
            }
            else EditorGUILayout.HelpBox("Choose the Level Window from this manager's scene. No first-manager fallback is used.", MessageType.Info);
            GUI.changed = changed;
        }
    }
}
