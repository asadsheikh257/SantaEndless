# Santa UI atlas package — 1.0.0
Approved-art production package, 14 December 2026 (Asia/Karachi).

Start with `START_HERE_CODEX.txt`. The full implementation task is in `CODEX_SANTA_UI_IMPLEMENTATION_FULL.md`.

This package contains five real packed PNG/JSON color atlases, 72 logical sprites, two offline SDF font proofs, source TTFs/licenses, material/font styles, nine-slice borders, reusable source controls, Santa artwork, existing-project character/board references, and explicit panel/scene mappings. It is not a Unity project, a `.unitypackage`, or proof that the game has been tested in the Editor.

Keep this extracted folder outside Unity's Assets. Codex copies only the two authoring C# files into the project, compiles them there, and invokes the import helper with this external folder path. The helper reuses hash-matching project assets and all existing roster/board references, imports new art once, creates native V2 atlases and TMP assets, then checks native packing/binding. Native scene/prefab authoring follows in the same Codex task.

Do not import PackedAtlases, Previews, ApprovedReferences or FontAtlasProofs as a second runtime UI set. Those are proofs and interchange assets. Their PNG rects are not the rects of a native Unity pack.

Large snow background and Santa cutout stay separate from the small color atlases and are shared across screens. All changing labels, names, prices, values, buttons and headings remain live TMP text. The two static brand wordmarks intentionally contain artwork text.

The scope uses existing kit functionality only. No Daily Rewards, vibration, new app quit, coin shop, new monetization service or plugin bootstrap is added. The owner handles startup/plugins later. The three-scene flow and the two distinct loading prefabs are detailed in Documentation/SCENE_MAP.md.

Useful files:

- Previews/Santa_UI_Atlas_Overview.png — actual shipped asset contact/proof rendering.
- Previews/NineSlice_Proof.png — actual exported border rendering.
- Documentation/ASSET_VALIDATION.json — mechanical source/page checks, with native limitations.
- Data/sprite_catalog.json — keys, hashes, native source paths and borders.
- Documentation/PANEL_ASSET_BINDINGS.csv — complete panel-to-art mapping.
- Documentation/NATIVE_IMPORT.md — Editor authoring procedure and API references.
- Manifest.json — SHA-256 and sizes for every delivered file except the manifest itself.

Reproduction: Python 3 with Pillow and fontTools; run `python Tools/repack_atlases.py`, `python Tools/make_proofs.py`, then `python Tools/validate_assets.py`. The repacker can recover unchanged existing-project pixels from the previous packed pages, or read your actual checkout using `--project /path/to/SantaEndless`. Raw repository art is referenced rather than duplicated into SourceArt.
