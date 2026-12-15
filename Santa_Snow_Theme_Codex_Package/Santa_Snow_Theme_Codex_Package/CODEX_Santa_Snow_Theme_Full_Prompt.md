# Codex: implement the approved Santa Snow theme

Repository: https://github.com/asadsheikh257/SantaEndless
Reviewed reference revision: 10cdff1ca725fba838f5588f3e55b9a6f878174f
Approval: the owner approved the snow concept supplied in References/Approved_Snow_Gameplay.png and authorized this implementation. Proceed with the approved texture/material work without asking again whether to start.

## 1. Read the actual approved target

Read AGENTS.md in the local project, then this prompt, APPROVED_DESIGN.md, TEXTURE_CREATION_SPEC.md, SOURCE_TEXTURE_REGISTER.csv, ACCEPTANCE_CHECKLIST.csv and Rules/UNITY_ENVIRONMENT_RULES_1_0_1.md. Open the approved PNG using your image-viewing capability. Reading its filename or substituting a generic Christmas reference is insufficient. Verify its SHA-256 against PACKAGE_MANIFEST.json.

The approved image is a concept edit of this game's own capture. Match its environment: bright white snowy roofs and ledges, pale icy-blue packed snow with visible stone detail, lighter cream/blue/evergreen building surfaces and warm amber windows. Keep the same architecture, lanes, bridge, fences, road proportions and existing obstacles. Preserve Santa, chaser, camera, HUD layout, input and gameplay.

Use the image to guide environmental surface art. Its illustrated HUD/characters do not authorize rebuilding or resizing the actual HUD or characters. Preserve the existing top reserved space and all UI behavior. Produce actual 3D environment material changes, not a full-screen image, billboard, color filter or screenshot background that merely resembles the mockup.

Complete the authorized work, verify it in Unity, commit, push, and return the full commit hash. Do not describe partial work as a completed snow theme.

## 2. Establish the current local baseline and protect it

Inspect the current branch, HEAD, worktree, AGENTS.md and connected Editor before changing anything. Preserve newer work; do not reset to the reference revision. Target the correct project explicitly through the available Unity CLI/plugin. Discover supported commands rather than guessing command names. Edit Unity native serialized assets through Editor APIs.

The reviewed lighting task used local owner instancing edits and an unsaved scene. These are not delivered production changes in the reference commit. Inspect the LIVE material flags, shader properties and unsaved scene rather than restoring older Git defaults. Record the effective pipeline, color space, quality, shadows, lights, camera and Android target settings. The earlier inspected setup was Unity 6000.6.12f1, Built-in/Gamma; preserve the current actual setup.

Create a durable recovery archive outside Assets, for example <project-parent>/SantaEndless_Backups/BeforeSnow_<timestamp>/. Record the actual path and SHA-256 in the report. Include the current touched assets/metas and material assignments, relevant scene/prefab state, and a native safe copy of the user's unsaved scene. Preserve the original dirty scene and do not save over it accidentally. Keep private saves outside Git.

Original textures and original material assets must remain byte-identical to this fresh local baseline, including owner edits. Make an original-to-snow mapping with GUIDs, asset paths, hashes and stable assignment identities. Verify original hashes after implementation. Do not use a disposable temporary folder as the only future recovery copy.

Do not stage unrelated owner modifications. If a binary scene contains unrelated edits, use a suitable Snow variant/assignment strategy that preserves the original. If separation genuinely requires an owner decision, show the exact affected file and proposed change after completing independent authorized work. Never discard local changes or blindly commit mixed content.

## 3. Audit actual assignments; cover generated chunks

SOURCE_TEXTURE_REGISTER.csv contains 20 verified repository candidates with source GUIDs and Git blob hashes. Six previously sampled source maps were 1024x1024. This is a starting inventory, not proof all candidates are active or all current UVs are identical.

Inspect active renderer materials, prefab sources, UV islands, tiling/offsets, texture channels and track-pool configuration. Determine which source maps are actually used by each route. Add any missing active source map to the implementation register. Mark unused candidates with a verified reason; do not generate twenty redundant maps just because twenty files are listed.

Map:
- Building B001 and C1 variants: roof, facade, window, door and trim islands.
- Cobbled floor/pavement, worn roads, special road surfaces and fence maps.
- Visible bridge/tunnel/gate surfaces, including top ledges.
- Existing sky/cloud material color only if a new Snow material variant is needed for the approved cool winter sky.

Test and configure all five actual gameplay routes listed in SCENE_REGISTER.csv, including their generated/recycled chunks. Editing only the currently visible street or one prefab instance is incomplete. New chunks must retain Snow materials after recycling, restart and scene reload. Inspect any relevant 3D menu consumer of shared environment materials without redesigning its UI.

## 4. Create real winter artwork

Use TEXTURE_CREATION_SPEC.md and the approved image as the art target. Inspect the source image and its UV usage before authoring. Reuse existing resources where they already match the required appearance. New snow-covered surfaces are distinct art; create them with available image-generation/material-authoring tools rather than a global white tint or desaturation filter.

Author source-specific winter albedo/atlas variants. Preserve UV island coordinates, scale, orientation, borders, required padding and intentional alpha. Do not repack an atlas, move windows/doors, change original model UVs, or use an unrelated seamless texture over a multi-part atlas. Check small islands and mip-level edge bleed on the mesh. Correct source alpha and tiling are required.

Keep the sampled 1024x1024 families at that starting resolution. Inspect other sources before choosing their dimensions. Do not automatically generate 4K maps or add normal/roughness/height maps the shader does not need. A generated color image is not automatically a validated material set.

Use separate folders:
Assets/Art/Themes/SantaSnow/Textures/
Assets/Art/Themes/SantaSnow/Materials/
Assets/Art/Themes/SantaSnow/Editor/
Use clear _Snow filenames and new GUIDs. Never overwrite original art or reuse an original GUID for new content.

If image generation is unavailable, identify the missing capability and exact required maps in TEXTURE_REQUESTS.md, with source paths, UV images, dimensions and creation instructions for ChatGPT/art support. Complete independent inventory/backup work. Do not invent generated assets, substitute flat-white placeholders, or claim the theme finished. Do not install paid tools, buy art or switch generation providers without authorization.

## 5. Apply shared materials without undoing performance work

Create one shared Snow variant per necessary original material configuration. Reuse it across matching renderers. Preserve the current shader, curved-world behavior, queue, blend/cull modes, instancing state and existing channel setup. Tint changes needed for the approved palette belong to the new Snow variants. Do not create a new material instance for every renderer or modify renderer.material every frame.

Retain the current geometry and submeshes. Do not add a second snow material pass, shell mesh, decals per object, displacement, tessellation, snowfall particles, real-time lights, post-processing or volumetric fog. Do not change shadow distance, shadow mode, exposure, ambient lighting, physics, packages, graphics API or pipeline as an unreported way to match the concept.

The approved image depicts some snow edges with illustrated depth. Match the surface art on existing meshes first. If a particular silhouette or brightness match actually requires new geometry or lighting, supply a real Unity comparison and the exact proposed addition for approval. Do not silently add it or pretend a flat texture creates real snow volume.

Replace painted spooky faces/witch/cat motifs on building texture islands with simple frost/window detail where they belong. Keep actual gravestone, monster, witch and other obstacle meshes, silhouettes, positions and collision roles. Their later Christmas replacements are a separate art task. Preserve Santa model/rig/animations/cadence, camera/chaser, coins, economy, ads, saves and controls. Do not include an unrelated revive-speed fix in this art commit.

The Snow theme must be the active delivered environment on all applicable routes, not merely an optional unused asset folder. Prefer persisted shared material/prefab assignments appropriate to the kit. Avoid a per-frame scene scanner or a heavyweight runtime theme system. Inspect and preserve existing load/pool behavior.

## 6. Make restoring the original theme practical

Keep all original assets available for future reuse. Supply Editor operations such as:
Tools > Santa Endless Runner > Environment Theme > Apply Snow
Tools > Santa Endless Runner > Environment Theme > Restore Original

The exact menu labels may follow existing conventions, but both operations must work with the recorded mappings. Use persistent asset/GUID/local-ID or reliable prefab/relative-renderer/material-slot identities, not runtime InstanceIDs alone. Do not add a player-facing theme selector.

Test original restore on the task-owned scene/prefab assignments, verify restoration, then reapply Snow for delivery. Guard against overwriting later user changes; report a mismatched mapping instead of blindly restoring unrelated state. Applying an already applied theme should not create duplicate assets/materials or remap unrelated slots.

Store backups outside release-loading folders. Keep old assets available without preloading both complete themes in gameplay. Inspect active dependencies and loaded game-owned texture counts; explain Editor cache effects instead of claiming Android RAM from Editor process totals.

## 7. Validate appearance in the actual Editor

Record Console status/cursor first and inspect only new task errors afterward; never clear the user's Console. Use the configured project components, avoiding invalid empty-component fixtures whose Reset methods can throw.

Open the approved image beside actual Unity captures. Use comparable camera, pose/route location, resolution and lighting for before/after views. Keep existing lights/settings; disable any diagnostic recording overhead consistently when measuring. Confirm frame count and game time advance during the gameplay check.

Required real engine evidence:
- A 720x1280 gameplay view similar to the approved street/bridge composition.
- Additional near-road, roof/facade and fence/ledge views showing the actual UV detail.
- Actual Snow views from all five gameplay scenes.
- A second portrait resolution such as 1080x2400 for overall readability.
- A before/after matched baseline view and an original-theme restore verification.

Capture native game output without AI repainting, color correction, a composited fake snow layer or manually altered evidence. Do not pass off the approved concept itself as the after screenshot.

Check every acceptance row. Reject unchanged dark roofs, a nearly black road, a featureless white floor, stretched window islands, visible atlas seams, repeated unique footprints, washed-out coins/Santa, random one-off palette mismatches and spawned chunks reverting to the old theme. Iterate the texture/material work and recapture.

If an unresolved visual difference is outside approved texture/material scope, identify it with a side-by-side real capture and specific recommendation. Do not mark it passed or assume approval for unrelated geometry/lighting changes.

## 8. Verify runtime and performance preservation

Run a short meaningful Editor check on affected routes: start, lane movement, jump/slide, pass through several recycled chunks, pause/resume, restart and scene reload. Check variants 2 and 3 explicitly. Confirm no gameplay/UV/collision changes, material growth or missing assets. Do not rerun unrelated full 38-clip/endurance/build suites for an art-only pass.

Compare matched before/after render counts, SetPass, submitted triangles, active material/texture dependencies and loaded texture sizes. Source mesh/vertex/submesh counts should be unchanged. Preserve instancing flags. Investigate an unexplained rise in draws, passes, source geometry or ongoing allocations before delivery. Use shared variants rather than accepting a performance regression as the price of snow.

Configure new imports for the current shader and Android target: albedo color-space settings, mipmaps/tiling/filtering and an appropriate existing-compatible mobile compression strategy. Avoid unnecessary Read/Write CPU copies. Record actual imported/runtime sizes; file size is not texture residency. Editor cached old/new assets do not establish phone RAM.

Editor testing only; no APK, signing changes or device/thermal claim. Restore progress and unrelated Editor state, keep Snow active as the intentional change, stop Play, and finish with the new-error check.

## 9. Required reports and completion gate

Write under docs/SantaSnowTheme/:
- IMPLEMENTATION_REPORT.md: actual changed assets/assignments, tools, scope and remaining differences.
- ORIGINAL_TO_SNOW.csv: original/new texture and material GUIDs/paths plus affected consumers.
- SOURCE_INTEGRITY.json: original source/metas/material hash preservation against fresh local state.
- BACKUP_AND_RESTORE.md: durable backup path/hash and tested restoration steps.
- VISUAL_ACCEPTANCE.csv: every checklist ID with PASS, FAIL, BLOCKED or justified NOT_APPLICABLE, and exact real evidence paths.
- VISUAL_COMPARISON.md: approved reference beside real before/after and per-route captures.
- PERFORMANCE_SANITY.csv: collection context and before/after resource/render observations.
- TEST_RESULTS.md: actual Editor checks, console results, restored state and limitations.

Include the approved PNG and its hash in the review evidence, subject to existing repo/LFS policy. Keep captures compact. Do not include private saves, credentials or a multi-gigabyte backup archive in Git.

The work is complete only when active generated chunks and all routes show the approved Snow treatment, originals remain preserved, restore/reapply works, visual checks pass, runtime checks pass and the delivered commit contains the evidence. Any core missing texture, unmatched atlas, inaccessible tool or unresolved visual criterion must remain explicit. Commit real partial work if blocked, but label it INCOMPLETE and explain the exact missing item instead of claiming success.

## 10. Commit and push

Review the diff and stage only intended Snow assets/metas, assignment/tool changes and reports. Follow existing Git LFS policy. Preserve unrelated local modifications; do not force-push, reset history or create an empty commit.

Commit and push through the established authorized remote/branch arrangement. Verify that the full commit is reachable from the remote branch.

Return repository URL, branch, full 40-character commit SHA, GitHub commit link, verified push status, concise implementation/test summary, report paths, representative real after captures and all unresolved differences. The owner will provide that exact commit to ChatGPT for review.
