# Editor verification

All work used the connected Unity 6000.6.12f1 Editor. No Android build or device test was performed. The complete check artifacts are linked below. Test preferences were isolated from the owner’s starting values and restored with an exact registry comparison.

| Area | Actual result and evidence |
| --- | --- |
| Pure accounting, recovery and timing | 553 assertions passed. [Native validation](NATIVE_VALIDATION.json) |
| Real first use | An unassisted Infinity run ended at 51 m and zero coins. New-best and failure generated one free pending home. Home played it and returned automatically. [Trace](FirstRun.txt), [result](InitialResult.png) |
| Financial callbacks | Controlled native callback totals tested 120 then 400 after revival, later single coins, quarter carry, a live unrelated bank credit, duplicate callbacks and two revivals. [Checks](Checks.jsonl) |
| Retry and abandonment | Rapid Retry retained paid deliveries. Pausing and abandoning a live run did not settle or reserve earnings. [Checks](Checks.jsonl) |
| Finite routes | Levels1, Levels2 and Levels3 loaded and started. Their original failure and win callbacks ran with controlled coin/score values. Finite banking remained unchanged and did not fund gifts. This was not three full natural play-throughs. [Checks](Checks.jsonl) |
| Selected characters and services | Santa and the existing second character were selected and entered gameplay. Shop navigation and a virtual upgrade were tested. No purchase, ad or SDK initialization was added. [Checks](Checks.jsonl) |
| Interrupted deliveries | Before-contact interruption resumed the same home. After confirmation the next home resumed and the earlier lights remained on. A mid-finale interruption resumed the finale once. Returning after completion caused no duplicate. [Checks](Checks.jsonl) |
| Playback controls | Loading Skip, handoff Skip, duplicate Skip, 1×/2× switching mid-knock, rapid speed taps, Run during departure, no lives, muted effects and automatic return passed. [Checks](Checks.jsonl) |
| Load failure and relaunch | Injecting an absent Resource returned Home with the queue retained. A reopened Editor resumed the one pending visit and left it delivered once. [Checks](Checks.jsonl), [relaunch](Relaunch.json) |
| Native bindings | Saved scene reopened and validated. Ten homes, eight resident variants, six gift types, fifty visit shots, one panorama, valid Avatars, no missing scripts, supported stage shaders. [Validation](NATIVE_VALIDATION.json) |
| Every porch | Every handoff and reaction was played in the full take. All fifty visit shot contexts were consumed. [Door table](Doors.csv), [full trace](TenHomes.csv), [video](TenHomes.mp4) |
| UI fit | Sixteen captures cover Street, long labels, large new-best and large fail summaries at 720×1280, 768×1024, 1080×2400 and 480×800. Assertions enforce fit, two-line results, correct state and the 90-unit reservation. [Fit records](Fit.jsonl) |
| Cleanup | Five final round trips, followed by gameplay, released monitored stage materials, textures, sounds, shots and instances. One active camera/listener/input owner remained. [Measurements](Cycles.jsonl) |
| Matched comparison | Feature-disabled and enabled empty-queue Home/Infinity windows used one process, fixed viewport, seed, quality and sample code. [Data](Matched.jsonl), [analysis](MEMORY.md) |
| Owner state | All 33 original save entries match their initial types and raw bytes. No test keys remain. Editor stopped on one clean LoadingScene with original view/layout and mute restored. [Save check](SAVE_RESTORE.json), [Editor state](FINAL_EDITOR_STATE.json) |
| Compilation and Console | Final project compilation succeeded. Final Console contained zero errors and one existing warning. Expected missing-resource injection was logged in an earlier session. [Editor state](FINAL_EDITOR_STATE.json) |

The first ledger test expected an extra life deduction during an immediate re-failure. The observed old kit uses its cached lifeSave value and writes the same revive balance during that sequence. The first failed expectation remains in Checks.jsonl. The later rerun verifies the actual unchanged semantics and separately verifies the bank and gift amounts.

Input automation remains limited. The first keyboard-arrow trial used keys different from the configured D/W/S bindings. Horizontal pointer replay subsequently moved the runner. Near-vertical pointer and queued configured-key trials did not reliably produce jump/roll movement. These attempts are retained in [the initial trial](KitSmoke-Initial.jsonl), [the swipe trial](KitSmoke-SwipeTrial.jsonl) and [the configured-key trial](KitSmoke-KeyboardTrial.jsonl). Board use, native coin pickup callbacks, native magnet activation, pause, paused settings persistence and resume passed in those same runs. A missing active magnet pickup was exercised through the native controller callback and is labelled accordingly. These callback checks do not establish an organic pickup play-through or a complete input regression pass.

[Door clearance](Doors.csv) is the minimum measured distance from the resident’s root capsule proxy to the actual rotating hinge segment. It stayed above 0.197 m. This is a geometric proxy, not a full per-triangle collision guarantee. The final recordings were visually inspected at walk, knock, opening, exchange, reaction, wave, retreat, inter-home travel and finale frames. Small cloth intersections between sampled frames cannot be excluded.

No long-term earning rate is established. The one natural baseline run earned zero coins at 51 m. The full ten-home visual test used isolated ledger settlements totalling 7,000 gross coins, which fund the fixed 1,750 reserved cost. Those fixtures are restored and their guard is removed. Prices and earning rates were not rebalanced.

The pre-existing URP/Built-in magenta rendering remains in normal Home and gameplay. One untracked recovery scene was reserialized during authoring and its initial binary bytes were not recovered. These are explicit limits on the overall acceptance result. [Preservation](PRESERVATION.json)
