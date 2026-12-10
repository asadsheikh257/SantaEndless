using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(D3SoundManager))]
public class D3SoundManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Sound Manager", "Managed by the scene editors");
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUILayout.BeginVertical("GroupBox");
        GUILayout.Space(10f);

        GUILayout.Label("This Script is Controlled by Infinity Runner Engine.\nTo Edit Go to Unity Menu:\nDenvzla Estudio/3D Infinity Runner Engine/Welcome Window", EditorStyles.boldLabel);

        GUILayout.Space(10f);

        GUILayout.EndVertical();

    }
}
