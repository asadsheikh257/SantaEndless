using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Creation only. Configuration belongs to D3Controller's normal Custom Editor.
    public sealed class IRE3DCharacterCreatorWindow : EditorWindow
    {
        [SerializeField] D3GameController manager;
        [SerializeField] GameObject model;
        [SerializeField] D3Controller template;
        [SerializeField] string characterName = "New Character";
        [SerializeField] bool register;
        GameObject created;
        IRE3DCharacterPreview preview;
        bool refresh = true, rebuild = true, needsTemplate;
        string issue = "Choose a 3D model.", result = "";

        [MenuItem("Denvzla Estudio/3D Infinity Runner Engine/Character Creator")]
        static void OpenMenu() => Open(null);
        internal static void Open(D3GameController context)
        {
            var window = GetWindow<IRE3DCharacterCreatorWindow>("Character Creator");
            window.manager = context;
            window.register = false;
            window.refresh = true;
            window.Show();
        }

        // Existing library callers keep their exact character; never open another configuration UI.
        internal static void Edit(D3Controller character, D3GameController context)
        {
            if (!character) return;
            Selection.activeGameObject = character.gameObject;
            EditorGUIUtility.PingObject(character);
            EditorApplication.ExecuteMenuItem("Window/General/Inspector");
        }
        void OnEnable()
        {
            titleContent = new GUIContent("Character Creator");
            minSize = new Vector2(570, 640);
            hasUnsavedChanges = false;
            EditorApplication.projectChanged += Invalidate;
            refresh = rebuild = true;
        }
        void OnDisable()
        {
            EditorApplication.projectChanged -= Invalidate;
            preview?.Dispose(); preview = null;
        }
        void Invalidate() { refresh = rebuild = true; Repaint(); }
        void ResolveTemplate()
        {
            refresh = false; needsTemplate = false;
            if (!model) { template = null; issue = "Choose a 3D model or visual prefab."; return; }
            var own = model.GetComponent<D3Controller>();
            if (own && IRE3DCharacterCreation.Validate(own, model) == "") template = own;
            else if (!template || IRE3DCharacterCreation.Validate(template, model) != "")
            {
                template = null;
                // Entry zero is the engine template's default, not the current scene's selection.
                var root = IRE3DCharacterTemplateSafety.TemplateRoot;
                var game = root ? root.GetComponentInChildren<D3GameController>(true) : null;
                var standard = game && game.playerPref != null && game.playerPref.Count > 0 ? game.playerPref[0] : null;
                if (standard && IRE3DCharacterCreation.Validate(standard, model) == "") template = standard;
                else
                {
                    var matches = IRE3DCharacterTemplateSafety.Templates.Where(t => IRE3DCharacterCreation.Validate(t, model) == "").ToArray();
                    if (matches.Length == 1) template = matches[0];
                    else if (matches.Length > 1) needsTemplate = true;
                }
            }
            issue = needsTemplate ? "Several compatible bases are available. Choose the character template to preserve its equipment and configuration."
                : template ? IRE3DCharacterCreation.Validate(template, model)
                : "This model does not match an available character skeleton. A single skinned body with matching bone names and bind poses is required; rigs are not converted.";
        }
        void CreateCharacter()
        {
            try
            {
                ResolveTemplate();
                if (issue.Length > 0) throw new InvalidOperationException(issue);
                created = IRE3DCharacterCreation.Create(template, model, IRE3DPrefabCreation.Folder, characterName,
                    Vector3.zero, Vector3.zero, 1, template.gravity, template.jumpValue, out string path);
                result = "Created: " + path;
                if (register)
                {
                    try { result += "\nAdded to " + manager.name + " · Shop ID " + IRE3DCharacterCreation.Register(manager, created.GetComponent<D3Controller>()); }
                    catch (Exception ex) { result += "\nPrefab created, but not registered: " + ex.Message; }
                }
                Selection.activeGameObject = created;
                EditorGUIUtility.PingObject(created);
                EditorApplication.ExecuteMenuItem("Window/General/Inspector");
            }
            catch (Exception ex) { result = ex.Message; }
        }
        void OnGUI()
        {
            using var theme = IRE3DEditorTheme.BeginWindow(this, "Character Creator", "Choose a model → name → destination → create", compactHeader: true);
            EditorGUIUtility.labelWidth = 135;
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                EditorGUI.BeginChangeCheck();
                var next = (GameObject)EditorGUILayout.ObjectField("3D Model", model, typeof(GameObject), false);
                if (EditorGUI.EndChangeCheck()) { model = next; template = null; result = ""; refresh = rebuild = true; }
                if (refresh) ResolveTemplate();
                if (needsTemplate)
                {
                    var chosen = (D3Controller)EditorGUILayout.ObjectField("Compatible template", template, typeof(D3Controller), false);
                    if (chosen != template) { template = chosen; refresh = rebuild = true; }
                }
                var rect = GUILayoutUtility.GetRect(200, 200, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                if (rebuild && Event.current.type == EventType.Repaint)
                {
                    preview ??= new IRE3DCharacterPreview();
                    try { preview.Build(template, model, Vector3.zero, Vector3.zero, 1); }
                    catch (Exception ex) { preview.Dispose(); issue = ex.Message; }
                    rebuild = false;
                }
                preview?.Draw(rect, template, Repaint);
                if (issue.Length > 0) EditorGUILayout.HelpBox(issue, MessageType.Info);
                else EditorGUILayout.LabelField("Compatible skin · Controller, animation and detectors from " + template.name, EditorStyles.wordWrappedMiniLabel);
                characterName = EditorGUILayout.TextField("Character Name", characterName);
                IRE3DPrefabCreation.DrawDestination(Repaint, true);
                bool folderValid = IRE3DCharacterTemplateSafety.ValidFolder(IRE3DPrefabCreation.Folder, out string folderIssue, template);
                string path = folderValid ? IRE3DCharacterTemplateSafety.ProposedPath(IRE3DPrefabCreation.Folder, characterName) : "";
                EditorGUILayout.LabelField("New prefab: " + (path.Length > 0 ? path : "Choose a valid name and destination folder."), EditorStyles.wordWrappedMiniLabel);
                if (!folderValid) EditorGUILayout.LabelField(folderIssue, EditorStyles.wordWrappedMiniLabel);
                if (IRE3DPrefabCreation.ValidContext(manager))
                    register = EditorGUILayout.ToggleLeft("Add to Player Prefabs · " + manager.name, register);
                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(issue.Length > 0 || !folderValid || path.Length == 0))
                        if (GUILayout.Button("Create Character", GUILayout.Height(30))) CreateCharacter();
                    if (created)
                    {
                        if (GUILayout.Button("Locate Prefab", GUILayout.Height(30))) { Selection.activeGameObject = created; EditorGUIUtility.PingObject(created); }
                        if (GUILayout.Button("Open Prefab", GUILayout.Height(30))) AssetDatabase.OpenAsset(created);
                    }
                }
                if (result.Length > 0) EditorGUILayout.HelpBox(result, MessageType.Info);
            }
        }
    }
}
