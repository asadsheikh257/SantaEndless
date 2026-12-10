using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    public abstract class IRE3DDiagnosticWindow : EditorWindow
    {
        private enum Scope { RootOrPrefab, LoadedScene, SavedScene }
        private Scope scope;
        private GameObject root;
        private SceneAsset sceneAsset;
        private Scene selectedScene;
        private D3GameController comparison;
        private IRE3DDiagnosticReport report;
        private bool stale = true, coverage;
        private string search = "";
        private int severity, page;
        private Object resourceFilter;
        private Vector2 scroll;
        private readonly IRE3DFindingCache findingCache = new IRE3DFindingCache();
        private Scene[] sceneCache = Array.Empty<Scene>();
        private string[] sceneLabels = Array.Empty<string>();
        private bool sceneCacheDirty = true;
        private IRE3DRepairPlan repairPlan;
        private string operationSummary = "", analysisStatus = "";
        protected abstract bool IsCatalog { get; }
        internal bool IsStale => stale;
        internal IRE3DDiagnosticReport Report => report;

        protected virtual void OnEnable()
        {
            minSize = new Vector2(330, 420);
            EditorApplication.hierarchyChanged += Invalidate;
            EditorApplication.projectChanged += Invalidate;
            Undo.undoRedoPerformed += Invalidate;
            ObjectChangeEvents.changesPublished += ObjectsChanged;
            EditorBuildSettings.sceneListChanged += Invalidate;
            Selection.selectionChanged += Invalidate;
            stale = true;
        }
        protected virtual void OnDisable()
        {
            EditorApplication.hierarchyChanged -= Invalidate;
            EditorApplication.projectChanged -= Invalidate;
            Undo.undoRedoPerformed -= Invalidate;
            ObjectChangeEvents.changesPublished -= ObjectsChanged;
            EditorBuildSettings.sceneListChanged -= Invalidate;
            Selection.selectionChanged -= Invalidate;
            findingCache.Clear(); repairPlan = null; report = null;
        }
        private void ObjectsChanged(ref ObjectChangeEventStream stream) => Invalidate();
        internal void Invalidate()
        {
            sceneCacheDirty = true;
            findingCache.Clear();
            // Only this window, once on transition to stale. No global repaint request.
            if (stale) return;
            stale = true; Repaint();
        }
        internal void SetContext(Object context)
        {
            root = context as GameObject ?? (context as Component)?.gameObject;
            // Preserve the caller's explicit scope, including a selected child root.
            scope = Scope.RootOrPrefab;
            Invalidate();
        }
        internal void AnalyzeNow()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            try
            {
                if (scope == Scope.RootOrPrefab && !root) throw new InvalidOperationException("Select a root or prefab. The previous object may have been deleted.");
                if (scope == Scope.SavedScene && !sceneAsset) throw new InvalidOperationException("Select a scene asset explicitly.");
                var timer = System.Diagnostics.Stopwatch.StartNew();
                report = IRE3DDiagnostics.Analyze(scope == Scope.RootOrPrefab ? root : null,
                    scope == Scope.SavedScene ? sceneAsset : null, selectedScene, IsCatalog, comparison,
                    Application.isBatchMode ? null : (Func<string, float, bool>)((message, progress) => EditorUtility.DisplayCancelableProgressBar("IRE3D analysis", message, progress)));
                analysisStatus = "Last analysis: " + timer.Elapsed.TotalMilliseconds.ToString("F1") + " ms. No scene or asset was saved.";
                findingCache.Clear(); repairPlan = null;
                stale = false; page = 0;
            }
            catch (OperationCanceledException)
            {
                analysisStatus = "Analysis cancelled. Previous results, if any, are stale. No corrections were applied.";
                Invalidate();
            }
            catch (Exception ex)
            {
                report = new IRE3DDiagnosticReport();
                report.Add(root, "", "Analysis could not finish: " + ex.Message, MessageType.Error);
                stale = true;
            }
            finally { if (!Application.isBatchMode) EditorUtility.ClearProgressBar(); }
        }
        protected virtual void OnGUI()
        {
            using (IRE3DEditorTheme.BeginWindow(this, IsCatalog ? "Catalog Links" : "Scene Health",
                IsCatalog ? "Trace products, IDs and pattern resources within an explicit scope • read-only"
                    : "Check scene references and destinations • analysis is read-only; corrections require preview and Apply", maximumBannerHeight: Mathf.Min(240f, position.height * 0.28f)))
            {
                scroll = EditorGUILayout.BeginScrollView(scroll);
                if (report == null) EditorGUILayout.HelpBox("Start here: choose Root / prefab, a loaded scene, or a saved scene below, then press Analyze selected scope. Opening this window performs no analysis or repairs.", MessageType.Info);
                IRE3DEditorTheme.Section("Analysis scope", "Selection never follows the active Inspector automatically. Inactive objects are included.");
                EditorGUI.BeginChangeCheck();
                scope = (Scope)EditorGUILayout.EnumPopup("Source", scope);
                if (scope == Scope.RootOrPrefab)
                    root = (GameObject)EditorGUILayout.ObjectField("Root / prefab", root, typeof(GameObject), true);
                else if (scope == Scope.SavedScene)
                {
                    sceneAsset = (SceneAsset)EditorGUILayout.ObjectField("Scene asset", sceneAsset, typeof(SceneAsset), false);
                    EditorGUILayout.HelpBox("Analyze explicitly reads a closed scene in an isolated preview and closes it without saving. If already loaded, unsaved values are inspected. For closed scenes, navigation selects the scene asset until you open it yourself; stable IDs then resolve the original component without opening scenes automatically.", MessageType.Info);
                }
                else
                {
                    if (sceneCacheDirty)
                    {
                        sceneCache = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).Where(s => s.isLoaded && !EditorSceneManager.IsPreviewScene(s)).ToArray();
                        sceneLabels = new[] { "Choose a loaded scene" }.Concat(sceneCache.Select(s => s.name + " — " + s.path)).ToArray();
                        sceneCacheDirty = false;
                    }
                    int index = Array.FindIndex(sceneCache, s => s == selectedScene) + 1;
                    int next = EditorGUILayout.Popup("Scene", index, sceneLabels);
                    selectedScene = next > 0 ? sceneCache[next - 1] : default;
                }
                if (IsCatalog)
                {
                    comparison = (D3GameController)EditorGUILayout.ObjectField("Compare game catalog", comparison, typeof(D3GameController), true);
                    EditorGUILayout.LabelField("Optional explicit mapping for shop IDs; different game systems are not paired automatically.", EditorStyles.wordWrappedMiniLabel);
                }
                if (EditorGUI.EndChangeCheck()) Invalidate();
                using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                    if (GUILayout.Button("Analyze selected scope", GUILayout.Height(28))) AnalyzeNow();
                IRE3DEditorTheme.EndSection();
                if (!string.IsNullOrEmpty(analysisStatus)) EditorGUILayout.LabelField(analysisStatus, EditorStyles.wordWrappedMiniLabel);
                if (stale) EditorGUILayout.HelpBox("Pending refresh. Context or data may have changed; previous results are not current. Press Analyze selected scope.", MessageType.Warning);
                if (!IsCatalog) DrawCorrections();
                if (report != null)
                {
                    coverage = EditorGUILayout.Foldout(coverage, "Coverage and exclusions", true);
                    if (coverage) foreach (var entry in report.Coverage) EditorGUILayout.LabelField(entry, EditorStyles.wordWrappedMiniLabel);
                    EditorGUI.BeginChangeCheck();
                    search = EditorGUILayout.TextField("Search", search);
                    severity = EditorGUILayout.Popup("Severity", severity, new[] { "All", "Errors", "Warnings", "Information" });
                    if (IsCatalog) resourceFilter = EditorGUILayout.ObjectField("Used resource", resourceFilter, typeof(Object), true);
                    if (EditorGUI.EndChangeCheck()) page = 0;
                    var rows = findingCache.Get(report, search, severity, resourceFilter);
                    EditorGUILayout.LabelField(rows.Length + " observations • " + findingCache.Errors + " errors • " + findingCache.Warnings + " warnings", EditorStyles.wordWrappedLabel);
                    const int size = 30;
                    page = Mathf.Clamp(page, 0, Math.Max(0, (rows.Length - 1) / size));
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        using (new EditorGUI.DisabledScope(page == 0)) if (GUILayout.Button("Previous")) page--;
                        GUILayout.Label("Page " + (page + 1));
                        using (new EditorGUI.DisabledScope((page + 1) * size >= rows.Length)) if (GUILayout.Button("Next")) page++;
                    }
                    foreach (var finding in rows.Skip(page * size).Take(size)) DrawFinding(finding);
                    if (rows.Length == 0) EditorGUILayout.HelpBox("No matching observations in this scope/filter. This is not a full-project health or unused-resource certification.", MessageType.Info);
                }
                EditorGUILayout.EndScrollView();
            }
        }
        private void DrawCorrections()
        {
            IRE3DEditorTheme.Section("Compatible corrections", "Explicit scene-instance operations only. Prefab assets, Prefab Mode, closed-scene snapshots, valid references and ambiguous candidates are excluded. No product, ID or saved-game changes.");
            using (new EditorGUI.DisabledScope(stale || report == null || EditorApplication.isPlayingOrWillChangePlaymode))
                if (GUILayout.Button("Preview compatible corrections"))
                    repairPlan = IRE3DRepairPlan.Create(report.Findings.Select(f => f.Owner).OfType<Component>());
            if (repairPlan != null)
            {
                if (repairPlan.Actions.Count == 0) EditorGUILayout.HelpBox("No safe corrections in this scope. Open the relevant scene and inspect the contextual guidance; no manager will be invented.", MessageType.Info);
                foreach (var action in repairPlan.Actions)
                    using (IRE3DEditorTheme.Card())
                    {
                        action.Selected = EditorGUILayout.ToggleLeft("Apply this correction", action.Selected);
                        EditorGUILayout.LabelField(action.Location + " / " + action.Owner?.GetType().Name, EditorStyles.wordWrappedLabel);
                        EditorGUILayout.LabelField("Property: " + action.Property + "\nPrevious value: None\nProposed: " + action.Proposal, EditorStyles.wordWrappedLabel);
                    }
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Cancel preview")) { repairPlan = null; operationSummary = "Preview cancelled. No data changed."; }
                    using (new EditorGUI.DisabledScope(stale || repairPlan == null || repairPlan.Consumed || !repairPlan.Actions.Any(a => a.Selected) || EditorApplication.isPlayingOrWillChangePlaymode))
                        if (GUILayout.Button("Apply selected"))
                        {
                            var plan = repairPlan;
                            plan.Apply(); operationSummary = plan.Summary;
                            // Re-run the same selected scope after application or rollback. No save operation.
                            AnalyzeNow();
                        }
                }
            }
            if (!string.IsNullOrEmpty(operationSummary)) EditorGUILayout.HelpBox(operationSummary, MessageType.Info);
            IRE3DEditorTheme.EndSection();
        }
        private void DrawFinding(IRE3DFinding finding)
        {
            using (IRE3DEditorTheme.Card())
            {
                DrawBasicFinding(finding);
                if (finding.Resource)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("Locate resource")) { Selection.activeObject = finding.Resource; EditorGUIUtility.PingObject(finding.Resource); }
                        if (IsCatalog && GUILayout.Button("Where used")) { resourceFilter = finding.Resource; page = 0; }
                    }
                    if (resourceFilter == finding.Resource) IRE3DEditorTheme.ObjectPreview(finding.Resource, 80, Repaint);
                }
            }
        }
        internal static void DrawBasicFinding(IRE3DFinding finding)
        {
                EditorGUILayout.LabelField(finding.Location, EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField("Property: " + (string.IsNullOrEmpty(finding.Property) ? "component context" : finding.Property), EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.HelpBox(finding.Message, finding.Severity);
                using (new EditorGUI.DisabledScope(!finding.Owner))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("Locate")) EditorGUIUtility.PingObject(finding.ResolveOwner());
                        if (GUILayout.Button("Inspector"))
                        {
                            Selection.activeObject = finding.ResolveOwner();
                            EditorGUIUtility.PingObject(Selection.activeObject);
                            EditorApplication.ExecuteMenuItem("Window/General/Inspector");
                        }
                    }
                }
                if (!finding.Owner) EditorGUILayout.LabelField("Source no longer available; refresh the analysis.", EditorStyles.wordWrappedMiniLabel);
        }
        internal static void Links(Object context)
        {
            bool changed = GUI.changed;
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Scene Health", GUILayout.Height(24))) IRE3DSceneHealthWindow.Open(context);
                if (GUILayout.Button("Catalog Links", GUILayout.Height(24))) IRE3DCatalogLinksWindow.Open(context);
            }
            GUI.changed = changed;
        }
    }

    public sealed class IRE3DSceneHealthWindow : IRE3DDiagnosticWindow
    {
        protected override bool IsCatalog => false;
        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Scene Health")]
        public static void ShowWindow() => Open(null);
        internal static void Open(Object context, bool resetContext = false)
        {
            var window = GetWindow<IRE3DSceneHealthWindow>("Scene Health");
            if (context || resetContext) window.SetContext(context);
            window.Show();
        }
    }
    public sealed class IRE3DCatalogLinksWindow : IRE3DDiagnosticWindow
    {
        protected override bool IsCatalog => true;
        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Catalog Links")]
        public static void ShowWindow() => Open(null);
        internal static void Open(Object context, bool resetContext = false)
        {
            var window = GetWindow<IRE3DCatalogLinksWindow>("Catalog Links");
            if (context || resetContext) window.SetContext(context);
            window.Show();
        }
    }
}
