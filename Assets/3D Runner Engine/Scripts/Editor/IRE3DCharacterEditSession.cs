using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Historical file retained with its existing meta. The edit-session / update / move machinery
    // has been removed; these creation-only guards are shared by validation and the creator.
    internal static class IRE3DCharacterTemplateSafety
    {
        internal static GameObject TemplateRoot => Resources.Load<GameObject>("Game/3DRunnerGameScene");
        static D3Controller[] templates;
        static HashSet<string> keys;
        static readonly Dictionary<string, string> folders = new();
        static IRE3DCharacterTemplateSafety() { EditorApplication.projectChanged += Invalidate; }
        internal static void Invalidate() { templates = null; keys = null; folders.Clear(); }
        internal static D3Controller[] Templates => templates ??= TemplateRoot
            ? AssetDatabase.GetDependencies(AssetDatabase.GetAssetPath(TemplateRoot), true)
                .Where(p => p.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                .Select(AssetDatabase.LoadAssetAtPath<GameObject>).Where(g => g && g.GetComponent<D3Controller>())
                .Select(g => g.GetComponent<D3Controller>()).OrderBy(c => AssetDatabase.GetAssetPath(c), StringComparer.Ordinal).ToArray()
            : Array.Empty<D3Controller>();
        internal static bool ValidFolder(string folder, out string reason, D3Controller additional = null)
        {
            string key = folder + "|" + (additional ? AssetDatabase.GetAssetPath(additional) : "");
            if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder) && AssetDatabase.IsValidFolder(folder) && folders.TryGetValue(key, out reason)) return reason.Length == 0;
            if (!IRE3DPrefabCreation.ValidFolder(folder, out reason, additional ? additional.gameObject : null)) return false;
            foreach (var t in Templates) if (!IRE3DPrefabCreation.ValidFolder(folder, out reason, t.gameObject)) return false;
            if (Templates.Length == 0) { reason = "Character templates are unavailable; protected locations cannot be verified."; return false; }
            folders[key] = ""; return true;
        }
        internal static string ProposedPath(string folder, string name)
        {
            string path = IRE3DPrefabCreation.ProposedPath(folder, name);
            if (path.Length == 0) return "";
            keys ??= new HashSet<string>(AssetDatabase.FindAssets("t:Prefab")
                .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(g => g && g.GetComponent<D3Controller>()).Select(g => g.name), StringComparer.Ordinal);
            for (int suffix = 1; keys.Contains(Path.GetFileNameWithoutExtension(path)); suffix++)
                path = IRE3DPrefabCreation.ProposedPath(folder, name + " " + suffix);
            return path;
        }
        internal static string SafeToLoad(GameObject root)
        {
            if (!root) return "Choose a character template.";
            foreach (var c in root.GetComponentsInChildren<Component>(true))
            {
                if (!c) return "The template contains a missing script.";
                if (!(c is MonoBehaviour)) continue;
                for (var t = c.GetType(); t != null && t != typeof(MonoBehaviour); t = t.BaseType)
                    if (Attribute.IsDefined(t, typeof(ExecuteAlways), true) || Attribute.IsDefined(t, typeof(ExecuteInEditMode), true)
                        || typeof(ISerializationCallbackReceiver).IsAssignableFrom(t)
                        || t.GetMethod("OnValidate", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly) != null)
                        return t.Name + " can execute in Edit Mode. This template cannot be loaded safely by the creator.";
            }
            return "";
        }
    }
}
