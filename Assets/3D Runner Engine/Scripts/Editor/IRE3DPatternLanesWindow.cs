using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    public sealed class IRE3DPatternLanesWindow : EditorWindow
    {
        private D3PatternSystem context;
        private int mode, patternIndex, proposed, selectedLane, selectedRow;
        private string cellPath, snapshot, result;
        private Vector2 scroll, detailScroll, helpScroll;
        private bool thumbnails = true, help, fitEntirePattern = true;
        private float cellHeight = 32, split = .64f;
        private string search = "";
        private GUIStyle cardTitle, cardMeta, laneTitle;
        private readonly IRE3DPositionProposal heightProposal = new IRE3DPositionProposal();
        private bool maintenance;
        private static readonly string[] LaneNames = { "Left", "Middle", "Right" };
        private static readonly Color Surface = new Color(.105f, .13f, .15f);
        private static readonly Color Border = new Color(.25f, .29f, .32f);
        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Visual Pattern Lanes")]
        private static void Menu() => Open(IRE3DEditorSafety.Unique<D3PatternSystem>(Selection.activeGameObject));
        public static void Open(D3PatternSystem owner, int mode = 0, int index = 0)
        {
            var window = GetWindow<IRE3DPatternLanesWindow>("Visual Pattern Lanes");
            if (window.snapshot != null || window.heightProposal.Pending)
            {
                window.Show();
                if (window.context == owner && window.mode == mode && window.patternIndex == index) return;
                if (!window.DiscardProposal()) return;
            }
            window.context = owner; window.mode = Mathf.Clamp(mode, 0, 5); window.patternIndex = Mathf.Max(0, index);
            IRE3DPatternNavigation.Remember(owner, window.mode, window.patternIndex);
            window.Clear(); window.minSize = new Vector2(900, 650); window.Show();
        }
        private void OnEnable()
        {
            minSize = new Vector2(900, 650); wantsMouseMove = true;
            Undo.undoRedoPerformed += Changed;
            EditorApplication.hierarchyChanged += Changed;
            EditorApplication.projectChanged += Changed;
        }
        private void OnDisable()
        {
            Undo.undoRedoPerformed -= Changed;
            EditorApplication.hierarchyChanged -= Changed;
            EditorApplication.projectChanged -= Changed;
        }
        private void Changed() { if (cellPath != null) result = "Data may have changed. Apply will revalidate; select the cell again to refresh."; Repaint(); }
        private void Clear() { cellPath = null; snapshot = null; result = null; proposed = 0; heightProposal.Clear(); }
        private bool DiscardProposal() => snapshot == null && !heightProposal.Pending || EditorUtility.DisplayDialog("Unapplied cell proposal",
            "Discard the proposal before opening a different pattern? Continue editing keeps the original context and cell.", "Discard proposal", "Continue editing");
        private void Styles()
        {
            if (cardTitle != null) return;
            cardTitle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = 11, clipping = TextClipping.Clip };
            cardTitle.normal.textColor = Color.white;
            cardMeta = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
            cardMeta.normal.textColor = new Color(.72f, .77f, .80f);
            laneTitle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
            laneTitle.normal.textColor = Color.white;
        }
        private void OnGUI()
        {
            using var theme = IRE3DEditorTheme.BeginWindow(this, "Visual Pattern Lanes",
                "Select a cell, choose an existing resource, then apply to that cell only.",
                compactHeader: true);
            Styles();
            if (Event.current.type == EventType.MouseMove) Repaint();
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Context", GUILayout.Width(48));
                var next = EditorGUILayout.ObjectField(context, typeof(D3PatternSystem), true) as D3PatternSystem;
                if (next != context && DiscardProposal()) { context = next; patternIndex = 0; Clear(); }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Mode:", GUILayout.Width(40));
                int family = mode == 1 ? 1 : mode == 2 || mode == 4 ? 2 : 0;
                int nextFamily = EditorGUILayout.Popup(family, new[] { "Default", "Rocket", "Special" }, GUILayout.Width(105));
                if (family != nextFamily)
                    ChangeMode(nextFamily == 1 ? 1 : IRE3DContentEditing.Buildings(mode) ? nextFamily == 2 ? 4 : 3 : nextFamily == 2 ? 2 : 0);
                GUILayout.Label("Content:", GUILayout.Width(55));
                bool buildings = IRE3DContentEditing.Buildings(mode);
                if (GUILayout.Toggle(!buildings, "Items", "Button", GUILayout.Width(90), GUILayout.Height(26)) && buildings)
                    ChangeMode(mode == 4 ? 2 : 0);
                using (new EditorGUI.DisabledScope(mode == 1 || mode == 5))
                    if (GUILayout.Toggle(buildings, new GUIContent("Buildings", mode == 1 ? "Rocket has no building patterns." : mode == 5 ? "Instantiated items have no building collection." : "Edit the two building lanes."), "Button", GUILayout.Width(90), GUILayout.Height(26)) && !buildings)
                        ChangeMode(mode == 2 ? 4 : 3);
                if (mode == 0 || mode == 5)
                {
                    bool instances = GUILayout.Toggle(mode == 5, new GUIContent("Instantiated items", "Existing instantiated-item collection; default shared item positions."));
                    if (instances != (mode == 5)) ChangeMode(instances ? 5 : 0);
                }
                if (mode == 1 || mode == 5) GUILayout.Label("No Buildings in this mode.", EditorStyles.miniLabel);
            }
            if (!context)
            {
                Clear(); EditorGUILayout.HelpBox("Choose a Pattern System explicitly. Selecting a resource elsewhere never changes this context.", MessageType.Info);
                DrawHelp(); return;
            }
            using var data = new SerializedObject(context);
            var patterns = data.FindProperty(IRE3DContentEditing.Lists[mode]);
            int count = patterns?.arraySize ?? 0;
            if (count == 0)
            {
                Clear(); EditorGUILayout.HelpBox("This mode has no patterns. Nothing is initialized or inserted by this view.", MessageType.Info);
                using (new EditorGUI.DisabledScope(!IRE3DContentEditing.Editable(context)))
                    if (mode < 5 && GUILayout.Button("+ Create pattern")) patternIndex = PaternWindowEditor.CreateStoredPattern(context, mode);
                DrawHelp(); return;
            }
            if (patternIndex >= count) { patternIndex = count - 1; Clear(); }
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(patternIndex == 0))
                    if (GUILayout.Button(new GUIContent("‹", "Previous pattern"), GUILayout.Width(32)) && DiscardProposal()) { patternIndex--; Clear(); scroll = Vector2.zero; }
                GUILayout.Label("Pattern " + (patternIndex + 1) + " of " + count, laneTitle);
                using (new EditorGUI.DisabledScope(patternIndex == count - 1))
                    if (GUILayout.Button(new GUIContent("›", "Next pattern"), GUILayout.Width(32)) && DiscardProposal()) { patternIndex++; Clear(); scroll = Vector2.zero; }
                GUILayout.Label("Index " + patternIndex, EditorStyles.miniLabel, GUILayout.Width(65));
                using (new EditorGUI.DisabledScope(mode == 5 || !IRE3DContentEditing.Editable(context)))
                    if (GUILayout.Button("+ Create", GUILayout.Width(80)) && DiscardProposal())
                    { patternIndex = PaternWindowEditor.CreateStoredPattern(context, mode); Clear(); data.Update(); }
                if (GUILayout.Button("Delete in editor…", GUILayout.Width(120)))
                { if (mode == 5) D3InstantiateItemsWindowEditor.Open(context, patternIndex); else PaternWindowEditor.Open(context, mode, patternIndex); }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                fitEntirePattern = GUILayout.Toggle(fitEntirePattern, "Fit entire pattern", GUILayout.Width(120));
                GUILayout.Label("Cell size", GUILayout.Width(52));
                EditorGUI.BeginChangeCheck();
                cellHeight = GUILayout.HorizontalSlider(cellHeight, 20, 64, GUILayout.Width(90));
                if (EditorGUI.EndChangeCheck()) fitEntirePattern = false;
                thumbnails = GUILayout.Toggle(thumbnails, "Thumbnails", GUILayout.Width(95));
            }
            float bodyWidth = position.width - 16;
            if (focusedWindow == this) IRE3DPatternNavigation.Remember(context, mode, patternIndex);
            float leftWidth = Mathf.Clamp(bodyWidth * split, 480, Mathf.Max(480, bodyWidth - 320));
            using var panels = new EditorGUILayout.HorizontalScope(GUILayout.ExpandHeight(true));
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(leftWidth)))
                DrawLanes(data, GUILayoutUtility.GetRect(leftWidth, 100, GUILayout.ExpandHeight(true)));
            var divider = GUILayoutUtility.GetRect(7, 100, GUILayout.Width(7), GUILayout.ExpandHeight(true));
            EditorGUIUtility.AddCursorRect(divider, MouseCursor.ResizeHorizontal);
            int dragId = GUIUtility.GetControlID("IRE3DPatternSplitter".GetHashCode(), FocusType.Passive);
            var e = Event.current;
            if (e.type == EventType.MouseDown && divider.Contains(e.mousePosition)) { GUIUtility.hotControl = dragId; e.Use(); }
            if (e.type == EventType.MouseDrag && GUIUtility.hotControl == dragId)
            { split = Mathf.Clamp(e.mousePosition.x / bodyWidth, 480 / bodyWidth, (bodyWidth - 320) / bodyWidth); e.Use(); Repaint(); }
            if (e.type == EventType.MouseUp && GUIUtility.hotControl == dragId) { GUIUtility.hotControl = 0; e.Use(); }
            EditorGUI.DrawRect(new Rect(divider.x + 3, divider.y, 1, divider.height), Border);
            using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
                DrawDetail(data, bodyWidth - leftWidth - 15);
        }
        private void ChangeMode(int nextMode)
        {
            if (mode == nextMode || !DiscardProposal()) return;
            mode = nextMode; Clear(); scroll = Vector2.zero;
            if (context)
            {
                using var data = new SerializedObject(context);
                patternIndex = Mathf.Clamp(patternIndex, 0, Mathf.Max(0, (data.FindProperty(IRE3DContentEditing.Lists[mode])?.arraySize ?? 0) - 1));
                IRE3DPatternNavigation.Remember(context, mode, patternIndex);
            }
        }
        private void DrawHelp()
        {
            help = EditorGUILayout.Foldout(help, "Help / More details", true);
            if (help)
            {
                using var helpView = new EditorGUILayout.ScrollViewScope(helpScroll, GUILayout.Height(100));
                helpScroll = helpView.scrollPosition;
                EditorGUILayout.HelpBox("Items: 3 lanes / 31 cells. Buildings: 2 side lanes / 4 cells (no middle lane). Resource IDs are 1-based; 0 is empty. Invalid values remain visible until an explicit edit. Occupation is ESTIMATED from configured size Z; this is not a simulation or a playability guarantee. Runtime pooling, slot skipping, transitions and custom positions can change the result.", MessageType.None);
                EditorGUILayout.LabelField("Rows follow the stored array order from index 0 downward. This is a stored distribution, not a spatial scale or a runtime simulation. Resource selection does not edit shared positions or Vector2.y. Apply Y is a separate explicit edit of shared positions. Choose a cell again after Apply or Undo to refresh its proposal.", EditorStyles.wordWrappedLabel);
            }
            using (new EditorGUI.DisabledScope(!context))
                if (GUILayout.Button("Open original numeric editor", EditorStyles.miniButton))
                { if (mode == 5) D3InstantiateItemsWindowEditor.Open(context, patternIndex); else PaternWindowEditor.Open(context, mode, patternIndex); }
        }
        private float Id(SerializedProperty cell) => IRE3DContentEditing.Buildings(mode) ? cell.intValue : cell.vector2Value.x;
        private GameObject Resource(SerializedProperty library, float id)
            => library != null && id > 0 && id == Mathf.Floor(id) && id <= library.arraySize ? library.GetArrayElementAtIndex((int)id - 1).objectReferenceValue as GameObject : null;
        private string ResourceName(SerializedProperty library, float id)
        {
            if (id == 0) return "Empty";
            if (!(id > 0 && id == Mathf.Floor(id) && id <= (library?.arraySize ?? 0))) return "Invalid ID " + id;
            var resource = Resource(library, id);
            return resource ? resource.name : "Missing resource " + id;
        }
        private void DrawLanes(SerializedObject data, Rect area)
        {
            GUI.BeginGroup(area);
            float width = area.width;
            bool buildings = IRE3DContentEditing.Buildings(mode);
            int columns = buildings ? 2 : 3, rows = 0;
            var lanes = new SerializedProperty[columns];
            for (int c = 0; c < columns; c++)
            {
                lanes[c] = data.FindProperty(IRE3DContentEditing.Lane(mode, patternIndex, buildings && c == 1 ? 2 : c));
                if (lanes[c] != null) rows = Mathf.Max(rows, lanes[c].arraySize);
            }
            var library = data.FindProperty(IRE3DContentEditing.Library(mode));
            float col = (width - 32 - 16 - 3 * (columns - 1)) / columns;
            // Header stays outside the scrolling rows; identical fixed rects keep each row aligned.
            GUI.Label(new Rect(0, 0, width, 18), "START ↓  Stored order · " + rows + " positions · index 0 downward", EditorStyles.miniLabel);
            var head = new Rect(0, 18, width, 23);
            for (int c = 0; c < columns; c++)
            {
                var r = new Rect(head.x + 32 + c * (col + 3), head.y, col, 22);
                EditorGUI.DrawRect(r, new Color(.17f, .20f, .23f));
                GUI.Label(r, LaneNames[buildings && c == 1 ? 2 : c], laneTitle);
            }
            float available = Mathf.Max(1, area.height - 43);
            float rowHeight = fitEntirePattern ? Mathf.Clamp(available / Mathf.Max(1, rows) - 2, 20, 48) : cellHeight;
            scroll = GUI.BeginScrollView(new Rect(0, 43, width, available), scroll,
                new Rect(0, 0, width - 16, rows * (rowHeight + 2)));
            for (int row = 0; row < rows; row++)
            {
                var line = new Rect(0, row * (rowHeight + 2), width - 16, rowHeight + 2);
                if (row > 0 && row % 5 == 0) EditorGUI.DrawRect(new Rect(0, line.y - 1, width - 16, 1), Border);
                GUI.Label(new Rect(line.x, line.y + rowHeight * .5f - 9, 29, 18), row.ToString("00"), cardMeta);
                for (int c = 0; c < columns; c++)
                {
                    var rect = new Rect(line.x + 32 + c * (col + 3), line.y, col, rowHeight);
                    var lane = lanes[c];
                    if (lane == null || row >= lane.arraySize)
                    { CompactCell(rect, null, "Missing cell", "—", "Not stored", false, false); continue; }
                    var cell = lane.GetArrayElementAtIndex(row);
                    float id = Id(cell);
                    var resource = Resource(library, id);
                    string meta = id == 0 ? "" : "ID " + id;
                    if (resource && resource.TryGetComponent<D3Item>(out var item)) meta += " · " + item.typeItem;
                    else if (resource && resource.GetComponent<D3Building>()) meta += " · Building";
                    if (lane.arraySize != (buildings ? 4 : 31)) meta = "Invalid lane size · " + meta;
                    if (CompactCell(rect, resource, ResourceName(library, id), id.ToString(), meta + "\n" + cell.propertyPath, cellPath == cell.propertyPath, true))
                    {
                        cellPath = cell.propertyPath; selectedLane = buildings && c == 1 ? 2 : c; selectedRow = row;
                        snapshot = IRE3DContentEditing.Snapshot(context);
                        proposed = id >= 0 && id == Mathf.Floor(id) && id <= (library?.arraySize ?? 0) ? (int)id : 0;
                        result = null; detailScroll = Vector2.zero;
                        heightProposal.Select(context, mode, selectedLane, selectedRow);
                    }
                }
            }
            GUI.EndScrollView();
            GUI.EndGroup();
        }
        private bool CompactCell(Rect rect, GameObject resource, string name, string id, string info, bool selected, bool enabled)
        {
            bool hover = enabled && rect.Contains(Event.current.mousePosition);
            EditorGUI.DrawRect(rect, selected ? IRE3DEditorTheme.Accent : Border);
            EditorGUI.DrawRect(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2),
                selected ? new Color(.26f, .08f, .10f) : hover ? new Color(.18f, .22f, .25f) : Surface);
            bool clicked;
            using (new EditorGUI.DisabledScope(!enabled)) clicked = GUI.Button(rect, new GUIContent("", name + "\n" + info), GUIStyle.none);
            float icon = thumbnails && resource ? Mathf.Min(28, rect.height - 4) : 0;
            if (icon > 0)
            {
                var texture = AssetPreview.GetAssetPreview(resource) ?? AssetPreview.GetMiniThumbnail(resource);
                if (texture) GUI.DrawTexture(new Rect(rect.x + 3, rect.y + (rect.height - icon) / 2, icon, icon), texture, ScaleMode.ScaleToFit);
                if (Event.current.type == EventType.Repaint && AssetPreview.IsLoadingAssetPreview(resource.GetEntityId())) Repaint();
            }
            float idWidth = Mathf.Min(48, rect.width * .3f);
            var label = new Rect(rect.x + icon + 5, rect.y, Mathf.Max(1, rect.width - icon - idWidth - 9), rect.height);
            string caption = name;
            while (caption.Length > 1 && EditorStyles.miniLabel.CalcSize(new GUIContent(caption)).x > label.width)
                caption = caption.TrimEnd('…').Substring(0, caption.TrimEnd('…').Length - 1) + "…";
            GUI.Label(label, new GUIContent(caption, name), EditorStyles.miniLabel);
            GUI.Label(new Rect(rect.xMax - idWidth - 3, rect.y, idWidth, rect.height), (selected ? "✓ " : "") + id, cardMeta);
            return clicked;
        }
        private bool Card(Rect rect, GameObject resource, string name, string meta, bool selected, bool enabled, string tooltip = null)
        {
            bool hover = enabled && rect.Contains(Event.current.mousePosition);
            EditorGUI.DrawRect(rect, selected ? IRE3DEditorTheme.Accent : Border);
            EditorGUI.DrawRect(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2),
                selected ? new Color(.26f, .08f, .10f) : hover ? new Color(.18f, .22f, .25f) : Surface);
            if (selected) EditorGUI.DrawRect(new Rect(rect.x, rect.y, 3, rect.height), IRE3DEditorTheme.AccentBright);
            bool click;
            using (new EditorGUI.DisabledScope(!enabled))
                click = GUI.Button(rect, new GUIContent("", tooltip ?? name + "\n" + meta), GUIStyle.none);
            if (resource && thumbnails)
            {
                var preview = new Rect(rect.x + 8, rect.y + 5, rect.width - 16, Mathf.Max(20, rect.height - 59));
                Texture texture = AssetPreview.GetAssetPreview(resource) ?? AssetPreview.GetMiniThumbnail(resource);
                if (texture) GUI.DrawTexture(preview, texture, ScaleMode.ScaleToFit);
                else GUI.Label(preview, "No preview", cardMeta);
                if (Event.current.type == EventType.Repaint && AssetPreview.IsLoadingAssetPreview(resource.GetEntityId())) Repaint();
            }
            float titleY = resource && thumbnails ? rect.yMax - 51 : rect.y + (rect.height - 47) * .5f;
            string caption = name;
            while (caption.Length > 1 && cardTitle.CalcHeight(new GUIContent(caption), rect.width - 14) > 32)
            {
                int lastSpace = caption.TrimEnd('…').LastIndexOf(' ');
                caption = (lastSpace > 0 ? caption.Substring(0, lastSpace) : caption.Substring(0, caption.Length - 2)) + "…";
            }
            GUI.Label(new Rect(rect.x + 7, titleY, rect.width - 14, 32), new GUIContent(caption, name), cardTitle);
            GUI.Label(new Rect(rect.x + 5, resource && thumbnails ? rect.yMax - 19 : titleY + 33, rect.width - 10, 16), new GUIContent(meta, meta), cardMeta);
            if (selected) GUI.Label(new Rect(rect.xMax - 20, rect.y + 2, 18, 16), "✓", cardMeta);
            return click;
        }
        private void DrawDetail(SerializedObject data, float width)
        {
            IRE3DEditorTheme.PanelHeading("Selected cell");
            using var view = new EditorGUILayout.ScrollViewScope(detailScroll, GUILayout.ExpandHeight(true));
            detailScroll = view.scrollPosition;
            DrawHelp();
            DrawProposal(data, width);
            maintenance = EditorGUILayout.Foldout(maintenance, "Maintenance", true);
            if (maintenance && context) IRE3DEditorSafety.InitializePattern(context);
        }
        private void DrawProposal(SerializedObject data, float width)
        {
            if (cellPath == null)
            { EditorGUILayout.HelpBox("Select a cell in the lanes. Its current resource and the searchable library appear here. Selection never applies a change.", MessageType.Info); return; }
            var cell = data.FindProperty(cellPath);
            if (cell == null) { Clear(); EditorGUILayout.HelpBox("Selected cell no longer exists.", MessageType.Warning); return; }
            var library = data.FindProperty(IRE3DContentEditing.Library(mode));
            float old = Id(cell);
            EditorGUILayout.LabelField(LaneNames[selectedLane] + " · Row " + selectedRow + " · ID " + old, EditorStyles.boldLabel);
            var current = Resource(library, old);
            EditorGUILayout.LabelField("Current: " + ResourceName(library, old), EditorStyles.wordWrappedLabel);
            if (current && thumbnails)
            {
                if (AssetPreview.GetAssetPreview(current) || AssetPreview.GetMiniThumbnail(current)) IRE3DResourceView.Preview(current, 82, Repaint);
                else EditorGUILayout.LabelField("Preview unavailable for this resource.", EditorStyles.wordWrappedMiniLabel);
            }
            if (current && current.TryGetComponent<D3Item>(out var item))
                EditorGUILayout.LabelField("Estimated occupation · size Z: " + item.distanceZ + " (not simulated)", EditorStyles.wordWrappedMiniLabel);
            if (IRE3DPositionEditing.Cell(data, mode, selectedLane, selectedRow) != null)
            {
                heightProposal.Draw();
                if (GUILayout.Button("Open Position Editor", GUILayout.Height(26)))
                    WindowEditPositionItems.Open(context, mode, selectedLane, selectedRow, patternIndex);
            }
            else EditorGUILayout.HelpBox("No compatible stored position for this cell. Y editing is unavailable; no Items position will be substituted.", MessageType.Info);
            if (help)
            {
                EditorGUILayout.LabelField(cellPath, EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.LabelField("Stored index: " + old + (IRE3DContentEditing.Buildings(mode) ? "" : " · Preserved Vector2.y: " + cell.vector2Value.y), EditorStyles.wordWrappedLabel);
            }
            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Proposal: " + ResourceName(library, proposed) + " · ID " + proposed, EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("Preview: " + old + " → " + proposed + " (this cell only)", EditorStyles.wordWrappedMiniLabel);
            if (!IRE3DContentEditing.Editable(context)) EditorGUILayout.HelpBox("Index edits require an Edit Mode scene instance. Shared assets and Prefab Mode are read-only here, avoiding Prefab Mode auto-save.", MessageType.Info);
            using (new EditorGUI.DisabledScope(!IRE3DContentEditing.Editable(context) || snapshot == null))
                if (GUILayout.Button("Apply to selected cell", GUILayout.Height(28)))
                {
                    IRE3DContentEditing.ApplyCell(context, mode, cellPath, snapshot, proposed, out result);
                    snapshot = null; data.Update();
                }
            if (GUILayout.Button("Cancel selection / proposal")) { Clear(); return; }
            if (!string.IsNullOrEmpty(result)) EditorGUILayout.HelpBox(result, MessageType.Info);
            search = EditorGUILayout.TextField("Find library entry", search);
            if (GUILayout.Button("Choose empty cell (0)")) proposed = 0;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width - 22) / 140));
            float cardWidth = (width - 22 - (columns - 1) * 6) / columns;
            int shown = 0; Rect rowRect = default;
            if (library != null) for (int i = 0; i < library.arraySize; i++)
            {
                var resource = library.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                string name = resource ? resource.name : "Missing";
                if (!string.IsNullOrWhiteSpace(search) && name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) < 0 && (i + 1).ToString() != search) continue;
                bool compatible = resource && (IRE3DContentEditing.Buildings(mode) ? resource.GetComponent<D3Building>() : (Component)resource.GetComponent<D3Item>());
                if (shown % columns == 0) rowRect = GUILayoutUtility.GetRect(width - 22, 118);
                var rect = new Rect(rowRect.x + (shown % columns) * (cardWidth + 6), rowRect.y, cardWidth, 112);
                if (Card(rect, resource, name, "ID " + (i + 1) + (compatible ? "" : " · Incompatible"), proposed == i + 1, compatible)) proposed = i + 1;
                shown++;
            }
            if (shown == 0) EditorGUILayout.LabelField("No matching library entries.", EditorStyles.wordWrappedMiniLabel);
        }
    }
}
