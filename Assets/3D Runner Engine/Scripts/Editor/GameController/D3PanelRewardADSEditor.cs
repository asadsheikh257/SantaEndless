using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(D3PanelRewardADS))]
public class D3PanelRewardADSEditor : Editor
{
    D3PanelRewardADS MyTarget;
    D3GUIManager GameGui;

    private void OnEnable()
    {
        MyTarget = target as D3PanelRewardADS;

        D3GUIManager[] ObjectD3GUIManager = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Candidates<D3GUIManager>(target);

        if (ObjectD3GUIManager.Length == 1)
        {
            GameGui = ObjectD3GUIManager[0];
        }
        else
        {
            Debug.LogWarning("<b>ERROR</b> D3GUIManager Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.</b>");
        }
    }

    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Rewarded Ad Panel", "Reward choice buttons and presentation");
        EditorGUI.BeginChangeCheck();
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("Panel Reward ADS Editor", style);
        GUILayout.EndVertical();
        if (MyTarget)
        {
            GUILayout.Space(10f);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);
            GUILayout.Label("Config", style);
            GUILayout.Space(10f);
            MyTarget.m_Animator = EditorGUILayout.ObjectField("Animator: ", MyTarget.m_Animator, typeof(Animator), true) as Animator;
            GUILayout.Space(10f);
            MyTarget.RewardButton = EditorGUILayout.ObjectField("Reward Button: ", MyTarget.RewardButton, typeof(Button), true) as Button;
            GUILayout.Space(10f);
            MyTarget.TextReward = EditorGUILayout.ObjectField("Text Reward: ", MyTarget.TextReward, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
            GUILayout.Space(10f);
            MyTarget.ImgReward = EditorGUILayout.ObjectField("Img Reward: ", MyTarget.ImgReward, typeof(Image), true) as Image;
            GUILayout.Space(10f);
            GUILayout.EndVertical();

        }
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {
                if (GameGui)
                {


                }

            }

        }
    }

}
