using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[CustomEditor(typeof(D3EnemyController))]
public class D3EnemyEditor : Editor
{
    public Object instance;
    D3EnemyController itemTarget;
    public Object targetPref;



    private void OnEnable()
    {
        itemTarget = target as D3EnemyController;
      
    }

    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Enemy", "Follower distance, damage and audio");
        EditorGUI.BeginChangeCheck();
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("Enemy Editor", style);
        GUILayout.EndVertical();
        if (itemTarget)
        {
            GUILayout.Space(10f);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);
            GUILayout.Label("Basic", style);
            EditorGUILayout.TextArea("Initial speed, gravity and jump distance", GUI.skin.GetStyle("HelpBox"));

            itemTarget.decreaseLife = EditorGUILayout.IntField("Decrease Life Player: ", itemTarget.decreaseLife);
            GUILayout.Space(10f);

            itemTarget.DistanceEnemy = EditorGUILayout.FloatField("Player distance: ", itemTarget.DistanceEnemy);

            GUILayout.Space(10f);
            EditorGUILayout.HelpBox("Clean running lets the officer fall behind, recover and make another approach. Three unresolved mistakes at close range can arm the existing arrest.", MessageType.None);

            GUILayout.Space(10f);

            itemTarget.FirsHitPlayerDistanceEnemy = EditorGUILayout.FloatField("Player's First Collision (Distance): ", itemTarget.FirsHitPlayerDistanceEnemy);

            GUILayout.Space(10f);

            itemTarget.SecondHitPlayerDistanceEnemy = EditorGUILayout.FloatField("Player's Second Collision (Distance): ", itemTarget.SecondHitPlayerDistanceEnemy);

            GUILayout.Space(10f);

            itemTarget.ThirdHitPlayerDistanceEnemy = EditorGUILayout.FloatField("Player's Third Collision (Distance): ", itemTarget.ThirdHitPlayerDistanceEnemy);

            GUILayout.Space(10f);

            itemTarget.PosEnemyWhenArrestPlayer = EditorGUILayout.Vector3Field("Pos Enemy When Arrest Player: ", itemTarget.PosEnemyWhenArrestPlayer);


            GUILayout.Space(10f);
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

            GUILayout.Space(10f);
            GUILayout.Label("Pursuit pace", style);
            EditorGUILayout.HelpBox("Approach and retreat rates are relative to the runner's actual forward speed.", MessageType.None);
            itemTarget.NearSeconds = Mathf.Max(.5f, EditorGUILayout.FloatField("Near duration (s)", itemTarget.NearSeconds));
            itemTarget.RegroupSeconds = Mathf.Max(1f, EditorGUILayout.FloatField("Regroup duration (s)", itemTarget.RegroupSeconds));
            itemTarget.RetreatRate = Mathf.Max(.2f, EditorGUILayout.FloatField("Retreat rate (m/s)", itemTarget.RetreatRate));
            itemTarget.SurgeRate = Mathf.Max(.5f, EditorGUILayout.FloatField("Approach rate (m/s)", itemTarget.SurgeRate));
            if (Application.isPlaying)
            {
                EditorGUILayout.LabelField("Phase", itemTarget.Phase.ToString());
                EditorGUILayout.LabelField("Gap / speed", $"{itemTarget.CurrentGap:F2} m / {itemTarget.ForwardSpeed:F2} m/s");
            }
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);
            GUILayout.Label("Audio", style);
            EditorGUILayout.HelpBox("Follower feedback: Far Police is the distance-related sound; ArrestPlayer is the capture sound. Assigning or previewing a clip does not run the follower or start an arrest.", MessageType.None);

            GUILayout.Space(10f);
            itemTarget.FarPolice = EditorGUILayout.ObjectField("Sound: Far Police: ", itemTarget.FarPolice, typeof(AudioClip), true) as AudioClip;
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(itemTarget.FarPolice);
            GUILayout.Space(10f);

            itemTarget.ArrestPlayer = EditorGUILayout.ObjectField("Sound: ArrestPlayer: ", itemTarget.ArrestPlayer, typeof(AudioClip), true) as AudioClip;
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(itemTarget.ArrestPlayer);
            GUILayout.Space(10f);


            GUILayout.Space(10f);
            GUILayout.EndVertical();

           


        }
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(itemTarget);
                PrefabUtility.RecordPrefabInstancePropertyModifications(itemTarget);



            }

        }
    }
}
