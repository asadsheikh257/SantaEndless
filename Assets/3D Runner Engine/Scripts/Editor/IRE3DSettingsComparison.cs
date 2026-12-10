using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Closed configuration whitelist: never enumerate arbitrary serialized fields for copying.
    internal sealed class IRE3DSettingsProposal
    {
        internal sealed class Field
        {
            internal string Path, SourceText, DestinationText;
            internal bool Different, Selected;
        }

        internal Component Source { get; private set; }
        internal Component Destination { get; private set; }
        internal Field[] Fields { get; private set; }
        private string sourceSnapshot, destinationSnapshot;
        private UnityEngine.SceneManagement.Scene sourceScene, destinationScene;

        internal static string[] Allowed(Component source)
        {
            if (source && source.GetType() == typeof(D3CameraFollow))
                return new[] { "angle", "distance", "height" };
            if (!source || source.GetType() != typeof(D3Item)) return Array.Empty<string>();
            switch (((D3Item)source).typeItem)
            {
                case D3Item.TypeItem.Coin: return new[] { "scoreAdd" };
                case D3Item.TypeItem.Obstacle:
                case D3Item.TypeItem.Obstacle_Roll: return new[] { "decreaseLife" };
                case D3Item.TypeItem.Moving_Obstacle: return new[] { "decreaseLife", "speedMove", "percentPlay" };
                case D3Item.TypeItem.ItemSprint:
                case D3Item.TypeItem.ItemMultiply:
                case D3Item.TypeItem.ItemSpecial: return new[] { "duration", "itemEffectValue" };
                case D3Item.TypeItem.ItemJump:
                case D3Item.TypeItem.ItemMagnet:
                case D3Item.TypeItem.ItemShield: return new[] { "duration" };
                default: return Array.Empty<string>();
            }
        }

        private static bool Compatible(Component source, Component destination, out string reason)
        {
            reason = "Choose two different components of the same supported type. Item types must match.";
            if (!source || !destination || source == destination || source.GetType() != destination.GetType()) return false;
            if (source is D3Item a && destination is D3Item b && a.typeItem != b.typeItem) return false;
            if (Allowed(source).Length == 0) { reason = "No verified copyable settings for this component / item type."; return false; }
            reason = "Edit Mode only. Destination must be a loaded scene instance, not a shared prefab or Prefab Mode object.";
            if (!IRE3DContentEditing.Editable(destination) || EditorApplication.isPlayingOrWillChangePlaymode) return false;
            if (!EditorUtility.IsPersistent(source) && (!source.gameObject.scene.IsValid() || !source.gameObject.scene.isLoaded)) return false;
            reason = null;
            return true;
        }

        private static string Value(SerializedProperty p)
        {
            if (p.propertyType == SerializedPropertyType.Integer) return p.intValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (p.propertyType == SerializedPropertyType.Float && !float.IsNaN(p.floatValue) && !float.IsInfinity(p.floatValue))
                return p.floatValue.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
            throw new InvalidOperationException("Unsupported or non-finite configuration value: " + p.propertyPath);
        }

        internal static IRE3DSettingsProposal Compare(Component source, Component destination, out string reason)
        {
            if (!Compatible(source, destination, out reason)) return null;
            try
            {
                using var s = new SerializedObject(source);
                using var d = new SerializedObject(destination);
                var rows = new List<Field>();
                foreach (var path in Allowed(source))
                {
                    var sp = s.FindProperty(path); var dp = d.FindProperty(path);
                    if (sp == null || dp == null || sp.propertyType != dp.propertyType) throw new InvalidOperationException("Configuration schema changed.");
                    string sv = Value(sp), dv = Value(dp);
                    rows.Add(new Field { Path = path, SourceText = sv, DestinationText = dv, Different = sv != dv });
                }
                return new IRE3DSettingsProposal { Source = source, Destination = destination, Fields = rows.ToArray(),
                    sourceSnapshot = IRE3DContentEditing.Snapshot(source), destinationSnapshot = IRE3DContentEditing.Snapshot(destination),
                    sourceScene = source.gameObject.scene, destinationScene = destination.gameObject.scene };
            }
            catch (Exception e) { reason = e.Message; return null; }
        }

        internal bool Current(out string reason)
        {
            if (!Compatible(Source, Destination, out reason)) return false;
            reason = "Objects or values changed. Compare again; nothing has been applied.";
            return sourceScene == Source.gameObject.scene && destinationScene == Destination.gameObject.scene
                && IRE3DContentEditing.Current(Source, sourceSnapshot) && IRE3DContentEditing.Current(Destination, destinationSnapshot);
        }

        internal bool Apply(out string result)
        {
            if (!Current(out result)) return false;
            var selected = Fields.Where(f => f.Selected).ToArray();
            var allowed = Allowed(Source);
            if (selected.Length == 0 || selected.Any(f => !allowed.Contains(f.Path) || !f.Different))
            { result = "Choose at least one differing allowed field. Nothing changed."; return false; }
            // Build and verify the complete change before opening an Undo group or writing to the object.
            using var s = new SerializedObject(Source);
            using var d = new SerializedObject(Destination);
            foreach (var f in selected)
            {
                var sp = s.FindProperty(f.Path); var dp = d.FindProperty(f.Path);
                if (sp == null || dp == null || Value(sp) != f.SourceText || Value(dp) != f.DestinationText)
                { result = "Preview is outdated. Compare again."; return false; }
                if (sp.propertyType == SerializedPropertyType.Integer) dp.intValue = sp.intValue;
                else dp.floatValue = sp.floatValue;
            }
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Copy selected runner settings");
            try
            {
                d.ApplyModifiedProperties();
                IRE3DEditorSafety.Changed(Destination);
                Undo.CollapseUndoOperations(group);
                result = "Copied " + selected.Length + " field(s) to " + Destination.name + ". Source unchanged. Nothing saved. Compare again for another operation.";
                destinationSnapshot = null; // A proposal is single-use, including after Undo.
                return true;
            }
            catch (Exception e)
            {
                Undo.RevertAllDownToGroup(group);
                destinationSnapshot = null;
                result = "Copy failed; Undo rollback requested: " + e.Message;
                return false;
            }
        }
    }

    internal sealed class IRE3DSettingsComparisonWindow : EditorWindow
    {
        private Component source, destination;
        private IRE3DSettingsProposal proposal;
        private bool stale;
        private string status;
        private Vector2 scroll;

        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Settings Comparison")]
        internal static void Open() => OpenFor(null);

        internal static void OpenFor(Component target, Component readSource = null)
        {
            var window = GetWindow<IRE3DSettingsComparisonWindow>("Settings Comparison");
            if (window.proposal != null)
            {
                window.Show();
                if (window.destination == target) return;
                if (!EditorUtility.DisplayDialog("Unapplied settings proposal", "Discard the comparison before choosing a different destination? Continue editing keeps the original source and destination.", "Discard proposal", "Continue editing")) return;
            }
            window.minSize = new Vector2(320, 420);
            window.destination = target;
            window.source = readSource;
            window.proposal = null;
            window.status = null;
            window.Show();
        }

        private void OnEnable()
        {
            Undo.undoRedoPerformed += Invalidate;
            EditorApplication.hierarchyChanged += Invalidate;
            EditorApplication.projectChanged += Invalidate;
            ObjectChangeEvents.changesPublished += ObjectsChanged;
            EditorApplication.playModeStateChanged += PlayChanged;
        }
        private void OnDisable()
        {
            Undo.undoRedoPerformed -= Invalidate;
            EditorApplication.hierarchyChanged -= Invalidate;
            EditorApplication.projectChanged -= Invalidate;
            ObjectChangeEvents.changesPublished -= ObjectsChanged;
            EditorApplication.playModeStateChanged -= PlayChanged;
        }
        private void ObjectsChanged(ref ObjectChangeEventStream stream) => Invalidate();
        private void PlayChanged(PlayModeStateChange state) => Invalidate();
        private void Invalidate() { stale = proposal != null; Repaint(); }

        private void OnGUI()
        {
            using var theme = IRE3DEditorTheme.BeginWindow(this, "Settings Comparison", "Explicit source → one destination · selected configuration only");
            using var scrolling = new EditorGUILayout.ScrollViewScope(scroll);
            scroll = scrolling.scrollPosition;
            if (!source || !destination)
                EditorGUILayout.HelpBox("To begin, choose a source component and a different scene-instance destination below, then click Compare. Both must be D3CameraFollow, or D3Item with the same typeItem. No fields are selected automatically.", MessageType.Info);
            EditorGUILayout.HelpBox("Scene-instance destination only. Shared prefabs may be read as sources, never edited here. No content is created or saved. Compare and Cancel do not change data.", MessageType.Info);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.LabelField("Source (read only)");
            var nextSource = EditorGUILayout.ObjectField(source, typeof(Component), true) as Component;
            EditorGUILayout.LabelField("Destination (single scene instance)");
            var nextDestination = EditorGUILayout.ObjectField(destination, typeof(Component), true) as Component;
            if (EditorGUI.EndChangeCheck()) { source = nextSource; destination = nextDestination; proposal = null; status = null; stale = false; }
            EditorGUILayout.LabelField("Drag the D3Item or D3CameraFollow component header, not an unrelated Transform.", EditorStyles.wordWrappedMiniLabel);
            if (source) EditorGUILayout.LabelField("Source: " + Location(source), EditorStyles.wordWrappedMiniLabel);
            if (destination) EditorGUILayout.LabelField("Destination: " + Location(destination), EditorStyles.wordWrappedMiniLabel);
            if (source is D3Item si) EditorGUILayout.LabelField("Source item type: " + si.typeItem);
            if (destination is D3Item di) EditorGUILayout.LabelField("Destination item type: " + di.typeItem);
            if (source is D3CameraFollow || destination is D3CameraFollow)
                EditorGUILayout.HelpBox("Initial Edit Mode configuration: angle is pitch; height and distance are follow offsets. Enemy animations can temporarily replace distance during play. Runtime values and follow targets are never copied.", MessageType.None);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                if (GUILayout.Button("Compare / refresh preview")) { proposal = IRE3DSettingsProposal.Compare(source, destination, out status); stale = false; }
            if (GUILayout.Button("Cancel / clear preview")) { proposal = null; status = "Preview cleared. No data changed."; stale = false; }
            if (proposal != null)
            {
                IRE3DEditorTheme.PanelHeading("Choose fields — nothing selected by default");
                if (stale) EditorGUILayout.HelpBox("Context changed. Refresh the preview before applying.", MessageType.Warning);
                foreach (var field in proposal.Fields)
                {
                    using (new EditorGUILayout.VerticalScope("GroupBox"))
                    {
                        using (new EditorGUI.DisabledScope(stale || !field.Different))
                            field.Selected = EditorGUILayout.ToggleLeft(ObjectNames.NicifyVariableName(field.Path) + (field.Different ? " — different" : " — equal"), field.Selected);
                        // Stacked labels stay readable in narrow windows; no editable preview values.
                        EditorGUILayout.LabelField("Source: " + field.SourceText, EditorStyles.wordWrappedLabel);
                        EditorGUILayout.LabelField("Destination: " + field.DestinationText, EditorStyles.wordWrappedLabel);
                    }
                }
                using (new EditorGUI.DisabledScope(stale || !proposal.Fields.Any(f => f.Selected) || EditorApplication.isPlayingOrWillChangePlaymode))
                    if (GUILayout.Button("Apply selected fields to destination"))
                    {
                        bool applied = proposal.Apply(out status);
                        if (applied) proposal = null; else stale = true;
                    }
            }
            if (!string.IsNullOrEmpty(status)) EditorGUILayout.HelpBox(status, MessageType.Info);
        }

        private static string Location(Component c) => EditorUtility.IsPersistent(c)
            ? AssetDatabase.GetAssetPath(c) + " (shared asset, read only)"
            : c.gameObject.scene.name + " / " + c.name + " (" + c.GetType().Name + ")";
    }
}
