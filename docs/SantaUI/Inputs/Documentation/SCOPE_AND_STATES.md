# Existing-kit UI scope and data states

The user's latest atlas authorization approves proceeding with the Santa UI artwork/handoff. Earlier Sheru identity, Daily Rewards, vibration, new coin packs, Rewards shortcuts, Home coin-plus and startup/plugin plans are superseded. Do not use old screenshots as authoritative product data. Main/Home, Loading and Characters approved references are included; remaining panels use the approved shared controls with this existing-feature mapping.

Data audit: SantaEndless at 53bcd716fdaecc0b7974a7067c4e135e466d88b7. This is a pinned reference, not a claim that the remote HEAD is still identical. Compare the executing checkout and preserve subsequent changes. Native shop data and exact image paths are included as compact extracted metadata; the repository remains the source of truth.

| Area | Required existing behavior |
| --- | --- |
| Characters | Santa 0; Sofia 1; Maria 2; Brad 3; Ross 4; Mark 5; Karen 6; Peter 7. Keep actual models, portraits, IDs, prices and ownership. Santa/Sofia zero-price rows still use actual ownership/claim state. |
| Boards | Keep all ten current cosmetic rows and original IDs. Cosmetic ownership and board-use consumables are different data. |
| Shop | 1 board use for 2,000 coins; 3 Life for 2,000; native free-Life row grants 1 at zero price through existing eligibility. Bind live quantities/costs; do not invent coin packs. Existing cash offers require actual store readiness/localized metadata; do not show catalog numeric fields as cash prices. |
| Settings | Existing Music/SFX only, two persisted controls. Same shared prefab in Main and Game. Closing from a paused context returns to Pause without resuming. |
| Upgrades | Sprint, Special/Jetpack, Multiply, Magnet, Shield for the selected character. Show authoritative current bonus/cap/next cost. Multiply is strength, not seconds. Never assume five upgrade levels. |
| Modes | Infinity, NoEnemy, Levels. Labels may read Endless, No Chaser, Levels without changing the underlying modes. |
| Levels | Three real configurations/targets/locks/ratings. Next is unavailable after the last level. |
| HUD | Run distance, run coins, bank balance where already relevant, saved Life distinct from in-run health, board uses, six actual effects: magnet, double jump, multiplier, shield, sprint, jetpack. Finite targets and stars only in finite mode. |
| Pause/results | Preserve Resume, Restart, Home, Settings, paused Hero/Upgrades, actual revive eligibility/cost and results. Revive and purchases call their authoritative transaction once. No app-quit feature is introduced. |
| Feedback | Existing new-record/near-best and transaction/reward receipts may use shared feedback styling. Ads/rewarded offers remain hidden or unavailable while the provider is disabled. No SDK is enabled or added. |

Browsing a locked character/board must not select it, deduct currency or launch gameplay. Already-selected state is not another buy button. A paid row with no ready store service is browseable but purchase-unavailable. An insufficient-funds state must explain why the original purchase cannot run, without opening an invented coin store.

Known gameplay findings from the earlier audit (revive speed/Life cache, coin banking on failure, pause effect timing, stale best, upgrade step/cap/defaults, strict star boundaries and Next bounds) are separate from drawing the UI. Read current fixes first. Bind authoritative data and report any unresolved behavior with reproduction evidence. Do not silently rebalance upgrades, change Life policy, unlock content, modify saves or disguise a defect by writing a fabricated displayed value.

Native implementation must use saved editable uGUI/TMP objects. Screenshots, offline proofs and generated art do not establish native behavior, text fit, scene wiring or performance. Relevant Editor checks appear in the full prompt; Android device performance remains outside this asset-production verification.

Sources:

- https://github.com/asadsheikh257/SantaEndless/blob/53bcd716fdaecc0b7974a7067c4e135e466d88b7/docs/FeatureAudit/SHOP_CATALOG.csv
- https://github.com/asadsheikh257/SantaEndless/blob/53bcd716fdaecc0b7974a7067c4e135e466d88b7/docs/FeatureAudit/Evidence/NativeAssets/Scene_005.json
- https://github.com/asadsheikh257/SantaEndless/blob/53bcd716fdaecc0b7974a7067c4e135e466d88b7/docs/FeatureAudit/GAPS_AND_DECISIONS.md
