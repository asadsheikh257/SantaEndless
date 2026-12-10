﻿using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using InfiniteRunnerEngine3D.EditorTools;
using UnityEngine.SceneManagement;

public partial class D3RunnerTitleSceneEditor : EditorWindow
{
    private static D3RunnerTitleSceneEditor window;

    private D3TitleScene titleScene;
    private D3RunnerGame gameM;

    private int selectedTab = 0;
    private readonly string[] tabs = { "Edit the Game", "Tools", "Help & Workflow", "Advanced Tools" };
    private Vector2 hubScroll;
    private bool contextCacheDirty = true, showShaders;
    private D3TitleScene[] titleCandidates = new D3TitleScene[0];
    private D3RunnerGame[] gameCandidates = new D3RunnerGame[0];
    private D3PatternSystem[] patternCandidates = new D3PatternSystem[0];
    private D3PatternSystem patternContext;
    private Component comparisonContext;
    private GameObject diagnosticContext;
    private int titleSection, gameSection;
    private readonly string[] titleSections = { "Game Config", "Levels", "Audio", "UI", "Shop / IAP", "Ads", "Help / Contact" };
    private readonly string[] gameSections = { "Game Manager", "Curved World", "Main Camera", "Audio", "Levels", "Obstacles", "Enemy", "Buildings", "Collectables", "Patterns", "UI", "Ads", "Instantiate Objects", "Input / Touch", "Help / Contact" };

    private const string ShadersResourcesFolder = "Assets/3D Runner Engine/Resources/Shaders";
    private static readonly string[] ShaderPackages =
    {
        "Shader Build-In.unitypackage",
       // "Shader HDRP.unitypackage",
        "Shader URP.unitypackage"
    };

    private const string CurvedWorldRelative = "Assets/3D Runner Engine/CurvedWorld/";

    private void OnEnable()
    {
        if (taskReport == null) reportStatus = null;
        RefreshReferences();
        EditorApplication.hierarchyChanged += InvalidateContexts;
        Undo.undoRedoPerformed += InvalidateContexts;
        EditorApplication.projectChanged += InvalidateTaskReport;
        ObjectChangeEvents.changesPublished += TaskObjectsChanged;
        EditorApplication.delayCall += EnsureTaskContext;
        EditorSceneManager.activeSceneChangedInEditMode += ActiveTaskSceneChanged;
        EditorApplication.hierarchyChanged += RefreshTaskAvailability;
    }

    private void OnDisable()
    {
        EditorApplication.hierarchyChanged -= InvalidateContexts;
        Undo.undoRedoPerformed -= InvalidateContexts;
        EditorApplication.projectChanged -= InvalidateTaskReport;
        ObjectChangeEvents.changesPublished -= TaskObjectsChanged;
        EditorApplication.delayCall -= EnsureTaskContext;
        EditorSceneManager.activeSceneChangedInEditMode -= ActiveTaskSceneChanged;
        EditorApplication.hierarchyChanged -= RefreshTaskAvailability;
    }

    [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Welcome Window", false, 1)]
    public static void Init()
    {
        window = GetWindow<D3RunnerTitleSceneEditor>(true, "Welcome To 3D Runner Editor");
        window.minSize = new Vector2(660, 740);
        window.EnsureTaskContext();
        window.Show();
    }

    [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Online Manual", false, 0)]
    public static void OpenOnlineManual() =>
        Application.OpenURL("https://denvzla-estudio.gitbook.io/infinite-runner-engine-3d/");

    [MenuItem("Denvzla Estudio/Official Website", false, 2)]
    public static void OpenOfficialWebsite() =>
        Application.OpenURL("https://denvzlaestudio.com");

    [MenuItem("Denvzla Estudio/Forum Oficial", false, 1)]
    public static void OpenOfficialForum() =>
        Application.OpenURL("https://denvzlaestudio.proboards.com/");

    private void RefreshReferences()
    {
        // Initial navigation context only. Later hierarchy events never replace explicit choices.
        if (!titleScene) titleScene = IRE3DEditorSafety.Unique<D3TitleScene>(Selection.activeGameObject);
        if (!gameM) gameM = IRE3DEditorSafety.Unique<D3RunnerGame>(Selection.activeGameObject);
        InvalidateContexts();
    }

    private void InvalidateContexts() { contextCacheDirty = true; InvalidateTaskReport(); Repaint(); }

    private static T[] LoadedContexts<T>() where T : Component
    {
        var list = new List<T>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded || EditorSceneManager.IsPreviewScene(scene)) continue;
            foreach (var root in scene.GetRootGameObjects()) list.AddRange(root.GetComponentsInChildren<T>(true));
        }
        return list.ToArray();
    }

    private static string ContextLabel(Component c) => c.gameObject.scene.name + " / " + AnimationUtility.CalculateTransformPath(c.transform, null);

    private static T ChooseContext<T>(string label, T current, T[] choices) where T : Component
    {
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        current = EditorGUILayout.ObjectField(current, typeof(T), true) as T;
        if (choices.Length > 0)
        {
            int index = System.Array.IndexOf(choices, current) + 1;
            var names = new[] { "Choose from loaded scenes (includes inactive objects)" }.Concat(choices.Select(ContextLabel)).ToArray();
            int next = EditorGUILayout.Popup(index, names);
            if (next != index) current = next == 0 ? null : choices[next - 1];
        }
        if (current) EditorGUILayout.LabelField(ContextLabel(current), EditorStyles.wordWrappedMiniLabel);
        else EditorGUILayout.HelpBox("Drag the matching component from the Hierarchy, or choose a loaded-scene candidate above. No objects are created or assigned by this selector.", MessageType.Info);
        return current;
    }

    private void OnGUI()
    {
        DrawTaskHub();
    }

    // Previous section bodies remain available for their original actions and guidance.
    private void DrawPreviousHub()
    {
        using var ire3dVisual = IRE3DEditorTheme.BeginWindow(this, "Infinite Runner Engine 3D", "Choose a context, configure content, then review relationships and scene health", maximumBannerHeight: Mathf.Min(240f, position.height * 0.28f));
        if (contextCacheDirty)
        {
            titleCandidates = LoadedContexts<D3TitleScene>();
            gameCandidates = LoadedContexts<D3RunnerGame>();
            patternCandidates = gameM ? IRE3DEditorSafety.Candidates<D3PatternSystem>(gameM) : LoadedContexts<D3PatternSystem>();
            contextCacheDirty = false;
        }
        var styleCenter = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        int nextTab = IRE3DEditorTheme.Tabs("WelcomeHub", tabs, selectedTab);
        if (nextTab != selectedTab) hubScroll = Vector2.zero;
        selectedTab = nextTab;
        using var scrolling = new EditorGUILayout.ScrollViewScope(hubScroll);
        hubScroll = scrolling.scrollPosition;
        switch (selectedTab)
        {
            case 0: DrawContexts(); break;
            case 1: DrawTools(); break;
            case 2: DrawWorkflow(); break;
            case 3: DrawAdvanced(styleCenter); break;
        }
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUILayout.HelpBox(
           "Remember to keep the Template Updated for better performance.\n" +
           "Your Rating is important. Go to Unity Asset Store and leave your comment.",
           MessageType.Info);
        if (GUILayout.Button("Visit Infinite Runner Engine 3D in Unity Asset Store"))
        {
            Application.OpenURL("https://assetstore.unity.com/packages/templates/systems/infinite-runner-engine-3d-60326");
        }
        GUILayout.EndVertical();
    }

    private void DrawContexts()
    {
        using (IRE3DEditorTheme.Panel("Title / Shop", "Menus, products, character selection and starting a run. Navigation only; edit values in the existing Inspector."))
        {
            titleScene = ChooseContext("Title / Shop context", titleScene, titleCandidates);
            titleSection = EditorGUILayout.Popup("Inspector section", titleSection, titleSections);
            using (new EditorGUI.DisabledScope(!titleScene))
                if (GUILayout.Button("Open Title / Shop section in Inspector")) OpenInspector(titleScene, "TitleScene", titleSection);
        }
        using (IRE3DEditorTheme.Panel("Game", "Configure the runner, camera, audio, libraries, patterns and input. Each context belongs to the scene shown below."))
        {
            var next = ChooseContext("Game context", gameM, gameCandidates);
            if (next != gameM) { gameM = next; patternContext = null; InvalidateContexts(); }
            gameSection = EditorGUILayout.Popup("Inspector section", gameSection, gameSections);
            using (new EditorGUI.DisabledScope(!gameM))
                if (GUILayout.Button("Open Game section in Inspector")) OpenInspector(gameM, "GameScene", gameSection);
        }
        EditorGUILayout.HelpBox("These choices are navigation state, not scene references. Multiple managers are listed explicitly; changing the Hierarchy selection does not replace your choices. A locked Inspector must be unlocked to follow the selected object.", MessageType.None);
    }

    private static void OpenInspector(Component owner, string key, int section)
    {
        if (!owner) return;
        SessionState.SetInt("IRE3D.Tab." + key, section);
        PingAndSelect(owner.gameObject);
        EditorApplication.ExecuteMenuItem("Window/General/Inspector");
    }

    private void DrawTools()
    {
        IRE3DEditorTheme.PanelHeading("Diagnostic scope — choose explicitly");
        diagnosticContext = EditorGUILayout.ObjectField("Root / prefab", diagnosticContext, typeof(GameObject), true) as GameObject;
        using (new EditorGUI.DisabledScope(!titleScene))
            if (GUILayout.Button("Use selected Title / Shop root")) diagnosticContext = titleScene.transform.root.gameObject;
        using (new EditorGUI.DisabledScope(!gameM))
            if (GUILayout.Button("Use selected Game root")) diagnosticContext = gameM.transform.root.gameObject;
        if (!diagnosticContext) EditorGUILayout.HelpBox("Choose a root above, use a context from Edit the Game, or select a scene/root inside the diagnostic window. Nothing is analyzed on opening.", MessageType.Info);
        ToolCard("Scene Health", "Check managers, missing references and scene destinations before testing a scene.",
            "Needs an explicit root, loaded scene or saved scene. Analysis is read-only; optional previewed corrections can modify selected scene instances.",
            "Open Scene Health", () => { IRE3DSceneHealthWindow.Open(diagnosticContext, true); });
        ToolCard("Catalog Links", "Trace product IDs, characters, hoverboards and pattern resources when checking how content is connected.",
            "Needs an explicit root or scene. Read-only; coverage is reported. An optional game catalog must be selected inside the window; no title/game pairing is assumed.",
            "Open Catalog Links", () => { IRE3DCatalogLinksWindow.Open(diagnosticContext, true); });
        using (IRE3DEditorTheme.Panel("Settings Comparison", "Compare verified item or camera settings before copying selected values to one destination."))
        {
            EditorGUILayout.LabelField("Needs two D3Items with the same typeItem, or two D3CameraFollow components. Compare is read-only; Apply changes selected destination fields with Undo. Shared prefab destinations are excluded.", EditorStyles.wordWrappedLabel);
            comparisonContext = EditorGUILayout.ObjectField("Destination context", comparisonContext, typeof(Component), true) as Component;
            bool compatible = !comparisonContext || comparisonContext is D3Item || comparisonContext is D3CameraFollow;
            if (!compatible) EditorGUILayout.HelpBox("Choose D3Item or D3CameraFollow, not a Transform or manager. You can also leave this empty and choose inside Settings Comparison.", MessageType.Warning);
            using (new EditorGUI.DisabledScope(!compatible))
                if (GUILayout.Button("Open Settings Comparison")) IRE3DSettingsComparisonWindow.OpenFor(comparisonContext);
        }
        using (IRE3DEditorTheme.Panel("Visual Pattern Lanes", "Inspect lane cells and assign an existing library entry to one cell without running the game."))
        {
            patternContext = ChooseContext("Pattern System context", patternContext, patternCandidates);
            EditorGUILayout.LabelField("Needs D3PatternSystem. If a Game context is selected, candidates come from that context. Viewing is read-only; Apply changes one cell index with Undo. Occupation is estimated. The numeric editor remains available.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Open Visual Pattern Lanes")) IRE3DPatternLanesWindow.Open(patternContext);
        }
    }

    private static void ToolCard(string title, string purpose, string scope, string action, System.Action open)
    {
        using (IRE3DEditorTheme.Panel(title, purpose))
        {
            EditorGUILayout.LabelField(scope, EditorStyles.wordWrappedLabel);
            if (GUILayout.Button(action)) open();
        }
    }

    private void DrawWorkflow()
    {
        using (IRE3DEditorTheme.Panel("A practical workflow", "Start with an existing scene and keep identity fields and catalog order unchanged."))
        {
            EditorGUILayout.LabelField("1. Edit the Game: choose the Title / Shop or Game context and open the relevant Inspector section. Configure references and values there.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("2. Tools > Visual Pattern Lanes: choose the matching Pattern System, mode and pattern. Inspect cells; apply an existing resource index only when intended. Use the original numeric editor for its other controls.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("3. Catalog Links: analyze the intended scope and inspect its coverage before interpreting resource relationships. Follow results to the original components.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("4. Scene Health: analyze references and destinations, open the affected Inspector, then re-analyze. Review any correction preview before applying it.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("5. Settings Comparison: choose compatible source/destination components, compare, select fields and apply. Cancel does not edit anything. Save changes yourself only after reviewing them.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Open Online Manual")) OpenOnlineManual();
            if (GUILayout.Button("Open Official Website")) OpenOfficialWebsite();
            if (GUILayout.Button("Open Support Forum")) OpenOfficialForum();
        }
    }

    private void DrawAdvanced(GUIStyle styleCenter)
    {
        using (IRE3DEditorTheme.Panel("Scene template actions", "Explicit content-changing actions. Choosing this section does not create, remove or save anything."))
        {
            EditorGUILayout.HelpBox("Remove deletes only the selected manager GameObject and all its children, with Undo. It does not delete a scene file, clear unrelated roots, or create a replacement. Creation instantiates a resource template in the currently active scene; it does not create a new .unity file. Choose contexts in Edit the Game first.", MessageType.Warning);
            DrawGameEditorUI(styleCenter);
            DrawTitleSceneUI(styleCenter);
            if (!titleScene && !gameM) DrawCreateSceneUI(styleCenter);
        }
        using (IRE3DEditorTheme.Panel("Validation — choose the right check", "Existing Validation menu entries remain available for compatibility."))
        {
            EditorGUILayout.LabelField("For configuring your game: use Scene Health for references and scene destinations, or Catalog Links for relationships. These tools do not require the internal test project.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Open Scene Health for selected diagnostic scope")) IRE3DSceneHealthWindow.Open(diagnosticContext, true);
            EditorGUILayout.LabelField("Development / troubleshooting: Validation > Observe read-only editing (20 seconds) snapshots the active scene, watches serialized values and dirty state, and writes a PASS/FAIL log. Navigate only during the observation; do not edit. This does not validate gameplay or purchases.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Start 20-second read-only navigation observation")) IRE3DPhase1Checks.Observe();
            EditorGUILayout.LabelField("Internal regression suites (IRE3DPhase*Checks / IRE3DFunctionalPhase*Checks) are explicit batchmode entry points for a marked isolated test copy. They create temporary fixtures and are not setup tools. They are not additional entries in the Validation submenu and are not run by Welcome.", EditorStyles.wordWrappedLabel);
        }
        showShaders = EditorGUILayout.Foldout(showShaders, "Existing shader tools — advanced, changes assets when executed", true);
        if (showShaders) DrawShadersUI(styleCenter);
    }

    private void DrawGameEditorUI(GUIStyle styleCenter)
    {
        if (!gameM) return;

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUILayout.TextArea("Current Scene: Game Editor", styleCenter);
        GUILayout.EndVertical();

        if (GUILayout.Button("Edit in the Inspector Window"))
        {
            PingAndSelect(gameM.gameObject);
        }
        GUILayout.Space(10f);

        if (GUILayout.Button("Remove selected Game manager hierarchy (Undo)"))
        {
            if (!EditorUtility.DisplayDialog("Remove selected hierarchy", "Remove " + ContextLabel(gameM) + " and all its children? No scene file is deleted and no replacement is created.", "Remove hierarchy", "Cancel")) return;
            Undo.DestroyObjectImmediate(gameM.gameObject);
            gameM = null;
        }
    }

    private void DrawTitleSceneUI(GUIStyle styleCenter)
    {
        if (!titleScene) return;

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUILayout.TextArea("Current Scene: Title And Shop Editor", styleCenter);
        GUILayout.EndVertical();

        if (GUILayout.Button("Edit in the Inspector Window"))
        {
            PingAndSelect(titleScene.gameObject);
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("Remove selected Title / Shop hierarchy (Undo)"))
        {
            if (!EditorUtility.DisplayDialog("Remove selected hierarchy", "Remove " + ContextLabel(titleScene) + " and all its children? No scene file is deleted and no replacement is created.", "Remove hierarchy", "Cancel")) return;
            Undo.DestroyObjectImmediate(titleScene.gameObject);
            titleScene = null;
        }
    }

    private void DrawCreateSceneUI(GUIStyle styleCenter)
    {
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUILayout.LabelField("No Title / Shop or Game context selected. Existing managers may still be present; choose them in Edit the Game before deciding to add a template.", EditorStyles.wordWrappedLabel);
        GUILayout.EndVertical();

        if (GUILayout.Button("Instantiate Title / Shop template in active scene"))
        {
            CreateSceneFromPrefab("Game/3DRunnerTitleScene", "3DRunnerTitleScene");
            Debug.Log("Infinity Runner Title And Shop Scene Prefabs Created!");
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("Instantiate Game template in active scene"))
        {
            CreateSceneFromPrefab("Game/3DRunnerGameScene", "3DRunnerGameScene");
            Debug.Log("Infinity Runner Game Prefabs Created!");
        }
    }

    private void CreateSceneFromPrefab(string resourcePath, string newName)
    {
        GameObject obj = Instantiate(Resources.Load<GameObject>(resourcePath));
        Undo.RegisterCreatedObjectUndo(obj, "Create " + newName);
        obj.name = newName;
        obj.transform.position = Vector3.zero;
    }

    private static void PingAndSelect(GameObject obj)
    {
        EditorGUIUtility.PingObject(obj);
        Selection.activeGameObject = obj;
        SceneView.lastActiveSceneView?.FrameSelected();
    }

    private Vector2 _shaderScroll;
    private string _statusMsg;

    private enum PipelineSet { None, BuiltIn, URP,/* HDRP */}

    private void DrawShadersUI(GUIStyle styleCenter)
    {
        EditorGUILayout.LabelField("Install Shaders (only 1 active)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "The Shaders packages must be in Assets/3D Runner Engine/Resources/Shaders.\n" +
            "They will be installed in 'Assets/3D Runner Engine/CurvedWorld'.\n" +
            "If you want to change pipelines, clean that folder first to avoid 'unrecognized shader' errors.",
            MessageType.Info);

        bool curvedWorldExists = Directory.Exists(CurvedWorldRelative);
        bool curvedWorldHasFiles = curvedWorldExists && Directory.GetFileSystemEntries(CurvedWorldRelative).Length > 0;

        using (new EditorGUILayout.VerticalScope("box"))
        {
            EditorGUILayout.LabelField("Destination:", CurvedWorldRelative);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = curvedWorldExists;
                if (GUILayout.Button("Open Folder"))
                {
                    EditorUtility.RevealInFinder(CurvedWorldRelative);
                }
                GUI.enabled = true;

                if (GUILayout.Button("Clean Folder (Reset)"))
                {
                    if (EditorUtility.DisplayDialog("Clean CurvedWorld",
                        "This will erase the contents of '" + CurvedWorldRelative + "' and your .goal. Continue?",
                        "Yes, clean", "Cancel"))
                    {
                        SafeDeleteDirectory(CurvedWorldRelative);
                        AssetDatabase.Refresh();
                        _statusMsg = "CurvedWorld folder cleaned.";
                    }
                }
            }
        }

        _shaderScroll = EditorGUILayout.BeginScrollView(_shaderScroll);
        foreach (var pkg in ShaderPackages)
        {
            DrawShaderPackageRow(pkg, curvedWorldHasFiles);
        }
        EditorGUILayout.EndScrollView();

        if (curvedWorldHasFiles)
        {
            EditorGUILayout.LabelField("Update Materials", EditorStyles.boldLabel);

            var activeSet = DetectActivePipelineSet();
            EditorGUILayout.LabelField("Detected:", activeSet.ToString());

            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = activeSet != PipelineSet.None;
                if (GUILayout.Button("Update Scene Materials"))
                {
                    int changed = UpdateSceneMaterials(activeSet);
                    _statusMsg = $"Scene materials updated: {changed}";
                }
                if (GUILayout.Button("Update All Project Materials"))
                {
                    int changed = UpdateProjectMaterials(activeSet);
                    _statusMsg = $"Project materials updated: {changed}";
                }
                GUI.enabled = true;
            }
            EditorGUILayout.HelpBox(
                "Rules:\n" +
                "- Built-In: CurvedSurface (opaque), CurvedSurfaceAlpha / CurvedSurfaceAdditive (transparent).\n" +
                "- URP: CurvedSurfaceURPCurvedSurface (opaque), CurvedSurfaceURPLitAlpha / CurvedSurfaceURPUnlitAlpha (transparent).\n", /*+
                "- HDRP: CurvedSurfaceHDRP_Opaque (opaque), CurvedSurfaceHDRP_Transparent / CurvedSurfaceHDRP_UnlitAlpha (transparent).",*/
                MessageType.None);

        }

        if (!string.IsNullOrEmpty(_statusMsg))
        {
            EditorGUILayout.HelpBox(_statusMsg, MessageType.None);
        }
    }

    private void DrawShaderPackageRow(string packageFileName, bool curvedWorldHasFiles)
    {
        using (new EditorGUILayout.HorizontalScope("box"))
        {
            GUILayout.Label(Path.GetFileNameWithoutExtension(packageFileName), GUILayout.Width(220));

            string projectRelativePath = Path.Combine(ShadersResourcesFolder, packageFileName).Replace("\\", "/");
            bool exists = File.Exists(projectRelativePath);

            if (!exists)
            {
                EditorGUILayout.HelpBox("Not found:" + projectRelativePath, MessageType.Warning);
                GUI.enabled = false;
                GUILayout.Button("Install");
                GUI.enabled = true;
                return;
            }

            if (curvedWorldHasFiles)
            {
                GUI.enabled = false;
                if (GUILayout.Button("Install")) { }
                GUI.enabled = true;
                GUILayout.Label("Clean the folder before installing another one.");
                return;
            }

            if (GUILayout.Button("Install"))
            {
                InstallShaderPackage(projectRelativePath);
            }
        }
    }

    private static void InstallShaderPackage(string projectRelativePath)
    {
        string absolute = ToAbsoluteProjectPath(projectRelativePath);
        if (!File.Exists(absolute))
        {
            EditorUtility.DisplayDialog("Install Shaders", "The package cannot be found:\n" + absolute, "Ok");
            return;
        }

        if (!Directory.Exists(CurvedWorldRelative))
        {
            Directory.CreateDirectory(CurvedWorldRelative);
            AssetDatabase.Refresh();
        }

        bool interactive = false;
        UnityEditor.AssetPackage.Package.Import(absolute, interactive);
        EditorUtility.DisplayDialog("Install Shaders", "Installation completed from:\n" + projectRelativePath, "Ok");
    }

    private static void SafeDeleteDirectory(string projectRelativeDir)
    {
        if (Directory.Exists(projectRelativeDir))
        {
            FileUtil.DeleteFileOrDirectory(projectRelativeDir);
            var meta = projectRelativeDir.TrimEnd('/') + ".meta";
            if (File.Exists(meta)) FileUtil.DeleteFileOrDirectory(meta);
        }
    }

    private static string ToAbsoluteProjectPath(string projectRelativePath)
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName.Replace("\\", "/");
        return Path.GetFullPath(Path.Combine(projectRoot, projectRelativePath)).Replace("\\", "/");
    }

    private static string NormalizeShaderName(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        // Quita espacios y compara en minúsculas para tolerar variantes tipo "Denvzla Estudio" vs "DenvzlaEstudio"
        return new string(s.Where(ch => !char.IsWhiteSpace(ch)).ToArray()).ToLowerInvariant();
    }

    private static bool ShaderNameMatches(string shaderName, string desired)
    {
        if (string.IsNullOrEmpty(shaderName) || string.IsNullOrEmpty(desired)) return false;

        var a = NormalizeShaderName(shaderName);
        var b = NormalizeShaderName(desired);

        if (a == b) return true;
        if (a.EndsWith("/" + b)) return true;
        if (a.EndsWith(b)) return true;
        return false;
    }

    private static Shader FindShaderSmart(IEnumerable<string> desiredNames)
    {
        if (desiredNames == null) return null;

        // 1) Fast path: Shader.Find para cada candidato exacto
        foreach (var desired in desiredNames)
        {
            if (string.IsNullOrWhiteSpace(desired)) continue;
            var s = Shader.Find(desired);
            if (s) return s;
        }

#if UNITY_EDITOR
    var candidates = desiredNames.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
    if (candidates.Length == 0) return null;

    // 2) Intento con búsqueda “narrow” por último segmento (a menudo coincide con filename/token)
    var preferredGuids = new HashSet<string>();
    foreach (var desired in candidates)
    {
        var token = desired.Split('/').LastOrDefault();
        if (string.IsNullOrEmpty(token)) continue;
        foreach (var g in AssetDatabase.FindAssets($"{token} t:Shader"))
            preferredGuids.Add(g);
    }

    IEnumerable<string> guidsToCheck = preferredGuids;
    if (preferredGuids.Count == 0)
        guidsToCheck = AssetDatabase.FindAssets("t:Shader");

    foreach (var guid in guidsToCheck)
    {
        var path = AssetDatabase.GUIDToAssetPath(guid);
        var sh = AssetDatabase.LoadAssetAtPath<Shader>(path);
        if (!sh) continue;

        var n = sh.name;
        foreach (var desired in candidates)
        {
            if (ShaderNameMatches(n, desired))
                return sh;
        }
    }
#endif

        return null;
    }

    private PipelineSet DetectActivePipelineSet()
    {
        string bi = Path.Combine(CurvedWorldRelative, "Shaders Build-In/Curved").Replace("\\", "/");
        string urp = Path.Combine(CurvedWorldRelative, "Shaders Universal RP").Replace("\\", "/");
        //string hdrp = Path.Combine(CurvedWorldRelative, "Shaders HDRP").Replace("\\", "/");

        bool hasBI = Directory.Exists(bi);
        bool hasURP = Directory.Exists(urp);
      //  bool hasHDRP = Directory.Exists(hdrp);

        if (hasBI && !hasURP /*&& !hasHDRP*/) return PipelineSet.BuiltIn;
        if (!hasBI && hasURP /*&& !hasHDRP*/) return PipelineSet.URP;
        /*if (!hasBI && !hasURP && hasHDRP) return PipelineSet.HDRP;*/

        if (hasBI) return PipelineSet.BuiltIn;
        if (hasURP) return PipelineSet.URP;
        //if (hasHDRP) return PipelineSet.HDRP;
        return PipelineSet.None;
    }

    private struct TargetShaders
    {
        // Ordered from most-preferred to fallback.
        public string[] Opaque;
        public string[] TransparentLit;
        public string[] TransparentUnlitOrAdd;
    }

    private TargetShaders GetTargets(PipelineSet set)
    {
        switch (set)
        {
            case PipelineSet.BuiltIn:
                return new TargetShaders
                {
                    Opaque = new[]
                    {
                    "DenvzlaEstudio/Curved/CurvedSurface",
                    "Denvzla Estudio/Curved/CurvedSurface"
                },
                    TransparentLit = new[]
                    {
                    "DenvzlaEstudio/Curved/CurvedSurfaceAlpha",
                    "Denvzla Estudio/Curved/CurvedSurfaceAlpha",
                    "DenvzlaEstudio/Curved/CurvedSurface Alpha",
                    "Denvzla Estudio/Curved/CurvedSurface Alpha"
                },
                    TransparentUnlitOrAdd = new[]
                    {
                    "DenvzlaEstudio/Curved/CurvedSurfaceAdditive",
                    "Denvzla Estudio/Curved/CurvedSurfaceAdditive",
                    "DenvzlaEstudio/Curved/CurvedSurface Additive",
                    "Denvzla Estudio/Curved/CurvedSurface Additive"
                }
                };

            case PipelineSet.URP:
                return new TargetShaders
                {
                    // NOTE: los nombres varían según versión del paquete URP -> dejamos varios candidatos
                    Opaque = new[]
                    {
                    // Como lo documentas en tu HelpBox
                    "DenvzlaEstudio/Curved/CurvedSurfaceURPCurvedSurface",

                    // Variantes comunes
                    "DenvzlaEstudio/Curved/CurvedSurface Lit",
                    "Denvzla Estudio/Curved/CurvedSurface Lit",
                    "DenvzlaEstudio/Curved/CurvedSurface URP Lit",
                    "DenvzlaEstudio/Curved/CurvedSurfaceURP Lit"
                },
                    TransparentLit = new[]
                    {
                    "DenvzlaEstudio/Curved/CurvedSurfaceURPLitAlpha",
                    "DenvzlaEstudio/Curved/CurvedSurface Lit Alpha",
                    "Denvzla Estudio/Curved/CurvedSurface Lit Alpha",
                    "DenvzlaEstudio/Curved/CurvedSurfaceURP Lit Alpha"
                },
                    TransparentUnlitOrAdd = new[]
                    {
                    "DenvzlaEstudio/Curved/CurvedSurfaceURPUnlitAlpha",
                    "DenvzlaEstudio/Curved/CurvedSurface Unlit Alpha",
                    "Denvzla Estudio/Curved/CurvedSurface Unlit Alpha",
                    "DenvzlaEstudio/Curved/CurvedSurfaceURP Unlit Alpha"
                }
                };

            default:
                return default;
        }
    }

    private int UpdateSceneMaterials(PipelineSet set)
    {
        var mats = new HashSet<Material>();
        foreach (var r in Resources.FindObjectsOfTypeAll<Renderer>())
        {
            if (r == null) continue;
            if (ShouldSkipRenderer(r)) continue;
            var shared = r.sharedMaterials;
            if (shared == null) continue;
            foreach (var m in shared)
                if (m && !ShouldSkipMaterial(m)) 
                    mats.Add(m);
        }
        Debug.Log($"[D3] Unique materials on the scene: {mats.Count}");
        return UpdateMaterialsCore(mats, set);
    }

    private int UpdateProjectMaterials(PipelineSet set)
    {
        var ids = AssetDatabase.FindAssets("t:Material");
        var mats = new HashSet<Material>();
        foreach (var id in ids)
        {
            var path = AssetDatabase.GUIDToAssetPath(id);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat && !ShouldSkipMaterial(mat)) 
                mats.Add(mat);
        }
        Debug.Log($"[D3] Unique materials in the project (leaked): {mats.Count}");
        return UpdateMaterialsCore(mats, set);
    }
    
    
    private static readonly string[] ShaderPrefixesToSkip =
    {
    "textmeshpro/", "tmpro/", "ui/", "ui/unlit/", "textmeshpro/sprite",
    "particles/", "legacy shaders/particles", "fx/", "vfx/", "mobile/particles",
    "sprites/", "skybox/","legacy shaders/sprites", "universal render pipeline/particles"
    };

    private static readonly string[] ShaderContainsToSkip =
    {
    "font", "tmpro", "sprite", "particle", "particles",
    "trail", "line", "fx", "vfx", "effect", "ui","skybox"
    };
    private static bool ShouldSkipShaderName(string shaderName)
    {
        if (string.IsNullOrEmpty(shaderName)) return false;
        shaderName = shaderName.ToLowerInvariant();

        foreach (var p in ShaderPrefixesToSkip)
            if (shaderName.StartsWith(p)) return true;

        foreach (var c in ShaderContainsToSkip)
            if (shaderName.Contains(c)) return true;

        return false;
    }

    private static bool ShouldSkipMaterial(Material m)
    {
        if (m == null) return true;

        if (m.shader != null && ShouldSkipShaderName(m.shader.name)) return true;

        var mn = m.name?.ToLowerInvariant() ?? "";
        foreach (var c in ShaderContainsToSkip)
            if (mn.Contains(c)) return true;

        var path = AssetDatabase.GetAssetPath(m);
        if (!string.IsNullOrEmpty(path))
        {
            var lp = path.ToLowerInvariant();

            if (lp.Contains("/textmesh pro/") || lp.Contains("/tmpro/") || lp.Contains("/fonts/"))
                return true;

        }
        return false;
    }

    private static bool ShouldSkipRenderer(Renderer r)
    {
        if (r == null) return true;

        if (r is ParticleSystemRenderer) return true;
        if (r is TrailRenderer) return true;
        if (r is LineRenderer) return true;
#if UNITY_2D_COMMON 
    if (r is SpriteRenderer) return true;
#endif

        var go = r.gameObject;
        var tmpType = System.Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro");
        if (tmpType != null && go.GetComponent(tmpType) != null) return true;
        if (go.GetComponentInParent<Canvas>() != null) return true;

        return false;
    }


    private int UpdateMaterialsCore(IEnumerable<Material> materials, PipelineSet set)
    {
        var map = GetTargets(set);
        int changed = 0;

        foreach (var mat in materials)
        {
            if (mat == null) continue;
            if (ShouldSkipMaterial(mat)) continue;
            bool isTransparent = IsTransparent(mat);
            bool isAdditive = IsAdditive(mat);
            bool isUnlit = IsUnlit(mat);

            string[] targetCandidates;
            if (!isTransparent)
            {
                targetCandidates = map.Opaque;
            }
            else
            {
                if (set == PipelineSet.BuiltIn)
                    targetCandidates = isAdditive ? map.TransparentUnlitOrAdd : map.TransparentLit;
                else
                    targetCandidates = isUnlit ? map.TransparentUnlitOrAdd : map.TransparentLit;
            }

            var targetShader = FindShaderSmart(targetCandidates);
            if (targetShader == null)
            {
                var names = targetCandidates != null ? string.Join(" | ", targetCandidates) : "<null>";
                Debug.LogWarning($"[D3] No matching shader was found. Candidates: {names}");
                continue;
            }

            if (mat.shader == targetShader) continue;

            CopyCommonPropsAndSwap(mat, targetShader);
            EditorUtility.SetDirty(mat);
            changed++;
        }

        if (changed > 0)
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.MarkAllScenesDirty();
        }

        return changed;
    }

 
    private static bool IsTransparent(Material m)
    {
        if (m == null) return false;

        if (m.renderQueue >= 2500) return true;

        if (m.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT")) return true;
        if (m.IsKeywordEnabled("_ALPHATEST_ON")) return true;
        if (m.IsKeywordEnabled("_ALPHABLEND_ON")) return true;

        var sn = m.shader ? m.shader.name.ToLowerInvariant() : "";
        if (sn.Contains("transparent") || sn.Contains("alpha") || sn.Contains("fade")) return true;

        string rqTag = m.GetTag("RenderType", false, "");
        if (rqTag.Contains("Transparent")) return true;

        return false;
    }

    private static bool IsAdditive(Material m)
    {
        if (m == null) return false;
        var sn = m.shader ? m.shader.name.ToLowerInvariant() : "";
        if (sn.Contains("add") || sn.Contains("additive")) return true;
        string bt = m.GetTag("BlendOp", false, "").ToLowerInvariant();
        if (bt.Contains("add")) return true;
        return false;
    }

    private static bool IsUnlit(Material m)
    {
        if (m == null) return false;
        var sn = m.shader ? m.shader.name.ToLowerInvariant() : "";
        if (sn.Contains("unlit")) return true;
        if (m.IsKeywordEnabled("_UNLIT")) return true;
        return false;
    }

    private static void CopyCommonPropsAndSwap(Material m, Shader target)
    {
        Texture mainTex = null;
        Color color = Color.white;

        if (m.HasProperty("_MainTex")) mainTex = m.GetTexture("_MainTex");
        if (m.HasProperty("_BaseMap") && mainTex == null) mainTex = m.GetTexture("_BaseMap");

        if (m.HasProperty("_Color")) color = m.GetColor("_Color");
        else if (m.HasProperty("_BaseColor")) color = m.GetColor("_BaseColor");

        m.shader = target;

        if (mainTex && m.HasProperty("_MainTex")) m.SetTexture("_MainTex", mainTex);
        if (mainTex && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);

        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
    }
}
