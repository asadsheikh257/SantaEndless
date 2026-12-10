using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    internal static class IRE3DPrefabCreation
    {
        internal sealed class Kind
        {
            internal readonly string category, name, resource, description;
            internal Kind(string category, string name, string resource, string description)
            { this.category = category; this.name = name; this.resource = "Game/" + resource; this.description = description; }
        }
        internal static readonly Kind[] Kinds = {
            new Kind("Buildings", "Building", "Building", "Building and decoration template."),
            new Kind("Collectables", "Coin", "Coin", "Coin collectible template."),
            new Kind("Collectables", "Double Jump", "Item_Jump", "Double-jump power-up template."),
            new Kind("Collectables", "Sprint", "Item_Sprint", "Sprint power-up template."),
            new Kind("Collectables", "Magnet", "Item_Magnet", "Magnet power-up template."),
            new Kind("Collectables", "Multiplier", "Item_Multiply", "Multiplier power-up template."),
            new Kind("Collectables", "Shield", "Item_Shield", "Shield power-up template."),
            new Kind("Collectables", "Special", "Item_Special", "Special power-up template."),
            new Kind("Obstacles", "Barrier", "Barrier", "Barrier obstacle template."),
            new Kind("Obstacles", "Bridge", "Bridge", "Bridge obstacle template."),
            new Kind("Obstacles", "Board Up", "BoardUp", "Board Up obstacle template."),
            new Kind("Obstacles", "Object Moving", "BusMoving", "Moving obstacle template."),
            new Kind("Obstacles", "Bus", "Bus", "Bus obstacle template."),
            new Kind("Obstacles", "Car", "Car", "Car obstacle template."),
            new Kind("Obstacles", "Obstacle Roll", "Obstacle_Roll", "Roll obstacle template."),
            new Kind("Obstacles", "Tunnel", "Tunnel_Long", "Long tunnel obstacle template.")
        };
        internal static string PreferenceKey => "IRE3D.PrefabDestination." + Application.dataPath;
        internal static string Folder { get => EditorPrefs.GetString(PreferenceKey, ""); set => EditorPrefs.SetString(PreferenceKey, value); }
        internal static string AssetFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder)) return "";
            try
            {
                string full = Path.GetFullPath(folder).Replace('\\', '/').TrimEnd('/');
                string assets = Path.GetFullPath(Application.dataPath).Replace('\\', '/').TrimEnd('/');
                return full.Equals(assets, StringComparison.OrdinalIgnoreCase) ? "Assets" :
                    full.StartsWith(assets + "/", StringComparison.OrdinalIgnoreCase) ? "Assets" + full.Substring(assets.Length) : "";
            }
            catch { return ""; }
        }
        internal static bool ValidFolder(string folder, out string reason, GameObject additionalTemplate = null)
        {
            reason = "Choose a destination folder before creating a prefab.";
            if (string.IsNullOrEmpty(folder) || folder != AssetFolder(folder) || !Directory.Exists(folder) || !AssetDatabase.IsValidFolder(folder)) return false;
            // Resolve original template locations from actual Resources assets, including prefab dependencies.
            foreach (var kind in Kinds)
            {
                var template = Resources.Load<GameObject>(kind.resource);
                if (!template) { reason = "A creation template is missing; restore it before choosing a destination."; return false; }
                foreach (string dependency in AssetDatabase.GetDependencies(AssetDatabase.GetAssetPath(template), true))
                {
                    if (!dependency.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                    string protectedFolder = Path.GetDirectoryName(dependency).Replace('\\', '/');
                    if (folder.Equals(protectedFolder, StringComparison.OrdinalIgnoreCase) || folder.StartsWith(protectedFolder + "/", StringComparison.OrdinalIgnoreCase))
                    { reason = "Template folders are protected. Choose a folder for your own prefabs."; return false; }
                }
            }
            if (additionalTemplate)
            {
                foreach (string dependency in AssetDatabase.GetDependencies(AssetDatabase.GetAssetPath(additionalTemplate), true))
                {
                    if (!dependency.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                    string protectedFolder = Path.GetDirectoryName(dependency).Replace('\\', '/');
                    if (folder.Equals(protectedFolder, StringComparison.OrdinalIgnoreCase) || folder.StartsWith(protectedFolder + "/", StringComparison.OrdinalIgnoreCase))
                    { reason = "Character template folders are protected. Choose your own prefab folder."; return false; }
                }
            }
            // Do not allow junctions/symlinks to bypass the Assets/template boundary.
            for (var directory = new DirectoryInfo(Path.GetFullPath(folder)); directory != null; directory = directory.Parent)
            {
                if ((directory.Attributes & FileAttributes.ReparsePoint) != 0)
                { reason = "Choose a regular folder inside Assets (not a linked folder)."; return false; }
                if (directory.FullName.Equals(Path.GetFullPath(Application.dataPath), StringComparison.OrdinalIgnoreCase)) break;
            }
            reason = ""; return true;
        }
        internal static bool ValidContext(Object context)
        {
            var component = context as Component;
            return component && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorUtility.IsPersistent(component)
                && component.gameObject.scene.IsValid() && component.gameObject.scene.isLoaded
                && PrefabStageUtility.GetPrefabStage(component.gameObject) == null;
        }
        internal static string ProposedPath(string folder, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name != name.Trim() || name.EndsWith(".") || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
                || name == "." || name == "..") return "";
            string stem = name.Split('.')[0].ToUpperInvariant();
            if (stem == "CON" || stem == "PRN" || stem == "AUX" || stem == "NUL" ||
                (stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) && char.IsDigit(stem[3]))) return "";
            string path = folder + "/" + name + ".prefab";
            path = AssetDatabase.GenerateUniqueAssetPath(path);
            // Also protect files/meta files not yet imported by the Asset Database.
            int suffix = 1;
            while (File.Exists(path) || File.Exists(path + ".meta"))
                path = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + name + " " + suffix++ + ".prefab");
            return path;
        }
        internal static void DrawDestination(Action repaint, bool compact = false)
        {
            string typed = EditorGUILayout.TextField("Destination Folder", Folder);
            if (typed != Folder) Folder = typed.Replace('\\', '/').TrimEnd('/');
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Choose Folder", compact ? new[] { GUILayout.Width(120) } : Array.Empty<GUILayoutOption>())) ChooseDestination(repaint);
                using (new EditorGUI.DisabledScope(!AssetDatabase.IsValidFolder(Folder)))
                    if (GUILayout.Button("Locate Folder", compact ? new[] { GUILayout.Width(120) } : Array.Empty<GUILayoutOption>())) EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<DefaultAsset>(Folder));
                if(compact)GUILayout.FlexibleSpace();
            }
        }
        internal static void ChooseDestination(Action repaint)
        {
            EditorApplication.delayCall += () =>
            {
                string chosen = EditorUtility.OpenFolderPanel("Choose your prefab folder inside Assets", Application.dataPath, "");
                if (string.IsNullOrEmpty(chosen)) return;
                string assetFolder = AssetFolder(chosen);
                if (!string.IsNullOrEmpty(assetFolder) && !AssetDatabase.IsValidFolder(assetFolder)) AssetDatabase.ImportAsset(assetFolder, ImportAssetOptions.ForceSynchronousImport);
                Folder = assetFolder;
                repaint?.Invoke();
            };
        }
        internal static GameObject Create(Object context, Kind kind, string folder, string name, out string savedPath)
        {
            savedPath = "";
            if (!ValidContext(context)) throw new InvalidOperationException("Select a gameplay scene instance before creating a prefab.");
            if (!ValidFolder(folder, out var reason)) throw new InvalidOperationException(reason);
            string path = ProposedPath(folder, name);
            if (string.IsNullOrEmpty(path)) throw new InvalidOperationException("Enter a valid prefab name (without a file extension).");
            var template = Resources.Load<GameObject>(kind.resource);
            if (!template || Array.IndexOf(Kinds, kind) < 0) throw new InvalidOperationException("Creation template is unavailable.");
            GameObject contents = null;
            try
            {
                contents = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(template));
                // Unpack a variant root before saving: the result is a regular, independent prefab.
                if (PrefabUtility.IsPartOfPrefabInstance(contents))
                    PrefabUtility.UnpackPrefabInstance(contents, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                contents.name = Path.GetFileNameWithoutExtension(path);
                if (File.Exists(path) || File.Exists(path + ".meta")) throw new IOException("Destination changed. Review the proposed path again.");
                var prefab = PrefabUtility.SaveAsPrefabAsset(contents, path, out bool success);
                if (!success || !prefab) throw new IOException("Could not save the new prefab. No scene instance was created. Check: " + path);
                savedPath = path;
            }
            finally { if (contents) PrefabUtility.UnloadPrefabContents(contents); }
            GameObject instance = null;
            try
            {
                var owner = (Component)context;
                instance = PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(savedPath), owner.gameObject.scene) as GameObject;
                if (!instance) throw new InvalidOperationException("Could not instantiate the saved prefab.");
                Undo.IncrementCurrentGroup();
                Undo.SetCurrentGroupName("Create " + instance.name);
                Undo.RegisterCreatedObjectUndo(instance, "Create " + instance.name);
                IRE3DEditorSafety.Changed(instance);
                return instance;
            }
            catch
            {
                if (instance) Object.DestroyImmediate(instance);
                throw new InvalidOperationException("The prefab was saved at " + savedPath + ", but no scene instance was kept. Open the saved prefab to retry instantiation.");
            }
        }
    }

    internal sealed class IRE3DPrefabCreationView
    {
        IRE3DPrefabCreation.Kind selected;
        Object owner;
        string category, prefabName = "", result = "";
        string checkedFolder, folderError;
        bool folderValid;
        bool pending;
        double nextFolderCheck;
        readonly Dictionary<string, Texture2D> creationIcons = new Dictionary<string, Texture2D>();
        GUIStyle cardTitle;
        string iconFolder;

        Texture2D CreationIcon(IRE3DPrefabCreation.Kind kind)
        {
            if (creationIcons.TryGetValue(kind.resource, out var icon) && icon) return icon;
            if (iconFolder == null)
            {
                // Resolve next to this Editor script so moving the product folder does not break the icons.
                foreach (string guid in AssetDatabase.FindAssets("IRE3DPrefabCreation t:MonoScript"))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (Path.GetFileName(path) != "IRE3DPrefabCreation.cs") continue;
                    iconFolder = Path.GetDirectoryName(path).Replace('\\', '/') + "/Icons/PrefabCreation/";
                    break;
                }
                if (iconFolder == null) return null;
            }
            icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconFolder + Path.GetFileName(kind.resource) + ".png");
            creationIcons[kind.resource] = icon;
            return icon;
        }

        public void Draw(Object context, string group, Action repaint)
        {
            bool wasChanged = GUI.changed;
            if (owner != context || category != group) { owner = context; category = group; selected = null; result = ""; }
            string folder = IRE3DPrefabCreation.Folder;
            IRE3DEditorTheme.PanelHeading("New Prefab Location");
            EditorGUI.BeginChangeCheck();
            string typed = EditorGUILayout.TextField("Destination Folder", folder);
            if (EditorGUI.EndChangeCheck()) { folder = typed.Replace('\\', '/').TrimEnd('/'); IRE3DPrefabCreation.Folder = folder; }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Choose Folder"))
                {
                    // Native dialogs/imports must run outside the active IMGUI layout scopes.
                    IRE3DPrefabCreation.ChooseDestination(() => { nextFolderCheck = 0; repaint?.Invoke(); });
                }
                using (new EditorGUI.DisabledScope(!AssetDatabase.IsValidFolder(folder)))
                    if (GUILayout.Button("Locate Folder")) EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<DefaultAsset>(folder));
            }
            if (checkedFolder != folder || EditorApplication.timeSinceStartup >= nextFolderCheck)
            {
                checkedFolder = folder; folderValid = IRE3DPrefabCreation.ValidFolder(folder, out folderError);
                nextFolderCheck = EditorApplication.timeSinceStartup + 1;
            }
            bool valid = !pending && folderValid && Directory.Exists(folder) && AssetDatabase.IsValidFolder(folder) && IRE3DPrefabCreation.ValidContext(context);
            if (!folderValid || !AssetDatabase.IsValidFolder(folder))
            {
                EditorGUILayout.HelpBox("Choose a destination folder before creating a prefab.", MessageType.Info);
                if (!string.IsNullOrEmpty(folderError) && folderError != "Choose a destination folder before creating a prefab.") EditorGUILayout.HelpBox(folderError, MessageType.Warning);
            }
            if (!IRE3DPrefabCreation.ValidContext(context)) EditorGUILayout.HelpBox("Select a gameplay scene instance outside Play Mode and Prefab Mode.", MessageType.Info);
            // The confirmation replaces the chooser; it must never be hidden below a long icon grid.
            // Keep this branch stable for the current IMGUI event when a type is clicked.
            if (selected == null)
            {
                EditorGUILayout.LabelField("Choose a type, then enter its name and confirm with Create Prefab.", EditorStyles.wordWrappedLabel);
                var kinds = Array.FindAll(IRE3DPrefabCreation.Kinds, k => k.category == group);
                int columns = Mathf.Max(1, Mathf.FloorToInt((EditorGUIUtility.currentViewWidth - 64) / 190));
                int rows = Mathf.CeilToInt(kinds.Length / (float)columns);
                if (cardTitle == null) cardTitle = new GUIStyle(EditorStyles.boldLabel) { wordWrap = true };
                Rect grid = GUILayoutUtility.GetRect(0, rows * 158, GUILayout.ExpandWidth(true));
                float width = (grid.width - (columns - 1) * 6) / columns;
                for (int i = 0; i < kinds.Length; i++)
                {
                    var kind = kinds[i];
                    Rect card = new Rect(grid.x + i % columns * (width + 6), grid.y + i / columns * 158, width, 152);
                    EditorGUI.DrawRect(card, new Color(.12f, .15f, .17f));
                    if (selected == kind) EditorGUI.DrawRect(new Rect(card.x, card.y, card.width, 2), IRE3DEditorTheme.Accent);
                    var template = Resources.Load<GameObject>(kind.resource);
                    var icon = CreationIcon(kind);
                    if (icon) GUI.DrawTexture(new Rect(card.x + 8, card.y + 6, 64, 64), icon, ScaleMode.ScaleToFit, true);
                    GUI.Label(new Rect(card.x + 80, card.y + 16, width - 88, 50), kind.name, cardTitle);
                    GUI.Label(new Rect(card.x + 8, card.y + 76, width - 16, 36), kind.description, EditorStyles.wordWrappedMiniLabel);
                    using (new EditorGUI.DisabledScope(!valid || !template))
                        if (GUI.Button(new Rect(card.x + 6, card.y + 120, width - 12, 26), "Create " + kind.name))
                        { selected = kind; prefabName = kind.name; result = ""; GUI.FocusControl(null); repaint?.Invoke(); }
                }
            }
            else
            {
                IRE3DEditorTheme.PanelHeading("New " + selected.name + " Prefab");
                EditorGUILayout.LabelField("Review the name and destination below. Create Prefab saves the file and adds its linked instance to this scene.", EditorStyles.wordWrappedLabel);
                using (new EditorGUI.DisabledScope(pending))
                    prefabName = EditorGUILayout.TextField("Name", prefabName);
                string path = folderValid ? IRE3DPrefabCreation.ProposedPath(folder, prefabName) : "";
                EditorGUILayout.LabelField("Final path: " + (string.IsNullOrEmpty(path) ? "Choose a valid folder and name." : path), EditorStyles.wordWrappedLabel);
                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(!valid || string.IsNullOrEmpty(path)))
                        if (GUILayout.Button(pending ? "Creating prefab..." : "Create Prefab", GUILayout.Height(28)))
                        {
                            var requestKind = selected;
                            string requestName = prefabName, requestFolder = folder;
                            pending = true;
                            EditorApplication.delayCall += () =>
                            {
                                try
                                {
                                    if (owner != context || selected != requestKind || prefabName != requestName || IRE3DPrefabCreation.Folder != requestFolder)
                                    { result = "Creation cancelled because its context changed. Review the proposal again."; return; }
                                    var instance = IRE3DPrefabCreation.Create(context, requestKind, requestFolder, requestName, out var saved);
                                    result = "Created: " + saved;
                                    Debug.Log(result + " (Undo affects the scene instance, not the file.)", instance);
                                    EditorGUIUtility.PingObject(instance);
                                    Selection.activeGameObject = instance;
                                    if (SceneView.lastActiveSceneView)
                                    {
                                        SceneView.lastActiveSceneView.FrameSelected();
                                        SceneView.lastActiveSceneView.ShowNotification(new GUIContent(result));
                                    }
                                    selected = null;
                                }
                                catch (Exception ex) { result = ex.Message; Debug.LogWarning(result, context); }
                                finally { pending = false; repaint?.Invoke(); }
                            };
                        }
                    using (new EditorGUI.DisabledScope(pending))
                        if (GUILayout.Button("Cancel / Back to types", GUILayout.Height(28)))
                        { selected = null; GUI.FocusControl(null); repaint?.Invoke(); }
                }
                EditorGUILayout.HelpBox("Creates a regular prefab, then a linked instance in this manager's scene. No library entries are added. Undo removes the scene instance only; the prefab file remains. Delete the file manually only when it is no longer used.", MessageType.None);
            }
            if (!string.IsNullOrEmpty(result)) EditorGUILayout.HelpBox(result, MessageType.Info);
            GUI.changed = wasChanged;
        }
    }
}
