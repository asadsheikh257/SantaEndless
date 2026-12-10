using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(D3RunnerShopScene))]

public class D3RunnerShopSceneEditor : Editor
{

    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Shop Scene", "Managed by the title and shop editor");
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
    }

}
