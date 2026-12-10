using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.InputSystem;
using InfiniteRunnerEngine3D.EditorTools;

public class PaternWindowEditor : EditorWindow {

	private static PaternWindowEditor window;
	private D3PatternSystem pattern;

    public string stringToEdit = "Default Pattern System: It is the default generation of the scene.\nRocket Pattern System: It is the generation of Items when activating the rokect.\nSpecial Pattern System: It is the generation of items and buildings when activating the Special Item.\nThe system is responsible for selecting them randomly. They are not consecutive. This configuration is only valid for this scene.\n";

    private int indexPatternItem;
	private int indexPatternBuilding;
    private int indexPatternBuildingSpecial;
    private int indexPatternItemRocket;
    private int indexPatternItemSpecial;

    private float offset_X;
	private float offset_X_Building;

    private float offset_XBSpecial = 0f;
    private float offset_X_BuildingSpecial = 0f;

    public int[] sizeInt;
	public string[] stringSize;
	
	public int[] sizeInt_Building;
	public string[] stringSize_Building;

    public int[] sizeInt_BuildingSpecial;
    public string[] stringSize_BuildingSpecial;

    public int[] sizeInt_ItemRocket;
    public string[] stringSize_ItemRocket;

    public int[] sizeIntSpecial;
    public string[] stringSizeSpecial;

    int selected = 0;
    private Vector2 patternScroll;
    private GUIStyle ire3dActionLabel;

    // The numeric canvas scrolls at its real width; it must not be clipped by the
    // shared window's fixed-size canvas or overlap the context controls above it.
    private sealed class IRE3DPatternLayoutScope : System.IDisposable
    {
        internal IRE3DPatternLayoutScope(PaternWindowEditor owner, float height)
        {
            owner.patternScroll = EditorGUILayout.BeginScrollView(owner.patternScroll);
            Rect canvas = GUILayoutUtility.GetRect(860f, height, GUILayout.Width(860f), GUILayout.Height(height));
            GUI.BeginGroup(canvas);
        }
        public void Dispose() { GUI.EndGroup(); EditorGUILayout.EndScrollView(); }
    }

    private bool IRE3DActionButton(Rect rect, string text)
        => IRE3DActionButton(rect, new GUIContent(text));

    private bool IRE3DActionButton(Rect rect, GUIContent content)
    {
        if (ire3dActionLabel == null)
            ire3dActionLabel = new GUIStyle(EditorStyles.boldLabel)
            { alignment = TextAnchor.MiddleCenter, wordWrap = true, padding = new RectOffset(8, 8, 4, 4) };
        bool hover = rect.Contains(Event.current.mousePosition);
        bool positions = content.text.Contains("Position");
        bool delete = content.text.StartsWith("Delete");
        var label = new GUIContent(content);
        if (positions)
        {
            label.text = "Edit item\npositions (Y)";
            label.tooltip = "Modify Item Position: open Pattern Positions for this system and mode. Position Y for All Item changes height while preserving X/Z.";
        }
        Color border = positions || delete ? new Color(0.86f, 0.12f, 0.15f) : new Color(0.43f, 0.49f, 0.54f);
        EditorGUI.DrawRect(rect, border);
        EditorGUI.DrawRect(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2),
            positions ? new Color(hover ? 0.72f : 0.55f, 0.07f, 0.09f) :
            hover ? new Color(0.27f, 0.32f, 0.37f) : new Color(0.18f, 0.22f, 0.26f));
        ire3dActionLabel.normal.textColor = GUI.enabled ? Color.white : Color.gray;
        bool clicked = GUI.Button(rect, label, ire3dActionLabel);
        if (Event.current.type == EventType.MouseMove) Repaint();
        return clicked;
    }
    string[] options = new string[]
    {
    "Default Patter System", "Rocket Pattern System", "Special Pattern System",
    };

    public static void Open(D3PatternSystem context)
    {
        var editor = GetWindow<PaternWindowEditor>();
        editor.ClearNumericSelection();
        editor.pattern = context;
        editor.Show();
    }

    // Visual lanes use separate item/building modes; the numeric editor groups them.
    // Transfer window selection only. Never initialize or normalize the pattern data here.
    public static void Open(D3PatternSystem context, int mode, int patternIndex)
    {
        if (!context || mode < 0 || mode > 4) return;
        var editor = GetWindow<PaternWindowEditor>();
        editor.ClearNumericSelection();
        editor.pattern = context;
        editor.selected = mode == 1 ? 1 : mode == 2 || mode == 4 ? 2 : 0;
        editor.numericBuildings = mode == 3 || mode == 4;
        int count = mode == 0 ? context.patternItem?.Count ?? 0
            : mode == 1 ? context.patternItemRocket?.Count ?? 0
            : mode == 2 ? context.patternItemSpecial?.Count ?? 0
            : mode == 3 ? context.patternBuilding?.Count ?? 0
            : context.patternBuildingSpecial?.Count ?? 0;
        int index = Mathf.Clamp(patternIndex, 0, Mathf.Max(0, count - 1));
        IRE3DPatternNavigation.Remember(context, mode, index);
        switch (mode)
        {
            case 0: editor.indexPatternItem = index; break;
            case 1: editor.indexPatternItemRocket = index; break;
            case 2: editor.indexPatternItemSpecial = index; break;
            case 3: editor.indexPatternBuilding = index; break;
            case 4: editor.indexPatternBuildingSpecial = index; break;
        }
        editor.Show();
        editor.Repaint();
    }

    public static void Init()
	{
		// Get existing open window or if none, make a new one:
		window = (PaternWindowEditor)EditorWindow.GetWindow(typeof(PaternWindowEditor));
        window.Show();
    }
	void OnEnable()
	{
        minSize = new Vector2(640f, 480f);
        wantsMouseMove = true;
        pattern = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Unique<D3PatternSystem>(Selection.activeGameObject);
    }

    private bool numericBuildings, numericHelp, numericMaintenance;
    private Vector2 numericScroll, numericDetailScroll;
    private int numericLane, numericRow = -1;
    private readonly IRE3DPositionProposal numericY = new IRE3DPositionProposal();
    private int NumericMode => selected == 1 ? 1 : numericBuildings ? (selected == 2 ? 4 : 3) : selected == 2 ? 2 : 0;
    private int NumericIndex
    {
        get => NumericMode == 0 ? indexPatternItem : NumericMode == 1 ? indexPatternItemRocket : NumericMode == 2 ? indexPatternItemSpecial : NumericMode == 3 ? indexPatternBuilding : indexPatternBuildingSpecial;
        set { switch (NumericMode) { case 0: indexPatternItem = value; break; case 1: indexPatternItemRocket = value; break; case 2: indexPatternItemSpecial = value; break; case 3: indexPatternBuilding = value; break; case 4: indexPatternBuildingSpecial = value; break; } }
    }
    private void ClearNumericSelection() { numericRow = -1; numericY.Clear(); }
    private void OnGUI()
    {
        using var theme = IRE3DEditorTheme.BeginWindow(this, "Pattern Editor", "", compactHeader: true);
        minSize = new Vector2(820, 450);
        using (new EditorGUILayout.HorizontalScope())
        {
            var next = EditorGUILayout.ObjectField("System", pattern, typeof(D3PatternSystem), true) as D3PatternSystem;
            int nextMode = EditorGUILayout.Popup(selected, options, GUILayout.Width(190));
            if (next != pattern || nextMode != selected) { pattern = next; selected = nextMode; ClearNumericSelection(); }
            using (new EditorGUI.DisabledScope(selected == 1))
            {
                bool buildings = GUILayout.Toggle(numericBuildings && selected != 1, "Buildings", "Button", GUILayout.Width(80));
                if (buildings != numericBuildings) { numericBuildings = buildings; ClearNumericSelection(); }
            }
        }
        if (!pattern) { EditorGUILayout.HelpBox("Select the Pattern System to edit. No data is initialized automatically.", MessageType.Info); return; }
        using var data = new SerializedObject(pattern);
        var patterns = data.FindProperty(IRE3DContentEditing.Lists[NumericMode]);
        int count = patterns?.arraySize ?? 0;
        NumericIndex = Mathf.Clamp(NumericIndex, 0, Mathf.Max(0, count - 1));
        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUI.DisabledScope(NumericIndex == 0)) if (GUILayout.Button("‹", GUILayout.Width(30))) { NumericIndex--; ClearNumericSelection(); }
            GUILayout.Label(count == 0 ? "No patterns" : "Pattern " + (NumericIndex + 1) + " of " + count, EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(NumericIndex >= count - 1)) if (GUILayout.Button("›", GUILayout.Width(30))) { NumericIndex++; ClearNumericSelection(); }
            GUILayout.Label("Index", GUILayout.Width(34));
            EditorGUI.BeginChangeCheck(); int index = EditorGUILayout.IntField(NumericIndex, GUILayout.Width(52));
            if (EditorGUI.EndChangeCheck()) { NumericIndex = Mathf.Clamp(index, 0, Mathf.Max(0, count - 1)); ClearNumericSelection(); }
            using (new EditorGUI.DisabledScope(!IRE3DContentEditing.Editable(pattern)))
            {
                if (GUILayout.Button("+ Create pattern", GUILayout.Width(130))) { CreateNumericPattern(); data.Update(); ClearNumericSelection(); }
                using (new EditorGUI.DisabledScope(count == 0 || NumericIndex == 0))
                    if (GUILayout.Button(new GUIContent("Delete last…", "Deletes the last stored entry, not necessarily the selected one. The original protection while index 0 is selected is retained. Undo is available."), GUILayout.Width(100)) && EditorUtility.DisplayDialog("Delete last pattern", "Delete the last pattern of this collection? No asset or scene will be saved.", "Delete last", "Cancel"))
                    { DeleteNumericPattern(); data.Update(); ClearNumericSelection(); }
            }
        }
        if (focusedWindow == this) IRE3DPatternNavigation.Remember(pattern, NumericMode, NumericIndex);
        using var body = new EditorGUILayout.HorizontalScope();
        using (new EditorGUILayout.VerticalScope(GUILayout.Width(Mathf.Max(430, position.width - 342))))
        {
            if (count == 0) EditorGUILayout.HelpBox("This collection is empty. Use Create pattern explicitly to add an entry.", MessageType.Info);
            else DrawNumericGrid(data);
        }
        using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
        {
            using var view = new EditorGUILayout.ScrollViewScope(numericDetailScroll); numericDetailScroll = view.scrollPosition;
            IRE3DEditorTheme.PanelHeading("Selection & related tools");
            if (numericRow >= 0) numericY.Draw();
            else EditorGUILayout.LabelField("Select a cell to inspect its shared height. Edit its numeric resource ID directly in the grid.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Open Position Editor", GUILayout.Height(28))) WindowEditPositionItems.Open(pattern, NumericMode, numericLane, Mathf.Max(0, numericRow), NumericIndex);
            if (GUILayout.Button("Open complementary visual lanes")) IRE3DPatternLanesWindow.Open(pattern, NumericMode, NumericIndex);
            DrawNumericLegend(data);
            numericHelp = EditorGUILayout.Foldout(numericHelp, "Help / More details", true);
            if (numericHelp)
            {
                EditorGUILayout.LabelField(stringToEdit, EditorStyles.wordWrappedLabel);
                EditorGUILayout.HelpBox("[0] = Null / empty. Item IDs start at 1. The number edits only the resource ID; Vector2.y is preserved. The color swatch uses the same alpha composition as the legend; the selection border is separate. Stored row 30 is generated first for the item pattern; the display retains stored index order.", MessageType.Info);
                EditorGUILayout.HelpBox("1) Warning: Pattern system with empty or only 2 object is not recommended, it may cause overlapping.\n2) Warning: To avoid overlaps do not leave positions [0] [1] [2] empty; place at least 1 item in any of those.\n3) Warning: To avoid overlaps do not leave positions [28] [29] [30] empty; place at least 1 item in any of those. Occupation based on distanceZ is estimated, not a collision simulation.", MessageType.Warning);
            }
            numericMaintenance = EditorGUILayout.Foldout(numericMaintenance, "Maintenance", true);
            if (numericMaintenance)
            {
                IRE3DEditorSafety.InitializePattern(pattern);
                IRE3DPatternSafety.DrawRepairIfNeeded(pattern, false, selected);
            }
        }
    }
    private void CreateNumericPattern()
    {
        NumericIndex = CreateStoredPattern(pattern, NumericMode);
    }
    internal static int CreateStoredPattern(D3PatternSystem owner, int mode)
    {
        if (!IRE3DContentEditing.Editable(owner)) return 0;
        Undo.RecordObject(owner, "Create pattern");
        int index = 0;
        switch (mode)
        {
            case 0: owner.patternItem.Add(new D3PatternSystem.SetItem()); index = owner.patternItem.Count - 1; break;
            case 1: owner.patternItemRocket.Add(new D3PatternSystem.SetItem()); index = owner.patternItemRocket.Count - 1; break;
            case 2: owner.patternItemSpecial.Add(new D3PatternSystem.SetItem()); index = owner.patternItemSpecial.Count - 1; break;
            case 3: owner.patternBuilding.Add(new D3PatternSystem.SetBuilding()); index = owner.patternBuilding.Count - 1; break;
            case 4: owner.patternBuildingSpecial.Add(new D3PatternSystem.SetBuilding()); index = owner.patternBuildingSpecial.Count - 1; break;
        }
        IRE3DEditorSafety.Changed(owner); return index;
    }
    private void DeleteNumericPattern()
    {
        // Preserve the existing first-pattern protection and last-entry semantics.
        if (NumericIndex == 0) return;
        Undo.RecordObject(pattern, "Delete last pattern");
        switch (NumericMode)
        {
            case 0: pattern.patternItem.RemoveAt(pattern.patternItem.Count - 1); break;
            case 1: pattern.patternItemRocket.RemoveAt(pattern.patternItemRocket.Count - 1); break;
            case 2: pattern.patternItemSpecial.RemoveAt(pattern.patternItemSpecial.Count - 1); break;
            case 3: pattern.patternBuilding.RemoveAt(pattern.patternBuilding.Count - 1); break;
            case 4: pattern.patternBuildingSpecial.RemoveAt(pattern.patternBuildingSpecial.Count - 1); break;
        }
        NumericIndex = Mathf.Max(0, NumericIndex - 1); IRE3DEditorSafety.Changed(pattern);
    }
    private void DrawNumericGrid(SerializedObject data)
    {
        bool buildings = IRE3DContentEditing.Buildings(NumericMode);
        int columns = buildings ? 2 : 3, rows = 0, occupied = 0, edgeStart = 0, edgeEnd = 0;
        var lanes = new SerializedProperty[columns];
        for (int col = 0; col < columns; col++)
        { lanes[col] = data.FindProperty(IRE3DContentEditing.Lane(NumericMode, NumericIndex, buildings && col == 1 ? 2 : col)); rows = Mathf.Max(rows, lanes[col]?.arraySize ?? 0); }
        EditorGUILayout.LabelField("Stored order ↓ · " + rows + " rows · " + (buildings ? "building slots" : "pattern end → start (generated first)"), EditorStyles.miniLabel);
        using (new EditorGUILayout.HorizontalScope())
        { GUILayout.Label("Row", GUILayout.Width(32)); for (int col = 0; col < columns; col++) GUILayout.Label(IRE3DPositionEditing.Lanes[buildings && col == 1 ? 2 : col], EditorStyles.boldLabel); }
        using var view = new EditorGUILayout.ScrollViewScope(numericScroll); numericScroll = view.scrollPosition;
        var library = data.FindProperty(IRE3DContentEditing.Library(NumericMode));
        for (int row = 0; row < rows; row++)
        {
            using var line = new EditorGUILayout.HorizontalScope(GUILayout.Height(24));
            GUILayout.Label(row.ToString("00"), GUILayout.Width(32));
            for (int col = 0; col < columns; col++)
            {
                int lane = buildings && col == 1 ? 2 : col;
                if (lanes[col] == null || row >= lanes[col].arraySize) { GUILayout.Label("Missing cell"); continue; }
                var cell = lanes[col].GetArrayElementAtIndex(row); float id = buildings ? cell.intValue : cell.vector2Value.x;
                if (id > 0) { occupied++; if (row < 3) edgeEnd++; if (row >= 28) edgeStart++; }
                var resource = id > 0 && id == Mathf.Floor(id) && id <= library.arraySize ? library.GetArrayElementAtIndex((int)id - 1).objectReferenceValue as GameObject : null;
                var item = resource ? resource.GetComponent<D3Item>() : null;
                Rect rect = GUILayoutUtility.GetRect(60, 23, GUILayout.ExpandWidth(true));
                bool active = numericRow == row && numericLane == lane;
                EditorGUI.DrawRect(rect, active ? IRE3DEditorTheme.Accent : new Color(.24f,.28f,.31f));
                EditorGUI.DrawRect(new Rect(rect.x+1,rect.y+1,rect.width-2,rect.height-2), new Color(.09f,.11f,.13f));
                IRE3DPatternSafety.Swatch(new Rect(rect.x+3,rect.y+3,16,rect.height-6), buildings ? IRE3DBuildingColors.Get(resource) : item ? item.colorPattern : new Color(.4f,.4f,.4f));
                GUI.Label(new Rect(rect.x+2,rect.y,18,rect.height), new GUIContent("", resource ? resource.name + (item ? " · estimated size Z " + item.distanceZ : "") : id == 0 ? "Empty" : "Invalid or missing resource"));
                if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                { numericRow = row; numericLane = lane; numericY.Select(pattern, NumericMode, lane, row); Repaint(); }
                using (new EditorGUI.DisabledScope(!IRE3DContentEditing.Editable(pattern)))
                {
                    EditorGUI.BeginChangeCheck(); int next = EditorGUI.IntField(new Rect(rect.x+23,rect.y+2,rect.width-27,rect.height-4), (int)id);
                    if (EditorGUI.EndChangeCheck())
                    { if (buildings) cell.intValue = next; else { var v = cell.vector2Value; v.x = next; cell.vector2Value = v; } }
                }
            }
        }
        if (data.ApplyModifiedProperties()) IRE3DEditorSafety.Changed(pattern);
        if (!buildings && (occupied <= 2 || edgeStart == 0 || edgeEnd == 0)) EditorGUILayout.HelpBox("Sparse / empty edge positions: review the original spacing warnings in Help. No values are repaired automatically.", MessageType.Warning);
        if (rows != (buildings ? 4 : 31)) EditorGUILayout.HelpBox("Unexpected lane dimensions. Maintenance exposes the existing repair controls; this view never resizes arrays.", MessageType.Warning);
    }
    private void DrawNumericLegend(SerializedObject data)
    {
        IRE3DEditorTheme.PanelHeading("Resource legend · stored IDs");
        EditorGUILayout.LabelField("0 · Empty");
        var library = data.FindProperty(IRE3DContentEditing.Library(NumericMode));
        bool buildings = IRE3DContentEditing.Buildings(NumericMode);
        if (buildings) EditorGUILayout.LabelField("Colors are Editor-only preferences, not prefab data. Unsaved scene resources keep colors for this session only.", EditorStyles.wordWrappedMiniLabel);
        for (int i = 0; library != null && i < library.arraySize; i++)
        {
            var go = library.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
            using var line = new EditorGUILayout.HorizontalScope();
            var item = go ? go.GetComponent<D3Item>() : null;
            Rect swatch = GUILayoutUtility.GetRect(18, 22, GUILayout.Width(18), GUILayout.Height(22));
            swatch.y += 3; swatch.height = 16;
            IRE3DPatternSafety.Swatch(swatch, buildings ? IRE3DBuildingColors.Get(go) : item ? item.colorPattern : Color.gray);
            GUILayout.Label(new GUIContent((i+1) + " · " + (go ? go.name : "Missing"), go ? go.name : "Missing"), EditorStyles.wordWrappedMiniLabel);
            if (buildings)
            { IRE3DBuildingColors.Draw(GUILayoutUtility.GetRect(46,18,GUILayout.Width(46),GUILayout.Height(18)),go); if (GUI.changed) Repaint(); }
            else if (item)
            { IRE3DPatternSafety.DrawResourceColor(GUILayoutUtility.GetRect(40,18,GUILayout.Width(40)),item); if (GUI.changed) Repaint(); }
        }
    }

    // Retained legacy drawing helpers and explanatory comments for compatibility.
    void DrawLegacyNumeric(){
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginWindow(this, "Pattern Editor", "Create and organize runner patterns", 0f, 150f);
        pattern = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.PatternContext(pattern);
        if (!pattern) return;
        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.InitializePattern(pattern);
        indexPatternItem = Mathf.Clamp(indexPatternItem, 0, Mathf.Max(0, pattern.patternItem.Count - 1));
        indexPatternBuilding = Mathf.Clamp(indexPatternBuilding, 0, Mathf.Max(0, pattern.patternBuilding.Count - 1));
        indexPatternBuildingSpecial = Mathf.Clamp(indexPatternBuildingSpecial, 0, Mathf.Max(0, pattern.patternBuildingSpecial.Count - 1));
        indexPatternItemRocket = Mathf.Clamp(indexPatternItemRocket, 0, Mathf.Max(0, pattern.patternItemRocket.Count - 1));
        indexPatternItemSpecial = Mathf.Clamp(indexPatternItemSpecial, 0, Mathf.Max(0, pattern.patternItemSpecial.Count - 1));
        using var ire3dChanges = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.TrackObjects("Edit Pattern", pattern);
        EditorGUI.BeginChangeCheck();
        float canvasHeight = Mathf.Max(1080f, 520f + Mathf.Max(pattern.item_Pref.Count, pattern.building_Pref.Count) * 20f);
        using var canvas = new IRE3DPatternLayoutScope(this, canvasHeight);
        const int width = 780;
        const int height = 970;

        var x = (Screen.currentResolution.width - width) / 2;
        var y = (Screen.currentResolution.height - height) / 2;


        offset_X = 0;
		offset_X_Building = 100;

        GUI.Label(new Rect(10, 0, 840, 210), "Select the Pattern System to Edit", "box");
        
        GUI.Label(new Rect(20, 28, 810, 98), stringToEdit, EditorStyles.wordWrappedLabel);

        bool navigationChanged = GUI.changed;
        selected = EditorGUI.Popup(new Rect(30, 136, 770, 20), "Pattern System to Edit:", selected,options);
        GUI.changed = navigationChanged;
        if (InfiniteRunnerEngine3D.EditorTools.IRE3DPatternSafety.DrawRepairIfNeeded(pattern, false, selected))
        {
            EditorGUI.EndChangeCheck();
            return;
        }
        if (IRE3DActionButton(new Rect(20, 168, 330, 32), "Open complementary visual lanes"))
            InfiniteRunnerEngine3D.EditorTools.IRE3DPatternLanesWindow.Open(pattern, selected == 0 ? 0 : selected == 1 ? 1 : 2, selected == 0 ? indexPatternItem : selected == 1 ? indexPatternItemRocket : indexPatternItemSpecial);
        
        
        // Default positions are initialized only by the explicit action above.

        GUI.BeginGroup(new Rect(0, 90, 860, canvasHeight - 90));
        switch (selected)
        {
            case 0:
                GUI.Label(new Rect(10, 130, 760, 830), "Items for Default Pattern System", "box");
               

                if (IRE3DActionButton(new Rect(15, 180, 120, 50), "Create \n Pattern Item"))
                {
                    if (pattern != null)
                    {
                        pattern.patternItem.Add(new D3PatternSystem.SetItem());
                        indexPatternItem = pattern.patternItem.Count - 1;
                    }
                }
                EditorGUILayout.Space();


                if (IRE3DActionButton(new Rect(145, 180, 120, 50), new GUIContent("Delete last\n Pattern Item", "Deletes the last entry in this collection, not necessarily the selected pattern. Undo is available.")))
                {
                    if (pattern != null)
                    {
                        if (indexPatternItem != 0)
                        {
                            pattern.patternItem.RemoveRange(pattern.patternItem.Count - 1, 1);
                        }
                        indexPatternItem -= 1;
                        if (indexPatternItem <= 0)
                        {
                            indexPatternItem = 0;
                        }
                    }
                }


                if (IRE3DActionButton(new Rect(275, 180, 120, 50), "Modify \n Item Position"))
                {
                    if (pattern != null)
                    {
                        WindowEditPositionItems window = (WindowEditPositionItems)EditorWindow.GetWindow(typeof(WindowEditPositionItems), false, " Position Items Editor");
                        window.position = new Rect(x, y, width, height);
                        window.pattern = pattern;
                        window.selected = selected;
                        window.Show();
                    }
                }



                if (IRE3DActionButton(new Rect(450, 180, 120, 50), "Create \n Pattern Building"))
                {
                    if (pattern != null)
                    {
                        pattern.patternBuilding.Add(new D3PatternSystem.SetBuilding());
                        indexPatternBuilding = pattern.patternBuilding.Count - 1;
                    }
                }

                if (IRE3DActionButton(new Rect(585, 180, 120, 50), new GUIContent("Delete last\n Pattern Building", "Deletes the last entry in this collection, not necessarily the selected pattern. Undo is available.")))
                {
                    if (pattern != null)
                    {
                        if (indexPatternBuilding != 0)
                        {
                            pattern.patternBuilding.RemoveRange(pattern.patternBuilding.Count - 1, 1);
                        }
                        indexPatternBuilding -= 1;
                        if (indexPatternBuilding <= 0)
                        {
                            indexPatternBuilding = 0;
                        }
                    }
                }
                EditorGUILayout.Space();

                ButtonActiveIndex();

                SlotPatternItem();

                SlotPatternBuilding();

                ShowDetial();

                break;

            case 1:
                GUI.Label(new Rect(10, 130, 760, 830), "Rocket Pattern System", "box");

                if (IRE3DActionButton(new Rect(125, 180, 120, 50), "Create \n Pattern Item"))
                {
                    if (pattern != null)
                    {
                        pattern.patternItemRocket.Add(new D3PatternSystem.SetItem());
                        indexPatternItemRocket = pattern.patternItemRocket.Count - 1;
                    }
                }

                if (IRE3DActionButton(new Rect(310, 180, 120, 50), new GUIContent("Delete last\n Pattern Item", "Deletes the last entry in this collection, not necessarily the selected pattern. Undo is available.")))
                {
                    if (pattern != null)
                    {
                        if (indexPatternItemRocket != 0)
                        {
                            pattern.patternItemRocket.RemoveRange(pattern.patternItemRocket.Count - 1, 1);
                        }
                        indexPatternItemRocket -= 1;
                        if (indexPatternItemRocket <= 0)
                        {
                            indexPatternItemRocket = 0;
                        }
                    }
                }

                if (IRE3DActionButton(new Rect(500, 180, 120, 50), "Modify \n Item Position"))
                {
                    if (pattern != null)
                    {
                        WindowEditPositionItems window = (WindowEditPositionItems)EditorWindow.GetWindow(typeof(WindowEditPositionItems), false, " Position Items Editor");
                        window.position = new Rect(x, y, width, height);
                        window.pattern = pattern;
                        window.selected = selected;
                        window.Show();
                    }
                }

                EditorGUILayout.Space();

                ButtonActiveIndex();

                SlotPatternItemRockect();

                ShowDetial();

                break;

            case 2:
                GUI.Label(new Rect(10, 130, 760, 830), "Items for Special Pattern System", "box");

                if (IRE3DActionButton(new Rect(15, 180, 120, 50), "Create \n Pattern Item"))
                {
                    if (pattern != null)
                    {
                        pattern.patternItemSpecial.Add(new D3PatternSystem.SetItem());
                        indexPatternItemSpecial = pattern.patternItemSpecial.Count - 1;
                    }
                }
                EditorGUILayout.Space();


                if (IRE3DActionButton(new Rect(145, 180, 120, 50), new GUIContent("Delete last\n Pattern Item", "Deletes the last entry in this collection, not necessarily the selected pattern. Undo is available.")))
                {
                    if (pattern != null)
                    {
                        if (indexPatternItemSpecial != 0)
                        {
                            pattern.patternItemSpecial.RemoveRange(pattern.patternItemSpecial.Count - 1, 1);
                        }
                        indexPatternItemSpecial -= 1;
                        if (indexPatternItemSpecial <= 0)
                        {
                            indexPatternItemSpecial = 0;
                        }
                    }
                }

                if (IRE3DActionButton(new Rect(275, 180, 120, 50), "Modify \n Item Position"))
                {
                    if (pattern != null)
                    {
                        WindowEditPositionItems window = (WindowEditPositionItems)EditorWindow.GetWindow(typeof(WindowEditPositionItems), false, " Position Items Editor");
                        window.position = new Rect(x, y, width, height);
                        window.pattern = pattern;
                        window.selected = selected;
                        window.Show();
                    }
                }

                if (IRE3DActionButton(new Rect(450, 180, 120, 50), "Create \n Pattern Building"))
                {
                    if (pattern != null)
                    {
                        pattern.patternBuildingSpecial.Add(new D3PatternSystem.SetBuilding());
                        indexPatternBuildingSpecial = pattern.patternBuildingSpecial.Count - 1;
                    }
                }

                if (IRE3DActionButton(new Rect(585, 180, 120, 50), new GUIContent("Delete last\n Pattern Building", "Deletes the last entry in this collection, not necessarily the selected pattern. Undo is available.")))
                {
                    if (pattern != null)
                    {
                        if (indexPatternBuildingSpecial != 0)
                        {
                            pattern.patternBuildingSpecial.RemoveRange(pattern.patternBuildingSpecial.Count - 1, 1);
                        }
                        indexPatternBuildingSpecial -= 1;
                        if (indexPatternBuildingSpecial <= 0)
                        {
                            indexPatternBuildingSpecial = 0;
                        }
                    }
                }
                EditorGUILayout.Space();

                ButtonActiveIndex();

                SlotPatternItemSpecial();

                SlotPatternBuildingSpecial();


                ShowDetial();




                break;
        }


        GUI.EndGroup();
        if (EditorGUI.EndChangeCheck())
        {
            if (!Application.isPlaying)
            {

            }
        }

    }
	
	void Update(){
		if(pattern == null){
			GetTarget();	
		}else{
			return;	
		}
	}
	
	void OnSelectionChange(){
		GetTarget();
	}
	
	private void GetTarget(){
		if(Selection.gameObjects.Length > 0){
			if(Selection.gameObjects[0].GetComponent<D3PatternSystem>() != null){
				if (pattern != Selection.gameObjects[0].GetComponent<D3PatternSystem>()) ClearNumericSelection();
				pattern = Selection.gameObjects[0].GetComponent<D3PatternSystem>();
				Repaint();
			}
		}
	}
	
	private void ButtonActiveIndex(){
        Texture alert = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ResourceTexture("Img/Alert");
        if (pattern != null){
            switch (selected)
            {
                case 0: //Default

                    if (pattern.patternItem.Count > 0)
                    {
                    sizeInt = new int[pattern.patternItem.Count];
                    
                    stringSize = new string[pattern.patternItem.Count];
                    for (int i = 0; i < sizeInt.Length; i++)
                    {
                        sizeInt[i] = i;
                        stringSize[i] = (i).ToString();
                    }
                    EditorGUI.LabelField(new Rect(60, 220, 200, 50), "Active Index Pattern Item");
                    indexPatternItem = EditorGUI.IntPopup(new Rect(60, 270, 100, 20), "", indexPatternItem, stringSize, sizeInt);

                    int TotalItens = 0;
                    int TotalItensInit = 0;
                    int TotalItensEnd = 0;
                    string Text1, Text2, Text3;
                   
                    for (int i = 0; i < pattern.patternItem[indexPatternItem].itemType_Left.Length; i++)
                    {
                        if (pattern.patternItem[indexPatternItem].itemType_Left[i].x > 0)
                        {
                            TotalItens++;
                        }
                    }

                    for (int i = 0; i < pattern.patternItem[indexPatternItem].itemType_Right.Length; i++)
                    {
                        if (pattern.patternItem[indexPatternItem].itemType_Right[i].x > 0)
                        {
                            TotalItens++;
                        }
                    }

                    for (int i = 0; i < pattern.patternItem[indexPatternItem].itemType_Middle.Length; i++)
                    {
                        if (pattern.patternItem[indexPatternItem].itemType_Middle[i].x > 0)
                        {
                            TotalItens++;
                        }
                    }

                    if (TotalItens <= 2)
                    {
                        GUI.Box(new Rect(400, 710, 100, 65), alert);
                        Text1 = "1) Warning:\r\nPattern system with empty or only 2 object is not recommended,\r\nit may cause overlapping";
                    }
                    else {
                        Text1 = "";
                    }

                    for (int i = 0; i < 3; i++)
                    {
                        if (pattern.patternItem[indexPatternItem].itemType_Left[i].x > 0)
                        {
                            TotalItensInit++;
                        }
                        if (pattern.patternItem[indexPatternItem].itemType_Right[i].x > 0)
                        {
                            TotalItensInit++;
                        }
                        if (pattern.patternItem[indexPatternItem].itemType_Middle[i].x > 0)
                        {
                            TotalItensInit++;
                        }
                    }

                    if (TotalItensInit <= 0)
                    {
                        GUI.Box(new Rect(500, 710, 100, 65), alert);
                        Text2 = "2) Warning:\r\nTo avoid overlaps do not leave the positions\r\n[0] [1] [2] empty, place at least 1 item in any of those";
                    }
                    else {
                        Text2 = "";
                    }

                    if (pattern.patternItem[indexPatternItem].itemType_Left[28].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Right[28].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Middle[28].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Left[29].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Right[29].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Middle[29].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Left[30].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Right[30].x > 0)
                    {
                        TotalItensEnd++;
                    }
                    if (pattern.patternItem[indexPatternItem].itemType_Middle[30].x > 0)
                    {
                        TotalItensEnd++;
                    }

                    if (TotalItensEnd <= 0)
                    {
                        GUI.Box(new Rect(600, 710, 100, 65), alert);
                        Text3 = "3) Warning:\r\nTo avoid overlaps do not leave the positions\r\n[28] [29] [30] empty, place at least 1 item in any of those";
                    }
                    else {
                        Text3 = "";
                    }

                    string TextEnd = Text1 + "\r\n" + Text2 + "\r\n" + Text3;

                    EditorGUI.LabelField(new Rect(400, 775, 400, 190), TextEnd);

                    }
                    sizeInt_Building = new int[pattern.patternBuilding.Count];
                    stringSize_Building = new string[pattern.patternBuilding.Count];
                    for (int i = 0; i < sizeInt_Building.Length; i++)
                    {
                        sizeInt_Building[i] = i;
                        stringSize_Building[i] = (i).ToString();
                    }
                    EditorGUI.LabelField(new Rect(455, 230, 200, 50), "Active Index Pattern Building");
                    indexPatternBuilding = EditorGUI.IntPopup(new Rect(500, 280, 100, 20), "", indexPatternBuilding, stringSize_Building, sizeInt_Building);



                    break;




                case 1: //Rockect

                    sizeInt_ItemRocket = new int[pattern.patternItemRocket.Count];
                    stringSize_ItemRocket = new string[pattern.patternItemRocket.Count];
                    for (int i = 0; i < sizeInt_ItemRocket.Length; i++)
                    {
                        sizeInt_ItemRocket[i] = i;
                        stringSize_ItemRocket[i] = (i).ToString();
                    }
                    EditorGUI.LabelField(new Rect(300, 220, 200, 50), "Active Index Pattern Rocket");
                    indexPatternItemRocket = EditorGUI.IntPopup(new Rect(330, 270, 100, 20), "", indexPatternItemRocket, stringSize_ItemRocket, sizeInt_ItemRocket);






                    break;

                case 2: //Special


                    sizeIntSpecial = new int[pattern.patternItemSpecial.Count];
                    stringSizeSpecial = new string[pattern.patternItemSpecial.Count];
                    for (int i = 0; i < sizeIntSpecial.Length; i++)
                    {
                        sizeIntSpecial[i] = i;
                        stringSizeSpecial[i] = (i).ToString();
                    }
                    EditorGUI.LabelField(new Rect(60, 220, 200, 50), "Active Index Pattern Item");
                    indexPatternItemSpecial = EditorGUI.IntPopup(new Rect(60, 270, 100, 20), "", indexPatternItemSpecial, stringSizeSpecial, sizeIntSpecial);


                    sizeInt_BuildingSpecial = new int[pattern.patternBuildingSpecial.Count];
                    stringSize_BuildingSpecial = new string[pattern.patternBuildingSpecial.Count];
                    for (int i = 0; i < sizeInt_BuildingSpecial.Length; i++)
                    {
                        sizeInt_BuildingSpecial[i] = i;
                        stringSize_BuildingSpecial[i] = (i).ToString();
                    }
                    EditorGUI.LabelField(new Rect(465, 230, 200, 50), "Active Index Pattern Building");
                    indexPatternBuildingSpecial = EditorGUI.IntPopup(new Rect(500, 280, 100, 20), "", indexPatternBuildingSpecial, stringSize_BuildingSpecial, sizeInt_BuildingSpecial);





                    break;
            }


            EditorGUILayout.Space();
			EditorGUILayout.Space();
		}
	}


	private void SlotPatternItem(){
        if (!pattern || pattern.patternItem.Count == 0) return;
        if (pattern != null){

            Color normalColor = GUI.color;
            EditorGUI.LabelField(new Rect(20,160,200,15), "Item Pattern");
            GUI.color = normalColor;
            for (int i = 0; i < pattern.patternItem[indexPatternItem].itemType_Left.Length; i++){
				pattern.patternItem[indexPatternItem].itemType_Left[i].x = EditorGUI.IntField(new Rect(60+offset_X,310+(i*20),20,20), (int)pattern.patternItem[indexPatternItem].itemType_Left[i].x);
                GUI.color = normalColor;
                if (pattern.patternItem[indexPatternItem].itemType_Left[i].x >= 1 && (int)pattern.patternItem[indexPatternItem].itemType_Left[i].x <= pattern.item_Pref.Count){
					float disZ = pattern.item_Pref[(int)pattern.patternItem[indexPatternItem].itemType_Left[i].x-1].GetComponent<D3Item>().distanceZ;
					GUI.color = pattern.item_Pref[(int)pattern.patternItem[indexPatternItem].itemType_Left[i].x-1].GetComponent<D3Item>().colorPattern;
					GUI.Box(new Rect(60+offset_X, 310 + (i*20),20,20), "");
					if(disZ<=1)

						GUI.Box(new Rect(60+offset_X, 310 + (i*20),20,20*(-(disZ-1))), "");
					else
						GUI.Box(new Rect(60+offset_X, 310 + (i*20),20,20*(-(disZ))), "");
                    GUI.color = normalColor;

                }
			}
			
			for(int i = 0; i < pattern.patternItem[indexPatternItem].itemType_Middle.Length; i++){
				pattern.patternItem[indexPatternItem].itemType_Middle[i].x = EditorGUI.IntField(new Rect(110+offset_X, 310 + (i*20),20,20), (int)pattern.patternItem[indexPatternItem].itemType_Middle[i].x);
                GUI.color = normalColor;
                if (pattern.patternItem[indexPatternItem].itemType_Middle[i].x >= 1 && (int)pattern.patternItem[indexPatternItem].itemType_Middle[i].x <= pattern.item_Pref.Count){
					float disZ = pattern.item_Pref[(int)pattern.patternItem[indexPatternItem].itemType_Middle[i].x-1].GetComponent<D3Item>().distanceZ;
                    GUI.color = pattern.item_Pref[(int)pattern.patternItem[indexPatternItem].itemType_Middle[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(110 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)

                        GUI.Box(new Rect(110 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(110 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }
			}
			
			for(int i = 0; i < pattern.patternItem[indexPatternItem].itemType_Right.Length; i++){
				pattern.patternItem[indexPatternItem].itemType_Right[i].x = EditorGUI.IntField(new Rect(160+offset_X, 310 + (i*20),20,20), (int)pattern.patternItem[indexPatternItem].itemType_Right[i].x);
                GUI.color = normalColor;
                if (pattern.patternItem[indexPatternItem].itemType_Right[i].x >= 1 && (int)pattern.patternItem[indexPatternItem].itemType_Right[i].x <= pattern.item_Pref.Count){
					float disZ = pattern.item_Pref[(int)pattern.patternItem[indexPatternItem].itemType_Right[i].x-1].GetComponent<D3Item>().distanceZ;
					GUI.color = pattern.item_Pref[(int)pattern.patternItem[indexPatternItem].itemType_Right[i].x-1].GetComponent<D3Item>().colorPattern;
					GUI.Box(new Rect(160+offset_X, 310 + (i*20),20,20), "");
					if(disZ<=1)
						GUI.Box(new Rect(160+offset_X, 310 + (i*20),20,20*(-(disZ-1))), "");
					else
						GUI.Box(new Rect(160+offset_X, 310 + (i*20),20,20*(-(disZ))), "");
                    GUI.color = normalColor;
                }
			
			}
		}

	}
	
	
	private void SlotPatternBuilding(){
        if (!pattern || pattern.patternBuilding.Count == 0) return;
		if(pattern != null){

            EditorGUI.LabelField(new Rect(330+offset_X_Building,160,200,15), "Building Pattern");
			
			for(int i = 0; i < pattern.patternBuilding[indexPatternBuilding].stateBuilding_Left.Length; i++){
				pattern.patternBuilding[indexPatternBuilding].stateBuilding_Left[i] = EditorGUI.IntField(new Rect(400 + offset_X_Building,350+(i*30),20,20), pattern.patternBuilding[indexPatternBuilding].stateBuilding_Left[i]);
			}
			
			for(int i = 0; i < pattern.patternBuilding[indexPatternBuilding].stateBuilding_Right.Length; i++){
				pattern.patternBuilding[indexPatternBuilding].stateBuilding_Right[i] = EditorGUI.IntField(new Rect(460+offset_X_Building,350+(i*30),20,20), pattern.patternBuilding[indexPatternBuilding].stateBuilding_Right[i]);
			}	
		}
	}


    private void SlotPatternBuildingSpecial()
    {
        if (!pattern || pattern.patternBuildingSpecial.Count == 0) return;
        if (pattern != null)
        {

            EditorGUI.LabelField(new Rect(450 + offset_X_BuildingSpecial, 160, 200, 15), "Building Pattern");

            for (int i = 0; i < pattern.patternBuildingSpecial[indexPatternBuildingSpecial].stateBuilding_Left.Length; i++)
            {
                pattern.patternBuildingSpecial[indexPatternBuildingSpecial].stateBuilding_Left[i] = EditorGUI.IntField(new Rect(450 + offset_X_BuildingSpecial, 350 + (i * 30), 20, 20), pattern.patternBuildingSpecial[indexPatternBuildingSpecial].stateBuilding_Left[i]);
            }

            for (int i = 0; i < pattern.patternBuildingSpecial[indexPatternBuildingSpecial].stateBuilding_Right.Length; i++)
            {
                pattern.patternBuildingSpecial[indexPatternBuildingSpecial].stateBuilding_Right[i] = EditorGUI.IntField(new Rect(500 + offset_X_BuildingSpecial, 350 + (i * 30), 20, 20), pattern.patternBuildingSpecial[indexPatternBuildingSpecial].stateBuilding_Right[i]);
            }
        }
    }


    private void SlotPatternItemRockect()
    {
        if (!pattern || pattern.patternItemRocket.Count == 0) return;
        if (pattern != null)
        {
            EditorGUI.LabelField(new Rect(20, 160, 200, 15), "Item Pattern");
            Color normalColor = GUI.color;
            for (int i = 0; i < pattern.patternItemRocket[indexPatternItemRocket].itemType_Left.Length; i++)
            {
                pattern.patternItemRocket[indexPatternItemRocket].itemType_Left[i].x = EditorGUI.IntField(new Rect(140 + offset_X, 310 + (i * 20), 20, 20), (int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Left[i].x);
                
                if (pattern.patternItemRocket[indexPatternItemRocket].itemType_Left[i].x >= 1 && (int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Left[i].x <= pattern.item_Pref.Count)
                {
                    float disZ = pattern.item_Pref[(int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Left[i].x - 1].GetComponent<D3Item>().distanceZ;
                    GUI.color =pattern.item_Pref[(int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Left[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(140 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)
                        GUI.Box(new Rect(140 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(140 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }
            }

            for (int i = 0; i < pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle.Length; i++)
            {

                pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle[i].x = EditorGUI.IntField(new Rect(210 + offset_X, 310 + (i * 20), 20, 20), (int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle[i].x);
                if (pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle[i].x >= 1 && (int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle[i].x <= pattern.item_Pref.Count)
                {
                    float disZ = pattern.item_Pref[(int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle[i].x - 1].GetComponent<D3Item>().distanceZ;
                    GUI.color = pattern.item_Pref[(int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Middle[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(210 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)
                        GUI.Box(new Rect(210 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(210 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }
            }

            for (int i = 0; i < pattern.patternItemRocket[indexPatternItemRocket].itemType_Right.Length; i++)
            {
                pattern.patternItemRocket[indexPatternItemRocket].itemType_Right[i].x = EditorGUI.IntField(new Rect(280 + offset_X, 310 + (i * 20), 20, 20), (int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Right[i].x);
                if (pattern.patternItemRocket[indexPatternItemRocket].itemType_Right[i].x >= 1 && (int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Right[i].x <= pattern.item_Pref.Count)
                {
                    float disZ = pattern.item_Pref[(int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Right[i].x - 1].GetComponent<D3Item>().distanceZ;
                    GUI.color = pattern.item_Pref[(int)pattern.patternItemRocket[indexPatternItemRocket].itemType_Right[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(280 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)
                        GUI.Box(new Rect(280 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(280 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }

            }
        }

    }

    private void SlotPatternItemSpecial()
    {
        if (!pattern || pattern.patternItemSpecial.Count == 0) return;
        if (pattern != null)
        {

            EditorGUI.LabelField(new Rect(20, 160, 200, 15), "Item Pattern");
            Color normalColor = GUI.color;
            for (int i = 0; i < pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left.Length; i++)
            {
                pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left[i].x = EditorGUI.IntField(new Rect(60 + offset_X, 310 + (i * 20), 20, 20), (int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left[i].x);
                if (pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left[i].x >= 1 && (int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left[i].x <= pattern.item_Pref.Count)
                {
                    float disZ = pattern.item_Pref[(int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left[i].x - 1].GetComponent<D3Item>().distanceZ;
                    GUI.color = pattern.item_Pref[(int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Left[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(60 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)
                        GUI.Box(new Rect(60 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(60 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }
            }

            for (int i = 0; i < pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle.Length; i++)
            {
                pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle[i].x = EditorGUI.IntField(new Rect(110 + offset_X, 310 + (i * 20), 20, 20), (int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle[i].x);
                if (pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle[i].x >= 1 && (int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle[i].x <= pattern.item_Pref.Count)
                {
                    float disZ = pattern.item_Pref[(int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle[i].x - 1].GetComponent<D3Item>().distanceZ;
                    GUI.color = pattern.item_Pref[(int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Middle[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(110 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)
                        GUI.Box(new Rect(110 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(110 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }
            }

            for (int i = 0; i < pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right.Length; i++)
            {
                pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right[i].x = EditorGUI.IntField(new Rect(160 + offset_X, 310 + (i * 20), 20, 20), (int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right[i].x);
                if (pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right[i].x >= 1 && (int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right[i].x <= pattern.item_Pref.Count)
                {
                    float disZ = pattern.item_Pref[(int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right[i].x - 1].GetComponent<D3Item>().distanceZ;
                    GUI.color = pattern.item_Pref[(int)pattern.patternItemSpecial[indexPatternItemSpecial].itemType_Right[i].x - 1].GetComponent<D3Item>().colorPattern;
                    GUI.Box(new Rect(160 + offset_X, 310 + (i * 20), 20, 20), "");
                    if (disZ <= 1)
                        GUI.Box(new Rect(160 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ - 1))), "");
                    else
                        GUI.Box(new Rect(160 + offset_X, 310 + (i * 20), 20, 20 * (-(disZ))), "");
                    GUI.color = normalColor;
                }

            }
        }

    }

    private void ShowDetial(){
		if(pattern != null)
        {
            switch (selected)
            {
                case 0: //Default

                    EditorGUI.LabelField(new Rect(250 + offset_X, 285, 200, 100), "[ 0 ] = Null");
                    EditorGUI.LabelField(new Rect(70 + offset_X, 250, 200, 100), "---Pattern End---");
                    EditorGUI.LabelField(new Rect(40 + offset_X, 890, 200, 100), "---Start (Generated First)---");

                    for (int i = 0; i < pattern.defaultPosItem_Left.Count; i++)
                    {
                        EditorGUI.LabelField(new Rect(25, 267 + (i * 20), 220, 100), "[ " + (i) + " ]" );
                    }


                    for (int i = 0; i < pattern.item_Pref.Count; i++)
                    {
                        if (pattern.item_Pref[i].GetComponent<D3Item>() != null)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DPatternSafety.DrawResourceColor(new Rect(200 + offset_X, 350 + (i * 20), 30, 20), pattern.item_Pref[i].GetComponent<D3Item>());
                            EditorGUI.LabelField(new Rect(250 + offset_X, 305 + (i * 20), 200, 100), "[ " + (i + 1) + " ] = " + pattern.item_Pref[i].name + "");
                        }
                    }
                    EditorGUI.LabelField(new Rect(510 + offset_X_Building, 300, 220, 100), "[ 0 ] = Null");
                    for (int i = 0; i < pattern.building_Pref.Count; i++)
                    {
                        EditorGUI.LabelField(new Rect(510 + offset_X_Building, 330 + (i * 20), 220, 100), "[ " + (i + 1) + " ] = " + pattern.building_Pref[i].name + "");
                    }


                    break;





                case 1: //Rockect

                    EditorGUI.LabelField(new Rect(480 + offset_X, 285, 200, 100), "[ 0 ] = Null");
                    EditorGUI.LabelField(new Rect(170 + offset_X, 250, 200, 100), "---Pattern End---");
                    EditorGUI.LabelField(new Rect(140 + offset_X, 890, 200, 100), "---Start (Generated First)---");
                    for (int i = 0; i < pattern.defaultPosItem_LeftRocket.Count; i++)
                    {
                        EditorGUI.LabelField(new Rect(85, 267 + (i * 20), 220, 100), "[ " + (i) + " ]");
                    }
                    for (int i = 0; i < pattern.item_Pref.Count; i++)
                    {
                        if (pattern.item_Pref[i].GetComponent<D3Item>() != null)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DPatternSafety.DrawResourceColor(new Rect(430 + offset_X, 350 + (i * 20), 30, 20), pattern.item_Pref[i].GetComponent<D3Item>());
                            EditorGUI.LabelField(new Rect(480 + offset_X, 305 + (i * 20), 200, 100), "[ " + (i + 1) + " ] = " + pattern.item_Pref[i].name + "");

                        }
                    }



                    break;




                case 2: //Special

                    EditorGUI.LabelField(new Rect(250 + offset_XBSpecial, 285, 200, 100), "[ 0 ] = Null");
                    EditorGUI.LabelField(new Rect(70 + offset_XBSpecial, 250, 200, 100), "---Pattern End---");
                    EditorGUI.LabelField(new Rect(40 + offset_XBSpecial, 890, 200, 100), "---Start (Generated First)---");
                    for (int i = 0; i < pattern.defaultPosItem_LeftSpecial.Count; i++)
                    {
                        EditorGUI.LabelField(new Rect(25, 267 + (i * 20), 220, 100), "[ " + (i) + " ]");
                    }
                    for (int i = 0; i < pattern.item_Pref.Count; i++)
                    {
                        if (pattern.item_Pref[i].GetComponent<D3Item>() != null)
                        {
                            InfiniteRunnerEngine3D.EditorTools.IRE3DPatternSafety.DrawResourceColor(new Rect(200 + offset_XBSpecial, 350 + (i * 20), 30, 20), pattern.item_Pref[i].GetComponent<D3Item>());
                            EditorGUI.LabelField(new Rect(250 + offset_XBSpecial, 305 + (i * 20), 200, 100), "[ " + (i + 1) + " ] = " + pattern.item_Pref[i].name + "");
                        }
                    }
                    EditorGUI.LabelField(new Rect(540 + offset_X_BuildingSpecial, 300, 220, 100), "[ 0 ] = Null");
                    for (int i = 0; i < pattern.building_Pref.Count; i++)
                    {
                        EditorGUI.LabelField(new Rect(540 + offset_X_BuildingSpecial, 330 + (i * 20), 220, 100), "[ " + (i + 1) + " ] = " + pattern.building_Pref[i].name + "");
                    }


                    break;
            }


           


           

        }
	}
}

[System.Serializable]
class WindowEditPositionItems : EditorWindow
{
    public int selected = 0;
    public D3PatternSystem pattern;
    SerializedObject patternSerialized;
    Vector2 scrollPos;

    private void OnEnable()
    {
        pattern = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Unique<D3PatternSystem>(Selection.activeGameObject);
        if (pattern) patternSerialized = new SerializedObject(pattern);
    }

    private int positionMode = -1, sourcePatternIndex;
    private int selectedRow = -1, selectedLane;
    private bool advanced, help, maintenance, allHeights;
    private Vector2 tableScroll, detailScroll;
    private float allY;
    private string allSnapshot, allResult;
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DPositionProposal proposal = new InfiniteRunnerEngine3D.EditorTools.IRE3DPositionProposal();
    private static readonly string[] laneNames = { "Left", "Middle", "Right" };

    public static void Open(D3PatternSystem owner, int mode, int lane = 0, int row = 0, int patternIndex = 0)
    {
        var w = GetWindow<WindowEditPositionItems>("Position Items Editor");
        w.pattern = owner; w.positionMode = mode; w.selected = mode;
        w.sourcePatternIndex = patternIndex; w.selectedLane = lane; w.selectedRow = row;
        w.proposal.Select(owner, mode, lane, row); w.allSnapshot = null;
        w.minSize = new Vector2(760, 450); w.Show();
    }

    void OnGUI()
    {
        using var theme = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginWindow(this, "Position Items Editor", "", compactHeader: true);
        minSize = new Vector2(760, 450);
        int mode = positionMode < 0 ? selected : positionMode;
        using (new EditorGUILayout.HorizontalScope())
        {
            var next = EditorGUILayout.ObjectField("System", pattern, typeof(D3PatternSystem), true) as D3PatternSystem;
            int nextMode = EditorGUILayout.Popup(mode, InfiniteRunnerEngine3D.EditorTools.IRE3DContentEditing.Modes, GUILayout.Width(190));
            if (next != pattern || nextMode != mode)
            { pattern = next; positionMode = nextMode; selected = nextMode; mode = nextMode; selectedRow = -1; proposal.Clear(); allSnapshot = null; }
        }
        if (!pattern) { EditorGUILayout.HelpBox("Choose the Pattern System whose shared positions you want to edit.", MessageType.Info); return; }
        using var data = new SerializedObject(pattern);
        using var body = new EditorGUILayout.HorizontalScope();
        using (new EditorGUILayout.VerticalScope(GUILayout.Width(Mathf.Max(350, position.width - 342))))
        {
            EditorGUILayout.LabelField("Stored positions · index 0 downward", EditorStyles.miniLabel);
            bool buildings = InfiniteRunnerEngine3D.EditorTools.IRE3DContentEditing.Buildings(mode);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Row", GUILayout.Width(35));
                for (int lane = 0; lane < 3; lane++)
                    if (!buildings || lane != 1) GUILayout.Label(laneNames[lane] + " Y", EditorStyles.boldLabel);
            }
            using var view = new EditorGUILayout.ScrollViewScope(tableScroll);
            tableScroll = view.scrollPosition;
            int rows = 0;
            for (int lane = 0; lane < 3; lane++)
            {
                string path = InfiniteRunnerEngine3D.EditorTools.IRE3DPositionEditing.List(mode, lane);
                if (path != null) rows = Mathf.Max(rows, data.FindProperty(path)?.arraySize ?? 0);
            }
            if (rows == 0) EditorGUILayout.HelpBox("No stored positions. Use Maintenance only if you intend to initialize missing defaults.", MessageType.Info);
            var selectStyle = new GUIStyle(GUI.skin.button) { padding = new RectOffset(), wordWrap = false, alignment = TextAnchor.MiddleCenter };
            for (int row = 0; row < rows; row++)
            {
                using var line = new EditorGUILayout.HorizontalScope(GUILayout.Height(23));
                GUILayout.Label(row.ToString("00"), GUILayout.Width(35));
                for (int lane = 0; lane < 3; lane++)
                {
                    if (buildings && lane == 1) continue;
                    var cell = InfiniteRunnerEngine3D.EditorTools.IRE3DPositionEditing.Cell(data, mode, lane, row);
                    if (cell == null) { GUILayout.Label("Missing"); continue; }
                    using var slot = new EditorGUILayout.HorizontalScope();
                    bool active = selectedRow == row && selectedLane == lane;
                    var color = GUI.backgroundColor;
                    GUI.backgroundColor = active ? new Color(1, .25f, .25f) : color;
                    if (GUILayout.Button(active ? "●" : "○", selectStyle, GUILayout.Width(22), GUILayout.Height(20)))
                    { selectedRow = row; selectedLane = lane; proposal.Select(pattern, mode, lane, row); }
                    EditorGUI.BeginChangeCheck();
                    float y = EditorGUILayout.FloatField(active && proposal.Pending ? proposal.Value.y : cell.vector3Value.y);
                    if (EditorGUI.EndChangeCheck())
                    {
                        if (!active || !proposal.Pending) proposal.Select(pattern, mode, lane, row);
                        selectedRow = row; selectedLane = lane; proposal.Value.y = y;
                    }
                    GUI.backgroundColor = color;
                }
            }
        }
        using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
        {
            using var view = new EditorGUILayout.ScrollViewScope(detailScroll); detailScroll = view.scrollPosition;
            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Selected position");
            advanced = EditorGUILayout.Foldout(advanced, "Advanced positions · X/Z", true);
            proposal.Draw(advanced);
            allHeights = EditorGUILayout.Foldout(allHeights, "Set Y for all positions", true);
            if (allHeights)
            {
                EditorGUILayout.HelpBox("Affects all existing lanes and positions of this mode across every pattern. X/Z and resource indices are preserved. Typing does not apply.", MessageType.Info);
                EditorGUI.BeginChangeCheck(); allY = EditorGUILayout.FloatField("Proposed global Y", allY);
                if (EditorGUI.EndChangeCheck() && allSnapshot == null) allSnapshot = InfiniteRunnerEngine3D.EditorTools.IRE3DContentEditing.Snapshot(pattern);
                if (GUILayout.Button("Prepare / refresh global proposal")) allSnapshot = InfiniteRunnerEngine3D.EditorTools.IRE3DContentEditing.Snapshot(pattern);
                using (new EditorGUI.DisabledScope(allSnapshot == null))
                    if (GUILayout.Button("Apply Y to all positions"))
                    { InfiniteRunnerEngine3D.EditorTools.IRE3DPositionEditing.ApplyAll(pattern, mode, allSnapshot, allY, false, out allResult); allSnapshot = null; }
                if (!string.IsNullOrEmpty(allResult)) EditorGUILayout.HelpBox(allResult, MessageType.Info);
            }
            if (GUILayout.Button("Open Visual Pattern Lanes")) InfiniteRunnerEngine3D.EditorTools.IRE3DPatternLanesWindow.Open(pattern, mode, sourcePatternIndex);
            if (GUILayout.Button("Open Pattern Editor"))
            { if (mode == 5) D3InstantiateItemsWindowEditor.Open(pattern, sourcePatternIndex); else PaternWindowEditor.Open(pattern, mode, sourcePatternIndex); }
            maintenance = EditorGUILayout.Foldout(maintenance, "Maintenance", true);
            if (maintenance)
            {
                InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.InitializePattern(pattern);
                if (mode <= 2)
                {
                    EditorGUILayout.HelpBox(mode == 2 ? "Load Default Changes: reset shared Special Y to 0, preserving X/Z and list sizes." : "Load Default Changes: replace shared X/Y/Z with the default lane spacing and row positions. Existing list sizes are preserved.", MessageType.Warning);
                    if (GUILayout.Button("Load Default Changes") && EditorUtility.DisplayDialog("Restore shared positions", mode == 2 ? "Reset Y to 0 for every stored Special position? All Special patterns are affected." : "Replace X/Y/Z of every stored position in this mode? All patterns of this mode are affected. Undo is available.", "Restore", "Cancel"))
                        InfiniteRunnerEngine3D.EditorTools.IRE3DPositionEditing.ApplyAll(pattern, mode, InfiniteRunnerEngine3D.EditorTools.IRE3DContentEditing.Snapshot(pattern), mode == 1 ? 6 : 0, true, out allResult);
                }
            }
            help = EditorGUILayout.Foldout(help, "Help / More details", true);
            if (help) Text();
        }
    }


    void Text()
    {
        GUILayout.Space(5f);
        EditorGUILayout.TextArea("Attention, if you do not know how Unity handles the positions of X, Y, Z of each element, do not modify them, you could destroy the game.", GUI.skin.GetStyle("HelpBox"));

        GUILayout.Space(5f);
        EditorGUILayout.TextArea("Do not modify the Z position of the elements.", GUI.skin.GetStyle("HelpBox"));

        GUILayout.Space(5f);
        EditorGUILayout.TextArea("It is only advisable to move the Y position positively, and the X position if the element is larger or smaller than normal.", GUI.skin.GetStyle("HelpBox"));

        GUILayout.Space(5f);
        EditorGUILayout.TextArea("If it doesn't work correctly, revert the changes..", GUI.skin.GetStyle("HelpBox"));

        GUILayout.Space(5f);
        EditorGUILayout.TextArea("Do not add more elements, only 31 are allowed, that is enough, do not insist.", GUI.skin.GetStyle("HelpBox"));

    }

}
