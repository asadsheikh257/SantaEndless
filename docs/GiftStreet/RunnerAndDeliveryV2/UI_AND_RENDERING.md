# Saved UI and rendering checks

`MainScene.unity` contains one native Gift Street Home button and one saved progress panel on the existing Canvas. The button reuses the shared teal control, original gold shop-bag sprite, live TMP caption, a separate delivered count and ready badge. The panel has neighborhood selection, lock/unlock state, ready/delivered counts, next cost, exact savings/quarter, shared sliced savings fill and explicit Send/Later. No second Canvas, screenshot-based UI or runtime UI construction was added.

The existing 90 reference-unit reservation is applied once after safe area. [17 native assertions](UI_LAYOUT_CHECKS.json) cover 720×1280, 768×1024, 1080×2400 and 360×640, native full Editor safe area plus a clearly labelled synthetic tight inset case, locked/ready/pending-finale/completed states, one foreground panel, text overflow, viewport/control bounds and sliced-fill width. The first compact count layout overflowed; its native layout was corrected and rerun. [Fresh captures](After/UI/) include actual completed-render frame, panel, size and SHA metadata.

The runtime uses saved `SantaAction` commands and the existing navigation system. Visit Skip/Run/Speed listeners register once and are removed on destruction. Repeated Send is generation-guarded. A missing binding exposes a recoverable saved panel and pauses gift funding; actual ResourceRequest failure retains gifts and offers Retry. Opening progress does not load either 3D street.

`LoadingScene → MainScene ↔ GameScene` remains three saved production scenes with exactly two independent existing loading prefabs. Their original bytes and GUIDs are retained. The native [asset/dependency register](ASSET_AUDIT.json) records the contract; no cold-start gameplay autorun was introduced.

## Actual Editor routes and presentation

[Gameplay regression](REGRESSION.json) runs all five routes beyond 11 metres and into later obstacle content, plus board, magnet, bike, jetpack, double-jump, shield/multiplier, pause/settings/upgrades return, failure/revive, two restarts, menu idle after Settings/Shop/Upgrades and another existing character. Native captures are in [Regression](Regression/). Active material/shader support, one production scene and one listener are asserted on the checked routes/contexts.

[Ten Home cycles](Performance/HomeCycles.json) and [ten mixed street cycles](Performance/GiftCycles.json) return to the intended Home display camera and preview RT camera, one listener, no stage and one scene. During gameplay there is one production output camera. Visit cleanup restores only the preview cameras/lights/listener that were actually suspended.

The six fixed curved shaders, approved enhanced local Santa appearance, snow textures, physics, camera/FOV and equipment assets remain protected. Purple obstacles are original art, so a magenta-pixel threshold alone is not treated as an error-shader diagnosis. [Native Frame Debugger data](Performance/FrameDraws-Infinity-GameplayHUD.json), supported active material checks, direct visual review and [frozen equal-pixel proof](Performance/InstancingNativeAB.json) accompany the rendering claims.

The final preview compatibility correction removes the new animation component's dependency annotation, allowing the kit's existing menu preview teardown. It does not edit the owner's preview-camera script or production camera. All layout/dispatch/gameplay assertions were repeated. [Native contracts](FINAL_NATIVE_CONTRACT.json) check the three saved scene paths, exactly two loaders, saved stage bindings, missing scripts, supported live Home materials, one scene/listener and no surviving stage. [Console results](CONSOLE_VERIFICATION.json) retain the intentional missing-stage recovery test separately.

No new lights, environment replacement, global white/color filter, pipeline migration, SDK/startup initialization or quality cut was used. City-free comparison and both street finales are separate evidence in [city dependencies](CITY_DEPENDENCIES.md). Phone safe areas and phone rendering remain unverified.
