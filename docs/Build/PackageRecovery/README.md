# Package recovery, unused-package cleanup and Android test build

The recovery started from `333dbcf8a869e2bab6ba209b8cbe9aacb2bf72d0` on `codex/santa-ui-scroll-redesign`, with the owner's existing local edits retained. Unity is 6000.6.12f1.

Seven direct Package Manager entries had been deleted. The missing Unity Ads interfaces and Visual Scripting namespace caused ten current C# compilation errors. The native Package Manager first restored every removed entry at its original version so the original failure could be verified and the current project built. The owner then authorized unused-package removal.

| Package | Restored version | Final disposition |
| --- | --- | --- |
| Unity Ads | 4.19.0 | Retained, existing Ads source implements its interfaces |
| AI Inference | 2.6.1 | Removed after usage audit |
| Microsoft GDK | 1.7.1 | Removed after usage audit |
| Microsoft GDK Tools | 1.7.0 | Removed after usage audit |
| Mono.Cecil | 1.11.6 | Retained, required by Pipeline and Collections |
| Newtonsoft JSON | 3.2.2 | Retained, used by production code and tooling |
| Visual Scripting | 1.9.13 | Removed after replacing two Editor convenience calls |

[The initially deleted entries](RemovedPackages.json), [recovered manifest entries](RecoveredPackages.json) and [resolved dependency records](ResolvedPackages.json) record the recovery stage. The manifest and lockfile matched the tracked baseline at that stage. The final package files contain the subsequent authorized cleanup.

## Unused-package audit and corrections

The connected Editor scanned 151 source/assembly-definition files and recursive dependencies of 523 native assets, including scenes, prefabs, controllers, materials and data assets. [Usage evidence](PackageUsageAudit.json) records source hits, actual package-asset dependencies and installed-package dependents. The audit covered imported project content, including disabled and non-production assets. Unimported archives are outside runtime dependency analysis.

Removed 11 direct packages through native Package Manager commands: AI Assistant, AI Inference, AI Navigation, Unity Version Control/Collab, Rider integration, tutorial framework, Microsoft GDK, GDK Tools, Multiplayer Center, Timeline and Visual Scripting. Package Manager also released four dependencies used only by those packages: 2D Sprite Editor, App UI, Editor Coroutines and GDK Discovery. Registered packages decreased from 78 to 63; no retained package versions changed. [Verified package changes](PackageCleanup.json), [native removal operations](PackageCleanupOperations.json), [before inventory](PackagesBeforeCleanup.json), [after inventory](PackagesAfterCleanup.json).

Cinemachine is retained because `GiftStage.cs` uses its Brain and Camera classes and Gift Street assets reference them. Ads and Purchasing remain for the existing integrations. URP, Shader Graph, UGUI/TMP, Input System, Pipeline, JSON, Mono.Cecil and their dependencies remain. Collections requires the Performance Testing package. Visual Studio remains as the standard source-editor integration; the configured source editor was Default, with no Rider selection. Built-in engine modules remain. No service was enabled or initialized as part of this task.

Four kit files imported `Unity.VisualScripting`. Two actual extension-method uses existed in `D3GameEditor.cs`, where drag-and-drop values have type `UnityEngine.Object`. Both now use a local standard Unity component lookup supporting GameObject and Component inputs and ignoring unrelated objects. The four imports were removed. [Compiler findings](CleanupCompileFindings.txt) document the extension dependency. The two `AnimatorStateMachine` source hits in the audit belong to Unity's Animator API and are unrelated to Visual Scripting.

Changed implementation paths:

- `Packages/manifest.json` and `Packages/packages-lock.json`, resolved by Unity Package Manager.
- `Assets/3D Runner Engine/Scripts/Ads/D3ADSManager.cs`, unused namespace removal.
- `Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs`, unused namespace removal.
- `Assets/3D Runner Engine/Scripts/Editor/GameController/D3ControllerEditor.cs`, unused namespace removal.
- `Assets/3D Runner Engine/Scripts/Editor/GameController/D3GameEditor.cs`, namespace removal and the two standard component lookups.
- `Assets/Plugins/Android/mainTemplate.gradle` and required native `.meta` files, Kotlin alignment described below.

## Editor verification and owner-state protection

Compilation after cleanup completed with zero errors and zero compiler warnings. The fresh native Editor smoke check passed cold startup to Home, entry into the production Infinity runner, distance advancement beyond 5 metres, frozen distance during pause, resume and return to Home with one active scene. The Console had zero errors and zero warnings after the test. [Compilation after cleanup](RecompileAfterCleanup.json), [Editor results](EditorSmoke.json), [Console status after the smoke](ConsoleAfterSmoke.json). The [Home screenshot](EditorHome.png) and [running screenshot](EditorRunning.png) were captured from actual Play Mode and visually inspected. The earlier recovery-only results are retained in [BeforeCleanup](BeforeCleanup).

Both smokes used isolated profiles. All 40 original typed preference values were restored with zero raw key/type/value differences. [Owner restoration](OwnerRestoration.json) records the final comparison. A private backup of the owner's dirty files, native settings and original preferences is retained in the ignored `SourceArt/PackageRecovery_20261219` folder. Raw owner progress and raw environment-bearing build logs are excluded from publication. The current local URP, shader, preview-camera and other owner edits remain outside this scoped commit; the APK includes the current local project state.

The requested APK uses the owner's existing ARM64 IL2CPP Android configuration, minimum API 26 and target API 36, with a Development build and debug signing. Its application ID is temporarily suffixed with `.test` to keep its installed data separate. The existing three production scenes are included. The original application ID, signing configuration and build flags are restored after testing. [Original native settings](NativeSettingsBefore.json) and [test configuration](TestApkSettings.json) record these settings.

The package-recovery, removal and build commands used the connected Editor and the installed Unity Pipeline 1.1.0. The local Package Manager, Editor lifecycle, scripting and build-command documentation informed the procedure. The Unity CLI was updated to 1.4.0. Tools under [Tools](Tools) are explicit task utilities with private-backup and state guards; none is a runtime startup hook.

## Android packaging correction

The first fresh native APK attempt completed ARM64 compilation and failed Gradle's duplicate-class check. Its dependency graph combined `kotlin-stdlib:1.8.22` with `kotlin-stdlib-jdk7:1.6.21` and `kotlin-stdlib-jdk8:1.6.21`. [The native build result](BuildAttempt1.json) and [the duplicate-class diagnostics](KotlinDuplicateClasses.txt) retain the failure.

`Assets/Plugins/Android/mainTemplate.gradle` uses the template supplied by this installed Unity Editor, with a comment and one additional dependency line for `org.jetbrains.kotlin:kotlin-bom:1.8.22`. All original Unity substitutions, automatic dependencies and plug-in hooks remain present. The BOM aligns the related standard-library artifacts at the version already selected by the dependency graph. Kotlin documents BOM alignment for this exact class-duplication problem. [Kotlin guidance](https://kotlinlang.org/docs/whatsnew18.html#usage-of-the-latest-kotlin-stdlib-version-in-transitive-dependencies), [native template authoring](KotlinAlignment.json).

The build also brought the project drive below Unity's 1 GB free-space threshold. The generated Android compiler artifacts were moved to the test-build output folder on C, with a directory junction at their original path under `Library/Bee/artifacts/Android`. File counts and aggregate sizes matched after the move, and D recovered to approximately 4 GB free. [Cache relocation](CacheRelocation.json) records the exact paths and sizes. The cache is retained through the junction for subsequent incremental builds.

## Final APK and remaining warnings

The recovery-only build succeeded in 89.236 seconds with zero errors and one warning. The final build after package cleanup, `build_c3518b917ef3`, succeeded in 435.770 seconds with zero errors and six warnings. [Recovery-only build](BuildAttempt2.json), [final cleaned build](BuildAttempt3.json). The final Gradle dependency inspection exited successfully and confirms the Kotlin standard-library artifacts resolve to 1.8.22. [Final dependency graph](KotlinDependencyInsight.txt).

Final local artifact: `C:/Users/Free Soul/Downloads/SantaEndless_TestBuild_20261219/SantaEndless_Test_Clean.apk`.

- APK size: 111,062,753 bytes, 105.92 MiB. This is 10,140 bytes smaller than the recovery-only APK; no material APK-size or runtime-performance gain is claimed.
- SHA-256: `21295ed40af8ac84bf06b8fc154f4e9abcb8315198190fe83096f9121056db61`.
- Package: `com.DenvzlaEstudio.InfiniteRunnerEngine3D.test`, version 11.5 / code 19, minimum API 26, target API 36, ARM64, Development/debug signed.
- `apksigner verify`, `aapt2 dump badging` and `zipalign -c -P 16 -v 4` all exited zero. [Artifact record](APK.json), [signature](ApkSignature.txt), [badging](ApkBadging.txt), [alignment](ApkAlignment.txt).

The six final build warnings are one warning about disabled prebaked triangle collision on three cloud meshes, one unlinked Unity Services project warning, one TMP shader pragma deprecation, and three TMP IL2CPP large-method compilation warnings. They are retained in the build report. These warnings do not justify changing collision assets, linking a service or editing package shaders in this task.

One later inspection-helper diagnostic concerned an empty private EditorUserSettings comparison file, not a game file. The private comparison file was corrected, the inspection completed, and the exploratory helper was removed from the published utility. [The diagnostic](ToolDiagnostic.json) and [Console before history clear](ConsoleBeforeHistoryClear.json) are retained. Completed test/build history was then cleared; [the final Console](ConsoleFinal.json) reports zero errors, zero warnings and no compilation failure. The earlier fresh Play Mode test independently had zero errors and zero warnings before this diagnostic.

Native application/build/render settings and the original progress hash match the protected baseline after restoration. The original binary PlayerSettings file was saved through Unity's serialization API and is byte-identical to its backup. All 12 protected non-package files match their initial hashes, including the owner's uncommitted rendering and gameplay edits. The Editor is stopped, clean, auto-refresh enabled and auto-tick restored to false. [Settings and progress restoration](Restoration.json), [complete PlayerSettings restoration](PlayerSettingsRestoration.json), [protected file hashes](ExistingFilesPreserved.json), [final Editor state](EditorFinal.json). Package Manager changed the local EditorUserSettings installation marker for the removed Multiplayer Center from installed to uninstalled; this personal Editor bookkeeping is left local and excluded from the commit.

The APK remains local because the project contains private imported assets and the binary exceeds GitHub's regular-file limit. No device installation, phone performance test, live-ad test or real purchase was performed. The Editor checks are a short package/build smoke, not a full all-character/all-route regression. No gameplay, art, camera, physics, economy or quality settings were changed by this task. The generated Android cache now resides in `NativeAndroidBuildCache` beside the APK and remains linked from `Library/Bee/artifacts/Android`; keep that cache folder while using the junction.
