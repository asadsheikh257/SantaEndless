using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Editor-only context and explicit operations. Never searches another scene.
    internal static class IRE3DEditorSafety
    {
        private static readonly Dictionary<string, Component> ContextChoices = new Dictionary<string, Component>();
        internal static bool DrawManagerContext(Object owner)
        {
            bool changed = GUI.changed;
            bool picked = false;
            foreach (var type in new[] { typeof(D3TitleCharacter), typeof(D3GameController), typeof(D3GameAttribute),
                typeof(D3CameraFollow), typeof(D3SetFPS), typeof(D3GUIManager), typeof(D3PatternSystem),
                typeof(D3WorldCurver), typeof(D3SoundManager), typeof(D3ShopCharacter), typeof(D3ADSManager) })
            {
                var method = typeof(IRE3DEditorSafety).GetMethod(nameof(Candidates), BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(type);
                var candidates = (Component[])method.Invoke(null, new object[] {owner});
                if (candidates.Length < 2) continue;
                string key = owner.GetEntityId().GetHashCode() + ":" + type.FullName;
                ContextChoices.TryGetValue(key, out var current);
                var labels = new string[candidates.Length + 1];
                labels[0] = "Choose context (no data changes)";
                int index = 0;
                for (int i = 0; i < candidates.Length; i++)
                {
                    labels[i+1] = candidates[i].gameObject.scene.name + " / " + AnimationUtility.CalculateTransformPath(candidates[i].transform, null);
                    if (candidates[i] == current) index = i + 1;
                }
                int next = EditorGUILayout.Popup(type.Name, index, labels);
                if (next != index)
                {
                    ContextChoices[key] = next > 0 ? candidates[next-1] : null;
                    picked = true;
                }
            }
            GUI.changed = changed;
            return picked;
        }

        internal static T[] ResolvedCandidates<T>(Object context) where T : Component
        {
            var choice = Unique<T>(context);
            return choice ? new[] {choice} : Array.Empty<T>();
        }

        internal static T[] Candidates<T>(Object context) where T : Component
        {
            var go = context as GameObject ?? (context as Component)?.gameObject;
            if (!go) go = Selection.activeGameObject;
            if (!go) return Array.Empty<T>();
            var local = go.transform.root.GetComponentsInChildren<T>(true);
            if (local.Length > 0 || EditorUtility.IsPersistent(go)) return local;
            var found = new List<T>();
            if (go.scene.IsValid())
                foreach (var root in go.scene.GetRootGameObjects())
                    found.AddRange(root.GetComponentsInChildren<T>(true));
            return found.ToArray();
        }

        internal static T Unique<T>(Object context) where T : Component
        {
            if (context is T exact) return exact;
            var go = context as GameObject;
            if (go && go.TryGetComponent<T>(out var selected) && go.GetComponents<T>().Length == 1) return selected;
            var values = Candidates<T>(context);
            if (context && ContextChoices.TryGetValue(context.GetEntityId().GetHashCode() + ":" + typeof(T).FullName, out var choice))
                foreach (var value in values) if (value == choice) return value;
            return values.Length == 1 ? values[0] : null;
        }

        internal static void Changed(Object obj)
        {
            if (!obj) return;
            EditorUtility.SetDirty(obj);
            if (PrefabUtility.IsPartOfPrefabInstance(obj))
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
            var go = obj as GameObject ?? (obj as Component)?.gameObject;
            if (go && go.scene.IsValid() && go.scene.isLoaded)
                EditorSceneManager.MarkSceneDirty(go.scene);
        }

        internal static void Apply(string name, Object owner, Action action)
        {
            if (!owner || EditorApplication.isPlaying) return;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(name);
            Undo.RegisterCompleteObjectUndo(owner, name);
            action();
            Changed(owner);
            Undo.FlushUndoRecordObjects();
            Undo.CollapseUndoOperations(group);
        }

        internal static GameObject CreateResource(string path, Object context)
        {
            var prefab = Resources.Load<GameObject>(path);
            var owner = context as Component;
            if (!prefab || !owner || !owner.gameObject.scene.IsValid())
            {
                Debug.LogWarning("Cannot create resource '" + path + "': select a scene instance and check the resource.", context);
                GUIUtility.ExitGUI();
                return null;
            }
            var created = PrefabUtility.InstantiatePrefab(prefab, owner.gameObject.scene) as GameObject;
            Undo.RegisterCreatedObjectUndo(created, "Create " + prefab.name);
            Changed(created);
            return created;
        }

        internal static IDisposable FixedPatternCanvas()
        {
            return new PatternCanvasScope();
        }
        private sealed class PatternCanvasScope : IDisposable
        {
            internal PatternCanvasScope()
            {
                GUILayout.BeginArea(new Rect(0, 66, Mathf.Max(780, EditorGUIUtility.currentViewWidth - 24), 1100));
            }
            public void Dispose() { GUILayout.EndArea(); }
        }

        internal static void Navigation(Object context)
        {
            bool changed = GUI.changed;
            IRE3DDiagnosticWindow.Links(context);
            using (new EditorGUILayout.HorizontalScope())
            {
                Navigate<D3TitleScene>(context, "Title & Shop");
                Navigate<D3RunnerGame>(context, "Game");
                var pattern = Unique<D3PatternSystem>(context);
                using (new EditorGUI.DisabledScope(!pattern))
                    if (GUILayout.Button(new GUIContent("Patterns", "Open the pattern editor for this context. Ambiguous contexts require selecting a Pattern System.")))
                        PaternWindowEditor.Open(pattern);
            }
            var go = context as GameObject ?? (context as Component)?.gameObject;
            using (new EditorGUI.DisabledScope(!go || !go.scene.IsValid() || !go.scene.isDirty || EditorApplication.isPlaying))
                if (GUILayout.Button("Save this scene's changes"))
                    EditorSceneManager.SaveScene(go.scene);
            GUI.changed = changed;
        }

        private static void Navigate<T>(Object context, string label) where T : Component
        {
            var candidate = Unique<T>(context);
            using (new EditorGUI.DisabledScope(!candidate || candidate == context))
                if (GUILayout.Button(new GUIContent(label, "Select the unique manager in this hierarchy or scene. No data is changed.")))
                {
                    Selection.activeObject = candidate;
                    EditorGUIUtility.PingObject(candidate);
                }
        }

        internal static D3PatternSystem PatternContext(D3PatternSystem current)
        {
            bool changed = GUI.changed;
            var next = EditorGUILayout.ObjectField("Pattern System", current, typeof(D3PatternSystem), true) as D3PatternSystem;
            GUI.changed = changed;
            if (!next) EditorGUILayout.HelpBox("Select a Pattern System explicitly. No scene or asset will be changed by selecting it.", MessageType.Info);
            return next;
        }

        internal static void InitializePattern(D3PatternSystem pattern)
        {
            if (!pattern) return;
            bool changed = GUI.changed;
            using (new EditorGUI.DisabledScope(EditorApplication.isPlaying))
                if (GUILayout.Button(new GUIContent("Initialize missing pattern defaults", "Fill empty default position lists and empty pattern groups only. Existing entries are preserved. Undo is supported.")))
                    Apply("Initialize missing pattern defaults", pattern, pattern.SettingVariableFirst);
            GUI.changed = changed;
        }

        internal static List<string> MissingReferences(Object owner)
        {
            var result = new List<string>();
            if (!owner) return result;
            using (var so = new SerializedObject(owner))
            {
                var it = so.GetIterator();
                while (it.NextVisible(true))
                    if (it.propertyPath != "m_Script" && it.propertyType == SerializedPropertyType.ObjectReference
                        && !it.objectReferenceValue)
                        result.Add(it.propertyPath);
            }
            return result;
        }

        internal static Object Candidate(Object owner, string path)
        {
            // Only structural component links are eligible. Never infer UI roles from names.
            var type = PropertyType(owner.GetType(), path);
            if (type == null || !typeof(Component).IsAssignableFrom(type)) return null;
            var component = owner as Component;
            if (!component) return null;
            if (type == typeof(Animator) && path == "m_Animator")
            {
                var animators = component.GetComponents<Animator>();
                return animators.Length == 1 ? animators[0] : null;
            }
            if (!(type == typeof(D3SoundManager) || type == typeof(D3PatternSystem) ||
                type == typeof(D3GUIManager) || type == typeof(D3ShopCharacter) ||
                type == typeof(D3LevelSystemManager))) return null;
            var method = typeof(IRE3DEditorSafety).GetMethod(nameof(Unique), BindingFlags.Static | BindingFlags.NonPublic);
            return method.MakeGenericMethod(type).Invoke(null, new object[] { owner }) as Object;
        }

        private static Type PropertyType(Type type, string path)
        {
            var parts = path.Replace(".Array.data[", "[").Split('.');
            foreach (var part in parts)
            {
                string name = part.Split('[')[0];
                FieldInfo field = null;
                for (var t = type; t != null && field == null; t = t.BaseType)
                    field = t.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null) return null;
                type = field.FieldType;
                if (part.Contains("["))
                    type = type.IsArray ? type.GetElementType() :
                        type.IsGenericType ? type.GetGenericArguments()[0] : null;
                if (type == null) return null;
            }
            return type;
        }

        internal static string ContextMessage(Object owner, string path)
        {
            if (owner is D3TitleCharacter title)
            {
                if (path == "LevelSystemManager" || path == "WindowLevelSystem")
                    return title.EnabledLevelSystem ? "Required: level selection is enabled." : "Optional while the level system is disabled.";
                if (path == "RewardWindow")
                    return title.EnableRewardedWindow ? "Required: the reward window is enabled." : "Optional while the reward window is disabled.";
            }
            if (owner is D3GameController game && path == "Enemy")
                return game.UseEnemyFollower ? "Required: enemy following is enabled." : "Optional while enemy following is disabled.";
            if (owner is D3ShopCharacter shop && path.StartsWith("ListItemShop.Array.data["))
            {
                int start = path.IndexOf('[') + 1;
                int end = path.IndexOf(']', start);
                if (int.TryParse(path.Substring(start, end - start), out int index) && index < shop.ListItemShop.Count)
                {
                    var item = shop.ListItemShop[index];
                    if (item != null && path.EndsWith(".OnlyForCharacterTypeAddPrefab"))
                        return item.TypeItem == D3ItemShop.TypeItemShop.Character ?
                            "Required: character products need their character prefab. The ID must match the game character list." :
                            "Optional: this product is not a character. Its stored product type and ID are preserved.";
                }
            }
            if (owner is D3LevelObject && path.StartsWith("Star_Icons."))
                return "Star image is missing. Assign the image for this slot.";
            if (owner is D3AnimationManager && path == "m_Animator")
                return "Animator is missing. Configure the character animation link.";
            if (path.Contains("ListItemShop"))
                return "Shop entry: required references depend on the product category. IDs and product types are not changed.";
            return "Unassigned reference. Check the feature using this field; optional or disabled features may leave it empty.";
        }

        internal static void DrawValidation(Object owner)
        {
            if (owner is D3TitleScene || owner is D3RunnerGame)
            {
                bool priorChanged = GUI.changed;
                string groupKey = "IRE3D.ContextValidation." + owner.GetEntityId().GetHashCode();
                if (GUILayout.Button("Validate References"))
                    SessionState.SetBool(groupKey, true);
                if (SessionState.GetBool(groupKey, false))
                {
                    var root = ((Component)owner).transform.root;
                    foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (!component || component == owner || !component.GetType().Name.StartsWith("D3")) continue;
                        string key = groupKey + component.GetEntityId().GetHashCode();
                        bool open = SessionState.GetBool(key, false);
                        open = EditorGUILayout.Foldout(open, component.name + " — " + component.GetType().Name, true);
                        SessionState.SetBool(key, open);
                        if (open) DrawValidation(component);
                    }
                }
                GUI.changed = priorChanged;
                return;
            }
            bool changed = GUI.changed;
            if (GUILayout.Button(new GUIContent("Validate References", "Scan nested lists and structures without changing data.")))
                SessionState.SetBool("IRE3D.Validation." + owner.GetEntityId().GetHashCode(), true);
            if (SessionState.GetBool("IRE3D.Validation." + owner.GetEntityId().GetHashCode(), false))
            {
                var missing = MissingReferences(owner);
                if (missing.Count == 0) EditorGUILayout.HelpBox("All visible object references are assigned.", MessageType.Info);
                foreach (string path in missing)
                {
                    EditorGUILayout.HelpBox(path + "\n" + ContextMessage(owner, path), MessageType.Info);
                    using (var so = new SerializedObject(owner))
                    {
                        var prop = so.FindProperty(path);
                        if (prop == null) continue;
                        // Draw the original serialized field, including empty array entries.
                        EditorGUILayout.PropertyField(prop, new GUIContent(prop.displayName), true);
                        if (so.ApplyModifiedProperties()) Changed(owner);
                    }
                    var candidate = Candidate(owner, path);
                    if (candidate)
                    {
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            if (GUILayout.Button("Locate candidate")) EditorGUIUtility.PingObject(candidate);
                            using (new EditorGUI.DisabledScope(EditorApplication.isPlaying))
                                if (GUILayout.Button("Assign " + candidate.name))
                                {
                                    using (var so = new SerializedObject(owner))
                                    {
                                        var prop = so.FindProperty(path);
                                        if (prop != null && !prop.objectReferenceValue && Candidate(owner, path) == candidate)
                                        {
                                            prop.objectReferenceValue = candidate;
                                            if (so.ApplyModifiedProperties()) Changed(owner);
                                        }
                                    }
                                }
                        }
                    }
                }
            }
            GUI.changed = changed;
        }
    }
}
