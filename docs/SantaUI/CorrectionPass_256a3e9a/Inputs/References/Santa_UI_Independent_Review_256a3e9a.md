# Santa UI independent review

Reviewed revision: **256a3e9a61a5a202b35bc9a768897a57c4a38917**. Repository: [SantaEndless](https://github.com/asadsheikh257/SantaEndless/commit/256a3e9a61a5a202b35bc9a768897a57c4a38917). The connected GitHub account confirms this revision was the remote `main` tip during review. Parent: `53bcd716fdaecc0b7974a7067c4e135e466d88b7`.

**Verdict: retain this implementation, but complete a focused correction and validation pass before final UI or mobile-performance approval.** The scene/atlas foundation is present. The Settings slider rendering, menu preview presentation and visual-evidence capture need correction. The transition rollback also has a specific owner-restoration gap after partial destination initialization.

This is a read-only source/artifact review, dated 14 December 2026. I inspected the committed reports/registers, runtime source, relevant authoring/test source, raw measurements and selected native images. I did not execute this project in Unity, rerun its tests, compile native assets, build an APK or measure a phone here.

## What is established

| Area | Review result |
| --- | --- |
| Published delivery | Exact revision exists and was reachable as `main` during inspection. |
| Original-input preservation | Independent Git-tree comparison finds 9 modified original files: seven integration scripts and two Editor settings files. No original files were deleted. The original model/rig/animation/material/environment asset blobs are unchanged in this commit. There are 783 added files. |
| Approved art | Independently calculated Git blob hashes for all 51 package sprite PNGs and the two large-art layers. All 53 match the committed destination paths exactly. |
| Native assets | Committed validation records five nonempty V2 atlases, 72 bindings, two static TMP fonts with 99 required glyphs, and exactly two loading prefab assets. Registers identify saved editable panels and callbacks. This is native implementation evidence, beyond the earlier offline PNG atlas package. |
| Scene organization | The authored production flow is LoadingScene → MainScene ↔ GameScene. Five route configurations/resources retain Infinity, NoEnemy and Levels1–3. Source scenes remain recoverable. |
| Loading | Recorded initial minimums 0/8 seconds and secondary minimums 0/6 seconds wait for readiness and elapsed time; normal handoffs record one remaining production scene. Delivered Inspector defaults are 1.5/0.75 seconds. |
| Existing features | Eight roster entries, ten boards, actual virtual offers, conditional paid entries, five upgrade types and Music/SFX are represented. No new Daily Rewards, vibration, coin shop/Home coin-plus or plugin initialization was added. |
| Evidence accounting | The test CSV contains 179 rows: 175 PASS, one UNVERIFIED, one NOT_RUN and two EXCLUDED. These are the submitted test results, not 175 tests rerun by this review. Relative links in the delivery Markdown reports resolve to committed files. |

The submitted final Console snapshot reports no compilation failure and zero current errors. Historical tool/integration failures and compression warnings remain disclosed. None of the findings below requires replacing Santa's model, changing the environment or rebuilding the atlas art.

## Corrections required

### 1. Restore all source-owned global references after a partially initialized destination fails

**Priority: P1. Confirmed source omission; the failure scenario needs an Editor reproduction.**

`SantaGameUI.Restore()` restores the attribute, controller, GUI, pattern, camera, sound and player references. It does not restore `D3EnemyController.instance`, `D3Item.instance` or `D3Building.instance`. Their native scripts assign those statics in `Start`; re-enabling the old components does not rerun `Start`.

If a destination world has begun initialization and then fails readiness, its components can replace these references. `SantaFlow` unloads that destination and restores the source, leaving the omitted references pointing to destroyed destination objects. The resumed run can therefore lose valid chaser/item/building authorities. Those references are used by collision/chaser and reset/revive paths. The submitted missing-resource fallback succeeds before world instantiation and does not establish this later rollback case.

Capture the exact source owners before overlap and restore every applicable owner on failure, after disposing the partial destination. Do not choose an arbitrary first pooled item/building with FindAnyObjectByType. Verify that cleanup only clears references belonging to the discarded world. Test a failure injected after destination owners have registered and before Ready, then resume, collide, revive and retry the original run.

Sources: [restore implementation](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/Assets/SantaUI/Runtime/SantaGameUI.cs#L106-L120), [failure handling](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/Assets/SantaUI/Runtime/SantaFlow.cs#L131-L147), [enemy owner assignment](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3EnemyController.cs#L71-L75).

### 2. Fix the Settings sliders and finish the agreed bar slicing

**Priority: P2. Visible in the supplied native Settings capture.**

The gold Music/SFX fill is much taller than the thin teal track, forming a large block behind each knob. It is not the slim shared slider treatment. A text-overflow/top-reservation check will not detect this image-geometry error.

Give the track and fill a consistent bounded-height area, keep the handle centered, and ensure the Slider's driven fill anchors cannot stretch the fill through the full outer control height. Reuse the existing sprites. Check 0%, intermediate values and 100% at all three sizes and from both callers.

Loading, upgrade and effect authoring also uses `Image.Type.Filled` plus `fillAmount`, rather than the requested sliced fill-width treatment. Complete that agreement with a shared sliced fill component/rect so rounded caps and borders retain their proportions. Preserve the existing numeric progress and upgrade logic.

Sources: [native Settings image](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Evidence/Screenshots/Layout_720_SettingsPanel.png), [slider authoring](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Tools/AuthorUI.cs#L135-L148), [bar authoring](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Tools/AuthorUI.cs#L157-L179).

### 3. Correct the visual-capture harness before accepting the 31-layout claim

**Priority: P1 for validation confidence; this does not prove those panels fail at runtime.**

At each tested width, four differently named gameplay captures contain exactly the same image:

| Width | Files sharing one Git blob | Shared blob SHA |
| --- | --- | --- |
| 720 | HUD, Pause, GameSettings, GameUpgrades | `917ac27e0ca7d68b6b4e598e66a2e9fdb6cdcb5b` |
| 768 | HUD, Pause, GameSettings, GameUpgrades | `c725629ae7fbab8b9bfada153be7ba590df39282` |
| 1080 | HUD, Pause, GameSettings, GameUpgrades | `a7a77f1d201cdbc4b0a322046403037c3bf5fb71` |

The 720 image I opened is the HUD, including in files labelled Pause/Settings/Upgrades. Their geometry JSONs contain different panel text, so the measurements and images are not equivalent evidence. `GameLayouts.Run()` switches these panels and calls capture repeatedly without waiting for another rendered frame. That explains the stale capture as an inference from the code and image hashes.

Wait for the expected panel and a completed render before every capture. Record CurrentPanel, frame number, dimensions and image hash together. Recapture the affected states. In addition, `FullChecks.Layout()` currently records PASS when only the top-reservation violations array is empty; the overflow array is included in details but is not part of the pass condition. Make overflow, expected active-panel state, visible primary controls and geometry assertions actually fail the test.

Sources: [capture sequence](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Tools/GameLayouts.cs), [layout assertions](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Tools/FullChecks.cs#L16-L23), [image labelled Pause](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Evidence/Screenshots/Layout_720_Pause.png).

### 4. Improve the existing menu character preview presentation

**Priority: P2 visual correction; no new rig defect is established.**

The native Home/Characters images show a pale, low-contrast Santa in a running/leaning pose, appearing suspended above the street. This is visibly less polished than the approved standing presentation. The model input itself is unchanged, so this is not grounds to remake or decimate it.

Inspect preview-only lighting/layers, shader lighting inputs, camera/framing, floor alignment and the current native preview animation state. Prefer an appropriate already-supported preview/idle pose if available. Keep the actual selected kit character, model, rig and gameplay clips, one visible preview, no expensive world-wide lighting/shadow changes and no continuously active hidden previews. Confirm the result visually for Santa and at least one other existing character.

Sources: [Home](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Evidence/Screenshots/Layout_720_HomePanel.png), [Characters](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Evidence/Screenshots/Layout_720_CharacterSelectionPanel.png). Lighting/pose causes require inspection in the executing Editor; they are not a measured GPU diagnosis here.

## Performance assessment

The raw committed counters agree with the profiling report:

| Editor sample | Draws before → after | SetPass before → after | GC bytes/frame before → after | Texture counter MiB before → after |
| --- | --- | --- | --- | --- |
| Home | 17 → 9 | 4 → 8 | 8,745 → 61,325 | 295.87 → 349.09 |
| Infinity Ready | 101 → 92 | 77 → 78 | 43,325 → 51,665 | 426.85 → 449.16 |

The final Ready frame reports **517,264 triangles**. Its native Frame Debugger contains 96 events with all 96 event-detail reads populated; five late events use UI/TMP shaders, while 75 events use the existing curved-surface shader. The UI reduced draw submissions, but the world geometry cost is essentially unchanged. This is Ready-state evidence, not a worst-case running/coins/shadows/effects capture.

The higher Editor GC and texture counters warrant investigation. They do not identify an allocation source or prove a runtime memory leak: these are full Editor-inclusive samples, with caching, harness activity, different Home presentation and scene order. No script allocation call-stack capture or clean Player memory release measurement is supplied. Do not claim the new UI caused all of that increase, or that fewer draws alone make the game ready for midrange phones.

The next performance check should use consistent frame pacing and comparable warm states, isolate runtime script/TMP/input allocations, capture allocation call stacks, and compare running states as well as Ready. Check frame-time percentiles and scene-transition spikes. Verify runtime dependency/preview release separately from Editor caches. Optimize measured causes without reducing the approved art/model detail or changing gameplay. A device conclusion still requires a later explicitly authorized phone/build pass.

Source: [profiling report](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/PROFILING.md), [final Ready raw counters](https://github.com/asadsheikh257/SantaEndless/blob/256a3e9a61a5a202b35bc9a768897a57c4a38917/docs/SantaUI/Evidence/PROFILE_after_ready.json).

## Remaining validation and existing gameplay findings

- Run the explicitly untested cold-loader failure/Retry path. Also test a genuinely fresh isolated progress profile; the submitted fixture seeds upgrade defaults and does not exercise the kit's Editor-only first-load SaveAssets/Refresh branch. Preserve and restore the owner's saves.
- Keep the disclosed menu-atlas GPU-release result UNVERIFIED. Runtime dependency/hidden-preview cleanup has evidence, but Editor texture-cache retention does not establish complete GPU unloading.
- The original over-cap revive speed assignment, Life policy/cache concerns, double upgrade increments/cap/default behavior, strict star boundaries/rating overwrite and effect clocks under Pause remain follow-up gameplay work. The current source confirms several of these remain. They are separate existing findings, not regressions to attribute to the atlas files. Do not silently rebalance them in a presentation correction pass.
- The reported finite runs and Next checks are useful, including genuine Level 2/3 completion, but some use a 4× Editor clock and isolated replenished Life. They do not measure normal-speed mobile performance or establish gameplay balance.

Recommended next delivery: correct the four items above, recapture truthful panel evidence, close the fresh-profile/cold-failure gaps, and provide runtime-attributed Editor profiling. Keep Santa, source art, native catalog, gameplay/economy policy and plugins unchanged except for necessary scoped UI/transition corrections. Commit and push that implementation pass with revised reports and its full hash. This review made no repository changes and requires no empty commit.
