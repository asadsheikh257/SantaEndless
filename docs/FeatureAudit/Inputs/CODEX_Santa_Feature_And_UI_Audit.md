# Codex task: complete feature and functionality audit before the new UI

Repository: https://github.com/asadsheikh257/SantaEndless
Last reviewed revision: 3531b02a41a0e5683da4e5fb0bbeb0da2aa20def
Purpose: discover what this actual game kit supports, how its systems work and exactly what the future Santa UI must expose. Return the evidence-backed inventory to ChatGPT for review before any new UI is designed or implemented.

## 1. Scope and preservation

This is a read-only game audit. You may write reports and compact audit tools/evidence under docs/FeatureAudit. Do not implement/redesign UI, add features, fix gameplay bugs, change assets/settings, remove SDKs or restructure scenes. The audit should describe the existing game, including incomplete and inaccessible functionality.

Read current AGENTS.md, check HEAD/branch/worktree and locate the correct connected Unity Editor through the existing CLI/plugin. Preserve newer commits and local work; never reset to the reviewed revision. Record both the audited starting SHA and the eventual report commit SHA.

Protect the current Snow theme, original-theme backup/restore, Santa model/rig/animations, gameplay, current material instancing, lighting, UI and SDK behavior. Preserve any dirty scene and unrelated local edits. Save a Console cursor and make a fresh private recovery snapshot of state that Play Mode may modify, including progress/preferences and native scene/Editor state. Do not publish private user progress, credentials, IDs or save values. Report configured defaults/rules instead.

Use supported Editor APIs for scene/prefab/UI inspection; do not hand-edit native serialized assets. Keep audit helpers outside release Assets/runtime code. If Unity imports or Play Mode change unrelated files, restore only task-induced changes using the fresh baseline and current-hash checks. Never clear the user's Console.

Editor-only verification; no APK/device tests, engine/package upgrades or pipeline conversion. If a tool or compiler problem blocks Play, finish available source/asset inspection and label the affected verification as blocked. Do not silently turn the audit into a repair task.

## 2. Discover the whole kit

Inventory first-party source, serialized configuration, active/disabled scene objects, build scenes, Resources/prefab loading, data assets, external integration boundaries and documentation. Trace actual startup and runtime behavior rather than relying on filenames or old reports.

SCRIPT_ENTRY_POINTS.txt lists 55 verified first-party source candidates as a useful starting point, not a complete feature list. Search all relevant Assets/source/data and runtime-created objects for anything the starting list misses. Third-party package presence or a menu illustration does not prove a working game feature.

Distinguish:
- The player's normal route from bootstrap/main menu.
- Other supported modes/levels reached through normal navigation.
- Implemented options disabled by configuration.
- Unwired, unreachable or partially implemented behavior.
- Legacy demo scenes and editor-only utilities.
- Stub/placeholder callbacks and external-service dependencies.
- Features not found after a documented search.
- Previously approved UI concepts that have no current backend.

The earlier main/character/shop/settings/upgrades/daily-reward/gameplay/pause/fail/complete/exit/loading concepts are design history. Do not assume their backend or panels exist because they were approved as images. Likewise, the proposed Loading/Main/Game three-scene architecture must not be treated as the current scene structure or implemented in this task.

## 3. Feature coverage checklist

Inspect every applicable area below and extend the inventory for discoveries. These are questions to investigate, not assertions that every feature exists.

Gameplay and controls:
- Run/start/Ready, swipe/keyboard/touch bindings, lane movement, jump/double jump, slide/roll, input gating and control settings.
- Collision categories, stumble/catch, chaser presentation, failure/death, pause/resume, restart, revive/continue, quit/back and app pause/resume behavior.
- Speed/difficulty progression, caps, distance/score/coin accounting, best-score presentation and relevant edge cases.

Modes, levels and world:
- Endless, NoEnemy and all actual level variants; differences in mechanics, goals, entry routes and rewards.
- Native one/two/three-star or completion rules where present; progression/unlock rules, level selection, next-level/end-of-content behavior and persistence.
- Pattern generation, recycling, obstacle/pickup types, special routes, curved rendering and configurable gameplay options.
- Original/Snow environments and restoration tooling; classify Editor-only theme operations separately from player-facing features.

Characters, equipment and power-ups:
- Actual selectable roster versus enemies/props; current Santa replacement, selection/unlock/ownership and preview behavior.
- All board/equipment variants, counts/consumption, activation, duration, exit, cooldowns and whether differences are cosmetic or functional.
- Every implemented pickup/booster type, including any magnet, shield, multiplier, jump equipment, bike, jetpack or equivalent.
- Stacking/replacement/expiry rules, upgrade levels/caps, global versus character-specific effects and required HUD feedback.

Economy, shop and rewards:
- Every actual currency, stored-life/revive-credit counter, per-run counter, inventory and authoritative data field.
- How coins/rewards are earned, banked, spent, saved, restored and displayed.
- Character/board purchases, upgrades, consumables, prices/formulas, affordability, lock/owned/equipped/maxed states and failure messages.
- Reward windows, daily/calendar/streak/timer logic, free rewards, ad-based rewards or life top-ups where actually implemented.
- Any IAP, remove-ads, premium, bundles or store hooks: distinguish complete integration, source-only support, disabled configuration and stubs.

UI and user-facing systems:
- All current panels/popups/HUDs and interactive controls, including hidden/inactive and runtime-created ones.
- Settings, music, SFX, vibration, tutorials/help, exit confirmation, loading/progress/fade transitions and notifications/toasts.
- Best score, win/fail/complete and revive offer as distinct states where the code treats them separately.
- Plus buttons, links, rate/share/more-games, credits, language/localization/accessibility and any actual account/social functionality.
- Achievements, leaderboards, missions or daily objectives only if actual implementation/wiring is found.

Persistence and integration:
- Save keys/types/defaults, ownership/selection/upgrade/progression persistence, migrations, reset paths and missing-data behavior.
- Audio management, haptic calls, animation/FX feedback and platform-dependent behavior relevant to controls/UI.
- Ads/reward callbacks and success/failure/cancel/unavailable paths, analytics or other active services and their UI consequences.
- Inspector-configurable options and developer/editor-only controls in a separate appendix.

Specific semantic checks:
Do not infer meaning from artwork. Determine whether the heart counter is health, energy or stored revive credits; whether the rocket-looking button actually consumes a board; whether a gift/reward window is truly daily; and what each currency plus button actually calls. Use source and runtime wiring to settle these meanings.

## 4. Trace every feature end to end

Assign stable IDs such as FEAT-001. For each feature record:
- Exact name, category and player purpose.
- Implementation presence, reachability/configuration and verification status as separate fields.
- Trigger/input/entry point, prerequisites and unlock conditions.
- Authoritative owner/class/data fields, configuration source, callback/event path and source file/method/line evidence.
- Rules, limits, timers, prices, rewards and thresholds from current configuration/code. Clearly distinguish configured values from formulas or inspector defaults.
- State transitions, success, failure, cancel, insufficient currency, unavailable service and boundary/maxed cases where applicable.
- Persistence keys/types/defaults and when values are committed.
- Current UI panel/control, displayed values and live update source.
- What new UI must show or invoke to preserve the behavior.
- Actual verification performed, evidence path, limitations and known problems.

Use evidence at the correct level. A source method establishes implementation; a wired active object establishes configuration; an observed normal input/callback establishes that particular Editor path. Do not equate one with all three.

For missing features, name the searched source/configuration areas. Use NOT_FOUND with stated coverage rather than pretending imported packages or old design documents supply working functionality.

## 5. Audit all panels and controls for the future UI

Create a complete current panel register and action map. Inspect serialized persistent UnityEvents and runtime AddListener/EventTrigger/input registration; a persistent OnClick scan alone is incomplete. Include buttons, toggles, sliders, dropdowns, scroll selections and input/gesture actions with user-facing consequences.

For every control record scene/prefab, hierarchy or runtime creator, component, callback target/method, gates, data effects, next panel/state and associated feature IDs. Identify missing callbacks, duplicate listeners, misleading icons/labels, dead ends, hidden panels and controls with no backend. Do not repair them.

Document actual forward/back/modal navigation and which gameplay operations pause or continue underneath. Identify shared panels, currency widgets and settings used in more than one context.

Prepare a functional UI requirements map, not visual designs. For each real feature specify the necessary screen/control, labels/data, selected/locked/owned/affordable/maxed/disabled/error states and update triggers. An example UI category list is Home, Loading, Characters, Equipment, Shop, Upgrades, Rewards, Settings, Gameplay HUD, Pause, Revive, Fail, Complete/Win, Best Score, Help and Exit. Include a category only as an existing requirement or an explicitly labelled proposal; do not invent a working backend for it.

Respect the established portrait layout and approximately 90-pixel top reservation in future planning. Do not implement layout, create sprites, regenerate art or reorganize Canvases now.

## 6. Validate responsibly in the Editor

Verify representative reachable feature flows and materially different branches using actual configured controls. Confirm game time/frame count advance. Inspect current startup, shop/selection/settings/rewards, gameplay/power-ups, pause/failure/revive/restart and distinct mode/level paths where present.

Use a private reversible test profile or isolated fixture for paid/unlocked/maxed/default states, preserving the owner's exact progress. Label forced fixture states separately from natural gameplay. Never claim a forced goal/score is a real completion. Do not grind long progression merely to catalogue a threshold: source-verify it and mark the unexercised branch accordingly.

Do not make real-money purchases, spend real entitlement balances, intentionally serve live ads, sign into third-party accounts or send test service events just to prove a feature. Inspect source and existing Editor test mechanisms; mark real-service/device behavior unverified. A vibration toggle can be source-wired and saved without physical phone vibration being verified.

Capture compact real evidence for important states and unresolved issues; do not generate an enormous video archive. Reports must distinguish observed behavior, source-only conclusions and inference. Existing historical evidence is supporting context, not a fresh test result.

Record bugs and inconsistencies, including the previously noted revive-cap concern if still present. Do not fix them or change production behavior during this audit.

Restore preferences/progress, dirty scene/native state and unrelated Editor settings; stop Play and inspect errors since the saved cursor. Verify Assets, Packages and ProjectSettings are unchanged against the fresh local baseline. Document unavoidable limitations honestly.

## 7. Required deliverables

Write these under docs/FeatureAudit, using REPORT_SCHEMAS.md for consistent identifiers/columns:

1. README.md — short executive summary, audited SHA/environment, feature counts by status, real player journey, key gaps and exact links to the detailed reports.
2. FEATURE_REGISTER.csv — every discovered gameplay/product feature with implementation, reachability, rules, source/UI/data ownership and verification.
3. FEATURE_DETAILS.md — concise end-to-end explanations grouped by feature ID, covering mechanics, timers, upgrades, economy, state changes and boundaries.
4. CURRENT_UI_PANELS.csv and UI_ACTION_MAP.csv — all panels and actual control/callback bindings, including inactive/runtime-created controls.
5. UI_FEATURE_REQUIREMENTS.md — screen/state/data/action requirements for the new UI, linked to feature IDs. Separate existing backend support from proposed additions.
6. SCENE_AND_STATE_FLOW.md — actual startup, mode/level navigation, UI/game states and back/modal behavior. Use compact Mermaid graphs or tables where helpful.
7. ECONOMY_AND_SAVES.md — currencies/counter meanings, costs/rewards/formulas, ownership/upgrades, save keys/types/defaults and migration/reset behavior. Exclude the owner's private balances.
8. VALIDATION_RESULTS.md — actual Editor checks, failed/unverified branches, compact evidence and restoration/integrity results.
9. GAPS_AND_DECISIONS.md — blockers, dead UI, missing backends, bugs and concrete decisions for ChatGPT/owner review. Keep recommendations separate from implemented facts.
10. AUDIT_COVERAGE.md — inspected source/configuration/scene/prefab/service areas and any exclusions or inaccessible content, so completeness can be assessed.

Include audit helper source under docs if needed, outside the release game. Do not leave production instrumentation or test objects.

## 8. Completion and Git delivery

Finish the audit and UI requirements reports, then stop. Do not build the new UI, add advertised missing features, implement the three-scene plan or apply bug fixes. We will review the findings and choose the next UI work.

Review the diff. Commit and push only the real audit reports/tools/evidence using the existing authorized branch/remote. The owner requires every task's requested tracked reports to be committed and pushed. No empty commit, force push, history rewrite or staging of unrelated game changes.

Verify the report commit is reachable from the remote branch. Return:
- Audited starting SHA, report branch, full report commit SHA and GitHub commit link.
- Links to README, FEATURE_REGISTER and UI_FEATURE_REQUIREMENTS.
- Concise list of confirmed working systems, partial/disabled systems and unresolved blockers.
- Editor checks actually run, important unverified service/device behavior and confirmation that game files/progress were preserved.

ChatGPT will review that exact revision before the new UI work proceeds.
