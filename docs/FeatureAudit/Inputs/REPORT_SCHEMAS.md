# Feature audit report schemas

Use stable feature IDs (FEAT-001...), panel IDs (PANEL-001...), action IDs (ACT-001...) and validation IDs (TEST-001...). Link them across reports. One underlying feature may use several controls/panels; shared panels may support several features. Use extra rows/linked detail sections when a feature has different configured behavior by mode.

## FEATURE_REGISTER.csv

featureId,category,name,playerPurpose,implementationStatus,reachabilityStatus,verificationStatus,entryPoint,prerequisites,configurationSource,ownerClassAndFields,sourceEvidence,rulesAndLimits,economyEffects,persistenceEvidence,currentPanelIds,currentActionIds,newUiRequirement,validationIds,limitations

Implementation: IMPLEMENTED, PARTIAL, STUB, NOT_FOUND.
Reachability: PLAYER_REACHABLE, DISABLED_BY_CONFIG, UNWIRED, DEMO_ONLY, EDITOR_ONLY, SERVICE_DEPENDENT; combine applicable values explicitly.
Verification: EDITOR_VERIFIED, SOURCE_ONLY, FAILED, BLOCKED, NOT_RUN.
Do not mark a service/device path working from an imported SDK or a passing simulated reward callback.

## CURRENT_UI_PANELS.csv

panelId,name,scenePaths,prefabOrRuntimeCreator,hierarchyPath,role,defaultVisibility,entryActions,exitBackActions,modalOrStackRules,gameplayPauseBehavior,featureIds,sharedInstances,implementationStatus,evidence

## UI_ACTION_MAP.csv

actionId,panelId,sceneOrPrefab,hierarchyOrRuntimeCreator,controlType,visibleLabelOrIcon,semanticMeaning,eventOrInput,targetClassAndMethod,registrationSource,persistentOrRuntimeBinding,conditions,effects,nextPanelOrState,featureIds,validationIds,status,evidence

Cover buttons/toggles/sliders/dropdowns/selectable items and relevant input gestures. Inspect runtime listeners as well as persistent events. Icons are not authoritative semantics.

## Suggested sections for UI_FEATURE_REQUIREMENTS.md

| Existing feature IDs | UI context/panel | Data displayed and owner | Action/callback | Required states | Availability/gates | Backend readiness | Open decision |
| --- | --- | --- | --- | --- | --- | --- | --- |

Keep proposed additions in a separate section. Record the existing portrait/top-reservation constraints without designing the layout yet.

## Validation record

For every meaningful check provide TEST ID, feature/action IDs, scene, input/fixture method, preconditions, expected behavior, observed behavior, PASS/FAIL/BLOCKED/NOT_RUN, evidence and restored-state proof. Distinguish native inputs from fixtures and source-only inspection.

## Coverage and decisions

AUDIT_COVERAGE.md should account for first-party source groups, active/build/demo scenes, pool/Resources prefabs, data assets, persistent/runtime UI, save systems and active integration entry points. Explain any exclusion. A file inventory is not a feature audit by itself.

GAPS_AND_DECISIONS.md should separate existing defects, disabled/unwired supported systems, missing backends for desired UI, external/device verification needs and optional future ideas. Do not silently turn a suggestion into an implemented feature.

Reports must name the audited starting SHA and actual local modifications that affect observations. Do not publish current user balances, private progress, raw registry dumps or credentials.
