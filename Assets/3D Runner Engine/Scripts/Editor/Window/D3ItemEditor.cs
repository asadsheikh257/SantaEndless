using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using static D3Item;

[CustomEditor(typeof(D3Item))]
public class D3ItemEditor : Editor {
	
	public Object instance;
	D3Item itemTarget;
	public Object targetPref;


    private void OnEnable()
    {
        itemTarget = target as D3Item; 
    }


	public override void OnInspectorGUI ()
	{
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Item", "Gameplay type, dimensions, effects and feedback");
        EditorGUI.BeginChangeCheck();
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("Item Editor", style);
        GUILayout.EndVertical();
        if (itemTarget)
        {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            itemTarget.distanceZ = EditorGUILayout.FloatField("Size Object: ", itemTarget.distanceZ);
            EditorGUILayout.TextArea("Please adjust until the purple gizmo takes up the entire size of the item.", GUI.skin.GetStyle("HelpBox"));
            GUILayout.Space(10f);

            itemTarget.colorPattern = EditorGUILayout.ColorField("Color in Pattern and Gizmo", itemTarget.colorPattern);


            GUILayout.Space(10f);
            itemTarget.ShowGizmo = GUILayout.Toggle(itemTarget.ShowGizmo, "Show Gizmo");
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);

			itemTarget.typeItem = (TypeItem)EditorGUILayout.EnumPopup("Type Item: ", itemTarget.typeItem);
            GUILayout.EndVertical();


            GUILayout.Space(10f);

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Label("Config", style);
            EditorGUILayout.HelpBox("Only settings used by the selected Type Item are shown below; other stored values are preserved. Jump uses duration directly. Sprint, Magnet, Shield and Special add the corresponding character bonus; Multiply uses duration directly and adds its bonus to the multiplier value. This inspector never loads a saved character to calculate a preview.", MessageType.None);

            if (itemTarget.typeItem == TypeItem.Coin)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("Add money if item = coin", GUI.skin.GetStyle("HelpBox"));
                itemTarget.scoreAdd = EditorGUILayout.FloatField("Score Add: ", itemTarget.scoreAdd);
            }

            if (itemTarget.typeItem == TypeItem.Obstacle || itemTarget.typeItem == TypeItem.Obstacle_Roll || itemTarget.typeItem == TypeItem.Moving_Obstacle)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("decrease life if item = obstacle", GUI.skin.GetStyle("HelpBox"));
                itemTarget.decreaseLife = EditorGUILayout.IntField("Decrease Life: ", itemTarget.decreaseLife);

            }

            if (itemTarget.typeItem == TypeItem.Moving_Obstacle)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("Speed move for moving obstacle", GUI.skin.GetStyle("HelpBox"));
                itemTarget.speedMove = EditorGUILayout.FloatField("Speed Move: ", itemTarget.speedMove);

            }

            if (itemTarget.typeItem == TypeItem.ItemSprint )
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("effect value Max to add (20)", GUI.skin.GetStyle("HelpBox"));
                itemTarget.itemEffectValue = EditorGUILayout.FloatField("Speed Effect Value: ", itemTarget.itemEffectValue);

            }
            if (itemTarget.typeItem == TypeItem.ItemSpecial)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("effect value Max to add (20)", GUI.skin.GetStyle("HelpBox"));
                itemTarget.itemEffectValue = EditorGUILayout.FloatField("Speed Effect Value: ", itemTarget.itemEffectValue);
               

            }

            if (itemTarget.typeItem == TypeItem.ItemMultiply)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("effect value Max to add (20)", GUI.skin.GetStyle("HelpBox"));
                itemTarget.itemEffectValue = EditorGUILayout.FloatField("Multiply Coin Value: ", itemTarget.itemEffectValue);
                
            }
            if (itemTarget.itemEffectValue > 20)
            {
                EditorGUILayout.HelpBox("The recommended maximum effect value is 20.", MessageType.Warning);
                if (GUILayout.Button("Set recommended maximum (20)"))
                    itemTarget.itemEffectValue = 20;
            }

            if (itemTarget.typeItem == TypeItem.ItemSprint || itemTarget.typeItem == TypeItem.ItemMultiply || itemTarget.typeItem == TypeItem.ItemJump || itemTarget.typeItem == TypeItem.ItemShield || itemTarget.typeItem == TypeItem.ItemMagnet || itemTarget.typeItem == TypeItem.ItemSpecial)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("duration item", GUI.skin.GetStyle("HelpBox"));
                itemTarget.duration = EditorGUILayout.FloatField("Duration: ", itemTarget.duration);

            }

            if (itemTarget.typeItem == TypeItem.ItemSprint || itemTarget.typeItem == TypeItem.ItemMultiply || itemTarget.typeItem == TypeItem.ItemJump || itemTarget.typeItem == TypeItem.ItemShield || itemTarget.typeItem == TypeItem.ItemMagnet || itemTarget.typeItem == TypeItem.Coin || itemTarget.typeItem == TypeItem.ItemSpecial)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("rotate item// first add script D3 Item Rotate", GUI.skin.GetStyle("HelpBox"));
                itemTarget.itemRotate = EditorGUILayout.ObjectField("Item Rotate: ", itemTarget.itemRotate, typeof(D3ItemCoinRotate), true) as D3ItemCoinRotate;

            }


            GUILayout.Space(10f);
            EditorGUILayout.TextArea("effect when hit item", GUI.skin.GetStyle("HelpBox"));
            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Impact / collection feedback");
            itemTarget.effectHit = EditorGUILayout.ObjectField("Effect Hit: ", itemTarget.effectHit, typeof(GameObject), true) as GameObject;
            EditorGUILayout.HelpBox("Effect Hit is a resource reference used by the item's existing feedback logic. Changing this field changes only this item, not the effect asset. Use the Object field to locate the assigned resource.", MessageType.None);

            if (itemTarget.typeItem == TypeItem.Moving_Obstacle)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("Lights and sound with proximity to the player", GUI.skin.GetStyle("HelpBox"));
                InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Moving obstacle proximity feedback");
                itemTarget.listLights = EditorGUILayout.ObjectField("Lightst: ", itemTarget.listLights, typeof(GameObject), true) as GameObject;
                GUILayout.Space(10f);
                itemTarget.audioHorn = EditorGUILayout.ObjectField("Audio: ", itemTarget.audioHorn, typeof(AudioClip), true) as AudioClip;
                InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(itemTarget.audioHorn);
                GUILayout.Space(10f);
                itemTarget.percentPlay = EditorGUILayout.IntField("Percent Play: ", itemTarget.percentPlay);
                GUILayout.Space(10f);
            }

            GUILayout.EndVertical();


        }
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {



            }

        }

        // Keep the Setting Item entry point without replacing or saving the user's scene.
        var prefabPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(itemTarget.gameObject);
        if (string.IsNullOrEmpty(prefabPath) && EditorUtility.IsPersistent(itemTarget))
            prefabPath = AssetDatabase.GetAssetPath(itemTarget);
        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(prefabPath)))
            if (GUILayout.Button(itemTarget.isEditing ? "Apply" : "Setting Item"))
                AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
        EditorGUILayout.HelpBox("Setting Item opens the existing prefab for editing. Save explicitly in Prefab Mode; the current scene is not replaced or saved. For scene-only items, edit the instance here.", MessageType.Info);
        if (GUILayout.Button("Compare selected configuration settings"))
            InfiniteRunnerEngine3D.EditorTools.IRE3DSettingsComparisonWindow.OpenFor(itemTarget);
    }
}
