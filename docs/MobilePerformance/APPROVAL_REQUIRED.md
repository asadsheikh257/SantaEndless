# Approval status

**No approval is pending.** The owner approved all three bounded trials in this chat.

| Trial | Decision after verification | Evidence |
|---|---|---|
| Enable instancing on 20 existing curved materials | Reverted to exact original bytes. Fewer draws did not establish a repeatable overall CPU/GPU benefit. | [Final decision](Evidence/FINAL_INSTANCING_DECISION.json) |
| BGM Decompress On Load → Streaming | Retained. Native loaded clip 33,201,857 → 205,133 bytes; actual signal, progression, start/restart and native loop checks pass. Codec, quality, sample rate and WAV unchanged. Phone behavior unverified. | [Experiment](Evidence/AUDIO_STREAMING_EXPERIMENT.json), [playback](Evidence/AUDIO_PLAYBACK_VERIFICATION.json) |
| Fantastic shadow distance 150 → 60 | Retained. Five matched route trials, normal/maximum readability, final gameplay/profiles and memory checks pass. Distant shadows fade sooner and precision changes; SetPass increases in some cases. Resolution, cascades, lights, materials and pipeline stay original. Rollback: native quality setting 150. | [Decision](Evidence/SHADOW_DISTANCE_FINAL_DECISION.json), [native pairs](Evidence/SHADOW_STABLE_PIXEL_COMPARISON.json) |

No texture, mesh/detail, density, effect, physics, package or pipeline tradeoff is included. No Android build/device work was requested or performed.
