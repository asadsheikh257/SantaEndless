# Santa Endless Runner — feature and UI audit

Read-only audit of **`3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`**, existing [SantaEndless repository](https://github.com/asadsheikh257/SantaEndless), branch **main**, on **14 December 2026 (Asia/Karachi)**. Unity6000.6.12f1 / Pipeline1.0.1, Windows Editor, native720x1280 portrait evidence. Preserved owner instancing edits and the unsaved Infinity scene are included in the observation baseline. This delivery changes only reports/tools/evidence under `docs/FeatureAudit`.

The current game has a build-index-zero mode/demo selector, three titles and five gameplay scenes. It includes manual-start Infinity, auto-start NoEnemy, three level variants, eight retained character slots (Santa at0), ten board appearances, board-use inventory, six pickup/equipment types, five character upgrades, a coin wallet, saved lives, local best/level progress, virtual shop and volume settings. Rewarded ads/banners/interstitials are disabled by current scene flags. IAP code/configuration exists but external fulfillment is unverified. Concepts such as daily gifts, gems, missions, leaderboards and accounts have no first-party player backend found.

**Inventory:**70 feature records —53 IMPLEMENTED,4 PARTIAL,1 STUB,12 NOT_FOUND. Verification is separate:31 representative EDITOR_VERIFIED,37 SOURCE_ONLY,2 FAILED consistency/cap findings. Reachability includes46 player-reachable records,6 disabled/service-dependent,2 other service-dependent,1 unwired/service-dependent,1 legacy/unwired/demo,2 Editor-only and12 unwired/not-found. These are feature records, not a promise every branch was exercised.

The UI tables contain724 exact panel/container/blueprint rows and564 control/event/input records, including inactive/unbuilt content and runtime variants; they do **not** mean724 reachable screens. All111 first-party C# files,15 scenes and145 prefab paths were accounted for;93 functional/control prefabs were natively inspected. Catalogs distinguish the three current title configurations from unused blueprints and imported art.

**Editor checks:**23 representative diagnostics recorded observations successfully;1 extra alternate-character/board-selection input check is BLOCKED because the audit did not stabilize its intended active tab. Ready wait/start, movement, pause/resume, board use, title settings, a Sprint upgrade, free/paid virtual consumables, failure/record/revive with a physical obstacle fixture, restart twice, result exit and short runs on all five routes were covered. Service isolation, initial helper failures, method/unlock/state fixtures and exact limitations are explicit. Full production goals, fresh rating/unlock acceptance, alternate models, phone behavior/performance, real purchases and live ads were not passed or claimed.

**Findings for UI design:**saved Life is charged on loss and again on revive; the HUD life cache stays stale after revive. An explicit over-cap counter fixture reproduced revive speed300 vs configured cap18. A new record4 was followed by GameOver displaying cached best0. Upgrade code typically adds4 and doubles price; the multiplier “Time” upgrade changes multiplier strength. Effects continue during pause while distance freezes. Goal/star/rating boundaries, pattern-selector configuration risks, ad/IAP failure recovery and missing-backend decisions are documented without fixes.

**Preservation passed:**all29 original typed/raw save values restored,91 temporary keys removed; original dirty-scene private copies byte-identical;181 material states and121 enabled instancing flags preserved; all1,968 Assets/Packages/ProjectSettings files byte-identical with no additions/removals; original UserSettings and pre-existing dirty-status entries retained. Play stopped. Zero new Console errors, no compilation failure, no game/art/UI/settings/SDK/package change, no APK. Native serialization/SDK-generated side effects were restored using fresh backups and guarded Editor operations.

## Review entry points

- [FEATURE_REGISTER.csv](FEATURE_REGISTER.csv) — implementation/reachability/verification, exact ownership/rules, UI links and limits.
- [UI_FEATURE_REQUIREMENTS.md](UI_FEATURE_REQUIREMENTS.md) — functional screen/state/data/action requirements; unsupported proposals separate.
- [FEATURE_DETAILS.md](FEATURE_DETAILS.md) — end-to-end traces with pinned source references.
- [CURRENT_UI_PANELS.csv](CURRENT_UI_PANELS.csv) and [UI_ACTION_MAP.csv](UI_ACTION_MAP.csv) — exact hierarchies, persistent call order/arguments and observed runtime delegates.
- [SCENE_AND_STATE_FLOW.md](SCENE_AND_STATE_FLOW.md), [ECONOMY_AND_SAVES.md](ECONOMY_AND_SAVES.md), [SAVE_KEY_REGISTER.csv](SAVE_KEY_REGISTER.csv).
- [VALIDATION_RESULTS.md](VALIDATION_RESULTS.md) — actual inputs/fixtures/results/evidence/restoration and unrun areas.
- [GAPS_AND_DECISIONS.md](GAPS_AND_DECISIONS.md) — reproduced observations, source concerns, disabled/unwired content and missing backends.
- [AUDIT_COVERAGE.md](AUDIT_COVERAGE.md), [SCENE_REGISTER.csv](SCENE_REGISTER.csv), [CONFIGURATION_CATALOG.csv](CONFIGURATION_CATALOG.csv), [SHOP_CATALOG.csv](SHOP_CATALOG.csv), [ROSTER_AND_UPGRADES.csv](ROSTER_AND_UPGRADES.csv), [PICKUP_CATALOG.csv](PICKUP_CATALOG.csv).

The `Inputs` folder preserves the supplied audit package documents. They were interpreted within the explicit read-only user request; no implementation permission was inferred from earlier tasks or concept art. `Tools` contains only outside-Assets source/Editor diagnostics. Private state/registry/scene backups are excluded from Git and must not be published; restore tools refer to that specific private session snapshot and are not general reset utilities. Do not rerun runtime tools on owner data without a fresh private snapshot and service guard.

The delivered full commit SHA, GitHub commit link and verified remote reachability are supplied in the final delivery message. The audited source SHA above remains distinct from the audit-report commit.
