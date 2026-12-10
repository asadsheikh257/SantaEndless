using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Window context only; never serialized into a manager or selected scene.
    internal static class IRE3DPatternNavigation
    {
        private static readonly Dictionary<D3PatternSystem, Vector2Int> contexts = new Dictionary<D3PatternSystem, Vector2Int>();
        internal static void Remember(D3PatternSystem owner, int mode, int index)
        { if (owner) contexts[owner] = new Vector2Int(mode, index); }
        internal static Vector2Int Context(D3PatternSystem owner)
            => owner && contexts.TryGetValue(owner, out var value) ? value : Vector2Int.zero;
        internal static void Open(D3PatternSystem owner, bool visual)
        {
            if (!owner) return;
            var value = Context(owner);
            if (visual) IRE3DPatternLanesWindow.Open(owner, value.x, value.y);
            else if (value.x == 5) D3InstantiateItemsWindowEditor.Open(owner, value.y);
            else PaternWindowEditor.Open(owner, value.x, value.y);
        }
        internal static void Draw(D3PatternSystem owner)
        {
            EditorGUILayout.LabelField("Edit pattern using:", EditorStyles.boldLabel);
            using var disabled = new EditorGUI.DisabledScope(!owner);
            float height = EditorGUIUtility.currentViewWidth < 380 ? 44 : 30;
            Rect row = GUILayoutUtility.GetRect(0, height, GUILayout.ExpandWidth(true));
            float width = Mathf.Max(1, (row.width - 4) / 2);
            if (GUI.Button(new Rect(row.x, row.y, width, height), "Visual Editor")) Open(owner, true);
            if (GUI.Button(new Rect(row.x + width + 4, row.y, width, height), "Numbers & Colors")) Open(owner, false);
        }
    }

    internal static class IRE3DBuildingColors
    {
        private static readonly Dictionary<GameObject, Color> temporary = new Dictionary<GameObject, Color>();
        internal static string Key(GameObject resource)
        {
            if (!resource) return null;
            var source = PrefabUtility.GetCorrespondingObjectFromOriginalSource(resource);
            if (source) resource = source;
            if (!EditorUtility.IsPersistent(resource) && string.IsNullOrEmpty(resource.scene.path)) return null;
            return "IRE3D.Editor.BuildingColor.v1." + GlobalObjectId.GetGlobalObjectIdSlow(resource);
        }
        internal static Color Get(GameObject resource)
        {
            if (!resource) return Color.gray;
            string key = Key(resource);
            if (key == null) return temporary.TryGetValue(resource, out var value) ? value : Color.gray;
            return EditorPrefs.HasKey(key) ? JsonUtility.FromJson<Color>(EditorPrefs.GetString(key)) : Color.gray;
        }
        internal static void Set(GameObject resource, Color color)
        {
            if (!resource) return;
            string key = Key(resource);
            if (key == null) temporary[resource] = color;
            else EditorPrefs.SetString(key, JsonUtility.ToJson(color));
        }
        internal static void Draw(Rect rect, GameObject resource)
        {
            using var disabled = new EditorGUI.DisabledScope(!resource);
            EditorGUI.BeginChangeCheck();
            Color color = EditorGUI.ColorField(rect, GUIContent.none, Get(resource), true, true, false);
            if (EditorGUI.EndChangeCheck()) Set(resource, color);
            if (Event.current.type == EventType.Repaint)
                IRE3DPatternSafety.Swatch(new Rect(rect.x + 1, rect.y + 1, Mathf.Max(1, rect.width - 16), rect.height - 2), color);
        }
    }

    internal static class IRE3DPatternSafety
    {
        internal static Color SwatchColor(Color value)
        {
            // Identical opaque backing and alpha composition for cells and legend.
            var background = new Color(.12f, .14f, .16f, 1);
            var composite = Color.Lerp(background, new Color(value.r, value.g, value.b, 1), Mathf.Clamp01(value.a));
            composite.a = 1; return composite;
        }
        internal static void Swatch(Rect rect, Color value)
        {
            Color previous = GUI.color; GUI.color = Color.white;
            EditorGUI.DrawRect(rect, SwatchColor(value)); GUI.color = previous;
        }
        internal static void DrawResourceColor(Rect rect, D3Item item)
        {
            if (!item) return;
            using var data = new SerializedObject(item);
            EditorGUI.PropertyField(rect, data.FindProperty("colorPattern"), GUIContent.none);
            // Keep the color picker/eyedropper interactive, but do not let its
            // theme-dependent preview disagree with the grid's solid swatch.
            if (Event.current.type == EventType.Repaint)
                Swatch(new Rect(rect.x + 1, rect.y + 1, Mathf.Max(1, rect.width - 16), rect.height - 2), data.FindProperty("colorPattern").colorValue);
            if (data.ApplyModifiedProperties()) IRE3DEditorSafety.Changed(item);
        }
        internal static List<string> Issues(D3PatternSystem pattern)
        {
            if (!pattern) return new List<string> { "Pattern System is not selected" };
            using (var so = new SerializedObject(pattern))
            {
                var paths = new List<string>();
                var it = so.GetIterator();
                while (it.Next(true))
                {
                    string path = it.propertyPath;
                    // Unity's iterator exposes synthetic Array nodes; these are not editable field paths.
                    if (path.EndsWith(".Array")) continue;
                    if (it.isArray && it.propertyType != SerializedPropertyType.String &&
                        ((path.StartsWith("defaultPosItem") && it.arraySize != 31) ||
                         (path.StartsWith("defaultPosBuilding") && it.arraySize != 4) ||
                         (path.Contains(".itemType_") && it.arraySize != 31) ||
                         (path.Contains(".stateBuilding_") && it.arraySize != 4)))
                        paths.Add(path);
                    if (it.propertyType == SerializedPropertyType.ObjectReference &&
                        (path.StartsWith("item_Pref.") || path.StartsWith("ObjectToInstantiateObject.") ||
                         path.StartsWith("building_Pref.")))
                    {
                        var go = it.objectReferenceValue as GameObject;
                        if (!go || ((path.StartsWith("item_Pref.") || path.StartsWith("ObjectToInstantiateObject.")) && !go.GetComponent<D3Item>()))
                            paths.Add(path);
                    }
                    if (it.propertyType == SerializedPropertyType.Integer && path.Contains(".stateBuilding_") && path.Contains(".data[") &&
                        (it.intValue < 0 || it.intValue > (pattern.building_Pref?.Count ?? 0))) paths.Add(path);
                    if (it.propertyType == SerializedPropertyType.Vector2 && path.Contains(".itemType_"))
                    {
                        float id = it.vector2Value.x;
                        int count = path.StartsWith("ListItemsToInstantiate") ? (pattern.ObjectToInstantiateObject?.Count ?? 0) : (pattern.item_Pref?.Count ?? 0);
                        if (id < 0 || id > count || id != Mathf.Floor(id)) paths.Add(path);
                    }
                }
                return paths;
            }
        }

        internal static List<string> RelevantIssues(D3PatternSystem pattern, bool instances, int mode, bool positions)
        {
            var paths = Issues(pattern);
            if (!pattern || mode < 0 && !instances) return paths;
            string suffix = mode == 1 ? "Rocket" : mode == 2 ? "Special" : "";
            paths.RemoveAll(path =>
            {
                if (positions) return !path.StartsWith("defaultPosItem_") ||
                    (suffix.Length == 0 ? path.EndsWith("Rocket") || path.EndsWith("Special") : !path.EndsWith(suffix));
                if (instances) return !path.StartsWith("ListItemsToInstantiate.") && !path.StartsWith("ObjectToInstantiateObject.");
                return !path.StartsWith("patternItem" + suffix + ".") &&
                    !(mode != 1 && path.StartsWith("patternBuilding" + suffix + ".")) &&
                    !path.StartsWith("item_Pref.") && !(mode != 1 && path.StartsWith("building_Pref."));
            });
            return paths;
        }

        internal static bool DrawRepairIfNeeded(D3PatternSystem pattern, bool instances = false, int mode = -1, bool positions = false)
        {
            var paths = RelevantIssues(pattern, instances, mode, positions);
            if (paths.Count == 0) return false;
            EditorGUILayout.HelpBox("Pattern data needs attention before the grid can be drawn. Repair only the listed fields, or initialize empty default positions. Existing values are never reset automatically. Items use 31 slots; buildings use 4. IDs must refer to the corresponding resource list.", MessageType.Warning);
            if (!pattern) return true;
            using (var so = new SerializedObject(pattern))
            {
                foreach (var path in paths)
                {
                    var property = so.FindProperty(path);
                    if (property != null) EditorGUILayout.PropertyField(property, new GUIContent(path), true);
                }
                if (so.ApplyModifiedProperties()) IRE3DEditorSafety.Changed(pattern);
            }
            return true;
        }
    }

    // Editor-only access to the existing shared position arrays. No list resizing,
    // resource assignment, runtime invocation, preference writes or implicit saves.
    internal static class IRE3DPositionEditing
    {
        internal static readonly string[] Lanes = { "Left", "Middle", "Right" };
        internal const string SharedHelp = "SHARED POSITIONS: this lane/row is used by every pattern of this mode, not only the selected pattern. Default positions are also used by instantiated items. Resource IDs and Vector2.y are separate and remain unchanged.";
        internal static string List(int mode, int lane)
        {
            if (mode < 0 || mode > 5 || lane < 0 || lane > 2 || IRE3DContentEditing.Buildings(mode) && lane == 1) return null;
            if (mode == 3) return "defaultPosBuilding_" + Lanes[lane];
            if (mode == 4) return "defaultPosBuildingSpecial_" + Lanes[lane];
            return "defaultPosItem_" + Lanes[lane] + (mode == 1 ? "Rocket" : mode == 2 ? "Special" : "");
        }
        internal static SerializedProperty Cell(SerializedObject data, int mode, int lane, int row)
        {
            string path = List(mode, lane); var list = path == null ? null : data.FindProperty(path);
            return list != null && row >= 0 && row < list.arraySize ? list.GetArrayElementAtIndex(row) : null;
        }
        internal static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        internal static bool Apply(D3PatternSystem owner, int mode, int lane, int row, string snapshot, Vector3 proposal, bool onlyY, out string result)
        {
            result = "Context changed. Select the position again; nothing applied.";
            if (!IRE3DContentEditing.Editable(owner) || !IRE3DContentEditing.Current(owner, snapshot)) return false;
            if (!Finite(proposal.y) || !onlyY && (!Finite(proposal.x) || !Finite(proposal.z))) { result = "Enter finite values."; return false; }
            using var data = new SerializedObject(owner);
            var cell = Cell(data, mode, lane, row);
            if (cell == null) { result = "Position does not exist. No array was initialized or resized."; return false; }
            var value = cell.vector3Value;
            if (onlyY) value.y = proposal.y; else value = proposal;
            cell.vector3Value = value;
            if (data.ApplyModifiedProperties()) IRE3DEditorSafety.Changed(owner);
            result = "Applied to shared " + Lanes[lane] + " position " + row + ". No save performed.";
            return true;
        }
        internal static bool ApplyAll(D3PatternSystem owner, int mode, string snapshot, float y, bool restore, out string result)
        {
            result = "Context changed or unavailable. Refresh the proposal.";
            if (mode < 0 || mode > 5 || !Finite(y) || !IRE3DContentEditing.Editable(owner) || !IRE3DContentEditing.Current(owner, snapshot)) return false;
            using var data = new SerializedObject(owner);
            for (int lane = 0; lane < 3; lane++)
            {
                string path = List(mode, lane); if (path == null) continue;
                var list = data.FindProperty(path); if (list == null) continue;
                for (int row = 0; row < list.arraySize; row++)
                {
                    var cell = list.GetArrayElementAtIndex(row); var value = cell.vector3Value;
                    // Preserve the existing Special reset (height only). Default/Rocket
                    // restore the original -1.8/0/1.8, 15-row layout explicitly.
                    if (restore && (mode == 0 || mode == 1)) value = new Vector3((lane - 1) * 1.8f, y, 15 - row);
                    else value.y = y;
                    cell.vector3Value = value;
                }
            }
            string global = mode == 0 || mode == 5 ? "PositionYItem" : mode == 1 ? "PositionYItemRocket" : mode == 2 ? "PositionYItemSpecial" : null;
            if (global != null) data.FindProperty(global).floatValue = y;
            if (data.ApplyModifiedProperties()) IRE3DEditorSafety.Changed(owner);
            result = "Updated existing positions of this mode only. All patterns using them are affected. No save performed.";
            return true;
        }
    }

    internal sealed class IRE3DPositionProposal
    {
        internal D3PatternSystem Owner;
        internal int Mode, Lane, Row;
        internal Vector3 Value;
        internal string Snapshot, Result;
        internal bool Pending => Snapshot != null;
        internal void Clear() { Owner = null; Snapshot = null; Result = null; }
        internal void Select(D3PatternSystem owner, int mode, int lane, int row)
        {
            Clear(); Owner = owner; Mode = mode; Lane = lane; Row = row;
            if (!owner) return;
            using var data = new SerializedObject(owner);
            var cell = IRE3DPositionEditing.Cell(data, mode, lane, row);
            if (cell != null) { Value = cell.vector3Value; Snapshot = IRE3DContentEditing.Snapshot(owner); }
        }
        internal void Draw(bool advanced = false)
        {
            EditorGUILayout.HelpBox(IRE3DContentEditing.Buildings(Mode)
                ? "SHARED BUILDING POSITIONS: this lane/row is shared by all building patterns of this mode. Items positions and resource IDs are not edited by Apply Y."
                : IRE3DPositionEditing.SharedHelp, MessageType.Info);
            if (!Owner) { EditorGUILayout.LabelField("Select a stored position to propose a height.", EditorStyles.wordWrappedLabel); return; }
            using var data = new SerializedObject(Owner);
            var cell = IRE3DPositionEditing.Cell(data, Mode, Lane, Row);
            if (cell == null) { EditorGUILayout.HelpBox("Position missing. Nothing will be initialized automatically.", MessageType.Warning); return; }
            EditorGUILayout.LabelField(IRE3DPositionEditing.Lanes[Lane] + " · Position " + Row, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Current Y: " + cell.vector3Value.y);
            Value.y = EditorGUILayout.FloatField("Proposed Y", Value.y);
            using (new EditorGUI.DisabledScope(!Pending || !IRE3DContentEditing.Editable(Owner)))
                if (GUILayout.Button("Apply Y", GUILayout.Height(28)))
                { IRE3DPositionEditing.Apply(Owner, Mode, Lane, Row, Snapshot, Value, true, out Result); Snapshot = null; }
            if (GUILayout.Button("Refresh / cancel Y proposal")) Select(Owner, Mode, Lane, Row);
            if (advanced)
            {
                EditorGUILayout.HelpBox("Advanced X/Z edits change the shared distribution. Do not change Z unless you understand the runtime placement; invalid spacing can destroy the game layout. Undo is available.", MessageType.Warning);
                Value = EditorGUILayout.Vector3Field("Proposed X / Y / Z", Value);
                using (new EditorGUI.DisabledScope(!Pending || !IRE3DContentEditing.Editable(Owner)))
                    if (GUILayout.Button("Apply selected XYZ"))
                    { IRE3DPositionEditing.Apply(Owner, Mode, Lane, Row, Snapshot, Value, false, out Result); Snapshot = null; }
            }
            if (!string.IsNullOrEmpty(Result)) EditorGUILayout.HelpBox(Result, MessageType.Info);
        }
    }
}
