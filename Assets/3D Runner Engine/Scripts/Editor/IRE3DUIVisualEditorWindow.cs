using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    public sealed class IRE3DUIVisualEditorWindow : EditorWindow
    {
        [SerializeField] Component manager;
        [SerializeField] RectTransform selected;
        [SerializeField] string screenKey;
        sealed class ScreenEntry { internal string key, label; internal RectTransform root; }
        readonly List<ScreenEntry> screens=new List<ScreenEntry>();
        IRE3DUIPreview preview;
        IRE3DUIEditing.RectProposal drag;
        bool resizing, panning, pending=true, help;
        bool changeContext, hierarchy, advanced;
        [SerializeField] float leftWidth=175, rightWidth=265;
        readonly HashSet<string> shownRestrictions=new HashSet<string>();
        Vector2 dragStart, panStart, pan, leftScroll, rightScroll;
        float zoom=1;
        int resolutionIndex;
        string search="", message="", fingerprint="";
        double lastCheck;
        readonly Vector2[] resolutions={new Vector2(1280,720),new Vector2(1920,1080),new Vector2(720,1280),new Vector2(1024,768)};
        readonly string[] resolutionNames={"1280 × 720","1920 × 1080","720 × 1280","1024 × 768"};
        ScreenEntry Screen => screens.FirstOrDefault(s=>s.key==screenKey);

        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/UI Visual Editor")]
        public static void Open() { Open(null); }
        public static void Open(Component context)
        {
            var window=GetWindow<IRE3DUIVisualEditorWindow>();
            window.titleContent=new GUIContent("UI Visual Editor");
            window.minSize=new Vector2(1000,560);
            window.CancelDrag();
            window.SetManager(Compatible(context) ? context : FirstManager());
            window.Show();
        }
        static bool Compatible(Component candidate) => candidate && (candidate is D3GUIManager || candidate is D3TitleCharacter);
        static Component FirstManager()
        {
            var scene=SceneManager.GetActiveScene();
            if(!scene.IsValid() || !scene.isLoaded) return null;
            foreach(var root in scene.GetRootGameObjects().OrderBy(g=>g.transform.GetSiblingIndex()))
                foreach(var transform in root.GetComponentsInChildren<Transform>(true))
                {
                    var game=transform.GetComponent<D3GUIManager>(); if(game) return game;
                    var title=transform.GetComponent<D3TitleCharacter>(); if(title) return title;
                }
            return null;
        }
        void OnEnable()
        {
            minSize=new Vector2(1000,560); preview=new IRE3DUIPreview();
            Undo.undoRedoPerformed+=OnUndo;
            AssemblyReloadEvents.beforeAssemblyReload+=ReleasePreview;
            EditorApplication.playModeStateChanged+=OnPlayMode;
            if(!Compatible(manager)) manager=FirstManager();
            GatherScreens(); pending=true;
        }
        void OnDisable()
        {
            Undo.undoRedoPerformed-=OnUndo;
            AssemblyReloadEvents.beforeAssemblyReload-=ReleasePreview;
            EditorApplication.playModeStateChanged-=OnPlayMode;
            ReleasePreview();
        }
        void ReleasePreview() { drag=null; preview?.Dispose(); }
        void OnPlayMode(PlayModeStateChange state) { CancelDrag(); ReleasePreview(); pending=true; Repaint(); }
        void OnUndo() { CancelDrag(); pending=true; Repaint(); }
        void OnInspectorUpdate()
        {
            if(drag!=null || EditorApplication.timeSinceStartup-lastCheck<.5) return;
            lastCheck=EditorApplication.timeSinceStartup;
            var next=Fingerprint();
            if(next!=fingerprint) { fingerprint=next; pending=true; Repaint(); }
        }
        string Fingerprint()
        {
            if(!manager) return "missing";
            var b=new StringBuilder(EditorJsonUtility.ToJson(manager));
            var root=Screen?.root;
            if(root)
            {
                foreach(var c in root.GetComponentsInChildren<Component>(true))
                    if(c && (c is RectTransform || c is Graphic || c is LayoutGroup || c is ContentSizeFitter || c is AspectRatioFitter || c is CanvasGroup || c is Mask || c is RectMask2D || c is Selectable))
                        b.Append(c.GetEntityId().ToString()).Append(EditorJsonUtility.ToJson(c)).Append(c.gameObject.activeSelf);
                for(Transform t=root.parent;t;t=t.parent)
                    foreach(var c in t.GetComponents<Component>())
                        if(c is RectTransform || c is Canvas || c is CanvasScaler || c is CanvasGroup) b.Append(EditorJsonUtility.ToJson(c));
            }
            return Hash128.Compute(b.ToString()).ToString();
        }
        void SetManager(Component next)
        {
            CancelDrag(); manager=next; selected=null; screenKey=null; zoom=1;pan=Vector2.zero;
            GatherScreens(); pending=true; message=""; Repaint();
        }
        void GatherScreens()
        {
            screens.Clear(); if(!Compatible(manager)) return;
            if(manager is D3GUIManager g)
            {
                Add("InGameGui","HUD / In Game",g.InGameGui); Add("PauseGui","Pause",g.PauseGui);
                Add("GameOverGui","Game Over",g.GameOverGui); Add("WinGameGui","Win / Results",g.WinGameGui);
                Add("SettingsGUI","Settings",g.SettingsGUI); Add("BestScoreGUI","Best Score",g.BestScoreGUI);
                Add("HeroGui","Hero",g.HeroGui); Add("RewardWindow","Reward",g.RewardWindow);
                Add("CoinTObj","Shared · Coins",g.CoinTObj); Add("LifeTObj","Shared · Lives",g.LifeTObj);
                Add("PanelRandomReward","Reward panel",g.PanelRandomReward); Add("BGLoading","Loading",g.BGLoading);
                Add("PanelFade","Fade",g.PanelFade); Add("ImgInfoToRun","Touch instructions",g.ImgInfoToRun);
            }
            else if(manager is D3TitleCharacter t)
            {
                Add("TitleGUI","Title / Main Menu",t.TitleGUI); Add("SettingGUI","Settings",t.SettingGUI);
                Add("NoLifeGUI","No Lives",t.NoLifeGUI); Add("ShopGui","Shop",t.ShopGui);
                Add("HeroController","Hero",t.HeroController); Add("RewardWindow","Reward",t.RewardWindow);
                Add("TextObject","Shared · Currency / Text",t.TextObject);
                Add("WindowLevelSystem","Levels",t.WindowLevelSystem ? t.WindowLevelSystem.gameObject : null);
            }
            if(Screen==null) screenKey=screens.FirstOrDefault()?.key;
        }
        void Add(string key,string label,GameObject go)
        { if(go && go.transform is RectTransform rt) screens.Add(new ScreenEntry{key=key,label=label,root=rt}); }
        void Rebuild()
        {
            pending=false; GatherScreens();
            preview ??= new IRE3DUIPreview();
            if(Screen?.root) preview.Build(Screen.root,resolutions[resolutionIndex]); else preview.Dispose();
            if(selected && (!Screen?.root || !selected.IsChildOf(Screen.root))) selected=null;
            fingerprint=Fingerprint();
        }

        void OnGUI()
        {
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape && drag!=null)
            { CancelDrag(); message="Drag cancelled. The original was not changed."; Event.current.Use(); }
            if(pending && Event.current.type==EventType.Layout && drag==null) Rebuild();
            using(var theme=IRE3DEditorTheme.BeginWindow(this,"UI Visual Editor","",compactHeader:true))
            {
                using(new EditorGUILayout.HorizontalScope())
                {
                    string context=manager ? manager.name+" · "+manager.gameObject.scene.name : "No UI manager in the active scene";
                    GUILayout.Label(new GUIContent(context,context),EditorStyles.miniLabel,GUILayout.MinWidth(80));
                    if(GUILayout.Button("Change",EditorStyles.miniButton,GUILayout.Width(58))) changeContext=!changeContext;
                    GUILayout.FlexibleSpace();
                    GUILayout.Label(manager && IRE3DUIEditing.Editable(manager) ? "Editing scene instance" : "Read-only",EditorStyles.miniLabel);
                }
                float width=position.width-16, height=Mathf.Max(350,position.height-108);
                // Unity can dock a tab below its minSize. Never collapse the preview
                // into a sliver or persist invalid splitter widths in that state.
                if(width<760)
                {
                    EditorGUILayout.HelpBox("Widen this tab or double-click its title to make room for the preview and properties.",MessageType.Info);
                    return;
                }
                leftWidth=Mathf.Clamp(leftWidth,150,Mathf.Max(150,Mathf.Min(280,width-620)));
                rightWidth=Mathf.Clamp(rightWidth,245,Mathf.Max(245,Mathf.Min(380,width-leftWidth-360)));
                float center=width-leftWidth-rightWidth-16;
                using(new EditorGUILayout.HorizontalScope(GUILayout.Height(height)))
                {
                    DrawLeft(leftWidth);
                    Splitter(true,height);
                    DrawCenter(center,height);
                    Splitter(false,height);
                    DrawRight(rightWidth);
                }
            }
        }
        void Splitter(bool left,float height)
        {
            Rect rect=GUILayoutUtility.GetRect(5,height,GUILayout.Width(5),GUILayout.ExpandHeight(true));
            EditorGUI.DrawRect(new Rect(rect.center.x,rect.y,1,rect.height),new Color(.22f,.26f,.29f));
            EditorGUIUtility.AddCursorRect(rect,MouseCursor.ResizeHorizontal);
            int id=GUIUtility.GetControlID(FocusType.Passive);
            var e=Event.current;
            switch(e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if(e.button==0 && rect.Contains(e.mousePosition)) { GUIUtility.hotControl=id;e.Use(); }
                    break;
                case EventType.MouseDrag:
                    if(GUIUtility.hotControl==id) { if(left)leftWidth+=e.delta.x;else rightWidth-=e.delta.x;e.Use();Repaint(); }
                    break;
                case EventType.MouseUp:
                    if(GUIUtility.hotControl==id) {GUIUtility.hotControl=0;e.Use();}
                    break;
            }
        }
        void ChooseScreen(ScreenEntry screen)
        {
            if(screen==null || screen.key==screenKey)return;
            CancelDrag(); screenKey=screen.key; selected=null; pending=true;pan=Vector2.zero; zoom=1; message=""; GUI.FocusControl(null);
        }
        bool NavigationButton(string label,bool active,GUIStyle style=null)
        {
            Color old=GUI.backgroundColor; if(active) GUI.backgroundColor=IRE3DEditorTheme.Accent;
            var buttonStyle=style??new GUIStyle(GUI.skin.button){wordWrap=false,clipping=TextClipping.Clip};
            bool clicked=GUILayout.Button(new GUIContent(label,label),buttonStyle,GUILayout.MinWidth(0),GUILayout.Height(25)); GUI.backgroundColor=old; return clicked;
        }
        void DrawLeft(float width)
        {
            EditorGUILayout.BeginVertical("box",GUILayout.Width(width),GUILayout.ExpandHeight(true));
            leftScroll=EditorGUILayout.BeginScrollView(leftScroll);
            if(changeContext)
            {
                GUILayout.Label("UI manager",EditorStyles.boldLabel);
                EditorGUI.BeginChangeCheck();
                var next=EditorGUILayout.ObjectField(manager,typeof(Component),true) as Component;
                if(EditorGUI.EndChangeCheck())
                { if(!next || Compatible(next)) SetManager(next); else message="Choose a D3GUIManager or D3TitleCharacter component."; }
                if(GUILayout.Button("Detect active scene")) SetManager(FirstManager());
                if(GUILayout.Button("Refresh")) { CancelDrag(); pending=true; }
                GUILayout.Space(8);
            }
            GUILayout.Label("SCREENS",EditorStyles.boldLabel);
            foreach(var screen in screens)
                if(NavigationButton(screen.label,screen.key==screenKey))
                    ChooseScreen(screen);
            if(screens.Count==0) EditorGUILayout.HelpBox("No assigned UI screen references in this manager.",MessageType.Info);
            GUILayout.Space(10);hierarchy=EditorGUILayout.Foldout(hierarchy,"Elements & search",true);
            if(hierarchy)
            {
                search=EditorGUILayout.TextField(search,EditorStyles.toolbarSearchField);
                var style=new GUIStyle(GUI.skin.button){alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,fontSize=11,wordWrap=false};
                foreach(var element in preview?.Elements ?? new List<RectTransform>())
                {
                    if(!element || !element.name.ToLowerInvariant().Contains(search.ToLowerInvariant())) continue;
                    int depth=0; for(var p=element.parent;p && p!=Screen?.root;p=p.parent) depth++;
                    string label=new string(' ',Math.Min(depth,5)*2)+element.name+(!element.gameObject.activeSelf ? " [off]":"");
                    if(NavigationButton(label,selected==element,style)) Select(element);
                }
            }
            GUILayout.Space(10);DrawHelp();
            EditorGUILayout.EndScrollView();EditorGUILayout.EndVertical();
        }
        void Select(RectTransform element) { CancelDrag();selected=element;rightScroll=Vector2.zero; message="";Repaint(); }

        void DrawCenter(float width,float height)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(width),GUILayout.ExpandHeight(true));
            using(new EditorGUILayout.HorizontalScope())
            {
                using(new EditorGUI.DisabledScope(screens.Count==0))
                {
                    int current=screens.FindIndex(s=>s.key==screenKey);
                    int next=EditorGUILayout.Popup(Mathf.Max(0,current),screens.Select(s=>s.label.Replace(" / "," · ")).ToArray(),GUILayout.MinWidth(110),GUILayout.MaxWidth(210));
                    if(next!=current && next>=0 && next<screens.Count) ChooseScreen(screens[next]);
                }
                GUILayout.Label("Zoom",GUILayout.Width(32)); zoom=GUILayout.HorizontalSlider(zoom,.25f,3f,GUILayout.MinWidth(40));
                GUILayout.Label(Mathf.RoundToInt(zoom*100)+"%",GUILayout.Width(36));
                if(GUILayout.Button("Fit",GUILayout.Width(35))) { zoom=1;pan=Vector2.zero; }
            }
            Rect viewport=GUILayoutUtility.GetRect(width,height-80,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));
            EditorGUI.DrawRect(viewport,new Color(.055f,.065f,.075f));
            GUI.BeginGroup(viewport);
            Rect local=new Rect(0,0,viewport.width,viewport.height);
            var resolution=resolutions[resolutionIndex];
            float fit=Mathf.Min((local.width-24)/resolution.x,(local.height-24)/resolution.y);
            Vector2 size=resolution*fit*zoom;
            Rect view=new Rect((local.size-size)/2+pan,size);
            if(preview!=null && Screen?.root && string.IsNullOrEmpty(preview.Error) && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                if(Event.current.type==EventType.Repaint)
                {
                    var texture=preview.Render(); if(texture) GUI.DrawTexture(view,texture,ScaleMode.StretchToFill,false);
                }
                if(selected && preview.Copies.TryGetValue(selected,out var copy))
                {
                    Rect bounds=preview.Bounds(selected,view);
                    Border(bounds,IRE3DEditorTheme.AccentBright);
                    Rect handle=ResizeHandle(bounds,selected);
                    if(IRE3DUIEditing.Restriction(selected,"m_SizeDelta")==null && !copy.drivenByObject)
                    { EditorGUI.DrawRect(handle,Color.white);EditorGUIUtility.AddCursorRect(handle,MouseCursor.ResizeUpLeft); }
                }
                Input(local,view);
            }
            else GUI.Label(new Rect(15,15,local.width-30,100),preview?.Error ?? "Choose a screen to begin. Preview is disabled in Play Mode.",EditorStyles.wordWrappedLabel);
            GUI.EndGroup();
            GUILayout.Label(string.IsNullOrEmpty(message) || message=="No change applied." ? "" : message,EditorStyles.wordWrappedMiniLabel,GUILayout.Height(20));
            EditorGUILayout.EndVertical();
        }
        static void Border(Rect rect,Color color)
        {
            EditorGUI.DrawRect(new Rect(rect.x,rect.y,rect.width,2),color);EditorGUI.DrawRect(new Rect(rect.x,rect.yMax-2,rect.width,2),color);
            EditorGUI.DrawRect(new Rect(rect.x,rect.y,2,rect.height),color);EditorGUI.DrawRect(new Rect(rect.xMax-2,rect.y,2,rect.height),color);
        }
        static Rect ResizeHandle(Rect bounds,RectTransform target)
        { return new Rect((target.pivot.x>.9f ? bounds.xMin:bounds.xMax)-5,(target.pivot.y<.1f ? bounds.yMin:bounds.yMax)-5,10,10); }
        void Input(Rect viewport,Rect view)
        {
            var e=Event.current;
            if(e.type==EventType.ScrollWheel && viewport.Contains(e.mousePosition)) { zoom=Mathf.Clamp(zoom*(1-e.delta.y*.04f),.25f,3);e.Use();Repaint(); }
            if(e.type==EventType.MouseDown && e.button==2 && viewport.Contains(e.mousePosition)) { panning=true;panStart=e.mousePosition-pan; e.Use(); }
            if(e.type==EventType.MouseDrag && panning) { pan=e.mousePosition-panStart;e.Use();Repaint(); }
            if(e.type==EventType.MouseUp && panning) { panning=false;e.Use(); }
            if(e.type==EventType.MouseDown && e.button==0 && viewport.Contains(e.mousePosition))
            {
                resizing=false;
                if(selected && preview.Copies.ContainsKey(selected))
                { var bounds=preview.Bounds(selected,view);var handle=ResizeHandle(bounds,selected);resizing=handle.Contains(e.mousePosition); }
                if(!resizing) Select(preview.Pick(e.mousePosition,view));
                if(selected && preview.Copies.TryGetValue(selected,out var copy))
                {
                    string restriction=IRE3DUIEditing.Restriction(selected,resizing ? "m_SizeDelta":"m_AnchoredPosition");
                    if(restriction==null && !copy.drivenByObject)
                    { drag=new IRE3DUIEditing.RectProposal(selected);dragStart=e.mousePosition; GUIUtility.hotControl=GUIUtility.GetControlID(FocusType.Passive); }
                    else if(restriction!=null) message=restriction;
                }
                GUI.FocusControl(null);e.Use();Repaint();
            }
            if(e.type==EventType.MouseDrag && drag!=null)
            {
                if(!drag.Valid || !preview.Copies.TryGetValue(drag.Target,out var copy)) { CancelDrag();message="Context changed. Drag cancelled.";return; }
                Vector2 pixels=e.mousePosition-dragStart;
                var world=new Vector3(pixels.x/view.width*preview.LogicalSize.x,-pixels.y/view.height*preview.LogicalSize.y,0);
                var delta=resizing ? copy.InverseTransformVector(world) : copy.parent.InverseTransformVector(world);
                if(resizing)
                {
                    var pivot=drag.Target.pivot;
                    var change=new Vector2(pivot.x>.9f ? -delta.x/Mathf.Max(.1f,pivot.x) : delta.x/Mathf.Max(.1f,1-pivot.x),
                        pivot.y<.1f ? delta.y/Mathf.Max(.1f,1-pivot.y) : -delta.y/Mathf.Max(.1f,pivot.y));
                    var desired=drag.Target.sizeDelta+change;
                    desired.x=Mathf.Max(desired.x,drag.Target.sizeDelta.x-copy.rect.width+1);
                    desired.y=Mathf.Max(desired.y,drag.Target.sizeDelta.y-copy.rect.height+1);
                    // Keep the existing pivot and resize around it; never move an unselected field.
                    drag.Size=desired;copy.sizeDelta=desired;
                }
                else { drag.Position=drag.Target.anchoredPosition+(Vector2)delta;copy.anchoredPosition=drag.Position; }
                e.Use();Repaint();
            }
            if(e.type==EventType.MouseUp && drag!=null)
            {
                bool applied=drag.Apply(resizing);drag=null;GUIUtility.hotControl=0;pending=true;
                message=applied ? "Applied to this scene instance. Undo is available; nothing was saved." : "No change applied.";
                e.Use();Repaint();
            }
        }
        void CancelDrag()
        {
            if(drag!=null) {drag=null;GUIUtility.hotControl=0;pending=true;Repaint();}
        }
        void OnLostFocus() { CancelDrag(); }

        void DrawRight(float width)
        {
            EditorGUILayout.BeginVertical("box",GUILayout.Width(width),GUILayout.ExpandHeight(true));
            rightScroll=EditorGUILayout.BeginScrollView(rightScroll);
            float previous=EditorGUIUtility.labelWidth;EditorGUIUtility.labelWidth=92;
            shownRestrictions.Clear();
            if(!selected) EditorGUILayout.LabelField("Click an element to edit it.",EditorStyles.wordWrappedLabel);
            else
            {
                GUILayout.Label(selected.name,EditorStyles.boldLabel);
                if(GUILayout.Button("Locate in Hierarchy",EditorStyles.miniButton)) { Selection.activeGameObject=selected.gameObject;EditorGUIUtility.PingObject(selected.gameObject); }
                if(!selected.gameObject.activeSelf) EditorGUILayout.HelpBox(selected==Screen?.root ? "Inactive screen: shown only in this preview. Its original stays inactive." : "Inactive child: kept hidden in the preview and original.",MessageType.Info);
                foreach(var graphic in selected.GetComponents<Graphic>()) DrawGraphic(graphic);
                GUILayout.Space(10);GUILayout.Label("POSITION & SIZE",EditorStyles.boldLabel);
                VectorField(selected,"m_AnchoredPosition","Position",selected.anchoredPosition);
                VectorField(selected,"m_SizeDelta","Size delta",selected.sizeDelta);
                GUILayout.Space(10);advanced=EditorGUILayout.Foldout(advanced,"Advanced",true);
                if(advanced)
                {
                    VectorField(selected,"m_AnchorMin","Anchor min",selected.anchorMin);
                    VectorField(selected,"m_AnchorMax","Anchor max",selected.anchorMax);
                    VectorField(selected,"m_Pivot","Pivot",selected.pivot);
                    foreach(var graphic in selected.GetComponents<Graphic>()) DrawAlignment(graphic);
                    GUILayout.Space(8);GUILayout.Label("Preview resolution",EditorStyles.miniLabel);
                    int next=EditorGUILayout.Popup(resolutionIndex,resolutionNames);
                    if(next!=resolutionIndex) { CancelDrag(); resolutionIndex=next; pending=true; }
                    string path=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(selected.gameObject);
                    using(new EditorGUI.DisabledScope(string.IsNullOrEmpty(path)))
                        if(GUILayout.Button("Open Prefab",EditorStyles.miniButton)) AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                }
            }
            EditorGUIUtility.labelWidth=previous;EditorGUILayout.EndScrollView();EditorGUILayout.EndVertical();
        }
        void DrawHelp()
        {
            help=EditorGUILayout.Foldout(help,"Help",true);
            if(help)
            {
                EditorGUILayout.HelpBox("Choose a screen, click an element and edit it. Drag to move; use the white corner to resize. Scroll to zoom, middle-drag to pan, Fit to reset the view. Esc cancels a drag. Elements & search includes hidden children. Nothing is saved automatically.",MessageType.None);
                EditorGUILayout.HelpBox("Position is relative to the anchors. Size delta is an offset when anchors are stretched. Resize uses the current pivot. Layout-owned fields, Best Fit and Auto Size must be adjusted in their original Inspector. Button appearance uses Image/Text; OnClick, transitions and navigation remain untouched.",MessageType.None);
                EditorGUILayout.HelpBox("This is the stored UI, not a running game. Scripts, animations, button events and generated shop/level entries are not executed. Runtime counters and prices may replace initial text during play. Shared HUD groups are listed separately. Preview resolution never changes the original Canvas. Edits affect one scene component; save manually in Unity when ready. Prefab sources and Prefab Mode are read-only here.",MessageType.Info);
                foreach(var note in preview?.Notes ?? new List<string>()) EditorGUILayout.HelpBox(note,MessageType.Info);
            }
        }
        bool Restricted(Component component,string property)
        {
            string reason=IRE3DUIEditing.Restriction(component,property);
            if(reason==null) return false;
            if(shownRestrictions.Add(reason))
            {
                EditorGUILayout.LabelField(reason,EditorStyles.wordWrappedMiniLabel);
                if(component is RectTransform rt && IRE3DUIEditing.Controller(rt,property) is Object controller && controller)
                    if(GUILayout.Button("Locate "+controller.GetType().Name,GUILayout.Height(20))) {Selection.activeObject=controller;EditorGUIUtility.PingObject(controller);}
            }
            return true;
        }
        void VectorField(RectTransform target,string property,string label,Vector2 value)
        {
            bool disabled=Restricted(target,property);
            using(new EditorGUI.DisabledScope(disabled))
            {
                EditorGUI.BeginChangeCheck();
                Vector2 next;
                using(new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(new GUIContent(label,property=="m_SizeDelta" ? "Offset from stretched anchors; dimensions when anchors are together." : label),GUILayout.Width(80));
                    next=EditorGUILayout.Vector2Field(GUIContent.none,value);
                }
                if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(target,property,p=>p.vector2Value=next)) pending=true;
            }
        }
        void DrawGraphic(Graphic graphic)
        {
            GUILayout.Space(8);GUILayout.Label(graphic is TMP_Text || graphic is Text ? "TEXT" : "IMAGE",EditorStyles.boldLabel);
            using(new EditorGUI.DisabledScope(!IRE3DUIEditing.Editable(graphic)))
            {
                if(graphic is Text text)
                {
                    TextField(text,"m_Text",text.text);
                    bool locked=Restricted(text,"m_FontData.m_FontSize");
                    using(new EditorGUI.DisabledScope(locked))
                    {
                        EditorGUI.BeginChangeCheck();int size=EditorGUILayout.IntField("Font size",text.fontSize);
                        if(EditorGUI.EndChangeCheck() && size>0 && IRE3DUIEditing.Write(text,"m_FontData.m_FontSize",p=>p.intValue=size))pending=true;
                    }
                }
                else if(graphic is TextMeshProUGUI tmp)
                {
                    TextField(tmp,"m_text",tmp.text);
                    bool locked=Restricted(tmp,"m_fontSize");
                    using(new EditorGUI.DisabledScope(locked))
                    {
                        EditorGUI.BeginChangeCheck();float size=EditorGUILayout.FloatField("Font size",tmp.fontSize);
                        if(EditorGUI.EndChangeCheck() && size>0 && IRE3DUIEditing.Write(tmp,"m_fontSize",p=>p.floatValue=size)) pending=true;
                    }
                }
                else if(graphic is Image image)
                {
                    EditorGUI.BeginChangeCheck();var sprite=EditorGUILayout.ObjectField("Sprite",image.sprite,typeof(Sprite),false) as Sprite;
                    if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(image,"m_Sprite",p=>p.objectReferenceValue=sprite))pending=true;
                }
                else if(graphic is RawImage raw)
                {
                    EditorGUI.BeginChangeCheck();var texture=EditorGUILayout.ObjectField("Texture",raw.texture,typeof(Texture),false) as Texture;
                    if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(raw,"m_Texture",p=>p.objectReferenceValue=texture))pending=true;
                }
                string colorPath=graphic is TMP_Text ? "m_fontColor":"m_Color";
                EditorGUI.BeginChangeCheck();var color=EditorGUILayout.ColorField("Color",graphic.color);
                if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(graphic,colorPath,p=>p.colorValue=color)) pending=true;
            }
        }
        void DrawAlignment(Graphic graphic)
        {
            using(new EditorGUI.DisabledScope(!IRE3DUIEditing.Editable(graphic)))
            {
                if(graphic is Text text)
                {
                    EditorGUI.BeginChangeCheck();var alignment=(TextAnchor)EditorGUILayout.EnumPopup("Alignment",text.alignment);
                    if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(text,"m_FontData.m_Alignment",p=>p.intValue=(int)alignment))pending=true;
                }
                else if(graphic is TextMeshProUGUI tmp)
                {
                    EditorGUI.BeginChangeCheck();var horizontal=(HorizontalAlignmentOptions)EditorGUILayout.EnumPopup("Horizontal",tmp.horizontalAlignment);
                    if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(tmp,"m_HorizontalAlignment",p=>p.intValue=(int)horizontal))pending=true;
                    EditorGUI.BeginChangeCheck();var vertical=(VerticalAlignmentOptions)EditorGUILayout.EnumPopup("Vertical",tmp.verticalAlignment);
                    if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(tmp,"m_VerticalAlignment",p=>p.intValue=(int)vertical))pending=true;
                }
            }
        }
        void TextField(Component target,string property,string text)
        {
            EditorGUI.BeginChangeCheck();var next=EditorGUILayout.TextArea(text,GUILayout.MinHeight(48));
            if(EditorGUI.EndChangeCheck() && IRE3DUIEditing.Write(target,property,p=>p.stringValue=next)) pending=true;
        }
    }
}
