using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using InfiniteRunnerEngine3D.EditorTools;

// Presentation for the existing Welcome Window, not a second window or inspector.
public partial class D3RunnerTitleSceneEditor
{
    private GameObject taskRoot;
    private Scene taskScene;
    private int task, shopPage, patternMode, patternNumber, reviewMode, reviewPage, productFilter;
    private string productSearch = "", reportStatus;
    private bool advanced, reportStale = true;
    private Vector2 advancedScroll, taskNavigationScroll;
    private Component resolvedChoice;
    private IRE3DDiagnosticReport taskReport;
    private readonly IRE3DShopCompactView taskShop = new IRE3DShopCompactView();
    private readonly string[] taskNames = { "Configure Game", "Configure Shop & Menu", "Edit Patterns", "Review Configuration", "Compare Settings" };

    private void TaskObjectsChanged(ref ObjectChangeEventStream changes) => InvalidateTaskReport();
    private void InvalidateTaskReport() { reportStale = true; Repaint(); }
    private bool LeaveProposal() => taskShop.ConfirmDiscard();
    private void ResetTaskContext() { resolvedChoice = null; taskReport = null; reportStatus = null; reportStale = true; patternNumber = 0; taskShop.Discard(); }

    // Window context only. Called on opening or an explicit task/page change, never on repaint.
    private static string HierarchyOrder(Component component)
    {
        string key = "";
        for (var t = component.transform; t; t = t.parent) key = t.GetSiblingIndex().ToString("D8") + "/" + key;
        return key;
    }
    private Component[] TaskCandidates(GameObject root)
    {
        if (!root) return Array.Empty<Component>();
        var types = task == 4 ? new[] { typeof(D3Item), typeof(D3CameraFollow) }
            : task == 3 ? new[] { typeof(D3TitleScene), typeof(D3RunnerGame), typeof(D3PatternSystem), typeof(D3ShopCharacter) }
            : new[] { RequiredType };
        return types.SelectMany(t => root.GetComponentsInChildren(t, true).Cast<Component>())
            .OrderBy(HierarchyOrder, StringComparer.Ordinal).ThenBy(c => c.GetType().FullName, StringComparer.Ordinal).ToArray();
    }
    private void EnsureTaskContext()
    {
        minSize = new Vector2(660, 740);
        DetectSceneContext(SceneManager.GetActiveScene(), true);
    }
    private bool TaskAvailable(int index)
    {
        if (!taskRoot || !taskRoot.scene.IsValid() || !taskRoot.scene.isLoaded) return false;
        switch (index)
        {
            case 0: return LocalCandidates(typeof(D3RunnerGame)).Length > 0;
            case 1: return LocalCandidates(typeof(D3TitleScene)).Length > 0 || LocalCandidates(typeof(D3ShopCharacter)).Length > 0;
            case 2: return LocalCandidates(typeof(D3PatternSystem)).Length > 0;
            case 3: return true;
            case 4: return LocalCandidates(typeof(D3Item)).Length > 0 || LocalCandidates(typeof(D3CameraFollow)).Length > 0;
            default: return false;
        }
    }
    private string TaskRequirement(int index) => index == 0 ? "Requires a gameplay scene (D3RunnerGame)." : index == 1 ? "Requires a title/shop scene." : index == 2 ? "Requires a D3PatternSystem in this context." : index == 3 ? "Requires a loaded scene object." : "Requires a D3Item or D3CameraFollow in this context.";
    private Component[] SceneSystems(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded || EditorSceneManager.IsPreviewScene(scene)) return Array.Empty<Component>();
        var types = new[] { typeof(D3TitleScene), typeof(D3RunnerGame), typeof(D3ShopCharacter), typeof(D3PatternSystem), typeof(D3Item), typeof(D3CameraFollow) };
        return scene.GetRootGameObjects().SelectMany(r => types.SelectMany(t => r.GetComponentsInChildren(t, true).Cast<Component>()))
            .OrderBy(HierarchyOrder, StringComparer.Ordinal).ThenBy(c => Array.IndexOf(types, c.GetType())).ToArray();
    }
    private void SelectCompatibleTask(bool infer)
    {
        if (infer || !TaskAvailable(task))
            task = TaskAvailable(1) ? 1 : TaskAvailable(0) ? 0 : TaskAvailable(2) ? 2 : TaskAvailable(4) ? 4 : 3;
        if (task == 1 && (shopPage == 0 ? LocalCandidates(typeof(D3ShopCharacter)).Length == 0 : LocalCandidates(typeof(D3TitleScene)).Length == 0))
            shopPage = LocalCandidates(typeof(D3ShopCharacter)).Length > 0 ? 0 : 5;
        var candidates = TaskCandidates(taskRoot);
        if (!candidates.Contains(resolvedChoice)) resolvedChoice = candidates.FirstOrDefault();
        Repaint();
    }
    private void DetectSceneContext(Scene scene, bool preserve)
    {
        if (preserve && taskRoot && taskRoot.scene == scene && scene.isLoaded) { SelectCompatibleTask(false); return; }
        if (!LeaveProposal()) return;
        var first = SceneSystems(scene).FirstOrDefault();
        ResetTaskContext();
        taskRoot = first ? first.gameObject : null;
        taskScene = scene;
        resolvedChoice = first;
        SelectCompatibleTask(true);
    }
    private void ActiveTaskSceneChanged(Scene previous, Scene next) => DetectSceneContext(next, false);
    private void RefreshTaskAvailability()
    {
        if (!taskRoot) DetectSceneContext(taskScene.IsValid() && taskScene.isLoaded ? taskScene : SceneManager.GetActiveScene(), false);
        else if (!TaskAvailable(task) && LeaveProposal()) SelectCompatibleTask(false);
    }

    private void DrawTaskHub()
    {
        using var theme = IRE3DEditorTheme.BeginWindow(this, "Infinite Runner Engine 3D", "Choose a context, then the task you want to complete", maximumBannerHeight: Mathf.Min(190, position.height * .23f));
        DrawTaskContext();
        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(185)))
            using (var navigationScroll = new EditorGUILayout.ScrollViewScope(taskNavigationScroll))
            { taskNavigationScroll = navigationScroll.scrollPosition; DrawTaskNavigation(); }
            using (new EditorGUILayout.VerticalScope())
            {
                using var scrolling = new EditorGUILayout.ScrollViewScope(hubScroll);
                hubScroll = scrolling.scrollPosition;
                float previousLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = Mathf.Min(180, (position.width - 220) * .4f);
                try
                {
                EditorGUILayout.LabelField(taskNames[task], EditorStyles.boldLabel);
                if (!TaskAvailable(task)) EditorGUILayout.HelpBox(TaskRequirement(task) + " Choose a compatible object or explicitly select another loaded scene above.", MessageType.Info);
                else switch (task)
                {
                    case 0: DrawConfigureGame(); break;
                    case 1: DrawConfigureShop(); break;
                    case 2: DrawPatternTask(); break;
                    case 3: DrawReviewTask(); break;
                    case 4: DrawComparisonTask(); break;
                }
                }
                finally { EditorGUIUtility.labelWidth = previousLabelWidth; }
            }
        }
        GUILayout.Space(8);
        advanced = EditorGUILayout.Foldout(advanced, "Advanced — templates, removal, shaders and development checks", true);
        if (advanced)
        {
            using var advancedScrolling = new EditorGUILayout.ScrollViewScope(advancedScroll, GUILayout.Height(120));
            advancedScroll = advancedScrolling.scrollPosition;
            // Existing actions operate only on explicitly resolved context, never on stale legacy selectors.
            titleScene = Resolve<D3TitleScene>(); gameM = Resolve<D3RunnerGame>(); diagnosticContext = taskRoot;
            DrawAdvanced(new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter });
        }
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Manual")) OpenOnlineManual();
            if (GUILayout.Button("Support")) OpenOfficialForum();
            if (GUILayout.Button("Website")) OpenOfficialWebsite();
            if (GUILayout.Button("Asset Store")) Application.OpenURL("https://assetstore.unity.com/packages/templates/systems/infinite-runner-engine-3d-60326");
        }
        if (GUILayout.Button("Workflow guidance", EditorStyles.linkLabel)) EditorUtility.DisplayDialog("Workflow", "Configure existing objects in their Inspectors. Edit individual products here; review each proposal before Apply. Choose a pattern before opening the visual lane editor. Analyze the intended scope to review references and relationships. Compare only compatible components. Save changes yourself after reviewing them. Keep the template updated; the manual and support links remain available.", "Close");
    }

    private void DrawTaskNavigation()
    {
        for (int i = 0; i < taskNames.Length; i++)
        {
            var rect = GUILayoutUtility.GetRect(70, 42, GUILayout.ExpandWidth(true));
            bool available = TaskAvailable(i);
            EditorGUI.DrawRect(rect, i == task && available ? new Color(.76f, .035f, .065f) : new Color(.13f, .16f, .18f));
            var style = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true, padding = new RectOffset(5,5,3,3) };
            style.normal.textColor = Color.white;
            style.hover.textColor = style.active.textColor = style.focused.textColor = Color.white;
            using (new EditorGUI.DisabledScope(!available))
                if (GUI.Button(rect, new GUIContent(taskNames[i], available ? "" : TaskRequirement(i)), style) && i != task && LeaveProposal()) { task = i; hubScroll = Vector2.zero; SelectCompatibleTask(false); }
            if (!available) EditorGUILayout.LabelField(TaskRequirement(i), EditorStyles.wordWrappedMiniLabel);
        }
    }

    private void DrawTaskContext()
    {
        var scenes = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).Where(s => s.isLoaded && !EditorSceneManager.IsPreviewScene(s)).ToArray();
        int current = Array.FindIndex(scenes, s => s == taskScene) + 1;
        int next = EditorGUILayout.Popup("Scene", current, new[] { "Choose a loaded scene" }.Concat(scenes.Select(s => string.IsNullOrEmpty(s.name) ? "Untitled (unsaved scene)" : s.name)).ToArray());
        if (next != current) DetectSceneContext(next == 0 ? default : scenes[next-1], false);
        var picked = EditorGUILayout.ObjectField("Object", taskRoot, typeof(GameObject), true) as GameObject;
        if (picked != taskRoot && LeaveProposal())
        {
            if (!picked || (!EditorUtility.IsPersistent(picked) && picked.scene.IsValid() && picked.scene.isLoaded))
            { taskRoot = picked; if (picked) taskScene = picked.scene; ResetTaskContext(); SelectCompatibleTask(false); }
        }
        if (taskScene.IsValid() && taskScene.isLoaded)
        {
            var roots = taskScene.GetRootGameObjects();
            int rootIndex = Array.IndexOf(roots, taskRoot) + 1;
            int selectedRoot = EditorGUILayout.Popup("Scene roots", rootIndex, new[] { "Choose root or drag a specific object above" }.Concat(roots.Select(r => r.name)).ToArray());
            if (selectedRoot != rootIndex && LeaveProposal()) { taskRoot = selectedRoot == 0 ? null : roots[selectedRoot-1]; ResetTaskContext(); SelectCompatibleTask(false); }
        }
        if (!taskRoot)
        {
            EditorGUILayout.HelpBox("No compatible system in the selected scene. Choose a loaded scene above or a scene object for read-only review. No other scene is selected automatically.", MessageType.Info);
            foreach (var other in scenes.Where(s => s != taskScene))
            {
                var candidate = SceneSystems(other).FirstOrDefault();
                if (candidate && GUILayout.Button("Use " + other.name + " / " + candidate.name)) DetectSceneContext(other, false);
            }
        }
        else
        {
            EditorGUILayout.LabelField("Working on: " + taskRoot.scene.name + " / " + AnimationUtility.CalculateTransformPath(taskRoot.transform, null), EditorStyles.wordWrappedMiniLabel);
            if (GUILayout.Button("Locate selected context")) EditorGUIUtility.PingObject(taskRoot);
            DrawRequiredChoice();
        }
        if (GUILayout.Button("Refresh context in selected scene")) DetectSceneContext(taskScene.IsValid() ? taskScene : SceneManager.GetActiveScene(), true);
    }

    private Type RequiredType => task == 0 ? typeof(D3RunnerGame) : task == 1 ? (shopPage == 0 ? typeof(D3ShopCharacter) : typeof(D3TitleScene)) : task == 2 ? typeof(D3PatternSystem) : null;
    private Component[] LocalCandidates(Type type) => !taskRoot || type == null ? Array.Empty<Component>() : taskRoot.GetComponentsInChildren(type, true).Cast<Component>().ToArray();
    private T Resolve<T>() where T : Component
    {
        if (!taskRoot) return null;
        if (resolvedChoice is T chosen && chosen.transform.IsChildOf(taskRoot.transform)) return chosen;
        var candidates = LocalCandidates(typeof(T)); return candidates.Length == 1 ? (T)candidates[0] : null;
    }
    private void DrawRequiredChoice()
    {
        var type = RequiredType;
        var candidates = task == 4 ? LocalCandidates(typeof(D3Item)).Concat(LocalCandidates(typeof(D3CameraFollow))).ToArray() : LocalCandidates(type);
        if (task == 3) return;
        if (candidates.Length == 1) { EditorGUILayout.LabelField("Uses: " + ContextLabel(candidates[0]), EditorStyles.wordWrappedMiniLabel); return; }
        if (candidates.Length == 0) { EditorGUILayout.HelpBox("This object does not contain the component needed for this task. Choose the relevant system root (or the item/camera for comparison) above. Nothing will be created.", MessageType.Info); return; }
        int index = Array.IndexOf(candidates, resolvedChoice) + 1;
        int selected = EditorGUILayout.Popup("Choose task component", index, new[] { "Multiple candidates — choose explicitly" }.Concat(candidates.Select(ContextLabel)).ToArray());
        if (selected != index && LeaveProposal()) { resolvedChoice = selected == 0 ? null : candidates[selected-1]; taskShop.Discard(); }
    }

    private void DrawConfigureGame()
    {
        var owner = Resolve<D3RunnerGame>();
        EditorGUILayout.LabelField("Open the exact section in the existing Inspector. No embedded Inspector runs here.", EditorStyles.wordWrappedLabel);
        using (new EditorGUI.DisabledScope(!owner))
        for (int i = 0; i < gameSections.Length; i++)
            if (GUILayout.Button(gameSections[i])) OpenInspector(owner, "GameScene", i);
    }

    private void DrawConfigureShop()
    {
        int page = EditorGUILayout.Popup("Configure", shopPage, new[] { "Products", "Menu & UI", "Audio", "Levels", "Full shop settings", "Game config", "Ads", "Help / Contact" });
        if (page != shopPage && LeaveProposal()) { shopPage = page; resolvedChoice = TaskCandidates(taskRoot).FirstOrDefault(); }
        if (shopPage != 0)
        {
            var owner = Resolve<D3TitleScene>();
            int[] sections = { 4, 3, 2, 1, 4, 0, 5, 6 };
            EditorGUILayout.LabelField("Edit this section using its existing controls and guidance.", EditorStyles.wordWrappedLabel);
            if (!owner) EditorGUILayout.HelpBox("This section requires a D3TitleScene in the selected context. Products can be edited with D3ShopCharacter alone.", MessageType.Info);
            using (new EditorGUI.DisabledScope(!owner)) if (GUILayout.Button("Open selected section in Inspector")) OpenInspector(owner, "TitleScene", sections[shopPage]);
            return;
        }
        var shop = Resolve<D3ShopCharacter>();
        if (!shop) { EditorGUILayout.HelpBox("Products require a D3ShopCharacter in this context. Choose another section or the correct shop object.", MessageType.Info); return; }
        string search = EditorGUILayout.TextField("Find product", productSearch);
        int filter = EditorGUILayout.Popup("Show", productFilter, new[] { "All", "Virtual money", "Real money", "Undefined category" });
        if ((search != productSearch || filter != productFilter) && LeaveProposal()) { productSearch = search; productFilter = filter; }
        if (shop.ListItemShop == null || shop.ListItemShop.Count == 0) { EditorGUILayout.HelpBox("No stored products. Nothing is created by this view.", MessageType.Info); return; }
        for (int i = 0; i < shop.ListItemShop.Count; i++)
            if (IRE3DShopCompactView.Matches(shop.ListItemShop[i], productFilter, shop.EnableInAppPurchasing, productSearch)) taskShop.Row(shop, shop.ListItemShop[i], i);
        var title = Resolve<D3TitleScene>();
        using (new EditorGUI.DisabledScope(!title)) if (GUILayout.Button("Open full Shop configuration in Inspector") && LeaveProposal()) OpenInspector(title, "TitleScene", 4);
    }

    private void DrawPatternTask()
    {
        var patterns = Resolve<D3PatternSystem>();
        patternMode = EditorGUILayout.Popup("Mode", patternMode, IRE3DContentEditing.Modes);
        if (!patterns) return;
        using var data = new SerializedObject(patterns);
        int count = data.FindProperty(IRE3DContentEditing.Lists[patternMode])?.arraySize ?? 0;
        EditorGUILayout.LabelField("Stored patterns: " + count);
        if (count == 0) { EditorGUILayout.HelpBox("This mode has no patterns. No entries will be created.", MessageType.Info); return; }
        patternNumber = EditorGUILayout.IntSlider("Pattern index (0-based)", patternNumber, 0, count-1);
        EditorGUILayout.LabelField("Choose one cell in the visual editor, then review and apply its index. Occupation is estimated, not a simulation.", EditorStyles.wordWrappedLabel);
        if (GUILayout.Button("Edit selected pattern")) IRE3DPatternLanesWindow.Open(patterns, patternMode, patternNumber);
        if (GUILayout.Button("Open numeric pattern editor")) { if (patternMode == 5) D3InstantiateItemsWindowEditor.Open(patterns); else PaternWindowEditor.Open(patterns); }
    }

    private void DrawComparisonTask()
    {
        var candidates = LocalCandidates(typeof(D3Item)).Concat(LocalCandidates(typeof(D3CameraFollow))).ToArray();
        Component destination = candidates.Contains(resolvedChoice) ? resolvedChoice : candidates.Length == 1 ? candidates[0] : null;
        EditorGUILayout.LabelField("Compare verified item or camera settings. The chosen component is the destination; choose the source in the existing comparison window. No fields are copied automatically.", EditorStyles.wordWrappedLabel);
        using (new EditorGUI.DisabledScope(!destination)) if (GUILayout.Button("Compare settings for selected destination")) IRE3DSettingsComparisonWindow.OpenFor(destination);
    }

    private void DrawReviewTask()
    {
        int next = EditorGUILayout.Popup("Review", reviewMode, new[] { "Missing references & setup (Scene Health)", "Content relationships (Catalog Links)" });
        if (next != reviewMode) { reviewMode = next; taskReport = null; reportStatus = null; reportStale = true; }
        EditorGUILayout.LabelField("Read-only analysis of the selected object and its descendants. Inactive objects are included. Repairs stay in Scene Health.", EditorStyles.wordWrappedLabel);
        using (new EditorGUI.DisabledScope(!taskRoot || EditorApplication.isPlayingOrWillChangePlaymode))
        if (GUILayout.Button("Analyze selected context"))
        {
            try
            {
                taskReport = IRE3DDiagnostics.Analyze(taskRoot, null, default, reviewMode == 1, null,
                    (message, progress) => EditorUtility.DisplayCancelableProgressBar("Review configuration", message, progress));
                reportStale = false; reviewPage = 0; reportStatus = "Analysis complete. No data was modified or saved.";
            }
            catch (OperationCanceledException) { reportStale = true; reportStatus = "Analysis cancelled. Previous results are not current."; }
            catch (Exception ex) { reportStale = true; reportStatus = ex.Message; }
            finally { EditorUtility.ClearProgressBar(); }
        }
        if (!string.IsNullOrEmpty(reportStatus)) EditorGUILayout.HelpBox(reportStatus, MessageType.Info);
        if (taskReport != null)
        {
            if (reportStale) EditorGUILayout.HelpBox("Context or data changed. Analyze again before relying on these results.", MessageType.Warning);
            foreach (var coverage in taskReport.Coverage) EditorGUILayout.LabelField(coverage, EditorStyles.wordWrappedMiniLabel);
            int count = taskReport.Findings.Count;
            EditorGUILayout.LabelField(count + " findings · basic read-only results");
            if (count > 20) reviewPage = EditorGUILayout.IntSlider("Results page", reviewPage, 0, (count-1)/20);
            foreach (var finding in taskReport.Findings.Skip(reviewPage*20).Take(20))
                using (IRE3DEditorTheme.Card()) IRE3DDiagnosticWindow.DrawBasicFinding(finding);
        }
        using (new EditorGUI.DisabledScope(!taskRoot))
        {
            if (GUILayout.Button("Open Scene Health — advanced review / repairs")) IRE3DSceneHealthWindow.Open(taskRoot, true);
            if (GUILayout.Button("Open Catalog Links — full relationship view")) IRE3DCatalogLinksWindow.Open(taskRoot, true);
        }
    }
}
