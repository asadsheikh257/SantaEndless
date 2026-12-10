using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    /// <summary>
    /// Shared visual language for every Infinite Runner Engine 3D editor.
    /// It owns presentation only: it never searches the project or changes user data implicitly.
    /// </summary>
    internal static class IRE3DEditorTheme
    {
        internal static readonly Color Accent = new Color(0.86f, 0.08f, 0.10f);
        internal static readonly Color AccentBright = new Color(1f, 0.22f, 0.24f);
        internal static readonly Color Success = new Color(0.24f, 0.74f, 0.35f);
        internal static readonly Color Warning = new Color(1f, 0.62f, 0.13f);

        private static readonly Dictionary<string, bool> Foldouts = new Dictionary<string, bool>();
        private static readonly Dictionary<int, GUISkin> Skins = new Dictionary<int, GUISkin>();
        private static readonly Dictionary<int, string[]> ValidationResults = new Dictionary<int, string[]>();
        private static readonly Dictionary<int, Vector2> WindowScrollPositions = new Dictionary<int, Vector2>();
        private static readonly Dictionary<string, Texture> ResourceTextures = new Dictionary<string, Texture>();
        private static Texture2D _logo;
        private static Texture2D _panelBackground;
        private static Texture2D _cardBackground;
        private static Texture2D _accentBackground;
        private static Texture2D _selectedBackground;
        private static Texture2D _canvasBackground;
        private static Texture2D _sectionBackground;
        private static GUIStyle _headerTitle;
        private static GUIStyle _headerSubtitle;
        private static GUIStyle _sectionTitle;
        private static GUIStyle _cardTitle;
        private static GUIStyle _status;
        private static GUIStyle _canvasStyle;
        private static GUIStyle _panelStyle;
        private static GUIStyle _cardStyle;
        private static GUIStyle _tabStyle;
        private static GUIStyle _selectedTabStyle;
        private static GUIStyle _navigationText;
        private static GUIStyle _sectionBar;

        static IRE3DEditorTheme()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Cleanup;
            EditorApplication.quitting += Cleanup;
        }

        internal static IDisposable BeginInspector(
            SerializedObject serializedObject,
            UnityEngine.Object[] targets,
            string title,
            string subtitle, bool foldTools = false)
        {
            return new VisualScope(serializedObject, targets, null, title, subtitle, false, 0f, foldTools: foldTools);
        }

        internal static IDisposable BeginWindow(EditorWindow window, string title, string subtitle, float minimumContentHeight = 0f, float maximumBannerHeight = 0f, bool compactHeader = false)
        {
            return new VisualScope(null, null, window, title, subtitle, true, minimumContentHeight, maximumBannerHeight, compactHeader);
        }

        internal static IDisposable TrackObjects(string undoName, params UnityEngine.Object[] objects)
        {
            return new ObjectChangeScope(undoName, objects);
        }

        internal static void Section(string title, string description = null, Texture icon = null)
        {
            EnsureStyles();
            EditorGUILayout.BeginVertical("GroupBox");
            EditorGUILayout.BeginHorizontal();
            if (icon != null)
                GUILayout.Label(icon, GUILayout.Width(20f), GUILayout.Height(20f));
            GUILayout.Label(title, _sectionTitle);
            EditorGUILayout.EndHorizontal();
            if (!string.IsNullOrEmpty(description))
                EditorGUILayout.LabelField(description, EditorStyles.wordWrappedMiniLabel);
            GUILayout.Space(3f);
        }

        internal static void EndSection()
        {
            EditorGUILayout.EndVertical();
            GUILayout.Space(6f);
        }

        internal static bool Foldout(string key, string title, string description = null, bool defaultOpen = true)
        {
            EnsureStyles();
            if (!Foldouts.TryGetValue(key, out bool open))
                open = SessionState.GetBool("IRE3D.Foldout." + key, defaultOpen);

            EditorGUILayout.BeginVertical("GroupBox");
            Rect row = EditorGUILayout.GetControlRect(false, 26f);
            open = EditorGUI.Foldout(row, open, title, true, _sectionTitle);
            if (!string.IsNullOrEmpty(description) && open)
                EditorGUILayout.LabelField(description, EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();

            Foldouts[key] = open;
            SessionState.SetBool("IRE3D.Foldout." + key, open);
            return open;
        }

        internal static int Tabs(string stateKey, string[] labels, int current)
        {
            EnsureStyles();
            if (labels == null || labels.Length == 0)
                return 0;

            current = Mathf.Clamp(Event.current.type == EventType.Layout
                ? SessionState.GetInt("IRE3D.Tab." + stateKey, current) : current, 0, labels.Length - 1);
            // Size columns for up to two lines of whole words, rather than forcing
            // every label onto one line and collapsing the menu to a vertical list.
            float availableWidth = Mathf.Max(100f, EditorGUIUtility.currentViewWidth - 94f);
            float requiredWidth = 138f;
            foreach (string label in labels)
                requiredWidth = Mathf.Max(requiredWidth, TwoLineTextWidth(label) + 46f);
            int columns = Mathf.Clamp(Mathf.FloorToInt((availableWidth + 4f) / (requiredWidth + 4f)), 1, labels.Length);
            int rows = Mathf.CeilToInt((float)labels.Length / columns);
            int offset = 0;
            float textWidth = Mathf.Max(40f, (availableWidth - (columns - 1) * 4f) / columns - 46f);
            float height = 40f;
            foreach (string label in labels)
                height = Mathf.Max(height, _navigationText.CalcSize(new GUIContent(WrapAtWords(label, textWidth))).y + 10f);

            using (new EditorGUILayout.VerticalScope(_panelStyle))
            {
                for (int row = 0; row < rows; row++)
                {
                    int count = labels.Length / rows + (row < labels.Length % rows ? 1 : 0);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        for (int column = 0; column < count; column++)
                        {
                            int index = offset++;
                            string label = labels[index];
                            GUIStyle style = index == current ? _selectedTabStyle : _tabStyle;
                            Rect rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));
                            bool wasChanged = GUI.changed;
                            if (GUI.Button(rect, new GUIContent(string.Empty, label), style))
                            {
                                // Finish the current event with its existing layout tree. The next
                                // Layout event adopts the selection before measuring the new section.
                                SessionState.SetInt("IRE3D.Tab." + stateKey, index);
                                EditorWindow.focusedWindow?.Repaint();
                                GUI.FocusControl(null);
                            }
                            GUI.changed = wasChanged; // Navigation is presentation, never a serialized edit.
                            DrawIconAndText(rect, label, _navigationText, true);
                            if (index == current && Event.current.type == EventType.Repaint)
                                EditorGUI.DrawRect(new Rect(rect.x + 5f, rect.yMax - 3f, rect.width - 10f, 2f), AccentBright);
                            if (column + 1 < count) GUILayout.Space(4f);
                        }
                    }
                    if (row + 1 < rows) GUILayout.Space(4f);
                }
            }
            GUILayout.Space(8f);
            Intro(labels[current], TabDescription(labels[current]), stateKey);
            return current;
        }

        private static string WrapAtWords(string text, float width)
        {
            var lines = new List<string>();
            string line = string.Empty;
            foreach (string word in text.Split(' '))
            {
                string candidate = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && _navigationText.CalcSize(new GUIContent(candidate)).x > width)
                { lines.Add(line); line = word; }
                else line = candidate;
            }
            lines.Add(line);
            return string.Join("\n", lines);
        }

        private static float TwoLineTextWidth(string label)
        {
            float best = _navigationText.CalcSize(new GUIContent(label)).x;
            for (int split = 0; split < label.Length; split++)
            {
                if (label[split] != ' ') continue;
                float left = _navigationText.CalcSize(new GUIContent(label.Substring(0, split))).x;
                float right = _navigationText.CalcSize(new GUIContent(label.Substring(split + 1))).x;
                best = Mathf.Min(best, Mathf.Max(left, right));
            }
            return best;
        }

        private static string TabDescription(string title)
        {
            switch (title)
            {
                case "Edit the Game": return "Choose an existing Title / Shop or Game manager, then open its Inspector at the section you need. These choices do not assign scene references.";
                case "Tools": return "Choose a tool by task and pass an explicit context. Each card explains whether it only reads data or offers an explicit edit.";
                case "Help & Workflow": return "Configure through Inspectors, edit patterns, trace catalog links, then check scene health. Use the manual for detailed setup.";
                case "Advanced Tools": return "Template creation/removal, shader utilities and development checks. Opening this page does not execute any of these actions.";
                case "Game Manager": return "Configure core runner components and player resources. Choose the intended manager context before assigning references.";
                case "Curved World": return "Use the existing curvature controls for this game context. Shader installation remains a separate advanced action.";
                case "Main Camera": return "Configure follow angle, distance and height, camera references and FPS. Compare selected camera settings through the explicit comparison tool.";
                case "Level System": return "Inspect level configuration and UI references for this game. Stored starting values are distinct from saved player progress.";
                case "Obstacles": return "Configure obstacle libraries and collision-related settings. Library indices remain the links used by patterns.";
                case "Enemy Follower": return "Configure the pursuing enemy, encounter distances and feedback using the references in this game context.";
                case "Buildings": return "Browse and configure the building library used by side-lane patterns. Keep existing indices when reviewing resources.";
                case "Collectables": return "Configure collectible resources and their existing gameplay settings. Use resource previews to identify the assigned content.";
                case "Pattern System": return "Choose the Pattern System and open its numeric or visual lane editor. Visual edits change a single selected cell index.";
                case "Instantiate Object InGame": return "Configure existing object-instantiation entries and open their pattern tools. These entries use the main pattern system, not rocket or special-item modes.";
                case "Input And Touch Controller": return "Configure the existing input and touch controls for this runner. Review keyboard and swipe settings together before testing movement.";
                case "Game Config": return "Configure the title scene resources and the level system used when starting a run.";
                case "Level System + Scene Manager": return "Assign level templates, progression references and the first scene to load. Use the explicit controls below to manage level objects.";
                case "Audio Manager": return "Assign music and sound sources, volume sliders and named sound effects. Existing clips and sound names remain available below.";
                case "UI Manager": return "Choose a menu window and configure its buttons, text and component references. Activate or deactivate windows using their explicit buttons.";
                case "Shop Manager + In App Purchasing": return "Manage products, purchase identifiers, rewards and shop templates. Browse the existing catalogue and its character and item previews.";
                case "ADS Manager": return "Configure game IDs, placements and the existing rewarded, interstitial and banner controls.";
                case "Contact": return "Open the original documentation, support information and project links.";
                default: return "Review the configuration and guidance for " + title + ". The existing tools and actions are available below.";
            }
        }

        private static void DrawIconAndText(Rect rect, string label, GUIStyle textStyle, bool centered)
        {
            const float iconSize = 18f;
            string text = WrapAtWords(label, Mathf.Max(40f, rect.width - 46f));
            float textWidth = textStyle.CalcSize(new GUIContent(text)).x;
            float x = centered ? rect.x + Mathf.Max(8f, (rect.width - textWidth - iconSize - 6f) * .5f) : rect.x + 9f;
            Texture icon = TabContent(label).image;
            if (icon != null)
                GUI.DrawTexture(new Rect(x, rect.center.y - iconSize * .5f, iconSize, iconSize), icon, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(x + iconSize + 6f, rect.y, Mathf.Max(1f, rect.xMax - x - iconSize - 14f), rect.height), text, textStyle);
        }

        internal static void Intro(string title, string description, string key)
        {
            EnsureStyles();
            GUILayout.Label(title, _headerTitle);
            GUILayout.Label(description, _headerSubtitle);
            bool open = SessionState.GetBool("IRE3D.Help." + key + title, false);
            bool changed = GUI.changed;
            bool next = EditorGUILayout.Foldout(open, "More Help", true);
            if (next != open) SessionState.SetBool("IRE3D.Help." + key + title, next);
            GUI.changed = changed;
            if (next)
            {
                GUILayout.Label("Assign the scene components and assets required by this section. Reference fields retain their existing values. Use the explicit action buttons to apply configuration changes; use Undo to reverse edits.", _headerSubtitle);
                if (GUILayout.Button("Online Manual", GUILayout.Height(24f)))
                    Application.OpenURL("https://denvzla-estudio.gitbook.io/infinite-runner-engine-3d/");
            }
            GUILayout.Space(8f);
        }

        internal static IDisposable Panel(string title, string description = null)
        {
            EnsureStyles();
            var scope = new EditorGUILayout.VerticalScope(_panelStyle);
            PanelHeading(title);
            if (!string.IsNullOrEmpty(description))
                GUILayout.Label(description, _headerSubtitle);
            GUILayout.Space(5f);
            return scope;
        }

        internal static void PanelHeading(string title)
        {
            EnsureStyles();
            float width = Mathf.Max(80f, EditorGUIUtility.currentViewWidth - 130f);
            float height = Mathf.Max(34f, _navigationText.CalcSize(new GUIContent(WrapAtWords(title, width - 52f))).y + 12f);
            Rect header = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));
            GUI.Box(header, GUIContent.none, _sectionBar);
            DrawIconAndText(header, title, _navigationText, false);
            GUILayout.Space(6f);
        }

        internal static IDisposable Card(bool selected = false)
        {
            EnsureStyles();
            return new EditorGUILayout.VerticalScope(selected ? _selectedTabStyle : _cardStyle);
        }

        internal static void BeginCard(bool selected = false)
        {
            EnsureStyles();
            EditorGUILayout.BeginVertical(selected ? _selectedTabStyle : _cardStyle);
        }

        internal static void EndCard()
        {
            EditorGUILayout.EndVertical();
            GUILayout.Space(4f);
        }

        internal static void Status(string message, MessageType type = MessageType.None)
        {
            EnsureStyles();
            Color color = type == MessageType.Error ? AccentBright : type == MessageType.Warning ? Warning : Success;
            EditorGUILayout.BeginHorizontal("GroupBox");
            Rect dot = GUILayoutUtility.GetRect(10f, 10f, GUILayout.Width(10f), GUILayout.Height(18f));
            EditorGUI.DrawRect(new Rect(dot.x, dot.y + 4f, 8f, 8f), color);
            GUILayout.Label(message, _status);
            EditorGUILayout.EndHorizontal();
        }

        internal static void ObjectPreview(UnityEngine.Object asset, float height = 118f, System.Action repaint = null)
        {
            EnsureStyles();
            if (asset == null)
                return;

            Texture preview = AssetPreview.GetAssetPreview(asset) ?? AssetPreview.GetMiniThumbnail(asset);
            Rect rect = GUILayoutUtility.GetRect(64f, height, GUILayout.ExpandWidth(true));
            GUI.Box(rect, GUIContent.none, _cardStyle);
            if (preview != null)
                GUI.DrawTexture(new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f), preview, ScaleMode.ScaleToFit, true);
            if (AssetPreview.IsLoadingAssetPreview(asset.GetEntityId()) && Event.current.type == EventType.Repaint)
                repaint?.Invoke();
        }

        internal static bool ActionButton(string label, string tooltip = null, params GUILayoutOption[] options)
        {
            GUIContent content = new GUIContent(label, tooltip);
            return GUILayout.Button(content, options);
        }

        internal static Texture ResourceTexture(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
            if (!ResourceTextures.TryGetValue(resourcePath, out Texture texture) || texture == null)
            {
                texture = Resources.Load<Texture>(resourcePath);
                ResourceTextures[resourcePath] = texture;
            }
            return texture;
        }

        internal static void Help(string text, MessageType type = MessageType.Info)
        {
            EditorGUILayout.HelpBox(text, type);
        }

        internal static void ActivationButton(string label, bool active, params GameObject[] objects)
        {
            if (objects == null) return;
            var valid = new List<GameObject>();
            bool needsChange = false;
            foreach (GameObject obj in objects)
            {
                if (obj == null || valid.Contains(obj)) continue;
                valid.Add(obj);
                if (obj.activeSelf != active) needsChange = true;
            }

            if (!needsChange || valid.Count == 0) return;
            if (!GUILayout.Button(label)) return;

            Undo.RecordObjects(valid.ToArray(), label);
            foreach (GameObject obj in valid)
            {
                obj.SetActive(active);
                IRE3DEditorSafety.Changed(obj);
            }
        }

        private static string[] FindUnassignedReferences(SerializedObject serializedObject)
        {
            var missing = new List<string>();
            if (serializedObject == null || serializedObject.targetObject == null)
                return missing.ToArray();

            serializedObject.UpdateIfRequiredOrScript();
            SerializedProperty property = serializedObject.GetIterator();
            bool enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (property.propertyPath == "m_Script") continue;
                if (property.propertyType == SerializedPropertyType.ObjectReference
                    && property.objectReferenceValue == null)
                    missing.Add(property.displayName);
            }
            return missing.ToArray();
        }

        private static float DrawHeader(string title, string subtitle, float maximumBannerHeight = 0f)
        {
            EnsureStyles();
            _logo ??= Resources.Load<Texture2D>("Img/D3Icon");
            float bannerHeight = 0f;
            if (_logo != null && _logo.width > 0 && _logo.height > 0)
            {
                float width = Mathf.Max(100f, EditorGUIUtility.currentViewWidth - 42f);
                bannerHeight = width * _logo.height / _logo.width;
                // Opt-in for diagnostic windows: keep room for results when maximized.
                // ScaleToFit preserves the original image and aspect ratio. Other editors are unchanged.
                if (maximumBannerHeight > 0f) bannerHeight = Mathf.Min(bannerHeight, maximumBannerHeight);
                Rect rect = GUILayoutUtility.GetRect(0f, bannerHeight, GUILayout.ExpandWidth(true));
                GUI.DrawTexture(rect, _logo, ScaleMode.ScaleToFit, true);
            }
            else
            {
                EditorGUILayout.HelpBox("Missing banner resource: Resources/Img/D3Icon.png", MessageType.Error);
                bannerHeight = 38f;
            }

            GUILayout.Space(7f);
            using (new EditorGUILayout.VerticalScope(_panelStyle))
            {
                GUILayout.Label(title, _headerTitle);
                if (!string.IsNullOrEmpty(subtitle))
                    GUILayout.Label(subtitle, _headerSubtitle);
            }
            GUILayout.Space(7f);
            return bannerHeight + 66f;
        }

        private static GUISkin GetSkin(GUISkin source)
        {
            int key = (source != null ? source.GetEntityId().GetHashCode() : 0) ^ (EditorGUIUtility.isProSkin ? 1 : 2);
            if (Skins.TryGetValue(key, out GUISkin cached) && cached != null)
                return cached;

            GUISkin skin = UnityEngine.Object.Instantiate(source);
            skin.hideFlags = HideFlags.HideAndDontSave;

            Color text = EditorGUIUtility.isProSkin ? new Color(0.88f, 0.89f, 0.91f) : new Color(0.13f, 0.14f, 0.16f);
            Color muted = EditorGUIUtility.isProSkin ? new Color(0.65f, 0.67f, 0.70f) : new Color(0.32f, 0.34f, 0.37f);
            Color edge = EditorGUIUtility.isProSkin ? new Color(0.23f, 0.27f, 0.31f) : new Color(0.61f, 0.66f, 0.72f);
            _panelBackground ??= MakeTexture(EditorGUIUtility.isProSkin ? new Color(0.13f, 0.16f, 0.18f) : new Color(0.86f, 0.89f, 0.92f), edge);
            _cardBackground ??= MakeTexture(EditorGUIUtility.isProSkin ? new Color(0.095f, 0.115f, 0.135f) : new Color(0.94f, 0.95f, 0.97f), edge);
            _canvasBackground ??= MakeTexture(EditorGUIUtility.isProSkin ? new Color(0.085f, 0.105f, 0.12f) : new Color(0.80f, 0.84f, 0.88f), edge);
            _sectionBackground ??= MakeTexture(EditorGUIUtility.isProSkin ? new Color(.17f, .20f, .23f) : new Color(.78f, .83f, .88f), edge);
            _accentBackground ??= MakeTexture(Accent, AccentBright);
            _selectedBackground ??= MakeTexture(EditorGUIUtility.isProSkin ? new Color(0.24f, 0.075f, 0.085f) : new Color(1f, 0.84f, 0.85f), AccentBright);

            skin.box = CardStyle(skin.box, _cardBackground, text, 8, 8);
            skin.button = ButtonStyle(skin.button, _cardBackground, _accentBackground, text);
            skin.textArea = CardStyle(skin.textArea, _panelBackground, muted, 7, 7);
            skin.textField = CardStyle(skin.textField, _panelBackground, text, 4, 4);

            GUIStyle group = skin.FindStyle("GroupBox");
            if (group != null)
            {
                ClearScaledBackgrounds(group);
                group.normal.background = null;
                group.normal.textColor = text;
                group.padding = new RectOffset(4, 4, 3, 4);
                group.margin = new RectOffset(0, 0, 2, 2);
                group.border = new RectOffset(0, 0, 0, 0);
            }

            GUIStyle toolbar = skin.FindStyle("ToolbarButton");
            if (toolbar != null)
            {
                ClearScaledBackgrounds(toolbar);
                toolbar.fixedHeight = 30f;
                toolbar.normal.background = _cardBackground;
                toolbar.onNormal.background = _accentBackground;
                toolbar.active.background = _accentBackground;
                toolbar.onActive.background = _accentBackground;
                toolbar.normal.textColor = text;
                toolbar.onNormal.textColor = Color.white;
                toolbar.onActive.textColor = Color.white;
            }

            var custom = new List<GUIStyle>(skin.customStyles ?? Array.Empty<GUIStyle>());
            custom.Add(new GUIStyle(skin.box)
            {
                name = "IRE3D Panel",
                normal = { background = _panelBackground, textColor = text },
                padding = new RectOffset(12, 12, 8, 8),
                margin = new RectOffset(2, 2, 2, 2)
            });
            custom.Add(new GUIStyle(skin.box)
            {
                name = "IRE3D Selected Card",
                normal = { background = _selectedBackground, textColor = text },
                padding = new RectOffset(10, 10, 9, 9)
            });
            custom.Add(new GUIStyle(skin.box)
            {
                name = "IRE3D Canvas",
                normal = { background = _canvasBackground, textColor = text },
                padding = new RectOffset(9, 9, 9, 10),
                margin = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(2, 2, 2, 2)
            });
            skin.customStyles = custom.ToArray();
            Skins[key] = skin;
            return skin;
        }

        private static GUIStyle CardStyle(GUIStyle source, Texture2D background, Color text, int horizontal, int vertical)
        {
            GUIStyle result = new GUIStyle(source);
            ClearScaledBackgrounds(result);
            result.normal.background = background;
            result.normal.textColor = text;
            result.padding = new RectOffset(horizontal, horizontal, vertical, vertical);
            result.border = new RectOffset(3, 3, 3, 3);
            return result;
        }

        private static GUIStyle ButtonStyle(GUIStyle source, Texture2D normal, Texture2D active, Color text)
        {
            GUIStyle result = new GUIStyle(source)
            {
                fixedHeight = 0f,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                padding = new RectOffset(9, 9, 6, 6),
                margin = new RectOffset(2, 2, 2, 2),
                border = new RectOffset(2, 2, 2, 2)
            };
            ClearScaledBackgrounds(result);
            result.normal.background = normal;
            result.hover.background = active;
            result.active.background = active;
            result.focused.background = normal;
            result.onNormal.background = active;
            result.onHover.background = active;
            result.onActive.background = active;
            result.onFocused.background = active;
            result.normal.textColor = text;
            result.hover.textColor = Color.white;
            result.active.textColor = Color.white;
            result.onNormal.textColor = Color.white;
            result.onHover.textColor = Color.white;
            result.onActive.textColor = Color.white;
            return result;
        }

        private static void ClearScaledBackgrounds(GUIStyle style)
        {
            // Native high-DPI backgrounds override normal.background unless explicitly removed.
            foreach (GUIStyleState state in new[] { style.normal, style.hover, style.active, style.focused,
                style.onNormal, style.onHover, style.onActive, style.onFocused })
                state.scaledBackgrounds = Array.Empty<Texture2D>();
        }

        private static GUIContent TabContent(string label)
        {
            string normalized = label.ToLowerInvariant();
            string iconName = normalized.Contains("audio") || normalized.Contains("sound") ? "AudioSource Icon"
                : normalized.Contains("camera") ? "Camera Icon"
                : normalized.Contains("ui") ? "Canvas Icon"
                : normalized.Contains("level") || normalized.Contains("scene") ? "SceneAsset Icon"
                : normalized.Contains("shop") || normalized.Contains("purchas") || normalized.Contains("collect") ? "Prefab Icon"
                : normalized.Contains("ads") || normalized.Contains("advert") ? "VideoClip Icon"
                : normalized.Contains("contact") || normalized.Contains("help") ? "_Help"
                : normalized.Contains("input") ? "d_Keyboard"
                : normalized.Contains("enemy") || normalized.Contains("character") ? "Avatar Icon"
                : "Settings";
            Texture icon = EditorGUIUtility.IconContent(iconName)?.image;
            return new GUIContent(label, icon, label);
        }

        private static void EnsureStyles()
        {
            Color text = EditorGUIUtility.isProSkin ? new Color(0.9f, 0.91f, 0.93f) : new Color(0.12f, 0.13f, 0.15f);
            Color muted = EditorGUIUtility.isProSkin ? new Color(0.67f, 0.69f, 0.72f) : new Color(0.34f, 0.36f, 0.39f);
            _headerTitle ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, wordWrap = true, normal = { textColor = text } };
            _headerSubtitle ??= new GUIStyle(EditorStyles.wordWrappedLabel) { fontSize = 12, normal = { textColor = muted } };
            _sectionTitle ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 12, normal = { textColor = text } };
            _cardTitle ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 11, normal = { textColor = text } };
            _status ??= new GUIStyle(EditorStyles.wordWrappedMiniLabel) { normal = { textColor = muted }, alignment = TextAnchor.MiddleLeft };
            _canvasStyle ??= new GUIStyle(GUI.skin.FindStyle("IRE3D Canvas") ?? GUI.skin.box);
            _panelStyle ??= new GUIStyle(GUI.skin.FindStyle("IRE3D Panel") ?? GUI.skin.box);
            _cardStyle ??= new GUIStyle(GUI.skin.box) { padding = new RectOffset(10, 10, 9, 10), margin = new RectOffset(2, 2, 2, 4) };
            _cardStyle.normal.background = _cardBackground;
            _cardStyle.normal.textColor = text;
            _navigationText ??= new GUIStyle(EditorStyles.label) { fontSize = 12, wordWrap = false, alignment = TextAnchor.MiddleLeft, normal = { textColor = text }, padding = new RectOffset() };
            _sectionBar ??= new GUIStyle { normal = { background = _sectionBackground }, border = new RectOffset(2, 2, 2, 2) };
            _tabStyle ??= ButtonStyle(new GUIStyle(), _panelBackground, _accentBackground, text);
            _selectedTabStyle ??= new GUIStyle(_tabStyle) { fontStyle = FontStyle.Bold };
            _selectedTabStyle.normal.background = _accentBackground;
            _selectedTabStyle.normal.textColor = Color.white;
            _selectedTabStyle.hover.background = _accentBackground;
            _selectedTabStyle.hover.textColor = Color.white;
        }

        private static Texture2D MakeTexture(Color color, Color border)
        {
            Texture2D texture = new Texture2D(8, 8, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color[] pixels = new Color[64];
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    pixels[y * 8 + x] = x == 0 || x == 7 || y == 0 || y == 7 ? border : color;
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static void Cleanup()
        {
            foreach (GUISkin skin in Skins.Values)
                if (skin != null) UnityEngine.Object.DestroyImmediate(skin);
            Skins.Clear();
            if (_panelBackground != null) UnityEngine.Object.DestroyImmediate(_panelBackground);
            if (_cardBackground != null) UnityEngine.Object.DestroyImmediate(_cardBackground);
            if (_accentBackground != null) UnityEngine.Object.DestroyImmediate(_accentBackground);
            if (_selectedBackground != null) UnityEngine.Object.DestroyImmediate(_selectedBackground);
            if (_canvasBackground != null) UnityEngine.Object.DestroyImmediate(_canvasBackground);
            if (_sectionBackground != null) UnityEngine.Object.DestroyImmediate(_sectionBackground);
            _sectionBackground = null;
            _panelBackground = _cardBackground = _accentBackground = _selectedBackground = _canvasBackground = null;
            _headerTitle = _headerSubtitle = _sectionTitle = _cardTitle = _status = null;
            _canvasStyle = _panelStyle = _cardStyle = _tabStyle = _selectedTabStyle = null;
            _navigationText = _sectionBar = null;
        }

        private sealed class VisualScope : IDisposable
        {
            private readonly GUISkin _previousSkin;
            private readonly float _previousLabelWidth;
            private readonly UnityEngine.Object[] _targets;
            private readonly SerializedObject _serializedObject;
            private readonly bool _window;
            private readonly bool _windowArea;
            private readonly bool _windowScroll;
            private readonly int _windowScrollKey;
            private readonly bool _canvasOpen;
            private readonly bool _foldTools;
            private bool _disposed;
            private readonly ObjectChangeScope _changes;

            internal VisualScope(
                SerializedObject serializedObject,
                UnityEngine.Object[] targets,
                EditorWindow window,
                string title,
                string subtitle,
                bool isWindow,
                float minimumContentHeight,
                float maximumBannerHeight = 0f, bool compactHeader = false, bool foldTools = false)
            {
                _changes = new ObjectChangeScope("Edit " + title, targets);
                _serializedObject = serializedObject;
                _targets = targets;
                _window = isWindow;
                _foldTools = foldTools;
                _previousSkin = GUI.skin;
                _previousLabelWidth = EditorGUIUtility.labelWidth;
                GUI.skin = GetSkin(_previousSkin);
                EditorGUIUtility.labelWidth = Mathf.Clamp(EditorGUIUtility.currentViewWidth * 0.40f, 112f, 230f);

                if (_serializedObject != null && _serializedObject.targetObject != null)
                    _serializedObject.UpdateIfRequiredOrScript();

                if (_targets != null && _targets.Length > 0 && Event.current != null
                    && Event.current.type != EventType.Layout && Event.current.type != EventType.Repaint)
                    Undo.RecordObjects(_targets, "Edit " + title);

                float headerHeight;
                if (compactHeader)
                {
                    EditorGUI.DrawRect(new Rect(0, 0, window.position.width, 49), new Color(.105f, .13f, .15f));
                    GUI.Label(new Rect(10, 4, window.position.width - 20, 20), "Infinite Runner Engine 3D · v12.0", EditorStyles.boldLabel);
                    GUI.Label(new Rect(10, 25, window.position.width - 20, 19), title, EditorStyles.label);
                    EditorGUI.DrawRect(new Rect(8, 47, window.position.width - 16, 2), Accent);
                    headerHeight = 53f;
                }
                else headerHeight = DrawHeader(title, subtitle, maximumBannerHeight);
                if (isWindow && window != null)
                {
                    float areaHeight = Mathf.Max(1f, window.position.height - headerHeight - 8f);
                    float areaWidth = Mathf.Max(1f, window.position.width - 16f);
                    GUILayout.BeginArea(new Rect(8f, headerHeight, areaWidth, areaHeight));
                    EditorGUI.DrawRect(new Rect(0f, 0f, areaWidth, areaHeight),
                        EditorGUIUtility.isProSkin ? new Color(0.085f, 0.105f, 0.12f) : new Color(0.80f, 0.84f, 0.88f));
                    _windowArea = true;
                    if (minimumContentHeight > 0f)
                    {
                        _windowScrollKey = window.GetEntityId().GetHashCode();
                        WindowScrollPositions.TryGetValue(_windowScrollKey, out Vector2 scroll);
                        WindowScrollPositions[_windowScrollKey] = GUI.BeginScrollView(
                            new Rect(0f, 0f, areaWidth, areaHeight),
                            scroll,
                            new Rect(0f, 0f, Mathf.Max(780f, areaWidth - 16f), minimumContentHeight));
                        _windowScroll = true;
                    }
                }
                else
                {
                    EditorGUILayout.BeginVertical(_canvasStyle);
                    _canvasOpen = true;
                }
                if (_targets != null && _targets.Length > 1)
                    EditorGUILayout.HelpBox("Editing " + _targets.Length + " objects. Shared serialized values are supported; actions that require one object are disabled by their editor.", MessageType.Info);
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;

                if (_windowScroll)
                    GUI.EndScrollView();

                if (_windowArea)
                    GUILayout.EndArea();

                if (!_window)
                {
                    GUILayout.Space(5f);
                    if (_serializedObject != null && _serializedObject.targetObject != null)
                    {
                        if (!_foldTools || Foldout("Building.Tools", "Tools", defaultOpen: false))
                        {
                            IRE3DEditorSafety.DrawValidation(_serializedObject.targetObject);
                            IRE3DEditorSafety.Navigation(_serializedObject.targetObject);
                        }
                    }
                    Status(_targets != null && _targets.Length > 1
                        ? _targets.Length + " objects selected"
                        : "Infinite Runner Engine 3D editor ready");
                }

                if (_canvasOpen)
                    EditorGUILayout.EndVertical();

                if (_serializedObject != null && _serializedObject.targetObject != null)
                    _serializedObject.ApplyModifiedProperties();
                _changes.Dispose();

                EditorGUIUtility.labelWidth = _previousLabelWidth;
                GUI.skin = _previousSkin;
            }
        }

        private sealed class ObjectChangeScope : IDisposable
        {
            private readonly Dictionary<UnityEngine.Object, string> _before = new Dictionary<UnityEngine.Object, string>();
            internal ObjectChangeScope(string name, UnityEngine.Object[] objects)
            {
                if (objects == null || Event.current == null ||
                    Event.current.type == EventType.Layout || Event.current.type == EventType.Repaint) return;
                foreach (var obj in objects) Capture(obj, name);
            }
            private void Capture(UnityEngine.Object obj, string name)
            {
                if (!obj || _before.ContainsKey(obj)) return;
                _before[obj] = EditorJsonUtility.ToJson(obj);
                Undo.RecordObject(obj, name);
                if (obj is D3PatternSystem pattern)
                {
                    foreach (var prefab in pattern.item_Pref)
                        if (prefab) Capture(prefab.GetComponent<D3Item>(), name);
                    foreach (var prefab in pattern.ObjectToInstantiateObject)
                        if (prefab) Capture(prefab.GetComponent<D3Item>(), name);
                    foreach (var prefab in pattern.building_Pref)
                        if (prefab) Capture(prefab.GetComponent<D3Building>(), name);
                }
                if (obj is D3Controller controller && controller.magnetCollider)
                    Capture(controller.magnetCollider.GetComponent<D3Magnet>(), name);
                if (obj is D3GameController game && game.Enemy)
                    Capture(game.Enemy, name);
                if (obj is D3TitleCharacter title && title.HeroController)
                    Capture(title.HeroController.GetComponent<D3HeroController>(), name);
            }
            public void Dispose()
            {
                foreach (var entry in _before)
                    if (entry.Key && entry.Value != EditorJsonUtility.ToJson(entry.Key))
                        IRE3DEditorSafety.Changed(entry.Key);
            }
        }
    }
}
