using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(D3LevelSystemManager))]
public class D3LevelSystemManagerEditor : Editor
{
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLevelReadView overview = new InfiniteRunnerEngine3D.EditorTools.IRE3DLevelReadView();
    private bool showOverview;
    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Level System Manager", "Managed by the title scene editor");
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };

        GUILayout.BeginVertical("GroupBox");
        GUILayout.Space(10f);

        GUILayout.Label("This Script is Controlled by Infinity Runner Engine.\nTo Edit Go to Unity Menu:\nDenvzla Estudio/3D Infinity Runner Engine/Welcome Window", EditorStyles.boldLabel);

        GUILayout.Space(10f);

        GUILayout.EndVertical();
        bool changed = GUI.changed;
        showOverview = EditorGUILayout.Toggle("Read-only compact overview", showOverview);
        GUI.changed = changed;
        if (showOverview) overview.Draw(target as D3LevelSystemManager);


    }
}
