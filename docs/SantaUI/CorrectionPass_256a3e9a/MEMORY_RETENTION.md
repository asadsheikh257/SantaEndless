# Live resources and retaining references

Three actual Main→Infinity Ready→Home cycles were sampled before and after, at consistent checkpoints with the same pool/route and 0.5 s settling. Input harness callbacks/buffers were cleared before the final cycle study. No extra unload sweep, `GC.Collect`, Editor restart or lower quality was used.

| Phase | Cycle | State | Scene/native GOs* | Material instances | RTs* | Input refs* | Loaded authoring catalogs* | Runtime menu-art links |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| before | 1 | Game | 11529 | 43 | 27 | 8 | 0 | 0 |
| before | 1 | Home | 678 | 43 | 25 | 8 | 0 | 18 |
| before | 2 | Game | 11529 | 43 | 27 | 8 | 0 | 0 |
| before | 2 | Home | 678 | 43 | 25 | 8 | 0 | 18 |
| before | 3 | Game | 11529 | 43 | 27 | 8 | 0 | 0 |
| before | 3 | Home | 678 | 43 | 25 | 8 | 0 | 18 |
| after | 1 | Game | 11544 | 43 | 27 | 8 | 0 | 0 |
| after | 1 | Home | 688 | 43 | 25 | 8 | 0 | 18 |
| after | 2 | Game | 11544 | 43 | 27 | 8 | 0 | 0 |
| after | 2 | Home | 688 | 43 | 25 | 8 | 0 | 18 |
| after | 3 | Game | 11544 | 43 | 27 | 8 | 0 | 0 |
| after | 3 | Home | 688 | 43 | 25 | 8 | 0 | 18 |

*Native inventory includes Editor-owned scene-view objects/RTs and loaded caches; the per-scene split is in each `.memory.json`. It is not a player-memory measurement. Initial pre-warm Home had more temporary input references; cycles 1–3 are the comparison, not that initial checkpoint.

After warm-up, counts stayed flat across all three cycles. Home increased from 678 to 688 GOs: five upgrade FillAreas, four slider area objects and one preview-only light. Game increased 11529→11544: six effect FillAreas, five upgrade FillAreas and four slider area objects. This is explicit saved hierarchy, not accumulating objects. Material instances stayed 43, Home RTs 25 / Game 27, input references 8.

Every Game checkpoint reports **zero runtime menu/roster/board-art retaining links**, zero loaded `SantaUIAssets` authoring catalogs and zero active menu preview actors. Native scene dependency validation separately rejects authoring catalog or large menu-art dependencies in GameScene. Home owns the catalog rows and 18 actual serialized menu-art links, including `ShopData.ListItemShop[*].Image`; those are expected. Exact static owner identities/scenes are exported at every checkpoint. Owned destruction now clears a stale WorldCurver reference, and a transition ledger releases its strong references after success/failure.

Preview uses the existing shared render texture and shared source materials. It does not create a new material or RT per character/frame. Posed mesh bounds use one temporary baked mesh per newly visible actor, destroyed afterward. Hidden previews are disabled. Three-cycle counts support bounded ownership for these observed flows.

Loaded font/atlas/roster/board texture inventories are retained separately from live runtime serialized links. Editor/import/inspector and ephemeral diagnostic assemblies can retain caches; a global texture/allocated-memory increase is not proof that Game retained the Home catalog. This pass did not obtain a complete managed-heap dominator graph or GPU residency map, so the remaining Editor memory delta is only partially explained. No claim that all cached textures were released, or that phone RAM improved, is made.

See [cycle CSV](MEMORY_CYCLE_COUNTS.csv), `Evidence/before_Cycle*.memory.json`, `Evidence/after_Cycle*.memory.json`, [native dependencies](Evidence/NATIVE_VALIDATION.json), and [profiling limits](PROFILING.md).
