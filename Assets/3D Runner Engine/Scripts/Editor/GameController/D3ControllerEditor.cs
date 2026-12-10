
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.VisualScripting;

[ExecuteInEditMode]
[CustomEditor(typeof(D3Controller))]
public class D3ControllerEditor : Editor
{
    private int ire3dTab;
    private static readonly string[] ire3dTabs = { "Movement", "Model & Animation", "Upgrades", "Detectors & Effects", "Hoverboards", "Advanced / Help" };
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView hoverboardLibraryView = new InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView();
    public Object instance;
    D3Controller itemTarget;
    public Object targetPref;

    SerializedObject TargetS;


    private void OnEnable()
    {
        itemTarget = target as D3Controller;
        if (itemTarget)
        {
            TargetS = new SerializedObject(itemTarget);


        }
    }

    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Character", "Movement, upgrades, detectors and boards");
        ire3dTab = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Tabs("D3Controller:" + target.GetEntityId(), ire3dTabs, ire3dTab);
        DrawProperties(ire3dTab);
    }

    // The character's normal Inspector is the sole configuration surface.
    internal void DrawProperties(int tab)
    {
        using var changes = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.TrackObjects("Edit character", itemTarget);
            var animationManager = itemTarget ? itemTarget.GetComponent<D3AnimationManager>() : null;
            if (tab == 1)
            {
                EditorGUILayout.HelpBox("The Animator must match this character's skeleton. Editing its reference does not change shared Avatars or animation controllers.", MessageType.None);
                if (animationManager)
                {
                    using var animationData = new SerializedObject(animationManager);
                    EditorGUILayout.PropertyField(animationData.FindProperty("m_Animator"));
                    if (animationData.ApplyModifiedProperties()) InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(animationManager);
                    if (GUILayout.Button("Open Animator in Inspector") && animationManager.m_Animator) Selection.activeObject = animationManager.m_Animator;
                    if (animationManager.m_Animator)
                    {
                        var animator = animationManager.m_Animator;
                        bool local = animator.transform.IsChildOf(itemTarget.transform);
                        using (new EditorGUI.DisabledScope(!local))
                        using (var animatorData = new SerializedObject(animator))
                        {
                            EditorGUILayout.PropertyField(animatorData.FindProperty("m_Controller"));
                            EditorGUILayout.PropertyField(animatorData.FindProperty("m_Avatar"));
                            if (animatorData.ApplyModifiedProperties()) InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(animator);
                        }
                        if (!local) EditorGUILayout.HelpBox("Shared Animator: read-only. Choose an Animator belonging to this character.", MessageType.Info);
                    }
                }
            if (animationManager && !animationManager.m_Animator)
            {
                EditorGUILayout.HelpBox("Animator is not assigned. Configure it explicitly; selecting this character never adds components.", MessageType.Info);
                if (itemTarget.GetComponents<Animator>().Length > 1)
                    EditorGUILayout.HelpBox("Multiple Animators found. Assign the intended Animator explicitly on the animation component.", MessageType.Warning);
                if (itemTarget.GetComponents<Animator>().Length <= 1 && GUILayout.Button("Configure Animator"))
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Apply("Configure Animator", animationManager, () =>
                    {
                        var animator = itemTarget.GetComponent<Animator>();
                        if (!animator) animator = Undo.AddComponent<Animator>(itemTarget.gameObject);
                        animationManager.m_Animator = animator;
                    });
            }
            }
            EditorGUI.BeginChangeCheck();
            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            if (itemTarget)
            {
                if (tab == 0)
                {
                GUILayout.Space(10f);
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("Movement", style);
                EditorGUILayout.TextArea("Initial speed, gravity and jump distance", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);
                itemTarget.speedMove = EditorGUILayout.FloatField("Speed Move: ", itemTarget.speedMove);


                GUILayout.Space(10f);
                itemTarget.gravity = EditorGUILayout.FloatField("Gravity: ", itemTarget.gravity);

                GUILayout.Space(10f);
                itemTarget.jumpValue = EditorGUILayout.FloatField("JumpValue: ", itemTarget.jumpValue);

                GUILayout.Space(10f);
                GUILayout.EndVertical();
                }
                if (tab == 2)
                {
                GUILayout.Space(10f);
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("Statistics", style);
                EditorGUILayout.TextArea("Add Time to items", GUI.skin.GetStyle("HelpBox"));


                GUILayout.Space(10f);
                itemTarget.InitialPriceSprintTime = EditorGUILayout.IntField("Initial Price Sprint Time: ", itemTarget.InitialPriceSprintTime);
                GUILayout.Space(10f);
                itemTarget.AddSprintTime = EditorGUILayout.FloatField("Initial Add Sprint Time: ", itemTarget.AddSprintTime);
                GUILayout.Space(10f);
                itemTarget.AddSprintTimeMax = EditorGUILayout.FloatField("Max Add Sprint Time: ", itemTarget.AddSprintTimeMax);


                GUILayout.Space(10f);
                itemTarget.InitialPriceSpecialTime = EditorGUILayout.IntField("Initial Price Special Time: ", itemTarget.InitialPriceSpecialTime);
                GUILayout.Space(10f);
                itemTarget.AddSpecialTime = EditorGUILayout.FloatField("Initial Add Special Time: ", itemTarget.AddSpecialTime);
                GUILayout.Space(10f);
                itemTarget.AddSpecialTimeMax = EditorGUILayout.FloatField("Max Add Special Time: ", itemTarget.AddSpecialTimeMax);

                GUILayout.Space(10f);
                itemTarget.InitialPriceMultiplyTime = EditorGUILayout.IntField("Initial Price Multiply Time: ", itemTarget.InitialPriceMultiplyTime);
                GUILayout.Space(10f);
                itemTarget.AddMultiplyTime = EditorGUILayout.FloatField("Initial Add Multiply Time: ", itemTarget.AddMultiplyTime);
                GUILayout.Space(10f);
                itemTarget.AddMultiplyTimeMax = EditorGUILayout.FloatField("Max Add Multiply Time: ", itemTarget.AddMultiplyTimeMax);


                GUILayout.Space(10f);
                itemTarget.InitialPriceMagnetTime = EditorGUILayout.IntField("Initial Price Magnet Time: ", itemTarget.InitialPriceMagnetTime);
                GUILayout.Space(10f);
                itemTarget.AddMagnetTime = EditorGUILayout.FloatField("Initial Add Magnet Time: ", itemTarget.AddMagnetTime);
                GUILayout.Space(10f);
                itemTarget.AddMagnetTimeMax = EditorGUILayout.FloatField("Max Add Magnet Time: ", itemTarget.AddMagnetTimeMax);


                GUILayout.Space(10f);
                itemTarget.InitialPriceShieldTime = EditorGUILayout.IntField("Initial Price Shield Time: ", itemTarget.InitialPriceShieldTime);
                GUILayout.Space(10f);
                itemTarget.AddShieldTime = EditorGUILayout.FloatField("Initial Add Shield Time: ", itemTarget.AddShieldTime);
                GUILayout.Space(10f);
                itemTarget.AddShieldTimeMax = EditorGUILayout.FloatField("Max Add Shield Time: ", itemTarget.AddShieldTimeMax);


                GUILayout.Space(10f);
                GUILayout.EndVertical();
                }
                if (tab == 3)
                {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("(Optional)Immortality Effect (Shield)", style);
                EditorGUILayout.TextArea("adds a shield to protect the player when starting the game or resetting", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);
                itemTarget.useImmortalityOnInit = GUILayout.Toggle(itemTarget.useImmortalityOnInit, " Use Shield");

                if (itemTarget.useImmortalityOnInit)
                {
                    GUILayout.Space(10f);
                    itemTarget.ImmortalityTimeWhenRevived = EditorGUILayout.FloatField("Time Duration: ", itemTarget.ImmortalityTimeWhenRevived);
                    GUILayout.Space(10f);
                    EditorGUILayout.TextArea("It is recommended to add the shield effect to the character's spine, review the example characters", GUI.skin.GetStyle("HelpBox"));

                    itemTarget.ImmortalityEffect = EditorGUILayout.ObjectField("Effect: ", itemTarget.ImmortalityEffect, typeof(GameObject), true) as GameObject;

                    GUILayout.Space(10f);

                }
                else
                {
                    EditorGUILayout.HelpBox("Initial shield is disabled. Its duration and effect reference are preserved for later use.", MessageType.None);
                    if (itemTarget.ImmortalityTimeWhenRevived != 0 && GUILayout.Button("Set disabled initial shield duration to 0"))
                        itemTarget.ImmortalityTimeWhenRevived = 0;
                }
                GUILayout.Space(10f);
                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("Magnet Detector Collider", style);
                EditorGUILayout.TextArea("Used to detect coins (Required)", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);

                if (itemTarget.magnetCollider != null)
                {
                    itemTarget.magnetCollider = EditorGUILayout.ObjectField("Magnet Detect: ", itemTarget.magnetCollider, typeof(GameObject), true) as GameObject;

                    GUILayout.Space(10f);
                    EditorGUILayout.TextArea("It is recommended to add the Magnet item to the character's right hand, please review the example characters for more information.", GUI.skin.GetStyle("HelpBox"));

                    var magnet = itemTarget.magnetCollider ? itemTarget.magnetCollider.GetComponent<D3Magnet>() : null;
                    if (magnet)
                    {
                        using var sharedGuard = new EditorGUI.DisabledScope(!magnet.transform.IsChildOf(itemTarget.transform));
                        using var magnetData = new SerializedObject(magnet);
                        EditorGUILayout.PropertyField(magnetData.FindProperty("ObjectMagnet"), new GUIContent("Visual Object (Magnet): "));
                        if (magnetData.ApplyModifiedProperties()) InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(magnet);
                    }
                    else EditorGUILayout.HelpBox("Assign a Magnet Detect object containing D3Magnet. No component is added automatically.", MessageType.Warning);

                }
                if (itemTarget.magnetCollider == null)
                {
                    GUILayout.Space(10f);
                    if (GUILayout.Button("Magnet Detect not found, Click to add"))
                    {
                        //instantiate ui canvas
                        GameObject ASS = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("MagnetCollision", target);
                        //rename it
                        ASS.name = "MagnetCollision";
                        ASS.transform.position = new Vector3(0f, 0f, 0f);
                        ASS.transform.SetParent(itemTarget.gameObject.transform);

                        itemTarget.magnetCollider = ASS;

                        Debug.Log("Magnet Detect Created!");
                    }


                }

                GUILayout.Space(10f);
                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("Coin Detector Collider", style);
                EditorGUILayout.TextArea("Used to detect coins (Required)", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);

                if (itemTarget.coinRotate != null)
                {
                    itemTarget.coinRotate = EditorGUILayout.ObjectField("Coin Detect: ", itemTarget.coinRotate, typeof(D3CoinRotation), true) as D3CoinRotation;
                }
                if (itemTarget.coinRotate == null)
                {
                    GUILayout.Space(10f);
                    if (GUILayout.Button("Coin Detect not found, Click to add"))
                    {
                        //instantiate ui canvas
                        GameObject ASS = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("Get_Item_For_Delete", target);
                        //rename it
                        ASS.name = "Get_Item_For_Delete";
                        ASS.transform.position = new Vector3(0f, 0f, 0f);
                        ASS.transform.SetParent(itemTarget.gameObject.transform);

                        itemTarget.coinRotate = ASS.GetComponent<D3CoinRotation>();

                        Debug.Log("Coin Detect Created!");
                    }

                }

                GUILayout.Space(10f);
                GUILayout.EndVertical();


                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("HoverBike", style);
                EditorGUILayout.HelpBox("Sprint visual: HoverBike and Effect Hover are separate from the purchased HoverBoardList. Assign existing objects on this character; opening this section does not create or activate equipment.", MessageType.None);
                EditorGUILayout.TextArea("Object Visual to activate/deactivate", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);
                itemTarget.HoverBike = EditorGUILayout.ObjectField("HoverBike: ", itemTarget.HoverBike, typeof(GameObject), true) as GameObject;

                GUILayout.Space(10f);
                itemTarget.EffectHover = EditorGUILayout.ObjectField("Effect Hover: ", itemTarget.EffectHover, typeof(ParticleSystem), true) as ParticleSystem;

                GUILayout.Space(10f);
                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("Special Item", style);
                EditorGUILayout.TextArea("Object Visual to activate/deactivate", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);
                itemTarget.SpecialItem = EditorGUILayout.ObjectField("SpecialItem: ", itemTarget.SpecialItem, typeof(GameObject), true) as GameObject;

                GUILayout.Space(10f);
                GUILayout.EndVertical();
                }
                if (tab == 4)
                {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);
                GUILayout.Label("HoverBoard Position List", style);
                EditorGUILayout.TextArea("Object Visual to activate/deactivate", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);
                itemTarget.HoverBoardPositionList = EditorGUILayout.ObjectField("HoverBoardPositionList: ", itemTarget.HoverBoardPositionList, typeof(GameObject), true) as GameObject;


                GUILayout.Space(10f);

            TargetS.Update();

            Rect myRect2 = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(myRect2, "Drag and drop HoverBoard Prefab \n into this box!");

            if (myRect2.Contains(Event.current.mousePosition))
            {
                if (Event.current.type == EventType.DragUpdated)
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    Event.current.Use();
                }
                else if (Event.current.type == EventType.DragPerform)
                {
                    for (int i = 0; i < DragAndDrop.objectReferences.Length; i++)
                    {

                        GameObject AddGO = DragAndDrop.objectReferences[i] as GameObject;

                        if (AddGO)
                        {
                            itemTarget.HoverBoardList.Add(AddGO);
                            TargetS.ApplyModifiedProperties();
                            if (!Application.isPlaying)
                            {



                            }
                        }
                        else
                        {
                            Debug.Log("Invalid HoverBoard Prefab");
                        }

                    }
                    Event.current.Use();
                }
            }

            bool originalHoverboards = hoverboardLibraryView.Draw(itemTarget, itemTarget.HoverBoardList, false, Repaint, false);
            if (itemTarget.HoverBoardList.Count > 0)
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Remove Last HoverBoard Prefab"))
                {
                    itemTarget.HoverBoardList.RemoveAt(itemTarget.HoverBoardList.Count - 1);

                }
                GUILayout.Space(10);
                GUILayout.Label("Total items added: " + itemTarget.HoverBoardList.Count);
                if (originalHoverboards) for (int i = 0; i < itemTarget.HoverBoardList.Count; i++)
                {
                    if (itemTarget.HoverBoardList[i] != null)
                    {
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginCard();
                        GUILayout.Space(5f);
                        GUILayout.Label("ID For Shop Manager:  " + i, EditorStyles.boldLabel);
                        EditorGUILayout.TextArea("This is the ID Code that you must use in the shop administrator tab in the main scene.", GUI.skin.GetStyle("HelpBox"));
                        GUILayout.Space(5f);
                        itemTarget.HoverBoardList[i] = EditorGUILayout.ObjectField("HoverBoard Prefab: ", itemTarget.HoverBoardList[i], typeof(GameObject), true) as GameObject;
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ObjectPreview(itemTarget.HoverBoardList[i], 124f, Repaint);
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.EndCard();
                    }
                }

                if (GUILayout.Button("Remove Last HoverBoard Prefab"))
                {
                    itemTarget.HoverBoardList.RemoveAt(itemTarget.HoverBoardList.Count - 1);

                }
            }

                TargetS.ApplyModifiedProperties();

                GUILayout.Space(10f);
                GUILayout.EndVertical();
                }
                if (tab == 5)
                {
                    EditorGUILayout.LabelField("Saved-upgrade key: " + itemTarget.gameObject.name, EditorStyles.wordWrappedLabel);
                    EditorGUILayout.HelpBox("Keep existing character object names and library order unchanged: saved upgrades use the GameObject name and Shop uses the library index. Movement speed is replaced by Game Attributes when gameplay starts. Detector and equipment references belong to this character; changes never apply themselves to a shared prefab.", MessageType.Info);
                }
            }
            if (EditorGUI.EndChangeCheck())
            {
                if (!Application.isPlaying)
                {



                }

            }
    }
}

#endif

