using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using InfiniteRunnerEngine3D.EditorTools;

[CustomEditor(typeof(D3Building))]
public class D3BuildingEditor : Editor
{
    D3WorldCurver GameW;
    D3Building itemTarget;
    bool moreHelp;

    void OnEnable()
    {
        itemTarget = target as D3Building;
        var candidates = IRE3DEditorSafety.Candidates<D3WorldCurver>(target);
        if (candidates.Length == 1) GameW = candidates[0];
        Undo.undoRedoPerformed += RefreshGuides;
    }
    void OnDisable() { Undo.undoRedoPerformed -= RefreshGuides; }
    void RefreshGuides() { Repaint(); SceneView.RepaintAll(); }

    public override void OnInspectorGUI()
    {
        using var visual = IRE3DEditorTheme.BeginInspector(serializedObject, targets,
            "Building", "Placement guides and decoration", foldTools: true);
        bool previousChanged = GUI.changed;
        var current = IRE3DBuildingGuides.Mode(itemTarget);
        var next = (IRE3DBuildingGuideMode)EditorGUILayout.EnumPopup("Placement guides", current);
        if (next != current)
        {
            IRE3DBuildingGuides.SetMode(itemTarget, next);
            serializedObject.Update();
        }
        using (new EditorGUILayout.HorizontalScope())
        {
            var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(itemTarget.gameObject);
            if (string.IsNullOrEmpty(path) && EditorUtility.IsPersistent(itemTarget))
                path = AssetDatabase.GetAssetPath(itemTarget);
            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(path)))
                if (GUILayout.Button("Open Prefab")) AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(path));
            using (new EditorGUI.DisabledScope(!SceneView.lastActiveSceneView))
                if (GUILayout.Button("Frame Building"))
                {
                    var bounds = new Bounds(itemTarget.transform.position, Vector3.one);
                    var renderers = itemTarget.GetComponentsInChildren<Renderer>(true);
                    if (renderers.Length > 0) bounds = renderers[0].bounds;
                    foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                    SceneView.lastActiveSceneView.Frame(bounds, false);
                }
        }
        EditorGUILayout.LabelField("Keep the road area clear. Place buildings and decoration inside the side guides.", EditorStyles.wordWrappedLabel);
        using (new EditorGUI.DisabledScope(!GameW))
            if (GUILayout.Button(new GUIContent("Flatten Preview (Temporary)",
                "Affects global curvature. A World Curver may restore it on its next update.")))
            {
                Shader.SetGlobalVector(Shader.PropertyToID("_Curvature"), Vector3.zero);
                Shader.SetGlobalFloat(Shader.PropertyToID("_Distance"), 0);
            }
        moreHelp = EditorGUILayout.Foldout(moreHelp, "More Help", true);
        if (moreHelp)
        {
            EditorGUILayout.HelpBox("Gray Zone: Do not decorate, zone reserved for the road.\nGreen Zone: Buildings or Decoration, place your design here.\nAttention Editing the Asset with the curve is difficult, disable it and enable it when necessary", MessageType.None);
            EditorGUILayout.HelpBox("Outline and Transparent show guides while this Building is selected. Their display choice lasts for this Editor session. Original uses the existing solid gizmos; Off hides both. Choosing a mode explicitly updates ShowGizmo when needed, with Undo and prefab overrides. Opening this Inspector never changes it.\nGuides retain the original world-aligned dimensions and rotation condition; they do not change generation. Flatten Preview is global and temporary.", MessageType.None);
        }
        GUI.changed = previousChanged;
    }

    void OnSceneGUI()
    {
        if (!itemTarget || itemTarget.ShowGizmo || itemTarget.transform.rotation.y != 0) return;
        var mode = IRE3DBuildingGuides.Mode(itemTarget);
        if (mode != IRE3DBuildingGuideMode.Outline && mode != IRE3DBuildingGuideMode.Transparent) return;
        var p = itemTarget.transform.position;
        using (new Handles.DrawingScope(Matrix4x4.identity))
        {
            DrawZone(p + new Vector3(-3, 0, 0), new Vector3(6, .5f, 8), Color.gray, mode);
            DrawZone(p + new Vector3(13, 0, 0), new Vector3(26, .5f, 8), new Color(.25f, .8f, .4f), mode);
            DrawZone(p + new Vector3(-19, 0, 0), new Vector3(26, .5f, 8), new Color(.25f, .8f, .4f), mode);
            Handles.Label(p + new Vector3(-3, .3f, 4), "Road");
            Handles.Label(p + new Vector3(13, .3f, 4), "Decoration");
        }
    }
    static void DrawZone(Vector3 center, Vector3 size, Color color, IRE3DBuildingGuideMode mode)
    {
        Handles.color = color;
        Handles.DrawWireCube(center, size);
        if (mode != IRE3DBuildingGuideMode.Transparent) return;
        float x = size.x / 2, z = size.z / 2;
        var top = center + Vector3.up * (size.y / 2);
        Handles.color = new Color(color.r, color.g, color.b, .12f);
        Handles.DrawAAConvexPolygon(top + new Vector3(-x, 0, -z), top + new Vector3(-x, 0, z),
            top + new Vector3(x, 0, z), top + new Vector3(x, 0, -z));
    }
}

namespace InfiniteRunnerEngine3D.EditorTools
{
    internal enum IRE3DBuildingGuideMode { Off, Outline, Transparent, Original }

    // Transient Editor-only state: Undo restores the display choice without runtime fields.
    internal sealed class IRE3DBuildingGuideState : ScriptableObject
    {
        public IRE3DBuildingGuideMode mode;
    }

    internal static class IRE3DBuildingGuides
    {
        static readonly Dictionary<D3Building, IRE3DBuildingGuideState> States = new Dictionary<D3Building, IRE3DBuildingGuideState>();
        static IRE3DBuildingGuides()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Cleanup;
            EditorApplication.quitting += Cleanup;
        }
        internal static IRE3DBuildingGuideMode Mode(D3Building building)
        {
            if (building.ShowGizmo) return IRE3DBuildingGuideMode.Original;
            return States.TryGetValue(building, out var state) && state && state.mode != IRE3DBuildingGuideMode.Original
                ? state.mode : IRE3DBuildingGuideMode.Off;
        }
        internal static void SetMode(D3Building building, IRE3DBuildingGuideMode mode)
        {
            if (!building || mode == Mode(building)) return;
            if (!States.TryGetValue(building, out var state) || !state)
            {
                state = ScriptableObject.CreateInstance<IRE3DBuildingGuideState>();
                state.hideFlags = HideFlags.HideAndDontSave;
                state.mode = Mode(building);
                States[building] = state;
            }
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Change Building placement guides");
            Undo.RecordObjects(new Object[] { building, state }, "Change Building placement guides");
            state.mode = mode;
            bool original = mode == IRE3DBuildingGuideMode.Original;
            if (building.ShowGizmo != original)
            {
                building.ShowGizmo = original;
                IRE3DEditorSafety.Changed(building);
            }
            Undo.FlushUndoRecordObjects();
            Undo.CollapseUndoOperations(group);
            SceneView.RepaintAll();
        }
        static void Cleanup()
        {
            foreach (var state in States.Values) if (state) Object.DestroyImmediate(state);
            States.Clear();
        }
    }
}
