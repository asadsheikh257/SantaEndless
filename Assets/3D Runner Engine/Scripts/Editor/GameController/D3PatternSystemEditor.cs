using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(D3PatternSystem))]
public class D3PatternSystemEditor : Editor
{
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView resources = new InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView(1);
    private int library;
    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Pattern System", "Managed by the pattern editor window");
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUILayout.BeginVertical("GroupBox");
        GUILayout.Space(10f);

        GUILayout.Label("This Script is Controlled by Infinity Runner Engine.\nTo Edit Go to Unity Menu:\nDenvzla Estudio/3D Infinity Runner Engine/Welcome Window", EditorStyles.boldLabel);

        GUILayout.Space(10f);

        GUILayout.EndVertical();
        var pattern = target as D3PatternSystem;
        InfiniteRunnerEngine3D.EditorTools.IRE3DPatternNavigation.Draw(pattern);
        bool changed = GUI.changed;
        library = EditorGUILayout.Popup("Resource library", library, new[] { "Items", "Buildings", "Instantiated items" });
        GUI.changed = changed;
        if (pattern) resources.Draw(pattern, library == 0 ? pattern.item_Pref : library == 1 ? pattern.building_Pref : pattern.ObjectToInstantiateObject, library != 1, Repaint);


    }
}
