using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SantaEndless.Editor
{
    [Serializable] public sealed class SnowMaterialPair
    {
        public string originalGuid, snowGuid, originalPath, snowPath;
    }

    [Serializable] public sealed class SnowAssignment
    {
        public string prefabGuid, prefabPath, rendererPath, rendererType;
        public int[] childIndices;
        public string[] childNames;
        public int componentIndex, slot;
        public string originalGuid, snowGuid, meshGuid;
        public long meshLocalId;
    }

    [Serializable] public sealed class SnowThemeRegistry
    {
        public int version;
        public SnowMaterialPair[] materials;
        public SnowAssignment[] assignments;
    }

    [Serializable] public sealed class SnowThemeResult
    {
        public bool success;
        public string target;
        public int mappedSlots, changedSlots, savedPrefabs, alreadyTarget;
        public string[] conflicts;
    }

    /// <summary>Editor-only, persisted shared assignments. No runtime scanner or theme preload.</summary>
    public static class EnvironmentTheme
    {
        public const string RegistryPath = "Assets/Art/Themes/SantaSnow/Editor/SantaSnowAssignments.json";
        const string Menu = "Tools/Santa Endless Runner/Environment Theme/";

        [MenuItem(Menu + "Apply Snow")]
        public static void ApplySnow() { Report(Apply(true)); }

        [MenuItem(Menu + "Restore Original")]
        public static void RestoreOriginal() { Report(Apply(false)); }

        [MenuItem(Menu + "Apply Snow", true)]
        [MenuItem(Menu + "Restore Original", true)]
        static bool CanApply() { return !EditorApplication.isPlayingOrWillChangePlaymode && File.Exists(RegistryPath); }

        static void Report(SnowThemeResult result)
        {
            if (result.success)
                Debug.Log("Environment theme: " + result.target + "; " + result.changedSlots + " slots changed, " + result.alreadyTarget + " already assigned. No scenes saved.");
            else
                Debug.LogWarning("Environment theme unchanged: " + string.Join("; ", result.conflicts));
        }

        public static SnowThemeRegistry ReadRegistry()
        {
            var registry = JsonUtility.FromJson<SnowThemeRegistry>(File.ReadAllText(RegistryPath));
            if (registry == null || registry.version != 1 || registry.assignments == null || registry.materials == null)
                throw new InvalidDataException("Unsupported or missing Snow assignment registry.");
            return registry;
        }

        static string Guid(UnityEngine.Object asset)
        {
            return asset ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset)) : "";
        }

        static Renderer Resolve(GameObject root, SnowAssignment entry)
        {
            var transform = root.transform;
            for (int i = 0; i < entry.childIndices.Length; i++)
            {
                int index = entry.childIndices[i];
                if (index < 0 || index >= transform.childCount) return null;
                transform = transform.GetChild(index);
                if (transform.name != entry.childNames[i]) return null;
            }
            var renderers = transform.GetComponents<Renderer>();
            if (entry.componentIndex < 0 || entry.componentIndex >= renderers.Length) return null;
            var renderer = renderers[entry.componentIndex];
            if (renderer.GetType().FullName != entry.rendererType) return null;
            var filter = renderer.GetComponent<MeshFilter>();
            var mesh = renderer is SkinnedMeshRenderer skinned ? skinned.sharedMesh : filter ? filter.sharedMesh : null;
            if (!mesh || !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(mesh, out string meshGuid, out long meshId)
                || meshGuid != entry.meshGuid || meshId != entry.meshLocalId) return null;
            return renderer;
        }

        static string Conflict(GameObject root, SnowAssignment entry)
        {
            var renderer = Resolve(root, entry);
            string label = entry.prefabPath + ":" + entry.rendererPath + "[material " + entry.slot + "]";
            if (!renderer) return label + " renderer/hierarchy/mesh differs";
            var materials = renderer.sharedMaterials;
            if (entry.slot < 0 || entry.slot >= materials.Length) return label + " slot count differs";
            string guid = Guid(materials[entry.slot]);
            if (guid != entry.originalGuid && guid != entry.snowGuid) return label + " contains an unrelated material (" + guid + ")";
            return null;
        }

        public static SnowThemeResult Apply(bool snow)
        {
            var result = new SnowThemeResult { target = snow ? "Snow" : "Original", conflicts = Array.Empty<string>() };
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                result.conflicts = new[] { "Stop Play before changing persisted prefab assignments." };
                return result;
            }
            var registry = ReadRegistry();
            result.mappedSlots = registry.assignments.Length;
            var conflicts = new List<string>();
            foreach (var pair in registry.materials)
            {
                if (!AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(pair.originalGuid))
                    || !AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(pair.snowGuid)))
                    conflicts.Add("A recorded material is missing: " + pair.originalPath);
            }
            var groups = registry.assignments.GroupBy(a => a.prefabGuid).OrderBy(g => g.Key).ToArray();
            // Validate every assignment before making any write. A later owner edit blocks the operation.
            foreach (var group in groups)
            {
                string path = AssetDatabase.GUIDToAssetPath(group.Key);
                if (string.IsNullOrEmpty(path)) { conflicts.Add("Missing prefab GUID " + group.Key); continue; }
                var root = PrefabUtility.LoadPrefabContents(path);
                try { foreach (var entry in group) { string problem = Conflict(root, entry); if (problem != null) conflicts.Add(problem); } }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            if (conflicts.Count > 0) { result.conflicts = conflicts.ToArray(); return result; }
            foreach (var group in groups)
            {
                string path = AssetDatabase.GUIDToAssetPath(group.Key);
                var root = PrefabUtility.LoadPrefabContents(path);
                int changed = 0;
                try
                {
                    foreach (var entry in group)
                    {
                        var renderer = Resolve(root, entry);
                        var materials = renderer.sharedMaterials;
                        string targetGuid = snow ? entry.snowGuid : entry.originalGuid;
                        if (Guid(materials[entry.slot]) == targetGuid) { result.alreadyTarget++; continue; }
                        materials[entry.slot] = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(targetGuid));
                        renderer.sharedMaterials = materials;
                        if (PrefabUtility.IsPartOfPrefabInstance(renderer)) PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                        changed++;
                    }
                    if (changed > 0)
                    {
                        PrefabUtility.SaveAsPrefabAsset(root, path, out bool saved);
                        if (!saved) throw new IOException("Could not save theme assignments: " + path);
                        result.savedPrefabs++;
                    }
                    result.changedSlots += changed;
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            result.success = true;
            return result;
        }
    }
}
