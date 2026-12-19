using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static D3SoundManager;
using static D3ADSRandomReward;
using System.ComponentModel;




using UnityEngine.Advertisements;


[CustomEditor(typeof(D3RunnerGame))]
[ExecuteInEditMode]
public class D3GameEditor : Editor
{
    static T DraggedComponent<T>(Object candidate) where T : UnityEngine.Component
    {
        if (candidate is GameObject gameObject) return gameObject.GetComponent<T>();
        if (candidate is UnityEngine.Component component) return component.GetComponent<T>();
        return null;
    }
    private bool ire3dAddExisting;
    private D3Controller ire3dExistingCharacter;
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView itemLibraryView = new InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView();
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView buildingLibraryView = new InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView();
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView instanceLibraryView = new InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView();
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView characterLibraryView = new InfiniteRunnerEngine3D.EditorTools.IRE3DLibraryView();

    Vector2 scrollPos, scrollPos2, scrollPos3, scrollPos4, scrollPos5, scrollPos6, scrollPos7, scrollPos8, scrollPos9, scrollPos10, AdsScrollPos;
    SerializedObject GameGuiSe, GameSS, GamePSS,GameCS, SerializedADSManager;

    private string[] m_tabs = { "Game Manager", "Curved World", "Main Camera", "Audio Manager", "Level System", "Obstacles", "Enemy Follower", "Buildings", "Collectables", "Pattern System",  "UI Manager", "ADS Manager", "Instantiate Object InGame", "Input And Touch Controller", "Contact" };
    private int m_tabsSelected = -1;
    D3RunnerGame GameM;
    D3GameController Gamec;
    D3WorldCurver GameW;
    D3GameAttribute GameA;
    D3CameraFollow GameCamera;
    D3SetFPS GameFPS;
    D3GUIManager GameGui;
    D3SoundManager GameS;
    D3PatternSystem GamePS;
    D3ADSManager AdsManager;
    D3RewardWindow RewardWindow;
    D3PanelRewardADS PanelReward;
    int selected = 0;

   
    int CurvatureID;
    int DistanceID;

    string[] options = new string[]
    {
      "None","InGame Window", "Pause Window", "GameOver Window", "WinGame Window", "Settings Window", "Best Score Window", "Hero Window","Reward Window"
    };

    T GetFirstOrLog<T>(string missingMsgBoldTag) where T : UnityEngine.Component
    {
        var arr = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.ResolvedCandidates<T>(target);
        if (arr != null && arr.Length == 1) return arr[0];
        
        Debug.LogWarning($"<b>ERROR</b> {missingMsgBoldTag}");
        return null;
    }

    static void DirtyIfNotPlaying()
    {
        // The shared change scope marks only objects whose serialized data changed.
    }

    static void HelpInfo(string text) => EditorGUILayout.HelpBox(text, MessageType.Info);

    // Helpers de UI
    static void BeginSection(string title = null)
    {
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (!string.IsNullOrEmpty(title))
            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading(title);
    }

    static void EndSection() => GUILayout.EndVertical();

    void OnEnable()
    {
        DisposeContext();
        RewardWindow = null;
        PanelReward = null;
        EditorApplication.hierarchyChanged -= RefreshEditorContext;
        EditorApplication.hierarchyChanged += RefreshEditorContext;
        GameM = target as D3RunnerGame;
        if (!GameM) return;

        Gamec = GetFirstOrLog<D3GameController>("D3GameController Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        if (Gamec) GameCS = new SerializedObject(Gamec);

        GameA = GetFirstOrLog<D3GameAttribute>("D3GameAttribute Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        GameCamera = GetFirstOrLog<D3CameraFollow>("D3CameraFollow Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        GameFPS = GetFirstOrLog<D3SetFPS>("D3SetFPS Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");

        GameGui = GetFirstOrLog<D3GUIManager>("D3GUIManager Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        if (GameGui)
        {
            GameGuiSe = new SerializedObject(GameGui);

            if (GameGui.RewardWindow)
            {
                RewardWindow = GameGui.RewardWindow.GetComponent<D3RewardWindow>();
                if (!RewardWindow)
                    Debug.LogWarning("<b>ERROR</b> D3RewardWindow Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.</b>");
            }

            if (GameGui.PanelRandomReward)
            {
                PanelReward = GameGui.PanelRandomReward.GetComponent<D3PanelRewardADS>();
                if (!PanelReward)
                    Debug.LogWarning("<b>ERROR</b> D3PanelRewardADS Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.</b>");
            }
        }

        GameS = GetFirstOrLog<D3SoundManager>("D3SoundManager Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        if (GameS) GameSS = new SerializedObject(GameS);

        GamePS = GetFirstOrLog<D3PatternSystem>("D3PatternSystem Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        if (GamePS) GamePSS = new SerializedObject(GamePS);

        GameW = GetFirstOrLog<D3WorldCurver>("D3WorldCurver Script not found in the scene, it is recommended to delete the scene and create a new one or review the demo scene and compare the objects.");
        if (GameW)
        {
            CurvatureID = Shader.PropertyToID("_Curvature");
            DistanceID = Shader.PropertyToID("_Distance");
        }

        AdsManager = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Unique<D3ADSManager>(target);
        if (AdsManager) SerializedADSManager = new SerializedObject(AdsManager);
        else Debug.LogWarning("<b>ERROR</b> ADS manager is not installed in this scene, click on the ADS manager tab of 3DRunnerEditor for more information.</b>");
    }

    private void RefreshEditorContext() { if (target) { OnEnable(); Repaint(); } }
    private void DisposeContext()
    {
        GameGuiSe?.Dispose(); GameGuiSe = null;
        GameSS?.Dispose(); GameSS = null;
        GamePSS?.Dispose(); GamePSS = null;
        GameCS?.Dispose(); GameCS = null;
        SerializedADSManager?.Dispose(); SerializedADSManager = null;
    }
    private void OnDisable() { EditorApplication.hierarchyChanged -= RefreshEditorContext; DisposeContext(); }

    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Game Scene Editor", "Complete runner scene configuration");
        if (InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.DrawManagerContext(target)) OnEnable();
        RewardWindow = GameGui && GameGui.RewardWindow ? GameGui.RewardWindow.GetComponent<D3RewardWindow>() : null;
        PanelReward = GameGui && GameGui.PanelRandomReward ? GameGui.PanelRandomReward.GetComponent<D3PanelRewardADS>() : null;
        using var ire3dChanges = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.TrackObjects(
            "Edit Game Scene", Gamec, GameA, GameW, GameCamera, GameFPS, GameGui, GameS, GamePS, AdsManager, RewardWindow, PanelReward);
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        if (GameM)
        {
            GUILayout.Space(10f);
            if (GUILayout.Button("Online Manual"))
            {
                Application.OpenURL("https://denvzla-estudio.gitbook.io/infinite-runner-engine-3d/");
            }

            if (!GameGui)
            {
                Color defaultColor = GUI.color;
                GUI.color = Color.red;
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUI.color = defaultColor;
                if (GUILayout.Button("UI manager not found, Click to add"))
                {
                    //instantiate ui canvas
                    GameObject ASS = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("Game/GUI_Manager", target);
                    //rename it
                    ASS.name = "UI Manager";
                    ASS.transform.position = new Vector3(0f, 0f, 0f);
                    ASS.transform.SetParent(GameM.gameObject.transform);
                    EditorGUIUtility.PingObject(ASS);
                    Selection.activeGameObject = ASS.gameObject;
                    if (SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.FrameSelected();

                    Debug.Log("UI Manager Prefabs Created!");
                }
                GUILayout.EndVertical();
            }

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            
            GUILayout.Label("Game Scene Editor", style);
            GUILayout.EndVertical();
            GUILayout.Space(10f);
            EditorGUILayout.TextArea("To play without error, do it from the main scene, the assets must be loaded first.", GUI.skin.GetStyle("HelpBox"));

            RunnerGameEditor();
        }
    }
    void RunnerGameEditor()
    {
        EditorGUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        m_tabsSelected = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Tabs("GameScene", m_tabs, m_tabsSelected);
        EditorGUILayout.EndVertical();
        if (m_tabsSelected >= 0 && m_tabsSelected < m_tabs.Length)
        {
            switch (m_tabs[m_tabsSelected])
            {
                case "Game Manager":
                    GameManager();
                    break;
                case "Curved World":
                    CurvedWorld();
                    break;
                case "Obstacles":
                    Obstacles();
                    break;
                case "Main Camera":
                    MainCamera();
                    break;
                case "Buildings":
                    Building();
                    break;
                case "Audio Manager":
                    SoundManager();
                    break;
                case "Pattern System":
                    if (Application.isPlaying == false)
                    {
                        PatternSystem();
                    }
                    else
                    {
                        GUILayout.Label("Not available in Play Mode", EditorStyles.boldLabel);
                    }
                    break;
                case "Collectables":
                    Collectables();
                    break;
                case "Enemy Follower":
                    EnemyEditor();
                    break;
                case "UI Manager":
                    if (Application.isPlaying == false)
                    {
                        UIManager();
                    }
                    else {
                        GUILayout.Label("Not available in Play Mode", EditorStyles.boldLabel);
                    }
                    break;
                case "Level System":
                    if (Application.isPlaying == false)
                    {
                        LevelSystem();
                    }
                    else
                    {
                        GUILayout.Label("Not available in Play Mode", EditorStyles.boldLabel);
                    }
                    break;
                case "ADS Manager":
                    ADSManager();
                    break;
                case "Instantiate Object InGame":
                    InstantiateObjectInGame();
                    break;
                case "Input And Touch Controller":
                    InputManager();
                    break;
                case "Contact":
                    Contact();
                    break;
            }

        }
    }
    void Contact()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Help & Contact", "Documentation, support links and project information.");
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

        EditorGUILayout.TextArea("Thanks For Choosing 3D Infinite Runner Engine, Currently Still In Development We do not stop until we create a quality product, if you have problems write to us at denvzla@gmail.com", GUI.skin.GetStyle("HelpBox"));

        EditorGUILayout.TextArea("Do you want a Redesign?  We can do it - Includes Reeskim. - Code change to make it unique - Port to Android, IOS, PC, etc. denvzla@gmail.com or https://denvzlaestudio.com", GUI.skin.GetStyle("HelpBox"));

        var style0 = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };

        Texture m_Logo0 = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ResourceTexture("Img/Promo2");
        GUILayout.Label(m_Logo0, style0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        GUILayout.EndVertical();
    }
    void GameManager()
    {
        if (!Gamec || !GameA) { HelpInfo("Select a Game Controller and Game Attribute context before editing game configuration."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Game Manager", "Core game components, runner configuration and player prefabs.");
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("Game Manager Editor", EditorStyles.boldLabel);
        if (GameM)
        {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(5f);

            GUILayout.Label("System Components (Do not delete)", EditorStyles.boldLabel);

            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Add the PatternSystem", GUI.skin.GetStyle("HelpBox"));
            Gamec.patSysm = EditorGUILayout.ObjectField("PatternSystem: ", Gamec.patSysm, typeof(D3PatternSystem), true) as D3PatternSystem;
            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Add the Camera Follow", GUI.skin.GetStyle("HelpBox"));
            Gamec.cameraFol = EditorGUILayout.ObjectField("CameraFollow: ", Gamec.cameraFol, typeof(D3CameraFollow), true) as D3CameraFollow;
            GUILayout.Space(10f);

            GUILayout.Space(10f);

            GUILayout.EndVertical();


            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(5f);

            GUILayout.Label("Config", EditorStyles.boldLabel);

            GUILayout.Space(10f);

            GameA.SceneTitleToload = EditorGUILayout.TextField("Name Scene Title to Load: ", GameA.SceneTitleToload);
            GUILayout.Space(10f);

            GameA.starterSpeed = EditorGUILayout.FloatField("Starter Speed: ", GameA.starterSpeed);
            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Add the Speed Every Distance", GUI.skin.GetStyle("HelpBox"));
            Gamec.speedAddEveryDistance = EditorGUILayout.FloatField("Speed Add Every Distance: ", Gamec.speedAddEveryDistance);
            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Speed to add ", GUI.skin.GetStyle("HelpBox"));
            Gamec.speedAdd = EditorGUILayout.FloatField("Speed Add: ", Gamec.speedAdd);
            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Speed Max to add (18) ", GUI.skin.GetStyle("HelpBox"));
            Gamec.speedMax = EditorGUILayout.FloatField("Speed Max: ", Gamec.speedMax);
            if (Gamec.speedMax > 18)
            {
                EditorGUILayout.HelpBox("Speed Max is above the recommended maximum of 18.", MessageType.Warning);
                if (GUILayout.Button("Set recommended maximum (18)"))
                    Gamec.speedMax = 18;
            }
            
           
            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Add the Pos Start Player, (Minimum position in Z > 32 position of the first block)", GUI.skin.GetStyle("HelpBox"));
            Gamec.posStart = EditorGUILayout.Vector3Field("Pos Start: ", Gamec.posStart);
            if (Gamec.posStart.z < 32)
            {
                EditorGUILayout.HelpBox("The player start Z position should be at least 32 to remain ahead of the first block.", MessageType.Warning);
                if (GUILayout.Button("Set recommended Z position (32)"))
                    Gamec.posStart.z = 32;
            }

            GUILayout.Space(10f);


            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

            GameCS.Update();
            GUILayout.Label("Player Prefabs: ", EditorStyles.boldLabel);
            EditorGUILayout.TextArea("Add the Player Prefabs (D3Controller)", GUI.skin.GetStyle("HelpBox"));
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Create Character")) InfiniteRunnerEngine3D.EditorTools.IRE3DCharacterCreatorWindow.Open(Gamec);
                if (GUILayout.Button("Add Existing Character")) ire3dAddExisting = !ire3dAddExisting;
            }
            if (ire3dAddExisting)
            {
                var existingCharacterPrefab = (GameObject)EditorGUILayout.ObjectField("Existing prefab", ire3dExistingCharacter ? ire3dExistingCharacter.gameObject : null, typeof(GameObject), false);
                ire3dExistingCharacter = existingCharacterPrefab ? existingCharacterPrefab.GetComponent<D3Controller>() : null;
                if (existingCharacterPrefab && !ire3dExistingCharacter)
                    EditorGUILayout.HelpBox("Choose a character prefab with D3Controller on its root.", MessageType.Info);
                using (new EditorGUI.DisabledScope(!ire3dExistingCharacter || !EditorUtility.IsPersistent(ire3dExistingCharacter) || !InfiniteRunnerEngine3D.EditorTools.IRE3DPrefabCreation.ValidContext(Gamec)))
                    if (GUILayout.Button("Add to end of character list"))
                    {
                        InfiniteRunnerEngine3D.EditorTools.IRE3DCharacterCreation.Register(Gamec, ire3dExistingCharacter);
                        GameCS.Update();
                        ire3dExistingCharacter = null;
                        ire3dAddExisting = false;
                    }
            }
            GUILayout.Space(10f);
            Rect myRect = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(myRect, "Drag and drop Character Prefabs \n into this box!");

            if (myRect.Contains(Event.current.mousePosition))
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

                        D3Controller AddGO = DraggedComponent<D3Controller>(DragAndDrop.objectReferences[i]);

                        if (AddGO)
                        {
                            Gamec.playerPref.Add(AddGO);
                            GameCS.ApplyModifiedProperties();
                            if (!Application.isPlaying)
                            {

                            }
                        }
                        else
                        {
                            Debug.Log("Invalid Character Prefabs");
                        }

                    }
                    Event.current.Use();
                }
            }

            bool originalCharacters = characterLibraryView.DrawCharacters(Gamec, Gamec.playerPref, Repaint);
            if (Gamec.playerPref.Count > 0)
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Remove Last Player Prefabs"))
                {
                    Gamec.playerPref.RemoveAt(Gamec.playerPref.Count - 1);

                }

                if (originalCharacters) for (int i = 0; i < Gamec.playerPref.Count; i++)
                {
                    if (Gamec.playerPref[i] != null)
                    {
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginCard();
                        GUILayout.Space(10f);
                        GUILayout.Label("ID For Shop Manager:  " + i, EditorStyles.boldLabel);
                        EditorGUILayout.TextArea("This is the ID Code that you must use in the shop administrator tab in the main scene.", GUI.skin.GetStyle("HelpBox"));
                        GUILayout.Space(10f);

                        Gamec.playerPref[i] = EditorGUILayout.ObjectField("Player Prefabs: ", Gamec.playerPref[i], typeof(D3Controller), true) as D3Controller;
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ObjectPreview(Gamec.playerPref[i] ? Gamec.playerPref[i].gameObject : null, 132f, Repaint);
                        if (Gamec.playerPref[i] && GUILayout.Button("Edit Character"))
                            InfiniteRunnerEngine3D.EditorTools.IRE3DCharacterCreatorWindow.Edit(Gamec.playerPref[i], Gamec);

                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.EndCard();
                    }
                }
            }
            GUILayout.Space(10f);
            GUILayout.EndVertical();
            GameCS.ApplyModifiedProperties();

            GUILayout.EndVertical();

            EditorGUILayout.EndScrollView();

        }
        GUILayout.Space(10f);
        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck()) DirtyIfNotPlaying();
    }
    void CurvedWorld()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Curved World", "Configure the optional curved-world presentation and its runtime references.");
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (GameW)
        {
            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(5f);
            GUILayout.Label("Curved World", EditorStyles.boldLabel);
            GUILayout.Space(10f);

            GameW.Curvature = EditorGUILayout.Vector3Field("Curvature: ", GameW.Curvature);
           
            GUILayout.Space(10f);
            GameW.Distance = EditorGUILayout.FloatField("Distance: ", GameW.Distance);

            GUILayout.EndVertical();

            GUILayout.BeginVertical("GroupBox");

            EditorGUILayout.TextArea("Attention Editing the Asset with the curve is difficult, disable it and enable it when necessary", GUI.skin.GetStyle("HelpBox"));

            GUILayout.Space(10f);
            if (GUILayout.Button("See Curve Applied to this Scene"))
            {

                Vector3 curvature = GameW.CurvatureScaleUnit == 0 ? GameW.Curvature : GameW.Curvature / GameW.CurvatureScaleUnit;

                Shader.SetGlobalVector(CurvatureID, curvature);
                Shader.SetGlobalFloat(DistanceID, GameW.Distance);
            }
            GUILayout.Space(10f);
            if (GUILayout.Button("Disabled Curve"))
            {

                Shader.SetGlobalVector(CurvatureID, Vector3.zero);
                Shader.SetGlobalFloat(DistanceID, 0f);

            }

            GUILayout.EndVertical();
        }
        GUILayout.Space(10f);
        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck()) DirtyIfNotPlaying();

    }
    void MainCamera()
    {
        if (!GameCamera || !GameFPS) { HelpInfo("Select a Camera Follow and Set FPS context before editing camera configuration."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Main Camera", "Camera references, offsets and runner-follow behaviour.");
        EditorGUILayout.HelpBox("Player View is used for the UI character when Spawn Player In UI is enabled. Disabling that option preserves the assigned reference. TimeFade is not edited here.", MessageType.None);
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (GameM)
        {
            scrollPos2 = EditorGUILayout.BeginScrollView(scrollPos2, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(5f);

            GUILayout.Label("Main Camera", EditorStyles.boldLabel);
            GUILayout.Space(10f);


            EditorGUILayout.TextArea("Attention: A bad position of the camera can cause the floor to be removed and the character to fall into the void.", GUI.skin.GetStyle("HelpBox"));

            GUILayout.Space(10f);

            GameCamera.angle = EditorGUILayout.FloatField("Angle: ", GameCamera.angle);
            GUILayout.Space(10f);

            GameCamera.distance = EditorGUILayout.FloatField("Distance: ", GameCamera.distance);
            GUILayout.Space(10f);

            GameCamera.height = EditorGUILayout.FloatField("Height: ", GameCamera.height);
            if (GUILayout.Button("Compare camera configuration settings"))
                InfiniteRunnerEngine3D.EditorTools.IRE3DSettingsComparisonWindow.OpenFor(GameCamera);
            GUILayout.Space(10f);

            GameFPS.fpsTarget = EditorGUILayout.IntField("Set FPS: ", GameFPS.fpsTarget);
            
            if (GameGui)
            {
                GUILayout.Space(10f);
                GameGui.PanelFade = EditorGUILayout.ObjectField("Panel Fade: ", GameGui.PanelFade, typeof(GameObject), true) as GameObject;
            }
            GUILayout.Space(10f);

            if (Gamec)
            {
                Gamec.SpawnPlayerOnDead = GUILayout.Toggle(Gamec.SpawnPlayerOnDead, "Spawn Player In UI");

                if (Gamec.SpawnPlayerOnDead)
                {
                    GUILayout.Space(10f);
                    Gamec.PlayerView = EditorGUILayout.ObjectField("Panel Player View: ", Gamec.PlayerView, typeof(GameObject), true) as GameObject;
                }
            }

            GUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
        }
        GUILayout.Space(10f);
        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck()) DirtyIfNotPlaying();
    }
    void DrawWindowField(ref GameObject go, string label)
    {
        if (go) return; // si ya existe, NO toques su active state
        BeginSection();
        GUILayout.Space(10f);
        GUILayout.Label("ERROR: window not found, please assign:", EditorStyles.boldLabel);
        go = EditorGUILayout.ObjectField(label + ": ", go, typeof(GameObject), true) as GameObject;
        GUILayout.Space(10f);
        EndSection();
    }

    void WindowsValidation()
    {
        DrawWindowField(ref GameGui.PauseGui, "Pause Window");
        DrawWindowField(ref GameGui.GameOverGui, "GameOver Window");
        DrawWindowField(ref GameGui.InGameGui, "InGameGui Window");
        DrawWindowField(ref GameGui.WinGameGui, "WinGameGui");
        DrawWindowField(ref GameGui.CoinTObj, "Coin Obj");
        DrawWindowField(ref GameGui.LifeTObj, "Life Obj");
        DrawWindowField(ref GameGui.SettingsGUI, "Settings Window");
        DrawWindowField(ref GameGui.BestScoreGUI, "BestScore Window");
        DrawWindowField(ref GameGui.HeroGui, "Hero Window");
        DrawWindowField(ref GameGui.RewardWindow, "Reward Window");
        DrawWindowField(ref GameGui.PanelRandomReward, "Panel Random Reward");
    }
    void UIManager()
    {
        if (GameGuiSe != null) GameGuiSe.Update();
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("UI Manager", "Game HUD, pause, results and interface references.");
        if (GameGui && !Application.isPlaying)
        {
            if (GUILayout.Button("Open UI Visual Editor")) InfiniteRunnerEngine3D.EditorTools.IRE3DUIVisualEditorWindow.Open(GameGui);
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.CurrencyTexts(GameGui);
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.CompletedText(GameGui);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);
            GUILayout.Label("Attention: ", EditorStyles.boldLabel);
            EditorGUILayout.TextArea("It is recommended to delete the old GUI Manager and create it from this editor. When you delete it, the option to create it will appear. If you already have it, skip this message.", GUI.skin.GetStyle("HelpBox"));
            EditorGUILayout.TextArea("Do not break the connection of the new UI manager, the idea is to have the same one in all the scenes and apply the changes in only one.", GUI.skin.GetStyle("HelpBox"));

            GUILayout.Space(10f);
            GUILayout.EndVertical();

            EditorGUI.BeginChangeCheck();

            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(5f);


            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(5f);
            GUILayout.Label("UI Manager", EditorStyles.boldLabel);
            GUILayout.Space(10f);

            if (Gamec)
            {
                Gamec.SpawnPlayerOnDead = GUILayout.Toggle(Gamec.SpawnPlayerOnDead, "Spawn Player In UI");

                if (Gamec.SpawnPlayerOnDead)
                {
                    GUILayout.Space(10f);
                    Gamec.PlayerView = EditorGUILayout.ObjectField("Panel Player View: ", Gamec.PlayerView, typeof(GameObject), true) as GameObject;
                }
            }
            GUILayout.Space(10f);

            selected = EditorGUILayout.Popup("Select Window to Edit: ", selected, options);

            GUILayout.Space(10f);
            GUILayout.EndVertical();

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            if (GameM)
            {
                scrollPos3 = EditorGUILayout.BeginScrollView(scrollPos3, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

                switch (selected)
                {
                    case 0:
                        WindowsValidation();
                        break;
                    case 1:
                        WindowsValidation();
                        if (GameGui.InGameGui && GameGui.CoinTObj && GameGui.LifeTObj && GameGui.PanelRandomReward)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton(
                                "Activate InGame UI for editing", true,
                                GameGui.InGameGui, GameGui.CoinTObj, GameGui.LifeTObj, GameGui.PanelRandomReward);

                            GUILayout.Label("General Configuration", EditorStyles.boldLabel);

                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(5f);
                            GUILayout.Label("Gui Text", EditorStyles.boldLabel);
                            GUILayout.Space(10f);
                            GameGui.TextScore = EditorGUILayout.TextField("Text Score: ", GameGui.TextScore);

                            GUILayout.Space(10f);

                            GameGui.TextToWinInfo = EditorGUILayout.TextField("Informational Text from Victory: ", GameGui.TextToWinInfo);

                            GUILayout.Space(10f);
                            GameGui.TextBestScore = EditorGUILayout.TextField("Text to Best Distance: ", GameGui.TextBestScore);
                            GUILayout.Space(10f);

                            GUILayout.Space(20f);

                            GUILayout.Label("Start ", EditorStyles.boldLabel);
                            GUILayout.Space(10f);
                            GameGui.StartOFF1 = EditorGUILayout.ObjectField("Start OFF 1: ", GameGui.StartOFF1, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.StartON1 = EditorGUILayout.ObjectField("Start ON 1: ", GameGui.StartON1, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(20f);


                            GameGui.StartOFF2 = EditorGUILayout.ObjectField("Start OFF 2: ", GameGui.StartOFF2, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.StartON2 = EditorGUILayout.ObjectField("Start ON 2: ", GameGui.StartON2, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(20f);


                            GameGui.StartOFF3 = EditorGUILayout.ObjectField("Start OFF 3: ", GameGui.StartOFF3, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.StartON3 = EditorGUILayout.ObjectField("Start ON 3: ", GameGui.StartON3, typeof(GameObject), true) as GameObject;

                            GUILayout.EndVertical();


                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("InGame Gui", EditorStyles.boldLabel);
                            GUILayout.Space(10f);

                            GameGui.TextCoinCollect = EditorGUILayout.ObjectField("Text Coin Collect: ", GameGui.TextCoinCollect, typeof(Text), true) as Text;
                            GUILayout.Space(10f);

                            GUILayout.Label("Item State Set", EditorStyles.boldLabel);
                            GUILayout.Space(10f);

                            SerializedProperty stringsProperty3 = GameGuiSe.FindProperty("itemStateSet");
                            EditorGUILayout.PropertyField(stringsProperty3, true);
                            GUILayout.Space(10f);

                            GameGui.CoinTObj = EditorGUILayout.ObjectField("Current Coin: ", GameGui.CoinTObj, typeof(GameObject), true) as GameObject;

                            GUILayout.Space(10f);

                            GameGui.LifeTObj = EditorGUILayout.ObjectField("Current Life: ", GameGui.LifeTObj, typeof(GameObject), true) as GameObject;

                            GUILayout.Space(10f);

                            GameGui.BGLoading = EditorGUILayout.ObjectField("Background loading: ", GameGui.BGLoading, typeof(GameObject), true) as GameObject;

                            GUILayout.Space(10f);

                            GUILayout.Label("Progress Bar", EditorStyles.boldLabel);

                            GUILayout.Space(10f);

                            if (Gamec) Gamec.useShowPercent = GUILayout.Toggle(Gamec.useShowPercent, "Use Show Percent");
                            else HelpInfo("Use Show Percent requires a Game Controller context.");
                            GUILayout.Space(10f);

                            GameGui.LoadingBar = EditorGUILayout.ObjectField("Texture Progress: ", GameGui.LoadingBar, typeof(Slider), true) as Slider;
                            GUILayout.Space(10f);

                            GameGui.LoadingBarText = EditorGUILayout.ObjectField("Text Progress: ", GameGui.LoadingBarText, typeof(Text), true) as Text;
                            GUILayout.Space(10f);

                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }
                        break;

                    case 2:
                        WindowsValidation();
                        if (GameGui.PauseGui)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Pause UI for editing", true, GameGui.PauseGui);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Pause Gui", EditorStyles.boldLabel);
                            GUILayout.Space(10f);

                            GameGui.PauseScore = EditorGUILayout.ObjectField("Text Pause Score: ", GameGui.PauseScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.PauseToWinScore = EditorGUILayout.ObjectField("Text Pause To Win: ", GameGui.PauseToWinScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.PauseBestScore = EditorGUILayout.ObjectField("Text Pause Best Score: ", GameGui.PauseBestScore, typeof(Text), true) as Text;

                            GUILayout.Space(10f);
                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }
                        break;

                    case 3:
                        WindowsValidation();
                        if (GameGui.GameOverGui)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Game Over UI for editing", true, GameGui.GameOverGui);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Game Over Gui", EditorStyles.boldLabel);


                            GUILayout.Space(10f);

                            if (GameA) GameA.SceneTitleToload = EditorGUILayout.TextField("Name Scene Title to Load: ", GameA.SceneTitleToload);
                            else HelpInfo("Scene and death timing require a Game Attribute context.");
                            GUILayout.Space(10f);

                            GUILayout.Space(10f);

                            if (GameA) GameA.TimeToShowTheWindowDeath = EditorGUILayout.IntField("Second To Show Window Death: ", GameA.TimeToShowTheWindowDeath);

                            GUILayout.Space(10f);
                            GameGui.GameOverScore = EditorGUILayout.ObjectField("Text Score: ", GameGui.GameOverScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.GameToWinScore = EditorGUILayout.ObjectField("Text To Win Score: ", GameGui.GameToWinScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.GameOverBestScore = EditorGUILayout.ObjectField("Text Best Score: ", GameGui.GameOverBestScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);

                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }

                        break;

                    case 4:
                        WindowsValidation();
                        if (GameGui.WinGameGui)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Win UI for editing", true, GameGui.WinGameGui);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Game Win Gui", EditorStyles.boldLabel);
                            GUILayout.Space(5f);

                            GUILayout.Space(10f);
                            GameGui.WinScore = EditorGUILayout.ObjectField("Text Score: ", GameGui.WinScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.WinDistance = EditorGUILayout.ObjectField("Text Distance: ", GameGui.WinDistance, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.WinTextBestScore = EditorGUILayout.ObjectField("Text Best Score: ", GameGui.WinTextBestScore, typeof(Text), true) as Text;
                            GUILayout.Space(10f);

                            GameGui.StartWinON1 = EditorGUILayout.ObjectField("Start Win ON 1: ", GameGui.StartWinON1, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.StartWinOFF1 = EditorGUILayout.ObjectField("Start Win OFF 1: ", GameGui.StartWinOFF1, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);

                            GameGui.StartWinON2 = EditorGUILayout.ObjectField("Start Win ON 2: ", GameGui.StartWinON2, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.StartWinOFF2 = EditorGUILayout.ObjectField("Start Win OFF 2: ", GameGui.StartWinOFF2, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);

                            GameGui.StartWinON3 = EditorGUILayout.ObjectField("Start Win ON 3: ", GameGui.StartWinON3, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.StartWinOFF3 = EditorGUILayout.ObjectField("Start Win OFF 3: ", GameGui.StartWinOFF3, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                           

                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }

                        break;
                    
                    case 5:
                        WindowsValidation();
                        if (GameGui.SettingsGUI)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Settings UI for editing", true, GameGui.SettingsGUI);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Settings Gui", EditorStyles.boldLabel);
                            GUILayout.Space(5f);

                            GUILayout.Space(10f);
                            if (GameS) GameS.musicVolumeSlider = EditorGUILayout.ObjectField("Music Volumen Slider: ", GameS.musicVolumeSlider, typeof(Slider), true) as Slider;
                            else HelpInfo("Volume controls require a Sound Manager context.");
                            GUILayout.Space(10f);
                            if (GameS) GameS.SFXVolumeSlider = EditorGUILayout.ObjectField("SFX Volumen Slider: ", GameS.SFXVolumeSlider, typeof(Slider), true) as Slider;

                            GUILayout.Space(10f);
                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }
                        break;
                    
                    case 6:
                        WindowsValidation();
                        if (GameGui.BestScoreGUI)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Best Score UI for editing", true, GameGui.BestScoreGUI);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Best Score Gui", EditorStyles.boldLabel);
                            GUILayout.Space(5f);

                            GUILayout.Space(10f);
                            GameGui.BestScoreGUI = EditorGUILayout.ObjectField("Best Score: ", GameGui.BestScoreGUI, typeof(GameObject), true) as GameObject;
                            GUILayout.Space(10f);
                            GameGui.BestScoreText = EditorGUILayout.ObjectField("(BestScore) Best Score: ", GameGui.BestScoreText, typeof(Text), true) as Text;
                            GUILayout.Space(10f);

                            GUILayout.Space(10f);
                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }
                        break;
                   
                    case 7:
                        WindowsValidation();
                        if (GameGui.HeroGui)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Hero UI for editing", true, GameGui.HeroGui);
                            GUILayout.Label("Hero Gui", EditorStyles.boldLabel);
                            GUILayout.Space(5f);

                            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };

                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Basic", style);
                            GUILayout.Space(10f);
                            GameGui.NamePlayerText = EditorGUILayout.ObjectField("Player Name Text: ", GameGui.NamePlayerText, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.ImageButtonBuy = EditorGUILayout.ObjectField("Image Button Buy: ", GameGui.ImageButtonBuy, typeof(Sprite), true) as Sprite;
                            GUILayout.Space(10f);
                            GameGui.ImageButtonNoCoin = EditorGUILayout.ObjectField("Image Button No Coin: ", GameGui.ImageButtonNoCoin, typeof(Sprite), true) as Sprite;
                            GUILayout.Space(10f);
                            GameGui.BuyText = EditorGUILayout.TextField("Buy Text: ", GameGui.BuyText);
                            GUILayout.Space(10f);
                            GameGui.NOCoinText = EditorGUILayout.TextField("NO Coin Text: ", GameGui.NOCoinText);
                            GUILayout.Space(10f);
                            GameGui.MultiplyPriceWhenPurchasing = EditorGUILayout.IntField("Cant Multiply Price When Purchasing :", GameGui.MultiplyPriceWhenPurchasing);
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();


                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Upgrades", style);

                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Sprint", style);
                            GUILayout.Space(10f);
                            GameGui.PriceTextSprintTime = EditorGUILayout.ObjectField("Object Text Price: ", GameGui.PriceTextSprintTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.ScrollbarAddTimeSprintTime = EditorGUILayout.ObjectField("Object Slider: ", GameGui.ScrollbarAddTimeSprintTime, typeof(Slider), true) as Slider;
                            GUILayout.Space(10f);
                            GameGui.TextAddTimeSprintTime = EditorGUILayout.ObjectField("Object Text Add Time: ", GameGui.TextAddTimeSprintTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                            GUILayout.Space(10f);
                            GameGui.ButtonSprintTime = EditorGUILayout.ObjectField("Object Button: ", GameGui.ButtonSprintTime, typeof(Button), true) as Button;
                            GUILayout.Space(10f);
                            GameGui.ButtonTextSprintTime = EditorGUILayout.ObjectField("Object Text Button: ", GameGui.ButtonTextSprintTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();

                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Special", style);
                            GUILayout.Space(10f);
                            GameGui.PriceTextSpecialTime = EditorGUILayout.ObjectField("Object Text Price: ", GameGui.PriceTextSpecialTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.ScrollbarAddTimeSpecialTime = EditorGUILayout.ObjectField("Object Slider: ", GameGui.ScrollbarAddTimeSpecialTime, typeof(Slider), true) as Slider;
                            GUILayout.Space(10f);
                            GameGui.TextAddTimeSpecialTime = EditorGUILayout.ObjectField("Object Text Add Time: ", GameGui.TextAddTimeSpecialTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                            GUILayout.Space(10f);
                            GameGui.ButtonSpecialTime = EditorGUILayout.ObjectField("Object Button: ", GameGui.ButtonSpecialTime, typeof(Button), true) as Button;
                            GUILayout.Space(10f);
                            GameGui.ButtonTextSpecialTime = EditorGUILayout.ObjectField("Object Text Button: ", GameGui.ButtonTextSpecialTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();

                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Multiply", style);
                            GUILayout.Space(10f);
                            GameGui.PriceTextMultiplyTime = EditorGUILayout.ObjectField("Object Text Price: ", GameGui.PriceTextMultiplyTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.ScrollbarAddTimeMultiplyTime = EditorGUILayout.ObjectField("Object Slider: ", GameGui.ScrollbarAddTimeMultiplyTime, typeof(Slider), true) as Slider;
                            GUILayout.Space(10f);
                            GameGui.TextAddTimeMultiplyTime = EditorGUILayout.ObjectField("Object Text Add Time: ", GameGui.TextAddTimeMultiplyTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                            GUILayout.Space(10f);
                            GameGui.ButtonMultiplyTime = EditorGUILayout.ObjectField("Object Button: ", GameGui.ButtonMultiplyTime, typeof(Button), true) as Button;
                            GUILayout.Space(10f);
                            GameGui.ButtonTextMultiplyTime = EditorGUILayout.ObjectField("Object Text Button: ", GameGui.ButtonTextMultiplyTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();

                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Magnet", style);
                            GUILayout.Space(10f);
                            GameGui.PriceTextMagnetTime = EditorGUILayout.ObjectField("Object Text Price: ", GameGui.PriceTextMagnetTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.ScrollbarAddTimeMagnetTime = EditorGUILayout.ObjectField("Object Slider: ", GameGui.ScrollbarAddTimeMagnetTime, typeof(Slider), true) as Slider;
                            GUILayout.Space(10f);
                            GameGui.TextAddTimeMagnetTime = EditorGUILayout.ObjectField("Object Text Add Time: ", GameGui.TextAddTimeMagnetTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                            GUILayout.Space(10f);
                            GameGui.ButtonMagnetTime = EditorGUILayout.ObjectField("Object Button: ", GameGui.ButtonMagnetTime, typeof(Button), true) as Button;
                            GUILayout.Space(10f);
                            GameGui.ButtonTextMagnetTime = EditorGUILayout.ObjectField("Object Text Button: ", GameGui.ButtonTextMagnetTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();

                            GUILayout.Space(10f);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Space(10f);
                            GUILayout.Label("Shield", style);
                            GUILayout.Space(10f);
                            GameGui.PriceTextShieldTime = EditorGUILayout.ObjectField("Object Text Price: ", GameGui.PriceTextShieldTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GameGui.ScrollbarAddTimeShieldTime = EditorGUILayout.ObjectField("Object Slider: ", GameGui.ScrollbarAddTimeShieldTime, typeof(Slider), true) as Slider;
                            GUILayout.Space(10f);
                            GameGui.TextAddTimeShieldTime = EditorGUILayout.ObjectField("Object Text Add Time: ", GameGui.TextAddTimeShieldTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                            GUILayout.Space(10f);
                            GameGui.ButtonShieldTime = EditorGUILayout.ObjectField("Object Button: ", GameGui.ButtonShieldTime, typeof(Button), true) as Button;
                            GUILayout.Space(10f);
                            GameGui.ButtonTextShieldTime = EditorGUILayout.ObjectField("Object Text Button: ", GameGui.ButtonTextShieldTime, typeof(Text), true) as Text;
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();

                            GUILayout.Space(10f);
                            GUILayout.EndVertical();
                        }
                        else
                        {
                            OnEnable();
                        }
                        break;
                    
                    case 8:
                        WindowsValidation();
                        if (GameGui.RewardWindow)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Reward UI for editing", true, GameGui.RewardWindow);
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Reward Window", EditorStyles.boldLabel);

                            GUILayout.Space(10f);

                            if (RewardWindow)
                            {

                                GUILayout.Space(10f);
                                RewardWindow.TextReward = EditorGUILayout.ObjectField("Reward Text: ", RewardWindow.TextReward, typeof(Text), true) as Text;

                                GUILayout.Space(10f);
                                RewardWindow.ImageReward = EditorGUILayout.ObjectField("Image Reward: ", RewardWindow.ImageReward, typeof(Image), true) as Image;

                            }
                            else
                            {
                                OnEnable();
                            }
                            GUILayout.Space(10f);
                            GUILayout.EndVertical();
                        }
                        break;
                }
                /////

                GameGuiSe.ApplyModifiedProperties();

                EditorGUILayout.EndScrollView();

            }
            GUILayout.Space(10f);
            GUILayout.EndVertical();

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(5f);
            GUILayout.Label("Menu Button Set", EditorStyles.boldLabel);
            GUILayout.Space(10f);

            SerializedProperty stringsProperty4 = GameGuiSe.FindProperty("menuButtonSet");
            EditorGUILayout.PropertyField(stringsProperty4, true);
            if (GameGuiSe.ApplyModifiedProperties()) InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(GameGui);
            GUILayout.Space(10f);

            GUILayout.Space(10f);
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.EndVertical();

            if (EditorGUI.EndChangeCheck())
            {

            }
        }
        else {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);

            GUILayout.Label("UI manager not found", EditorStyles.boldLabel);

            GUILayout.Space(10f);
            GUILayout.EndVertical();

        }

    }
    private int audioFunctionFilter;
    void SoundManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Sound Manager", "Music, effects and audio source configuration.");
        if (!GameS) { EditorGUILayout.HelpBox("Choose the Sound Manager for this context before editing audio.", MessageType.Info); return; }
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (GameM)
        {
            scrollPos4 = EditorGUILayout.BeginScrollView(scrollPos4, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(5f);

            GUILayout.Label("System", EditorStyles.boldLabel);
            GUILayout.Space(10f);


            
            GameS.bgmSound = EditorGUILayout.ObjectField("Audio Source: ", GameS.bgmSound, typeof(AudioSource), true) as AudioSource;
            GUILayout.Space(10f);

            GameS.SFXSound = EditorGUILayout.ObjectField("SFX Source: ", GameS.SFXSound, typeof(AudioSource), true) as AudioSource;
            GUILayout.Space(10f);

            GameS.BGSound = EditorGUILayout.ObjectField("BG Music: ", GameS.BGSound, typeof(AudioClip), true) as AudioClip;
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(GameS.BGSound);
            GUILayout.Space(10f);

            GameS.BGSoundSpecial = EditorGUILayout.ObjectField("BG Music Item Special: ", GameS.BGSoundSpecial, typeof(AudioClip), true) as AudioClip;
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(GameS.BGSoundSpecial);
            EditorGUILayout.HelpBox("Music: BG Music is the normal track; BG Music Item Special is used by the special-mode music coroutine. These clip references do not change AudioSource settings.", MessageType.None);

            GUILayout.Space(10f);

            if (GameGui)
            {
                if (GameS.musicVolumeSlider == null && GameGui.musicVolumeSlider != null)
                {
                    if (GUILayout.Button("Assign this UI's music slider"))
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Apply("Assign music slider", GameS, () => GameS.musicVolumeSlider = GameGui.musicVolumeSlider);
                }

                if (GameS.SFXVolumeSlider == null && GameGui.SFXVolumeSlider !=null)
                {
                    if (GUILayout.Button("Assign this UI's SFX slider"))
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Apply("Assign SFX slider", GameS, () => GameS.SFXVolumeSlider = GameGui.SFXVolumeSlider);
                }

            }


            GameS.musicVolumeSlider = EditorGUILayout.ObjectField("Music Volumen Slider: ", GameS.musicVolumeSlider, typeof(Slider), true) as Slider;
            GUILayout.Space(10f);
            GameS.SFXVolumeSlider = EditorGUILayout.ObjectField("SFX Volumen Slider: ", GameS.SFXVolumeSlider, typeof(Slider), true) as Slider;

            GUILayout.Space(10f);
            GameSS.Update();

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

            GUILayout.Label("Sound List ", EditorStyles.boldLabel);


            GUILayout.Space(10f);

            if (GUILayout.Button("Add New Custom Sound"))
            {
                GameS.sound_List.Add(new SoundGroup());

            }
            if (GameS.sound_List.Count >=8)
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Remove Last Custom Sound"))
                {
                    GameS.sound_List.RemoveAt(GameS.sound_List.Count - 1);

                }
            }

            GUILayout.Space(10f);

            EditorGUILayout.TextArea("To play a custom sound you must call the following line of code: D3SoundManager.instance.PlayingAudioClip(_soundName);", GUI.skin.GetStyle("HelpBox"));




            GUILayout.EndVertical();

            string[] defaults = { "GetCoin", "Jump", "HitOBJ", "GetItem", "Step", "Roll", "Button" };
            audioFunctionFilter = InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioFilter(audioFunctionFilter);
            InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioMissing(GameS, true);


            if (GameS.sound_List.Count > 0)
            {

                for (int i = 0; i < GameS.sound_List.Count; i++)
                {
                    var grp = GameS.sound_List[i];
                    if (grp == null) continue;
                    if (audioFunctionFilter != 0 && InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioGroup(grp.soundName) != audioFunctionFilter) continue;

                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Space(10f);

                    bool isDefault = i < defaults.Length;
                    EditorGUILayout.LabelField(InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioDescription(GameS, i), EditorStyles.wordWrappedLabel);
                    GUILayout.Label(isDefault ? "Default Sound:" : "Custom Sound:", EditorStyles.boldLabel);
                    GUILayout.Space(10f);

                    grp.audioClip = EditorGUILayout.ObjectField("Audio Clip: ", grp.audioClip, typeof(AudioClip), true) as AudioClip;
                    InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(grp.audioClip);
                    GUILayout.Space(10f);

                    if (isDefault)
                    {
                        if (grp.soundName != defaults[i] && GUILayout.Button("Use default sound name: " + defaults[i])) grp.soundName = defaults[i];
                        GUILayout.Label("Sound Name: " + grp.soundName);
                    }
                    else
                    {
                        grp.soundName = EditorGUILayout.TextField("Sound Name: ", grp.soundName);
                    }

                    GUILayout.EndVertical();
                }

            }
            GUILayout.EndVertical();
            EditorGUILayout.EndScrollView();

        }
        GUILayout.Space(10f);
        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck()) DirtyIfNotPlaying();
    }
    void PatternSystem()
    {
        if (!GamePS) { HelpInfo("Select a Pattern System context before editing its libraries and configuration."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Pattern System", "Create and edit obstacle, collectable and environment patterns.");
        InfiniteRunnerEngine3D.EditorTools.IRE3DPatternNavigation.Draw(GamePS);
        const int width = 780;
        const int height = 970;

        var x = (Screen.currentResolution.width - width) / 2;
        var y = (Screen.currentResolution.height - height) / 2;

        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (GameM)
        {
            scrollPos5 = EditorGUILayout.BeginScrollView(scrollPos5, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(5f);

            GUILayout.Label("System", EditorStyles.boldLabel);
            GUILayout.Space(10f);

            EditorGUILayout.TextArea("Pattern Setup: Before configuring the distribution pattern, first create the items and build them, then add each item to the distribution list.", GUI.skin.GetStyle("HelpBox"));

            GUILayout.Space(20f);

            EditorGUILayout.TextArea("System Object (do not delete)", GUI.skin.GetStyle("HelpBox"));

            GamePS.spawnObj_Pref = EditorGUILayout.ObjectField("Spawn Obj Pref: ", GamePS.spawnObj_Pref, typeof(GameObject), true) as GameObject;


            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

            GUILayout.Space(10f);
            GUILayout.Label("Config", EditorStyles.boldLabel);
            GUILayout.Space(10f);
            GamePS.FirstFloorClean = GUILayout.Toggle(GamePS.FirstFloorClean, " First Floor Clean");
            EditorGUILayout.TextArea("When starting or restarting the game, the first generated block will be unobstructed to prevent the user from losing immediately.", GUI.skin.GetStyle("HelpBox"));


            GUILayout.Space(20f);
            GamePS.TimeForTheTransitionToSpecial = EditorGUILayout.FloatField("Time For The Transition To Special: ", GamePS.TimeForTheTransitionToSpecial);
            GUILayout.Space(20f);
            GamePS.PositionAnimationYItemSpecial = EditorGUILayout.FloatField("Position Animation Y Item Special: ", GamePS.PositionAnimationYItemSpecial);

            GUILayout.Space(20f);
            GamePS.TimeForTheTransitionToRocket = EditorGUILayout.FloatField("Time For The Transition To Rocket: ", GamePS.TimeForTheTransitionToRocket);

            GUILayout.Space(20f);
            GamePS.CleanwhenFinishingRocketItem = GUILayout.Toggle(GamePS.CleanwhenFinishingRocketItem, " Clean Floor when Finishing Rocket Item");

            if (GamePS.CleanwhenFinishingRocketItem)
            {
                GUILayout.Space(10f);
                GamePS.FloorsCleanwhenFinishingRocketItem = EditorGUILayout.IntField("Number of Floors to Clean when Finishing Rocket Item: ", GamePS.FloorsCleanwhenFinishingRocketItem);
            }

            GUILayout.Space(20f);

            GamePS.ChangueSkybox = GUILayout.Toggle(GamePS.ChangueSkybox, "Change Skybox in Special tem");

            if (GamePS.ChangueSkybox)
            {
                GUILayout.Space(20f);

                GamePS.SkyBoxForDefaultPatternSystem = EditorGUILayout.ObjectField("SkyBox Default Pattern System: ", GamePS.SkyBoxForDefaultPatternSystem, typeof(Material), true) as Material;

                GUILayout.Space(10f);
                GamePS.SkyBoxForSpecialtPatternSystem = EditorGUILayout.ObjectField("SkyBox Special Pattern System: ", GamePS.SkyBoxForSpecialtPatternSystem, typeof(Material), true) as Material;


                GUILayout.Space(20f);
            }
            GUILayout.EndVertical();

            GUILayout.Space(10f);


            GamePSS.Update();

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Label("List of Buildings ", EditorStyles.boldLabel);
            GUILayout.Space(10f);
            EditorGUILayout.TextArea("List of Buildings to be distributed", GUI.skin.GetStyle("HelpBox"));

            
            Rect myRect = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(myRect, "Drag and drop Building Prefab \n into this box!");

            if (myRect.Contains(Event.current.mousePosition))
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

                        D3Building AddGO = DraggedComponent<D3Building>(DragAndDrop.objectReferences[i]);

                        if (AddGO)
                        {
                            GamePS.building_Pref.Add(AddGO.gameObject);
                            GamePSS.ApplyModifiedProperties();
                            if (!Application.isPlaying)
                            {

                            }
                        }
                        else
                        {
                            Debug.Log("Invalid Building Prefab");
                        }

                    }
                    Event.current.Use();
                }
            }

            bool originalBuildings = buildingLibraryView.Draw(GamePS, GamePS.building_Pref, false, Repaint);
            if (GamePS.building_Pref.Count >= 1)
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Remove Last Building Prefab"))
                {
                    GamePS.building_Pref.RemoveAt(GamePS.building_Pref.Count - 1);

                }
                GUILayout.Space(10);
                GUILayout.Label("Total Buildings added: " + GamePS.building_Pref.Count);
                if (originalBuildings) for (int i = 0; i < GamePS.building_Pref.Count; i++)
                {
                    if (GamePS.building_Pref[i] != null)
                    {
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginCard();
                        GamePS.building_Pref[i] = EditorGUILayout.ObjectField("Building Prefab: ", GamePS.building_Pref[i], typeof(GameObject), true) as GameObject;
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ObjectPreview(GamePS.building_Pref[i], 112f, Repaint);
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.EndCard();
                    }
                }
                if (GUILayout.Button("Remove Last Building Prefab"))
                {
                    GamePS.building_Pref.RemoveAt(GamePS.building_Pref.Count - 1);

                }
            }
            GUILayout.EndVertical();


            GUILayout.Space(10f);

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Label("List of Item ", EditorStyles.boldLabel);
            GUILayout.Space(10f);
            EditorGUILayout.TextArea("List of item to be distributed", GUI.skin.GetStyle("HelpBox"));



            Rect myRect2 = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(myRect2, "Drag and drop Item Prefab \n into this box!");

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
                            GamePS.item_Pref.Add(AddGO);
                            GamePSS.ApplyModifiedProperties();
                            if (!Application.isPlaying)
                            {

                            }
                        }
                        else
                        {
                            Debug.Log("Invalid Item Prefab");
                        }

                    }
                    Event.current.Use();
                }
            }

            bool originalItems = itemLibraryView.Draw(GamePS, GamePS.item_Pref, true, Repaint);
            if (GamePS.item_Pref.Count >= 1)
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Remove Last Item Prefab"))
                {
                    GamePS.item_Pref.RemoveAt(GamePS.item_Pref.Count - 1);

                }
                GUILayout.Space(10);
                GUILayout.Label("Total items added: "+ GamePS.item_Pref.Count);
                if (originalItems) for (int i = 0; i < GamePS.item_Pref.Count; i++)
                {
                    if (GamePS.item_Pref[i] != null)
                    {
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginCard();
                        GamePS.item_Pref[i] = EditorGUILayout.ObjectField("Item Prefab: ", GamePS.item_Pref[i], typeof(GameObject), true) as GameObject;
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ObjectPreview(GamePS.item_Pref[i], 112f, Repaint);
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.EndCard();
                    }
                }

                if (GUILayout.Button("Remove Last Item Prefab"))
                {
                    GamePS.item_Pref.RemoveAt(GamePS.item_Pref.Count - 1);

                }
            }


            GUILayout.EndVertical();

            GUILayout.Space(10f);

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

            GUILayout.Space(10f);
            GUILayout.Label("Floor ", EditorStyles.boldLabel);
            EditorGUILayout.TextArea("Add the object that contains the floor", GUI.skin.GetStyle("HelpBox"));

            GUILayout.Space(10f);
            GamePS.floor_Pref = EditorGUILayout.ObjectField("3D Floor Pref: ", GamePS.floor_Pref, typeof(D3Floor), true) as D3Floor;
           
            GUILayout.Space(10f);

            GUILayout.EndVertical();

            GamePSS.ApplyModifiedProperties();
            EditorGUILayout.EndScrollView();

        }
        GUILayout.Space(10f);
        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {

            }
        }
    }
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DPrefabCreationView prefabCreation = new InfiniteRunnerEngine3D.EditorTools.IRE3DPrefabCreationView();

    void Collectables()
    {
        using var panel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Collectables", "Manage collectable prefabs, values and spawn settings.");
        prefabCreation.Draw(target, "Collectables", Repaint);
    }
    void Obstacles()
    {
        using var panel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Obstacles", "Manage obstacle prefabs and their runner behaviour.");
        prefabCreation.Draw(target, "Obstacles", Repaint);
    }
    void Building()
    {
        using var panel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Buildings", "Manage environment prefabs and generation settings.");
        prefabCreation.Draw(target, "Buildings", Repaint);
    }
    void LevelSystem()
    {
        if (!GameA) { HelpInfo("Select a Game Attribute context before editing level rules."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Level System", "Progression, level objects and scene-flow configuration.");
        EditorGUILayout.HelpBox("Target score: Random uses the integer range [Min, Max), so Max is excluded. With Random off, Specific uses Min as the fixed target. With both off the stored target becomes 0. Star UI and the next-level button are separate options; configuring them does not create levels or change saved progress.", MessageType.None);
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("Level System", EditorStyles.boldLabel);
        GUILayout.Space(10f);
        EditorGUILayout.TextArea("Level System, Place a random number and each time the game scene starts, the score to win will be random, including the star system, everything is automatic.", GUI.skin.GetStyle("HelpBox"));


        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

        GUILayout.Space(10f);

        GameA.UseRandomScore = GUILayout.Toggle(GameA.UseRandomScore, "Use Random Score To Win Level:");

        if (GameA.UseRandomScore)
        {
            GUILayout.Space(10f);
            EditorGUILayout.TextArea("Every time you win the level, the next level will be a random number to win", GUI.skin.GetStyle("HelpBox"));
            GUILayout.Space(10f);
            GameA.MinScoreToWin = EditorGUILayout.IntField("Min Score To Win:", GameA.MinScoreToWin);
            GUILayout.Space(10f);
            GameA.MaxScoreToWin = EditorGUILayout.IntField("Max Score To Win:", GameA.MaxScoreToWin);
            GUILayout.Space(10f);
        }

        if (!GameA.UseRandomScore && Application.isPlaying == false)
        {
            GUILayout.Space(10f);
            GameA.UseSpecificScore = GUILayout.Toggle(GameA.UseSpecificScore, "Use Specific Score To Win Level:");
            if (GameA.UseSpecificScore)
            {
                GUILayout.Space(10f);
                GameA.MinScoreToWin = EditorGUILayout.IntField("Score To Win:", GameA.MinScoreToWin);
                GUILayout.Space(10f);
            }
            if (!GameA.UseSpecificScore)
            {
                GUILayout.Space(10f);
                EditorGUILayout.TextArea("No Score to Win, always win", GUI.skin.GetStyle("HelpBox"));
                GUILayout.Space(10f);
            }


        }

        GUILayout.EndVertical();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

        GUILayout.Space(10f);

        GameGui.ButtonToNewLevel = EditorGUILayout.ObjectField("Button To New Level: ", GameGui.ButtonToNewLevel, typeof(GameObject), true) as GameObject;
        
        GUILayout.Space(10f);

        EditorGUILayout.TextArea("This button is automatically disabled and enabled if a new level is available and if you have activated the level system on the title screen.", GUI.skin.GetStyle("HelpBox"));
        
        GUILayout.Space(10f);

        EditorGUILayout.TextArea("Just set the scene on the main screen, the system automatically detects the current level and the level that comes next.", GUI.skin.GetStyle("HelpBox"));

        GUILayout.Space(10f);
        GUILayout.EndVertical();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

        GUILayout.Space(10f);

        GameA.UseStartSystem = GUILayout.Toggle(GameA.UseStartSystem, "Use: Start System");

        GUILayout.Space(10f);


        if (GameA.UseStartSystem && Application.isPlaying == false)
        {
            GUILayout.Space(10f);

            GUILayout.Label("Start System", EditorStyles.boldLabel);

            GUILayout.Space(10f);
            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton(
                "Activate Start System UI for editing", true,
                GameGui.StartON1, GameGui.StartON2, GameGui.StartON3,
                GameGui.StartOFF1, GameGui.StartOFF2, GameGui.StartOFF3);

            GameGui.StartOFF1 = EditorGUILayout.ObjectField("Start OFF 1: ", GameGui.StartOFF1, typeof(GameObject), true) as GameObject;
            GUILayout.Space(10f);

            GameGui.StartON1 = EditorGUILayout.ObjectField("Start ON 1: ", GameGui.StartON1, typeof(GameObject), true) as GameObject;
            GUILayout.Space(10f);

            GameGui.StartOFF2 = EditorGUILayout.ObjectField("Start OFF 2: ", GameGui.StartOFF2, typeof(GameObject), true) as GameObject;
            GUILayout.Space(10f);

            GameGui.StartON2 = EditorGUILayout.ObjectField("Start ON 2: ", GameGui.StartON2, typeof(GameObject), true) as GameObject;
            GUILayout.Space(10f);

            GameGui.StartOFF3 = EditorGUILayout.ObjectField("Start OFF 3: ", GameGui.StartOFF3, typeof(GameObject), true) as GameObject;
            GUILayout.Space(10f);

            GameGui.StartON3 = EditorGUILayout.ObjectField("Start ON 3: ", GameGui.StartON3, typeof(GameObject), true) as GameObject;

        }
        if (!GameA.UseStartSystem && Application.isPlaying == false)
        {
            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton(
                "Deactivate Start System UI", false,
                GameGui.StartON1, GameGui.StartON2, GameGui.StartON3,
                GameGui.StartOFF1, GameGui.StartOFF2, GameGui.StartOFF3);
        }

        GUILayout.EndVertical();

        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck()) DirtyIfNotPlaying();
    }
    void EnemyEditor()
    {
        if (!Gamec) { HelpInfo("Select a Game Controller context before editing its enemy reference."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Enemies", "Enemy prefabs, spawn configuration and gameplay references.");
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("Game Manager Editor", EditorStyles.boldLabel);
        if (GameM)
        {
            scrollPos9 = EditorGUILayout.BeginScrollView(scrollPos9, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.BeginVertical("GroupBox");
            GUILayout.Space(10f);

            GUILayout.Label("Enemy Follower Editor", EditorStyles.boldLabel);

            GUILayout.Space(20f);

            Gamec.UseEnemyFollower = GUILayout.Toggle(Gamec.UseEnemyFollower, " Use Enemy Follower");

            if (Gamec.UseEnemyFollower)
            {
                GUILayout.Space(10f);
                Gamec.Enemy = EditorGUILayout.ObjectField("Enemy: ", Gamec.Enemy, typeof(D3EnemyController), true) as D3EnemyController;

            }
            GUILayout.Space(10f);
            GUILayout.EndVertical();

            if (Gamec.Enemy != null && Gamec.UseEnemyFollower)
            {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Label("Enemy Settings", EditorStyles.boldLabel);
                GUILayout.Space(10f);

                Gamec.Enemy.decreaseLife = EditorGUILayout.IntField("Decrease Life Player: ", Gamec.Enemy.decreaseLife);
                GUILayout.Space(10f);

                Gamec.Enemy.DistanceEnemy = EditorGUILayout.FloatField("Player distance: ", Gamec.Enemy.DistanceEnemy);

                GUILayout.Space(10f);
                EditorGUILayout.TextArea("The enemy will get closer to the player as he collides with the obstacles, here you can modify the distance that the enemy will get when the player collides, the first collision of the player the enemy gets a little closer, the third collision (Random) the enemy approaches completely and takes life away from the player.", GUI.skin.GetStyle("HelpBox"));

                GUILayout.Space(10f);

                Gamec.Enemy.FirsHitPlayerDistanceEnemy = EditorGUILayout.FloatField("Player's First Collision (Distance): ", Gamec.Enemy.FirsHitPlayerDistanceEnemy);

                GUILayout.Space(10f);

                Gamec.Enemy.SecondHitPlayerDistanceEnemy = EditorGUILayout.FloatField("Player's Second Collision (Distance): ", Gamec.Enemy.SecondHitPlayerDistanceEnemy);
              
                GUILayout.Space(10f);

                Gamec.Enemy.ThirdHitPlayerDistanceEnemy = EditorGUILayout.FloatField("Player's Third Collision (Distance): ", Gamec.Enemy.ThirdHitPlayerDistanceEnemy);

                GUILayout.Space(10f);

                Gamec.Enemy.PosEnemyWhenArrestPlayer = EditorGUILayout.Vector3Field("Pos Enemy When Arrest Player: ", Gamec.Enemy.PosEnemyWhenArrestPlayer);

                GUILayout.Space(10f);
                Gamec.Enemy.FarPolice = EditorGUILayout.ObjectField("Sound: Far Police: ", Gamec.Enemy.FarPolice, typeof(AudioClip), true) as AudioClip;
                GUILayout.Space(10f);

                Gamec.Enemy.ArrestPlayer = EditorGUILayout.ObjectField("Sound: ArrestPlayer: ", Gamec.Enemy.ArrestPlayer, typeof(AudioClip), true) as AudioClip;
                GUILayout.Space(10f);

                GUILayout.EndVertical();
            }


            

            EditorGUILayout.EndScrollView();

        }
        GUILayout.Space(10f);
        GUILayout.EndVertical();
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {

                if (Gamec.Enemy != null && Gamec.UseEnemyFollower)
                {


                }
            }
        }

    }
    void ADSManager()
    {
        if (!Gamec || !GameGui) { HelpInfo("Select Game Controller and UI Manager contexts before configuring scene Ads."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Advertisement Manager", "Rewarded, interstitial and banner configuration.");
#if UNITY_ANDROID || UNITY_IOS
        EditorGUI.BeginChangeCheck();
        if (!AdsManager)
        {
            Color defaultColor = GUI.color;
            GUI.color = Color.red;
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUI.color = defaultColor;
            if (GUILayout.Button("Monetization Manager not found, Click to add"))
            {
                //instantiate ui canvas
                GameObject ASS = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("Game/MonetizationManager", target);
                //rename it
                ASS.name = "Monetization Manager";
                ASS.transform.position = new Vector3(0f, 0f, 0f);
                ASS.transform.SetParent(GameM.gameObject.transform);
                AdsManager = ASS.GetComponent<D3ADSManager>();

                OnEnable();

                Debug.Log("Monetization Manager Prefabs Created!");
            }
            GUILayout.EndVertical();
        }

        if (AdsManager)
        {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

            GUILayout.Label("ADS Manager", EditorStyles.boldLabel);

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
#if UNITY_ANDROID
GUILayout.Label("Current Platform: " + "ANDROID" );
#endif
#if UNITY_IOS
GUILayout.Label("Current Platform: " + "iOS"    );
#endif
            GUILayout.EndVertical();

            if (AdsManager.EnableUnityADS)
            {

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
#if UNITY_ANDROID
                GUILayout.Label("Unity ANDROID ADS ID: ");
                AdsManager.UNITY_ADSID_ANDROID = GUILayout.TextField(AdsManager.UNITY_ADSID_ANDROID, 25);
#endif
#if UNITY_IOS
			GUILayout.Label("Unity IOS ADS ID: ");
			AdsManager.UNITY_ADSID_IOS = GUILayout.TextField(AdsManager.UNITY_ADSID_IOS, 25);
#endif

                GUILayout.Label("Interstitia ID Name: ");
                AdsManager._AdInterstitiaUnitName = GUILayout.TextField(AdsManager._AdInterstitiaUnitName, 25);

                GUILayout.Label("Video ID Name: ");
                AdsManager._AdVideoUnitName = GUILayout.TextField(AdsManager._AdVideoUnitName, 25);

                GUILayout.Label("Banner ID Name: ");
                AdsManager._AdBannerUnitName = GUILayout.TextField(AdsManager._AdBannerUnitName, 25);

                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

                GUILayout.Space(10);

                Gamec.EnableADSOnScene = GUILayout.Toggle(Gamec.EnableADSOnScene, " Enable ADS On Scene");

                GUILayout.Space(10);

                AdsManager.EnableTESTMODE = GUILayout.Toggle(AdsManager.EnableTESTMODE, " Enable Test Mode");

                if (AdsManager.GameScene != Gamec && GUILayout.Button("Link Ads to this gameplay context"))
                    AdsManager.GameScene = Gamec;


                GUILayout.EndVertical();

                if (Gamec.EnableADSOnScene)
                {
                    AdsScrollPos = EditorGUILayout.BeginScrollView(AdsScrollPos, GUILayout.ExpandWidth(true), GUILayout.Height(600));

                    SerializedADSManager.Update();

                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("Banner ADS");
                    GUILayout.Space(10);
                    Gamec.UseBanner = GUILayout.Toggle(Gamec.UseBanner, " Use Banner");

                    if (Gamec.UseBanner)
                    {
                        SerializedProperty prop = SerializedADSManager.FindProperty("_bannerPosition");
                        if (prop != null)
                            EditorGUILayout.PropertyField(prop, true);

                        GUILayout.Space(10);

                        GUILayout.Label("Banner Events");

                        GUILayout.Space(10);

                        SerializedProperty prop2 = SerializedADSManager.FindProperty("ShowCompleteUnityBanner");
                        if (prop2 != null)
                            EditorGUILayout.PropertyField(prop2, true);
                        GUILayout.Space(10f);

                        SerializedProperty prop3 = SerializedADSManager.FindProperty("BannerDestroyOrHide");
                        if (prop3 != null)
                            EditorGUILayout.PropertyField(prop3, true);
                        GUILayout.Space(10f);

                    }

                    GUILayout.EndVertical();


                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GameCS.Update();
                    GUILayout.Label("Rewarded Video ADS");
                    Gamec.EnableRewardedADOnScene = GUILayout.Toggle(Gamec.EnableRewardedADOnScene, " Use Rewarded AD Buttons");

                    if (Gamec.EnableRewardedADOnScene)
                    {
                        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                        GUILayout.Label("Rewarded Window");

                        Gamec.EnableRewardedWindow = GUILayout.Toggle(Gamec.EnableRewardedWindow, " Enable Rewarded Window");

                        GUILayout.Space(10);

                        EditorGUILayout.TextArea("This window is used to show the player the amount of reward obtained.", GUI.skin.GetStyle("HelpBox"));

                        GUILayout.Space(10);
                        if (Gamec.EnableRewardedWindow)
                        {
                            GameGui.RewardWindow = EditorGUILayout.ObjectField("Reward Window: ", GameGui.RewardWindow, typeof(GameObject), true) as GameObject;
                            if (GameGui.RewardWindow)
                            {
                                if (RewardWindow)
                                {
                                    RewardWindow.TextReward = EditorGUILayout.ObjectField("Reward Text: ", RewardWindow.TextReward, typeof(Text), true) as Text;
                                    RewardWindow.ImageReward = EditorGUILayout.ObjectField("Image Reward: ", RewardWindow.ImageReward, typeof(Image), true) as Image;

                                }
                                else
                                {
                                    OnEnable();
                                }
                            }
                            GUILayout.Space(10);
                        }

                        GUILayout.EndVertical();

                        if (PanelReward)
                        {
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GUILayout.Label("Panel Reward ");
                            PanelReward.RewardButton = EditorGUILayout.ObjectField("Ad Button: ", PanelReward.RewardButton, typeof(Button), true) as Button;
                            PanelReward.m_Animator = EditorGUILayout.ObjectField("Animator: ", PanelReward.m_Animator, typeof(Animator), true) as Animator;
                            PanelReward.TextReward = EditorGUILayout.ObjectField("Text Reward: ", PanelReward.TextReward, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                            PanelReward.ImgReward = EditorGUILayout.ObjectField("Img Reward: ", PanelReward.ImgReward, typeof(Image), true) as Image;
                            GUILayout.EndVertical();
                            GUILayout.Space(10);

                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

                            GUILayout.Label("Random Reward");
                            GUILayout.Space(10);

                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            if (GUILayout.Button("Add Random Reward"))
                            {
                                Gamec.ListRandomRewardedAD.Add(new D3ADSRandomReward());

                            }
                            if (Gamec.ListRandomRewardedAD.Count > 0)
                            {
                                GUILayout.Space(10);
                                if (GUILayout.Button("Remove Random Reward"))
                                {
                                    Gamec.ListRandomRewardedAD.RemoveAt(Gamec.ListRandomRewardedAD.Count - 1);

                                }
                            }
                            GUILayout.EndVertical();


                            if (Gamec.ListRandomRewardedAD.Count > 0)
                            {
                                for (int i = 0; i < Gamec.ListRandomRewardedAD.Count; i++)
                                {
                                    if (Gamec.ListRandomRewardedAD[i] != null)
                                    {
                                        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                                        GUILayout.Label("AD Reward ID: " + i);

                                        if (Gamec.ListRandomRewardedAD[i].IdButton != i && GUILayout.Button("Assign reward index " + i))
                                            Gamec.ListRandomRewardedAD[i].IdButton = i;
                                        Gamec.ListRandomRewardedAD[i].TypeReward = (D3TypeRandomReward)EditorGUILayout.EnumPopup("Type Reward: ", Gamec.ListRandomRewardedAD[i].TypeReward);

                                        if (Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.Life || Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.Coin || Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.HoverboardKeyUse)
                                        {
                                            Gamec.ListRandomRewardedAD[i].CantReward = EditorGUILayout.IntField("Reward Value: ", Gamec.ListRandomRewardedAD[i].CantReward);
                                        }

                                        if (Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.ItemMultiply || Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.ItemShield || Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.ItemJump || Gamec.ListRandomRewardedAD[i].TypeReward == D3TypeRandomReward.ItemMagnet)
                                        {
                                            Gamec.ListRandomRewardedAD[i].duration = EditorGUILayout.FloatField("Duration Item: ", Gamec.ListRandomRewardedAD[i].duration);
                                        }
                                        Gamec.ListRandomRewardedAD[i].ImgReward = EditorGUILayout.ObjectField("Img Reward: ", Gamec.ListRandomRewardedAD[i].ImgReward, typeof(Sprite), true) as Sprite;

                                        GUILayout.EndVertical();
                                    }
                                }
                                if (Gamec.ListRandomRewardedAD.Count > 0)
                                {
                                    if (GUILayout.Button("Remove Random Reward"))
                                    {
                                        Gamec.ListRandomRewardedAD.RemoveAt(Gamec.ListRandomRewardedAD.Count - 1);

                                    }
                                }
                            }
                            GUILayout.EndVertical();

                        }
                        else {
                            OnEnable();
                        }

                        GUILayout.Space(10);

                        GUILayout.Label("Rewarded Events");

                        SerializedProperty prop5 = SerializedADSManager.FindProperty("ShowCompleteUnityRewardedVideo");
                        if (prop5 != null)
                            EditorGUILayout.PropertyField(prop5, true);
                        GUILayout.Space(10f);

                        SerializedProperty prop6 = SerializedADSManager.FindProperty("SkippedUnityRewardedVideo");
                        if (prop6 != null)
                            EditorGUILayout.PropertyField(prop6, true);
                        GUILayout.Space(10f);

                    }

                    GUILayout.EndVertical();



                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Space(10);
                    GUILayout.Label("Interstitial ADS");
                    GUILayout.Space(10f);
                    Gamec.EnableInterstitialADSOnGameOver = GUILayout.Toggle(Gamec.EnableInterstitialADSOnGameOver, " Use Interstitials in Game Over");
                    GUILayout.Space(10f);
                    EditorGUILayout.TextArea("Enable interstitial ads when the player loses the game", GUI.skin.GetStyle("HelpBox"));

                    GUILayout.Space(10f);

                    Gamec.EnableInterstitialADSOnWim = GUILayout.Toggle(Gamec.EnableInterstitialADSOnWim, " Use Interstitials in Win Game");
                    GUILayout.Space(10f);
                    EditorGUILayout.TextArea("Enable interstitial ads when the player wins the game", GUI.skin.GetStyle("HelpBox"));
                    GUILayout.Space(10f);

                    if (Gamec.EnableInterstitialADSOnGameOver || Gamec.EnableInterstitialADSOnWim)
                    {

                        GUILayout.Label("Interstitial Events");

                        GUILayout.Space(10);

                        SerializedProperty prop7 = SerializedADSManager.FindProperty("ShowCompleteUnityInterstitial");
                        if (prop7 != null)
                            EditorGUILayout.PropertyField(prop7, true);
                        GUILayout.Space(10f);

                        SerializedProperty prop8 = SerializedADSManager.FindProperty("SkippedUnityinterstitial");
                        if (prop8 != null)
                            EditorGUILayout.PropertyField(prop8, true);
                        GUILayout.Space(10f);

                    }

                    GUILayout.EndVertical();


                    SerializedADSManager.ApplyModifiedProperties();
                    GameCS.ApplyModifiedProperties();

                    EditorGUILayout.EndScrollView();
                }

                GUILayout.Space(10);




                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                if (GUILayout.Button("Disable Unity ADS"))
                {
                    AdsManager.EnableUnityADS = false;
                    Gamec.EnableInterstitialADSOnWim = false;
                    Gamec.EnableInterstitialADSOnGameOver = false;
                    Gamec.EnableRewardedADOnScene = false;
                    Gamec.UseBanner = false;
                    Gamec.EnableADSOnScene = false;
                }
                GUILayout.EndVertical();
            }

            if (!AdsManager.EnableUnityADS)
            {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

                if (GUILayout.Button("Enable Unity ADS"))
                {
                    AdsManager.EnableUnityADS = true;
                }

                GUILayout.EndVertical();
            }



            GUILayout.EndVertical();

        }
        
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {

            }
        }
#endif
#if !UNITY_ANDROID && !UNITY_IOS
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Space(10f);
        EditorGUILayout.TextArea("ADS Only Available for Android and IOS", GUI.skin.GetStyle("HelpBox"));
        GUILayout.Space(10f);
        GUILayout.EndVertical();

#endif
    }

    void InstantiateObjectInGame()
    {
        if (!GamePS) { HelpInfo("Select a Pattern System context before editing instantiated objects."); return; }
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Runtime Object Tool", "Preview and instantiate configured runner objects explicitly.");
        const int width = 780;
        const int height = 990;

        var x = (Screen.currentResolution.width - width) / 2;
        var y = (Screen.currentResolution.height - height) / 2;

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

        EditorGUILayout.TextArea("To prevent items from not appearing or being instantiated incorrectly, they are only instantiated in the main Pattern System, not in Rocket Mode or Special Item... The distance counter for instantiating items is paused when the player is in Rocket Mode or Special Item, this way you can be sure that the items will be seen by the player.", GUI.skin.GetStyle("HelpBox"));

        EditorGUILayout.TextArea("Even the user can avoid these objects, if a Rocket or a special Item appears just before.", GUI.skin.GetStyle("HelpBox"));

        EditorGUILayout.TextArea("This Setting is only valid for this Scene", GUI.skin.GetStyle("HelpBox"));


        GUILayout.EndVertical();

        EditorGUI.BeginChangeCheck();
        if (!Application.isPlaying)
        {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            if (GameM)
            {
                scrollPos10 = EditorGUILayout.BeginScrollView(scrollPos10, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));


                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(5f);

                GUILayout.Label("System", EditorStyles.boldLabel);
                GUILayout.Space(5f);

                EditorGUILayout.TextArea("Pattern Setup: Before configuring the distribution pattern, first create the items, then add each item to the distribution list.", GUI.skin.GetStyle("HelpBox"));

                if (GUILayout.Button("Modify Distribution Pattern To Instantiate Items"))
                {
                    D3InstantiateItemsWindowEditor.Open(GamePS);
                    EditorWindow.GetWindow(typeof(D3InstantiateItemsWindowEditor)).position = new Rect(x, y, width, height);

                }
                GUILayout.EndVertical();


                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(5f);
                GamePSS.Update();
                GUILayout.Label("List of Items To Instantiate", EditorStyles.boldLabel);
                EditorGUILayout.TextArea("List of Buildings to be distributed", GUI.skin.GetStyle("HelpBox"));
                GUILayout.Space(5f);
                Rect myRect2 = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
                GUI.Box(myRect2, "Drag and drop Item Prefab \n into this box!");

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
                                GamePS.ObjectToInstantiateObject.Add(AddGO);
                                GamePSS.ApplyModifiedProperties();
                                if (!Application.isPlaying)
                                {

                                }
                            }
                            else
                            {
                                Debug.Log("Invalid Item Prefab");
                            }

                        }
                        Event.current.Use();
                    }
                }
                GUILayout.Space(5);
                bool originalInstances = instanceLibraryView.Draw(GamePS, GamePS.ObjectToInstantiateObject, true, Repaint);
                GUILayout.Label("Total items added: " + GamePS.ObjectToInstantiateObject.Count);
                if (GamePS.ObjectToInstantiateObject.Count >= 1)
                {
                    GUILayout.Space(5);
                    if (GUILayout.Button("Remove Last Item Prefab"))
                    {
                        GamePS.ObjectToInstantiateObject.RemoveAt(GamePS.ObjectToInstantiateObject.Count - 1);

                    }

                    if (originalInstances) for (int i = 0; i < GamePS.ObjectToInstantiateObject.Count; i++)
                    {
                        if (GamePS.ObjectToInstantiateObject[i] != null)
                        {
                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            GamePS.ObjectToInstantiateObject[i] = EditorGUILayout.ObjectField("Item Prefab: ", GamePS.ObjectToInstantiateObject[i], typeof(GameObject), true) as GameObject;
                            GUILayout.EndVertical();
                        }
                    }
                }



                GamePSS.ApplyModifiedProperties();
                GUILayout.EndVertical();
                EditorGUILayout.EndScrollView();
            }
            GUILayout.Space(5f);
            GUILayout.EndVertical();
        }
        else
        {

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);

            GUILayout.Label("Not available in Play Mode", EditorStyles.boldLabel);

            GUILayout.Space(10f);
            GUILayout.EndVertical();

        }
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {

            }
        }
    }

    void InputManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Input Manager", "Runner controls, gestures and input-related references.");
        EditorGUILayout.HelpBox("Continue Run controls apply only when Auto Run is off. Hidden key and touch values are preserved. The optional instruction image is not required. Use the explicit start-position action below if Y needs adjustment.", MessageType.None);
        EditorGUI.BeginChangeCheck();
        if (!Application.isPlaying)
        {
            if (GameGui)
            {
                GameGuiSe.Update();
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Label("Attention: ", EditorStyles.boldLabel);
                EditorGUILayout.TextArea("This configuration is valid for all Scenes, (Global Configuration)", GUI.skin.GetStyle("HelpBox"));
                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(5f);
                GUILayout.Label("Input Manager", EditorStyles.boldLabel);
                GUILayout.Space(10f);
                
                GameGui.TouchInput = GUILayout.Toggle(GameGui.TouchInput, " Use Touch Input");
                EditorGUILayout.TextArea("Enable or Disable Touch Control", GUI.skin.GetStyle("HelpBox"));
                GUILayout.Space(10f);
                GameGui.KeyInput = GUILayout.Toggle(GameGui.KeyInput, " Use Key Input");
                EditorGUILayout.TextArea("Enable or Disable Control by Keyboard or Controller", GUI.skin.GetStyle("HelpBox"));
                GUILayout.Space(10f);
                if (GameGui.KeyInput)
                {
                    GameGui.KeyCodeUP = (KeyCode)EditorGUILayout.EnumPopup("Key Up:", GameGui.KeyCodeUP);
                    GUILayout.Space(10f);
                    GameGui.KeyCodeLeft = (KeyCode)EditorGUILayout.EnumPopup("Key Left:", GameGui.KeyCodeLeft);
                    GUILayout.Space(10f);
                    GameGui.KeyCodeRight = (KeyCode)EditorGUILayout.EnumPopup("Key Right:", GameGui.KeyCodeRight);
                    GUILayout.Space(10f);
                    GameGui.KeyCodeDown = (KeyCode)EditorGUILayout.EnumPopup("Key Down:", GameGui.KeyCodeDown);

                }
                else
                {
                    GUILayout.Label("Key Input Disabled", EditorStyles.boldLabel);
                }
                GUILayout.Space(10f);
                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Label("Auto Run", EditorStyles.boldLabel);
                GUILayout.Space(10f);

                GameGui.AutoRun = GUILayout.Toggle(GameGui.AutoRun, "Auto Run On Game Start");
                EditorGUILayout.TextArea("Enable or Disable Auto Runner on Game Start", GUI.skin.GetStyle("HelpBox"));
                
                GUILayout.Space(10f);

                if (!GameGui.AutoRun)
                {
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("Auto Run Disable", EditorStyles.boldLabel);
                    EditorGUILayout.TextArea("Note: This option sets the player's initial Y position to 0, to prevent the player from falling with the animation stopped.", GUI.skin.GetStyle("HelpBox"));
                    if (Gamec.posStart.y != 0 && GUILayout.Button("Set start Y to 0 for manual start"))
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Apply("Set manual start Y", Gamec, () => Gamec.posStart.y = 0);

                    GUILayout.Space(10f);
                    GameGui.TouchInputContinueRun = GUILayout.Toggle(GameGui.TouchInputContinueRun, " Use Touch Input To Init Run");
                    EditorGUILayout.TextArea("Enable or Disable Touch Input To Init Run", GUI.skin.GetStyle("HelpBox"));
                    GUILayout.Space(10f);

                    GameGui.KeyInputContinueRun = GUILayout.Toggle(GameGui.KeyInputContinueRun, " Use Key Input To Init Run");
                    EditorGUILayout.TextArea("Enable or Disable Key Input To Init Run", GUI.skin.GetStyle("HelpBox"));
                    GUILayout.Space(10f);
                    if (GameGui.KeyInputContinueRun)
                    {
                        GameGui.KeyCodeContinueRun = (KeyCode)EditorGUILayout.EnumPopup("Key To Init Run:", GameGui.KeyCodeContinueRun);
                    }
                    GUILayout.Space(10f);

                    EditorGUILayout.TextArea("Optional: You can leave empty, Press to run information image.", GUI.skin.GetStyle("HelpBox"));
                    GameGui.ImgInfoToRun = EditorGUILayout.ObjectField("Img Info To Run: ", GameGui.ImgInfoToRun, typeof(GameObject), true) as GameObject;
                    GUILayout.Space(10f);

                    GUILayout.EndVertical();
                }
                GUILayout.Space(10f);
                GUILayout.EndVertical();

                GameGuiSe.ApplyModifiedProperties();
            }
            else
            {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Space(10f);

                GUILayout.Label("UI manager not found", EditorStyles.boldLabel);

                GUILayout.Space(10f);
                GUILayout.EndVertical();

            }
        }
        else {

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Space(10f);

            GUILayout.Label("Not available in Play Mode", EditorStyles.boldLabel);

            GUILayout.Space(10f);
            GUILayout.EndVertical();

        }
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {



            }

        }
    }

}

