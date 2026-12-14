# Native Unity import and atlas setup

Target inspected: Unity 6000.6.12f1, uGUI 2.6.0, existing Built-in/Gamma project configuration. Do not migrate render pipelines or install Addressables. The helper is supplied as Editor authoring source and has not been compiled in a live Unity installation here. The executing Codex must compile it against the project before invoking it, resolve API differences if any, and retain evidence.

1. Inspect live repository instructions, branch/dirty state and current assets. Search for existing `[UNITY-SKILL:SPRITEATLAS]` scripts and compatible atlas tools. Reuse/update a suitable existing tool within this authorized UI scope.
2. Extract the package outside Assets. Verify Manifest.json. Copy UnityAuthoring/Runtime/SantaUIAssets.cs to Assets/SantaUI/Runtime and the Editor helper to Assets/SantaUI/Editor. Let Unity create .meta files. Stop Play and compile.
3. Invoke `SantaEndless.UI.Editor.SantaUIAtlasAuthoring.Import(absolutePackageRoot)` through the connected Editor/CLI bridge. No MenuItem or runtime bootstrap is required. The helper scans hashes, preserves matching GUIDs, binds existing native portraits/icons/boards, imports genuinely new sources once, and creates five `.spriteatlasv2` assets plus two TMP assets and shared material presets.
4. If a pinned external file changed or an existing multi-sprite frame differs, inspect that asset against the live catalog before changing the mapping. Do not overwrite an existing import layout or regenerate a character to silence the error. An importer failure is not permission to omit that entry; resolve the correct binding and rerun.
5. Inspect every packable's existing atlas ownership, including folders in older atlases. Remove redundant ownership only from the relevant UI atlas configuration, preserving unrelated consumers. The supplied validator checks the five new atlases, not every existing atlas in the project. Do not ship multiple copies of a sprite through old and new active atlases.
6. Verify V2 authoring uses SpriteAtlasAsset → Save → Import → SpriteAtlasImporter settings → SaveAndReimport. Settings: rotation off, tight packing off, gap 8, Bilinear, sRGB, no mipmaps, Read/Write off, includeInBuild true, max page 2048, Android ASTC4x4 for small UI/alpha. Use the default UI shader/material. Large background uses ASTC6x6; separate Santa cutout uses ASTC4x4. Verify actual alpha edges and color on Android-target import in the Editor; retain a compatible project-supported texture fallback if required by existing player settings.
7. Reuse all 8 current character portraits and all 10 board portraits by their native paths/sub-sprite IDs; no raw copies into SantaUI. Generated Santa navigation art is a presentation icon, not a new playable character or replacement for the real model/rig.
8. Build TMP fonts from the bundled licensed Lilita One and Nunito ExtraBold TTFs. Offline SDF proof pages are not Unity font assets. Generate static 1024 pages, sample 64, padding 9, SDFAA, required ASCII plus × ’ – …, no runtime atlas growth. Use arrow/check sprites instead of unsupported glyphs. Save atlas texture/material subassets. Share font materials; heading gold is a TMP vertex gradient, with white material face to avoid double tinting.
9. Use Image.Type.Sliced with the exact left/bottom/right/top source-pixel borders for scalable controls; all UI textures import as Sprite (2D and UI), FullRect, Clamp, PPU100 for new assets. Use Simple/preserveAspect for icons/logo/hero. Tint/scale for pressed, disabled and selected states instead of generating alternate duplicate PNGs. A progress track is Sliced; its Sliced fill rect changes width (hide at 0), with any mask shared and kept minimal.
10. Invoke ValidateNative after import and save its actual JSON. Then author/save the real Canvas/prefabs/scenes before Play, and perform the panel/state/transition checks in the full prompt. The helper neither creates the new game UI nor verifies gameplay by itself.

The source art package deliberately includes no hand-written .meta, .unity, .prefab, .spriteatlasv2 YAML, fabricated native output or startup/plugin initializer. The manifest/border JSONs are neutral data. Do not rename a packed PNG to `.spriteatlasv2` or describe it as a native atlas.

API references checked for this handoff:

- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/u2d/spriteatlasasset
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/u2d/spriteatlasasset/save
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/u2d/spriteatlasasset/load
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/u2d/spriteatlasimporter
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/u2d/spriteatlasimporter/packingsettings
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/u2d/spriteatlasimporter/texturesettings
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/textureimporter/spriteborder
- https://docs.unity3d.com/Packages/com.unity.ugui@2.0/api/UnityEngine.UI.Image.Type.html

Font provenance: Lilita One source is unchanged from the approved kit; Nunito is its fontTools static wght=800 instance from the official variable font. Original complete OFL licenses ship beside both TTFs. Use only English/current supported glyphs in this task; future translations need the proper licensed fallback font and coverage checks.
