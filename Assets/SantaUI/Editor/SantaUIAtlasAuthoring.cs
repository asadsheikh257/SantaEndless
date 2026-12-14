// [UNITY-SKILL:SPRITEATLAS] Santa UI built-in V2 atlas authoring, package version 1.0.0.
// Editor-only helper. Local Codex must compile and verify in the actual 6000.6.12f1 Editor.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.U2D;

namespace SantaEndless.UI.Editor
{
    public static class SantaUIAtlasAuthoring
    {
        public const string Root = "Assets/SantaUI";
        public const string Generated = Root + "/Generated";
        [Serializable] private sealed class Catalog { public Row[] sprites; public Background[] backgrounds; }
        [Serializable] private sealed class Row
        {
            public string name, path, projectPath, sourceKind, subSprite, atlasGroup, sourceSHA256, gitBlob;
            public int width, height;
            public int[] border;
        }
        [Serializable] private sealed class Background { public string name, path, projectPath, sourceSHA256; public bool keepAlpha; }
        [Serializable] private sealed class FontCatalog { public string characters; }
        [Serializable] private sealed class NativeReport { public string unityVersion, target, status; public int sprites, atlases; public string[] checks; }

        // Invoke explicitly through the connected Editor: Import("absolute/extracted/package/root").
        // Keep the package OUTSIDE Assets. Do not drag PackedAtlases or FontAtlasProofs into Assets.
        public static void Import(string packageRoot)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play before importing UI assets.");
            packageRoot = Path.GetFullPath(packageRoot);
            if (packageRoot.StartsWith(Path.GetFullPath(Application.dataPath) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Extract package outside Assets to prevent duplicate proof imports.");
            Catalog data = JsonUtility.FromJson<Catalog>(File.ReadAllText(Path.Combine(packageRoot, "Data/sprite_catalog.json")));
            if (data == null || data.sprites == null || data.sprites.Length != 72) throw new InvalidOperationException("Unexpected package catalog; verify manifest.");
            if (data.sprites.Select(x => x.name).Distinct(StringComparer.Ordinal).Count() != data.sprites.Length) throw new InvalidOperationException("Duplicate sprite keys.");
            EnsureFolder(Generated + "/Atlases"); EnsureFolder(Generated + "/Fonts");

            // One project-wide file-hash index. Reuse matching project assets and their GUIDs.
            var textureHashes = HashIndex("t:Texture2D");
            var groups = new Dictionary<string, List<UnityEngine.Object>>(StringComparer.Ordinal);
            var entries = new List<SantaUIAssets.Entry>();
            foreach (Row row in data.sprites)
            {
                string path = row.projectPath;
                Sprite sprite;
                if (row.sourceKind == "existingProject")
                {
                    if (!File.Exists(path)) throw new FileNotFoundException("Existing catalog art missing; do not substitute a character or board.", path);
                    if (GitBlob(path) != row.gitBlob) throw new InvalidOperationException("Pinned project art changed: " + path + ". Inspect the live asset and update the reference after review.");
                    sprite = ResolveSprite(path, row.subSprite);
                }
                else
                {
                    string source = Path.Combine(packageRoot, row.path);
                    VerifyHash(source, row.sourceSHA256);
                    bool reused = textureHashes.TryGetValue(row.sourceSHA256, out string matchingPath);
                    if (reused) path = matchingPath;
                    else
                    {
                        EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
                        if (File.Exists(path) && Sha256(path) != row.sourceSHA256) throw new InvalidOperationException("Destination holds different artwork: " + path);
                        if (!File.Exists(path)) File.Copy(source, path);
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                        textureHashes[row.sourceSHA256] = path;
                        ImportSingle(path, row.border, true, false);
                    }
                    sprite = ResolveSprite(path, null);
                    Vector4 expected = new Vector4(row.border[0], row.border[1], row.border[2], row.border[3]);
                    if (sprite.border != expected) throw new InvalidOperationException("Reused asset needs compatible slicing before binding: " + path + ". Preserve GUID and other consumers.");
                }
                if (!path.StartsWith("Assets/", StringComparison.Ordinal)) throw new InvalidOperationException("Atlas packables must be project Assets.");
                if (sprite.rect.width != row.width || sprite.rect.height != row.height) throw new InvalidOperationException("Sprite frame differs from the inspected source: " + row.name);
                entries.Add(new SantaUIAssets.Entry { key = row.name, sprite = sprite });
                if (!groups.TryGetValue(row.atlasGroup, out List<UnityEngine.Object> members)) groups.Add(row.atlasGroup, members = new List<UnityEngine.Object>());
                members.Add(sprite);
            }

            var art = new Dictionary<string, Sprite>();
            foreach (Background bg in data.backgrounds)
            {
                string source = Path.Combine(packageRoot, bg.path); VerifyHash(source, bg.sourceSHA256);
                string path = bg.projectPath;
                if (textureHashes.TryGetValue(bg.sourceSHA256, out string matchingPath)) path = matchingPath;
                else
                {
                    EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
                    if (File.Exists(path) && Sha256(path) != bg.sourceSHA256) throw new InvalidOperationException("Destination differs: " + path);
                    if (!File.Exists(path)) File.Copy(source, path);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    ImportSingle(path, new int[4], bg.keepAlpha, !bg.keepAlpha);
                    textureHashes[bg.sourceSHA256] = path;
                }
                art[bg.name] = ResolveSprite(path, null);
            }

            SpritePackerMode previousMode = EditorSettings.spritePackerMode;
            EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2;
            Debug.Log("Santa UI Sprite Packer: " + previousMode + " -> " + EditorSettings.spritePackerMode);
            foreach (KeyValuePair<string, List<UnityEngine.Object>> group in groups)
            {
                string path = Generated + "/Atlases/Santa_" + group.Key + ".spriteatlasv2";
                SpriteAtlasAsset authoring;
                if (File.Exists(path))
                {
                    authoring = SpriteAtlasAsset.Load(path);
                    SpriteAtlas runtime = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);
                    if (runtime != null) { UnityEngine.Object[] old = runtime.GetPackables(); if (old.Length > 0) authoring.Remove(old); }
                }
                else authoring = new SpriteAtlasAsset();
                authoring.Add(group.Value.Distinct().ToArray());
                SpriteAtlasAsset.Save(authoring, path);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                var importer = AssetImporter.GetAtPath(path) as SpriteAtlasImporter;
                if (importer == null) throw new InvalidOperationException("V2 importer unavailable: " + path);
                var packing = importer.packingSettings; packing.padding = 8; packing.enableRotation = false; packing.enableTightPacking = false; importer.packingSettings = packing;
                var texture = importer.textureSettings; texture.readable = false; texture.generateMipMaps = false; texture.sRGB = true; texture.filterMode = FilterMode.Bilinear; importer.textureSettings = texture;
                importer.includeInBuild = true;
                var defaults = importer.GetPlatformSettings("DefaultTexturePlatform"); defaults.maxTextureSize = 2048; defaults.textureCompression = TextureImporterCompression.CompressedHQ; importer.SetPlatformSettings(defaults);
                var android = importer.GetPlatformSettings("Android"); android.name = "Android"; android.overridden = true; android.maxTextureSize = 2048; android.format = TextureImporterFormat.ASTC_4x4; importer.SetPlatformSettings(android);
                importer.SaveAndReimport();
            }

            string[] fontFiles = { "LilitaOne-Regular.ttf", "Nunito-ExtraBold-Static.ttf" };
            var fontHashIndex = HashIndex("t:Font");
            var importedFonts = new Dictionary<string, string>();
            foreach (string file in fontFiles)
            {
                string source = Path.Combine(packageRoot, "Fonts/Source/" + file); string hash = Sha256(source);
                if (!fontHashIndex.TryGetValue(hash, out string path))
                {
                    path = Root + "/Fonts/Source/" + file; EnsureFolder(Root + "/Fonts/Source");
                    if (File.Exists(path) && Sha256(path) != hash) throw new InvalidOperationException("Font destination differs: " + path);
                    if (!File.Exists(path)) File.Copy(source, path);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
                importedFonts[file] = path;
            }
            // Carry the license with the imported TTFs, even when the font itself was reused.
            EnsureFolder(Root + "/Fonts/Licenses");
            foreach (string file in new[] { "LilitaOne-OFL.txt", "Nunito-OFL.txt" })
            {
                string source = Path.Combine(packageRoot, "Fonts/Source/" + file); string dest = Root + "/Fonts/Licenses/" + file;
                if (!File.Exists(dest)) File.Copy(source, dest);
            }
            string chars = JsonUtility.FromJson<FontCatalog>(File.ReadAllText(Path.Combine(packageRoot, "Data/font_catalog.json"))).characters;
            TMP_FontAsset display = FontAsset(importedFonts[fontFiles[0]], "Santa_Display", chars);
            TMP_FontAsset body = FontAsset(importedFonts[fontFiles[1]], "Santa_Body", chars);
            string catalogPath = Generated + "/SantaUIAssets.asset";
            SantaUIAssets catalog = AssetDatabase.LoadAssetAtPath<SantaUIAssets>(catalogPath);
            if (catalog == null) { catalog = ScriptableObject.CreateInstance<SantaUIAssets>(); AssetDatabase.CreateAsset(catalog, catalogPath); }
            catalog.sprites = entries.ToArray(); catalog.snowBackground = art["background_snow_street"]; catalog.santaCutout = art["hero_santa"];
            catalog.displayFont = display; catalog.bodyFont = body;
            catalog.displayCream = Preset(display, "Santa_Display_Cream", "#FFF3D4", "#452C15", .13f);
            catalog.displayGold = Preset(display, "Santa_Display_Gold", "#FFFFFF", "#281E1B", .16f);
            catalog.bodyCream = Preset(body, "Santa_Body_Cream", "#FFF3D4", "#092B35", .10f);
            EditorUtility.SetDirty(catalog); AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            ValidateNative();
        }

        public static void ValidateNative()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Validate saved imports outside Play.");
            var catalog = AssetDatabase.LoadAssetAtPath<SantaUIAssets>(Generated + "/SantaUIAssets.asset");
            if (catalog == null || catalog.sprites == null || catalog.sprites.Length != 72) throw new InvalidOperationException("Incomplete native catalog.");
            string[] paths = new[] { "core", "icons", "brand", "roster", "boards" }.Select(g => Generated + "/Atlases/Santa_" + g + ".spriteatlasv2").ToArray();
            SpriteAtlas[] atlases = paths.Select(p => AssetDatabase.LoadAssetAtPath<SpriteAtlas>(p)).ToArray();
            if (atlases.Any(a => a == null)) throw new InvalidOperationException("Missing native V2 atlas.");
            SpriteAtlasUtility.PackAtlases(atlases, EditorUserBuildSettings.activeBuildTarget);
            if (atlases.Any(a => a.spriteCount == 0)) throw new InvalidOperationException("An atlas packed zero sprites.");
            foreach (SantaUIAssets.Entry entry in catalog.sprites)
            {
                if (entry.sprite == null) throw new InvalidOperationException("Null sprite: " + entry.key);
                int owners = atlases.Count(a => a.CanBindTo(entry.sprite));
                if (owners != 1) throw new InvalidOperationException("Sprite does not bind to exactly one new atlas: " + entry.key);
            }
            for (int c = 32; c < 127; c++) if (!catalog.displayFont.HasCharacter((char)c) || !catalog.bodyFont.HasCharacter((char)c)) throw new InvalidOperationException("Missing ASCII glyph: " + c);
            var report = new NativeReport { unityVersion = Application.unityVersion, target = EditorUserBuildSettings.activeBuildTarget.ToString(), status = "IMPORT_AND_BINDING_PASS_ONLY", sprites = catalog.sprites.Length, atlases = atlases.Length, checks = new[] { "five nonempty packed native atlases", "72 nonnull logical sprite bindings, each in one new atlas", "both fonts contain ASCII 32..126", "does not establish scene wiring, console cleanliness, UI adaptation or device performance" } };
            Directory.CreateDirectory("docs/SantaUI"); File.WriteAllText("docs/SantaUI/NATIVE_ATLAS_IMPORT.json", JsonUtility.ToJson(report, true));
            Debug.Log("Santa UI native atlas import/binding checks completed. Validate panels and existing atlas ownership separately.");
        }

        private static Sprite ResolveSprite(string path, string name)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            if (!string.IsNullOrEmpty(name))
            {
                Sprite exact = sprites.FirstOrDefault(s => s.name == name);
                if (exact != null) return exact;
            }
            if (sprites.Length == 1) return sprites[0];
            throw new InvalidOperationException("Cannot resolve one sprite without changing existing import IDs: " + path + " / " + name);
        }

        private static void ImportSingle(string path, int[] border, bool alpha, bool background)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Texture importer missing: " + path);
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100; importer.spritePivot = new Vector2(.5f, .5f); importer.spriteBorder = new Vector4(border[0], border[1], border[2], border[3]);
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings); settings.spriteMeshType = SpriteMeshType.FullRect; importer.SetTextureSettings(settings);
            importer.alphaIsTransparency = alpha; importer.sRGBTexture = true; importer.mipmapEnabled = false; importer.isReadable = false;
            importer.filterMode = FilterMode.Bilinear; importer.wrapMode = TextureWrapMode.Clamp; importer.maxTextureSize = 2048;
            var android = importer.GetPlatformTextureSettings("Android"); android.name = "Android"; android.overridden = true; android.maxTextureSize = 2048; android.format = background ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4; importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
        }

        private static TMP_FontAsset FontAsset(string sourcePath, string name, string characters)
        {
            string path = Generated + "/Fonts/" + name + ".asset";
            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing != null) return existing;
            Font source = AssetDatabase.LoadAssetAtPath<Font>(sourcePath);
            if (source == null) throw new InvalidOperationException("Source TTF import failed: " + sourcePath);
            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, 64, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
            if (font == null) throw new InvalidOperationException("TMP font creation failed: " + sourcePath);
            font.name = name;
            if (!font.TryAddCharacters(characters, out string missing, true) || !string.IsNullOrEmpty(missing)) throw new InvalidOperationException("Missing required font characters: " + name + " / " + missing);
            font.atlasPopulationMode = AtlasPopulationMode.Static; AssetDatabase.CreateAsset(font, path);
            foreach (Texture2D texture in font.atlasTextures) if (texture != null && !AssetDatabase.Contains(texture)) AssetDatabase.AddObjectToAsset(texture, font);
            if (font.material != null && !AssetDatabase.Contains(font.material)) AssetDatabase.AddObjectToAsset(font.material, font);
            EditorUtility.SetDirty(font); return font;
        }

        private static Material Preset(TMP_FontAsset font, string name, string face, string outline, float width)
        {
            string path = Generated + "/Fonts/" + name + ".mat"; Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(font.material) { name = name }; AssetDatabase.CreateAsset(material, path); }
            ColorUtility.TryParseHtmlString(face, out Color faceColor); ColorUtility.TryParseHtmlString(outline, out Color outlineColor);
            material.SetColor("_FaceColor", faceColor); material.SetColor("_OutlineColor", outlineColor); material.SetFloat("_OutlineWidth", width);
            material.EnableKeyword("OUTLINE_ON"); EditorUtility.SetDirty(material); return material;
        }

        private static Dictionary<string, string> HashIndex(string filter)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string guid in AssetDatabase.FindAssets(filter, new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); if (!File.Exists(path)) continue;
                string hash = Sha256(path); if (!result.ContainsKey(hash)) result.Add(hash, path);
            }
            return result;
        }
        private static void VerifyHash(string path, string expected) { if (Sha256(path) != expected) throw new InvalidOperationException("Package checksum mismatch: " + path); }
        private static string Sha256(string path) { using (var hash = SHA256.Create()) using (var stream = File.OpenRead(path)) return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant(); }
        private static string GitBlob(string path)
        {
            byte[] bytes = File.ReadAllBytes(path), prefix = Encoding.UTF8.GetBytes("blob " + bytes.Length + "\0");
            using (var hash = SHA1.Create()) { hash.TransformBlock(prefix, 0, prefix.Length, prefix, 0); hash.TransformFinalBlock(bytes, 0, bytes.Length); return BitConverter.ToString(hash.Hash).Replace("-", "").ToLowerInvariant(); }
        }
        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/'); string current = parts[0];
            for (int i = 1; i < parts.Length; i++) { string next = current + "/" + parts[i]; if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]); current = next; }
        }
    }
}
#endif
