# Gaps and decisions

Audit-only findings at `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`. **No game, UI, art, economy, settings or SDK fix was applied.** Source references and configured consumers are in FEATURE_DETAILS.md and the catalogs. A passing diagnostic is not a declaration that the behavior is correct.

## Reproduced observations requiring a product/backend decision

| Finding | Evidence | Consequence for future UI |
| --- | --- | --- |
| Loss and revive both spend saved Life; cached HUD count remains stale after revive | TEST-010: isolated 5 -> 4 -> 3 persisted, cache stayed 4; physical obstacle trigger + native Save Me; `RUNTIME_FOLLOWUP_RESULTS.json` | Heart and SAVE ME semantics must be resolved before promising a price/remaining count. No coin revive was found despite method name. |
| Revive over-cap branch assigns speed 300 vs configured cap18 | TEST-021 direct existing Revival with explicit countAddSpeed=23; source D3GameAttribute.Revival | Existing speed restoration fault. Diagnostic fixture reproduced branch, not a natural max-speed run. |
| Effect timer keeps counting while paused | TEST-019 magnet 1.484 -> 0.483 across one paused game second; distance unchanged | Do not promise frozen powerups. Other effect timers have the same source absence of pause gating, not separate runtime tests. |
| Upgrade increases 0 -> 4 and doubles price | TEST-003 native Sprint buy: price200 ->400, 200 debit | Confirm desired increment and cap behavior before new UI wording; current code executes two increments. Other four paths inspected, not purchased. |
| GameOver uses the old cached best after a new record | TEST-023 native screenshots: record panel Best Distance4, subsequent GameOver Best Distance0; source NoWinGame reads attributes.BestScore initialized at run start | Result fields need correct saved-best refresh ownership. No UI/data fix applied. |
| Existing scene startup can contact SDKs even with ads apparently off | Source D3ADSManager.Start/InitializeAds; D3ShopCharacter.Start; native title IAP=true | Scene flags do not mean initialization is off. Audit guard prevented starts. No live service verification or permission to change startup was inferred. |
| Natural failure observation timed out after65 s because the run entered special equipment | Initial TEST-010 snapshot distance486, IsSpecial=true, life1; then fixture collision independently verified result/revive | This is a test coverage limit, not evidence failure/revive is unavailable. |

## Source-level concerns (not reproduced as natural-player failures)

- Multiplier upgrade labelled Time adds to multiplier **value**; pickup duration remains unchanged. UI copy needs actual semantics.
- Upgrade cap branches can overshoot some non-multiple caps; buy handlers rely on UI gating rather than cap rechecks. Missing individual upgrade keys under an existing FirstLaunchData=1 use zero defaults.
- Level win eligibility uses >=Q, while star/rating bands use strict comparisons excluding exact Q/2Q/4Q. UpdateData overwrites a higher old rating with a lower positive rating. LoadNewLevel indexes the next row before checking bounds; last-button hiding is the UI guard. No exception was intentionally triggered.
- The Win-state fixture recorded goal478/distance479, row0 rating0 and next-unlocked=true, but it loaded a scene directly after prior level navigation without resetting the persistent manager's CurrentLevel/locks. Those fields do **not** verify a fresh rating or unlock. Only Win panel/banking behavior is accepted from that fixture; progression rules remain source/config verified.
- Initial pattern selection loops until randomItem>1; pattern count<=2 can hang. Production tables currently contain8/9 patterns, so this configuration fault was not invoked. Special-pattern index has no randomized assignment beyond initial0. Equality-based scheduled insertion can skip a threshold at large frame steps; no natural skip reproduced.
- Sprint exit restoration adds speedAdd in a countAddSpeed+1 loop without its own cap. Enemy ResetTime decrements only while count>1, then checks <=0; it can stall around1. Arrest sound checks statusPlay after setting it false. These were source concerns, not independently reproduced catch/exit faults.
- Closing volume settings without accept does not roll back the live AudioSource values; accept writes prefs. Define intended cancel behavior.
- D3GUIManager.Update reactivates InGameGui every loaded frame, after pause/result handlers set it false. Native paused snapshot confirms the HUD remains active underneath the modal. Escape toggles pause/resume directly and is not a context-aware back stack; Hero/other modal input combinations were not independently exercised.
- Ready starts on pointer press without a UI-hit exclusion. Swipe angle logic lacks a pure-vertical dx=0 direction branch. Mouse UI/key controls passed; phone swipes and this exact edge were not exercised.
- Scene existence checks compare build index to0 rather than rejecting -1 and often pass scene names to the path lookup. Configured navigation succeeded; invalid-scene paths were not intentionally loaded.
- FadeIn only waits; FadeOut's while(i>=1) loop exits after one decrement. Close methods commonly deactivate immediately after Disappear. Presentation state is not a central modal stack.
- Virtual spending, reward grants, most level and volume writes do not explicitly flush PlayerPrefs at their transaction boundary. No transactional/cloud save or malformed-JSON recovery layer found. Editor first-character initialization calls SaveAssets/Refresh; audit bypassed it with seeded defaults.
- IAP has source callbacks for pending/failure/deferred/restore but uses developer-configured `$ Price`, not localized storefront metadata. Receipt-validation/platform/debug flags are not consumed in active fulfillment. Character/board rows are consumables, so confirmed-order non-consumable restoration handles only NoADS. Unsupported TypeItem.None consumables can be confirmed without a matching grant. No live transaction/receipt/idempotency claim is made.
- Rewarded show/load failures largely log without guaranteed button/gameplay recovery; completed and skipped branches differ. The reward window AutoClose code assumes gameplay attributes for its close gate. Current flags disable these paths; no live-ad failure was induced.
- GenerateItems instantiates both templates for every catalog row; runtime inspection found many inactive/orphaned clones in addition to the15 named virtual rows. Do not count the48 template/row objects as48 purchasable products. No cleanup optimization was authorized.

## Supported but disabled, unwired, legacy or imported-only

- Title rewarded topups, gameplay random-reward panel, banners and interstitials are disabled by current scene flags. Actual service completion is unverified.
- IAP=true in three titles and SDK code is present; store linkage, prices, real entitlement handling and external callbacks remain service-dependent. The audit used only a local virtual-shop fixture.
- RestorePurchases exists publicly but no player-facing serialized/runtime control calls it. Windows legacy save import is an explicit Editor menu, not a player reset/recovery screen.
- Eight roster indices and ten board appearances remain configured. Santa is current identity; alternate legacy-character input selection was not completed in an extra audit attempt. Their data/listener wiring exists; individual motion/rig testing was outside this read-only feature audit.
- Empty D3TitleScene, D3RunnerShopScene and D3PatternSystemRocket are not separate implemented modes. D3RunnerGame holds Editor/runtime references. D3ControlScene/D3ActionBtn/D3ActionBtnPlay are legacy handlers without active scene consumers found, not an extra shipped shop route.
- Original Karl/Player(1), New Character template, imported SantaClaus scene, four owner recovery scenes, unused volume/URP assets and package modules are not additional gameplay features. Current rendering remains Built-in/Gamma with existing curved shaders.
- Snow Apply/Restore and authoring/repair/reset/import utilities are Editor-only. They were read, not executed to change content.

## Missing backend versus possible future ideas

The documented search found no first-party daily/streak gift schedule, gems/premium wallet, mission/quest/battle-pass progression, achievements, leaderboard submission, player account/cloud save, player language/accessibility/vibration settings, standalone tutorial/help screen, rate/share/more-games/credits actions or application-quit confirmation. `FEATURE_SEARCH.json` includes search scope/hits; matches such as shared/cloud-looking environment content are not service implementations. Earlier approved UI images are concept evidence only.

Those ideas, a coin-store plus, regenerated energy, a runtime snow selector, a universal navigation stack or a restore-purchases button are **not implemented additions**. Decide which are desired, authorize their backends separately, and then define screen states/availability/actions. Preserve the existing portrait top reservation during that later design.

## Explicit unverified areas

No phone/device, APK, platform lifecycle, multitouch, real ads/purchases/sign-in, service telemetry or network failure tests. No production goals were forced to claim gameplay completion; V2/V3 short routes used clearly labelled unlock fixtures. Win panel was an explicit score-state fixture. No full clip/rig acceptance was repeated. Additional alternate-roster/board-selection input attempts timed out because the audit did not stabilize the intended active tab; they are retained as failed audit attempts, not labelled game failures or passed selection coverage.
