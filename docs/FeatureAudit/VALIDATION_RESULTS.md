# Validation results

Audited source SHA `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`; Windows Unity6000.6.12f1, Pipeline1.0.1, portrait720x1280. Editor only. No build, phone, service transaction, live ad, external sign-in or intentional analytics event test.

## Test-profile and evidence limits

Before Play, the audit privately captured all29 existing raw Windows Editor preferences and their typed native cache, the dirty scene through SaveAsCopy, UserSettings, diagnostic/input/Game View/quality/audio/random/profiler state, all181 native material states and a SHA-verified1,968-file project-input ZIP. Existing owner changes were the baseline; no stash/reset was used.

The initial shell sandbox sees a separate empty registry. That was identified before testing; capture/restore/verification were rerun under the actual owner account and all29 native values were captured. No empty snapshot was used for restoration. Private values/IDs/registry dumps are excluded from Git.

An isolated profile used public fixture values Coin10000, Life5, HoveBoard3, Santa0 owned, selected0, BestScore0. Later fixtures use labelled values such as Coin20000. Upgrade defaults and per-prefab FirstLaunchData were preseeded to bypass existing Editor SaveAssets/Refresh branches. This is not a clean upgrade-first-launch acceptance test. First-time title Life was tested separately.

Normal Menu startup ran. Before each title/game Start, a docs-only sceneLoaded guard disabled ADSManager Start and title Services/IAP Start; local shop Init was invoked with IAP off in memory. This prevented deliberate live service operations without modifying production code. Therefore title/shop evidence covers service-isolated local functionality, not the unmodified online startup or store fulfillment path.

Native mouse/keyboard events passed through InputSystem/uGUI. Direct handler/pool/preference/counter/unlock fixtures are individually labelled. Frame/game-time snapshots confirm advancing gameplay rather than a static Play indicator. Source-only rules are not claimed as runtime passes. CSV validationIds are feature-level representative links, not proof every duplicate scene/control was clicked.

## Effective representative checks

PASS below means the stated observation was obtained; it can expose a defect (life cache/cap) rather than approve the behavior. Feature verification separately marks those defects FAILED. TEST-017 is limited to fixture handler/banking observation; full progression and settled Win visuals remain unverified.

### TEST-001 — Build-index-zero startup and route selection

**Status:** PASS. **Features:** FEAT-001;FEAT-011;FEAT-065. **Representative action IDs:** ACT-0001;ACT-0002;ACT-0003;ACT-0004;ACT-0005;ACT-0006;ACT-0007;ACT-0008;ACT-0009;ACT-0010;ACT-0011;ACT-0012;ACT-0048;ACT-0128;ACT-0270;ACT-0318;ACT-0319;ACT-0320;ACT-0560;ACT-0561;ACT-0562.

**Scene/preconditions/input:** Unmodified Menu startup; native mouse UI click; service guard only affects subsequent scenes. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Build0 Menu loads its serialized Infinity title via native button; frames advance.

**Observed:** `{"route":"TitleInfintyRunner","shot":"Evidence/Screenshots/01_Menu.png","snapshot":{"utc":"2026-12-14T06:45:29.7789351Z","scene":"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/TitleInfintyRunner.unity","frame":25453,"time":75.3777,"width":720,"height":1280,"player":null,"game":{"distance":0.0,"coin":0.0,"speed":9.0,"starterSpeed":9.0,"ScoreToWin":0,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":0,"MaxScoreToWin":0,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":null}}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-002 — Settings sliders accept and close

**Status:** PASS. **Features:** FEAT-030. **Representative action IDs:** ACT-0020;ACT-0039;ACT-0040;ACT-0041;ACT-0042;ACT-0047;ACT-0049;ACT-0050;ACT-0051;ACT-0052;ACT-0100;ACT-0119;ACT-0120;ACT-0121;ACT-0122;ACT-0127;ACT-0129;ACT-0130;ACT-0131;ACT-0132;ACT-0180;ACT-0199;ACT-0200;ACT-0201;ACT-0202;ACT-0211;ACT-0230;ACT-0231;ACT-0232;ACT-0233;ACT-0242;ACT-0261;ACT-0262;ACT-0263;ACT-0264;ACT-0269;ACT-0271;ACT-0272;ACT-0273;ACT-0274;ACT-0328;ACT-0347;ACT-0348;ACT-0349;ACT-0350;ACT-0355;ACT-0356;ACT-0357;ACT-0358;ACT-0359;ACT-0407;ACT-0426;ACT-0427;ACT-0428;ACT-0429;ACT-0442;ACT-0461;ACT-0462;ACT-0463;ACT-0464.

**Scene/preconditions/input:** Native open/accept clicks; slider.value fixture calls configured UnityEvent. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Settings native open/accept, fixture slider values update audio and persist configured keys; close.

**Observed:** `{"before":{"musicVolume":1.0,"SFXVolume":1.0},"after":{"musicVolume":0.37,"SFXVolume":0.46},"closed":true}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-003 — Hero upgrade purchase and max/insufficient states

**Status:** PASS. **Features:** FEAT-020;FEAT-024;FEAT-037;FEAT-066. **Representative action IDs:** ACT-0018;ACT-0026;ACT-0027;ACT-0028;ACT-0029;ACT-0030;ACT-0031;ACT-0032;ACT-0033;ACT-0034;ACT-0035;ACT-0036;ACT-0037;ACT-0038;ACT-0043;ACT-0045;ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0059;ACT-0060;ACT-0061;ACT-0062;ACT-0063;ACT-0064;ACT-0065;ACT-0066;ACT-0067;ACT-0068;ACT-0069;ACT-0070;ACT-0071;ACT-0072;ACT-0073;ACT-0074;ACT-0075;ACT-0076;ACT-0077;ACT-0078;ACT-0079;ACT-0080;ACT-0081;ACT-0082;ACT-0083;ACT-0088;ACT-0098;ACT-0106;ACT-0107;ACT-0108;ACT-0109;ACT-0110;ACT-0111;ACT-0112;ACT-0113;ACT-0114;ACT-0115;ACT-0116;ACT-0117;ACT-0118;ACT-0123;ACT-0125;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0139;ACT-0140;ACT-0141;ACT-0142;ACT-0143;ACT-0144;ACT-0145;ACT-0146;ACT-0147;ACT-0148;ACT-0149;ACT-0150;ACT-0151;ACT-0152;ACT-0153;ACT-0154;ACT-0155;ACT-0156;ACT-0157;ACT-0158;ACT-0159;ACT-0160;ACT-0161;ACT-0162;ACT-0163;ACT-0168;ACT-0178;ACT-0186;ACT-0187;ACT-0188;ACT-0189;ACT-0190;ACT-0191;ACT-0192;ACT-0193;ACT-0194;ACT-0195;ACT-0196;ACT-0197;ACT-0198;ACT-0203;ACT-0209;ACT-0217;ACT-0218;ACT-0219;ACT-0220;ACT-0221;ACT-0222;ACT-0223;ACT-0224;ACT-0225;ACT-0226;ACT-0227;ACT-0228;ACT-0229;ACT-0234;ACT-0240;ACT-0248;ACT-0249;ACT-0250;ACT-0251;ACT-0252;ACT-0253;ACT-0254;ACT-0255;ACT-0256;ACT-0257;ACT-0258;ACT-0259;ACT-0260;ACT-0265;ACT-0267;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0281;ACT-0282;ACT-0283;ACT-0284;ACT-0285;ACT-0286;ACT-0287;ACT-0288;ACT-0289;ACT-0290;ACT-0291;ACT-0292;ACT-0293;ACT-0294;ACT-0295;ACT-0296;ACT-0297;ACT-0298;ACT-0299;ACT-0300;ACT-0301;ACT-0302;ACT-0303;ACT-0304;ACT-0305;ACT-0310;ACT-0326;ACT-0334;ACT-0335;ACT-0336;ACT-0337;ACT-0338;ACT-0339;ACT-0340;ACT-0341;ACT-0342;ACT-0343;ACT-0344;ACT-0345;ACT-0346;ACT-0351;ACT-0353;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0366;ACT-0367;ACT-0368;ACT-0369;ACT-0370;ACT-0371;ACT-0372;ACT-0373;ACT-0374;ACT-0375;ACT-0376;ACT-0377;ACT-0378;ACT-0379;ACT-0380;ACT-0381;ACT-0382;ACT-0383;ACT-0384;ACT-0385;ACT-0386;ACT-0387;ACT-0388;ACT-0389;ACT-0390;ACT-0395;ACT-0405;ACT-0413;ACT-0414;ACT-0415;ACT-0416;ACT-0417;ACT-0418;ACT-0419;ACT-0420;ACT-0421;ACT-0422;ACT-0423;ACT-0424;ACT-0425;ACT-0430;ACT-0440;ACT-0448;ACT-0449;ACT-0450;ACT-0451;ACT-0452;ACT-0453;ACT-0454;ACT-0455;ACT-0456;ACT-0457;ACT-0458;ACT-0459;ACT-0460;ACT-0465;ACT-0466;ACT-0467;ACT-0468;ACT-0469;ACT-0470;ACT-0471;ACT-0472;ACT-0473;ACT-0474;ACT-0475;ACT-0476;ACT-0477;ACT-0478;ACT-0479;ACT-0480;ACT-0481;ACT-0482;ACT-0483;ACT-0484;ACT-0486;ACT-0487;ACT-0488;ACT-0489;ACT-0490;ACT-0491;ACT-0492;ACT-0493;ACT-0494;ACT-0495;ACT-0496;ACT-0497;ACT-0498;ACT-0499;ACT-0500;ACT-0501;ACT-0502;ACT-0503;ACT-0504;ACT-0505;ACT-0506;ACT-0507;ACT-0508;ACT-0509;ACT-0513;ACT-0514;ACT-0515;ACT-0516;ACT-0517;ACT-0518;ACT-0519;ACT-0520;ACT-0521;ACT-0522;ACT-0523;ACT-0524;ACT-0525;ACT-0526;ACT-0527;ACT-0528;ACT-0529;ACT-0530;ACT-0531;ACT-0532;ACT-0533;ACT-0534;ACT-0535;ACT-0536;ACT-0537;ACT-0538;ACT-0539;ACT-0540;ACT-0541;ACT-0542;ACT-0543;ACT-0544;ACT-0545;ACT-0546;ACT-0547;ACT-0548;ACT-0549;ACT-0550;ACT-0551;ACT-0552;ACT-0553;ACT-0554;ACT-0555;ACT-0556.

**Scene/preconditions/input:** Native Hero/upgrade clicks; explicit temporary affordable, insufficient and max preference fixtures. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Native Sprint buy debits current price; current code upgrade/price changes; insufficient/MAX controls disabled.

**Observed:** `{"purchase":{"before":0.0,"after":4.0,"price":200,"coinDelta":200,"nextPrice":400},"insufficient":true,"max":true,"shot":"Evidence/Screenshots/02_Hero.png"}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-004 — Virtual shop free life, priced consumable and owned Santa

**Status:** PASS. **Features:** FEAT-019;FEAT-020;FEAT-022;FEAT-037. **Representative action IDs:** ACT-0018;ACT-0026;ACT-0027;ACT-0028;ACT-0029;ACT-0030;ACT-0031;ACT-0032;ACT-0033;ACT-0034;ACT-0035;ACT-0036;ACT-0037;ACT-0038;ACT-0045;ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0059;ACT-0060;ACT-0061;ACT-0062;ACT-0063;ACT-0064;ACT-0065;ACT-0066;ACT-0067;ACT-0068;ACT-0069;ACT-0070;ACT-0071;ACT-0072;ACT-0073;ACT-0074;ACT-0075;ACT-0076;ACT-0077;ACT-0078;ACT-0079;ACT-0080;ACT-0081;ACT-0082;ACT-0083;ACT-0084;ACT-0088;ACT-0091;ACT-0092;ACT-0098;ACT-0106;ACT-0107;ACT-0108;ACT-0109;ACT-0110;ACT-0111;ACT-0112;ACT-0113;ACT-0114;ACT-0115;ACT-0116;ACT-0117;ACT-0118;ACT-0125;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0139;ACT-0140;ACT-0141;ACT-0142;ACT-0143;ACT-0144;ACT-0145;ACT-0146;ACT-0147;ACT-0148;ACT-0149;ACT-0150;ACT-0151;ACT-0152;ACT-0153;ACT-0154;ACT-0155;ACT-0156;ACT-0157;ACT-0158;ACT-0159;ACT-0160;ACT-0161;ACT-0162;ACT-0163;ACT-0164;ACT-0168;ACT-0171;ACT-0172;ACT-0178;ACT-0186;ACT-0187;ACT-0188;ACT-0189;ACT-0190;ACT-0191;ACT-0192;ACT-0193;ACT-0194;ACT-0195;ACT-0196;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0218;ACT-0219;ACT-0220;ACT-0221;ACT-0222;ACT-0223;ACT-0224;ACT-0225;ACT-0226;ACT-0227;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0249;ACT-0250;ACT-0251;ACT-0252;ACT-0253;ACT-0254;ACT-0255;ACT-0256;ACT-0257;ACT-0258;ACT-0259;ACT-0260;ACT-0267;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0281;ACT-0282;ACT-0283;ACT-0284;ACT-0285;ACT-0286;ACT-0287;ACT-0288;ACT-0289;ACT-0290;ACT-0291;ACT-0292;ACT-0293;ACT-0294;ACT-0295;ACT-0296;ACT-0297;ACT-0298;ACT-0299;ACT-0300;ACT-0301;ACT-0302;ACT-0303;ACT-0304;ACT-0305;ACT-0306;ACT-0310;ACT-0313;ACT-0314;ACT-0326;ACT-0334;ACT-0335;ACT-0336;ACT-0337;ACT-0338;ACT-0339;ACT-0340;ACT-0341;ACT-0342;ACT-0343;ACT-0344;ACT-0345;ACT-0346;ACT-0353;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0366;ACT-0367;ACT-0368;ACT-0369;ACT-0370;ACT-0371;ACT-0372;ACT-0373;ACT-0374;ACT-0375;ACT-0376;ACT-0377;ACT-0378;ACT-0379;ACT-0380;ACT-0381;ACT-0382;ACT-0383;ACT-0384;ACT-0385;ACT-0386;ACT-0387;ACT-0388;ACT-0389;ACT-0390;ACT-0391;ACT-0395;ACT-0398;ACT-0399;ACT-0405;ACT-0413;ACT-0414;ACT-0415;ACT-0416;ACT-0417;ACT-0418;ACT-0419;ACT-0420;ACT-0421;ACT-0422;ACT-0423;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0449;ACT-0450;ACT-0451;ACT-0452;ACT-0453;ACT-0454;ACT-0455;ACT-0456;ACT-0457;ACT-0458;ACT-0459;ACT-0460;ACT-0466;ACT-0467;ACT-0468;ACT-0469;ACT-0470;ACT-0471;ACT-0472;ACT-0473;ACT-0474;ACT-0475;ACT-0476;ACT-0477;ACT-0478;ACT-0479;ACT-0480;ACT-0481;ACT-0482;ACT-0483;ACT-0484;ACT-0486;ACT-0487;ACT-0488;ACT-0489;ACT-0490;ACT-0491;ACT-0492;ACT-0493;ACT-0494;ACT-0495;ACT-0496;ACT-0497;ACT-0498;ACT-0499;ACT-0500;ACT-0501;ACT-0502;ACT-0503;ACT-0504;ACT-0505;ACT-0506;ACT-0507;ACT-0508;ACT-0509;ACT-0513;ACT-0514;ACT-0515;ACT-0516;ACT-0517;ACT-0518;ACT-0519;ACT-0520;ACT-0521;ACT-0522;ACT-0523;ACT-0524;ACT-0525;ACT-0526;ACT-0527;ACT-0528;ACT-0529;ACT-0530;ACT-0531;ACT-0532;ACT-0533;ACT-0534;ACT-0535;ACT-0536;ACT-0537;ACT-0538;ACT-0539;ACT-0540;ACT-0541;ACT-0542;ACT-0543;ACT-0544;ACT-0545;ACT-0546;ACT-0547;ACT-0548;ACT-0549;ACT-0550;ACT-0551;ACT-0552;ACT-0553;ACT-0554;ACT-0555;ACT-0556.

**Scene/preconditions/input:** Native Shop/tab/item clicks; IAP disabled in-memory, virtual-only generation. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Free Life grants1 at0 cost; paid board-use row grants1 for2000; owned selected Santa displays IN USE.

**Observed:** `{"virtualRows":48,"freeLifeDelta":1,"boardDelta":1,"boardPrice":2000.0,"owned":true,"shot":"Evidence/Screenshots/03_Shop.png"}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-005 — No-life title gate and currency-plus semantics

**Status:** PASS. **Features:** FEAT-018;FEAT-019. **Representative action IDs:** ACT-0022;ACT-0023;ACT-0044;ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0064;ACT-0069;ACT-0070;ACT-0084;ACT-0088;ACT-0091;ACT-0092;ACT-0102;ACT-0103;ACT-0124;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0144;ACT-0149;ACT-0150;ACT-0164;ACT-0168;ACT-0171;ACT-0172;ACT-0182;ACT-0183;ACT-0213;ACT-0214;ACT-0244;ACT-0245;ACT-0266;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0286;ACT-0291;ACT-0292;ACT-0306;ACT-0310;ACT-0313;ACT-0314;ACT-0330;ACT-0331;ACT-0352;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0371;ACT-0376;ACT-0377;ACT-0391;ACT-0395;ACT-0398;ACT-0399;ACT-0409;ACT-0410;ACT-0444;ACT-0445;ACT-0483;ACT-0491;ACT-0509;ACT-0518;ACT-0556.

**Scene/preconditions/input:** Temporary Life=0; native Play then close shop; no live rewarded ads. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Life0 title start opens current no-ad fallback Shop; no scene run starts.

**Observed:** `{"noLifeFallback":"Shop","rewardedEnabled":false}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-006 — Infinity Ready remains zero and start prompt transition

**Status:** PASS. **Features:** FEAT-002;FEAT-007;FEAT-010;FEAT-011;FEAT-038;FEAT-067;FEAT-069. **Representative action IDs:** ACT-0013;ACT-0015;ACT-0044;ACT-0093;ACT-0095;ACT-0124;ACT-0173;ACT-0175;ACT-0204;ACT-0206;ACT-0235;ACT-0237;ACT-0266;ACT-0316;ACT-0317;ACT-0321;ACT-0323;ACT-0352;ACT-0400;ACT-0402;ACT-0435;ACT-0437;ACT-0511;ACT-0559.

**Scene/preconditions/input:** Native title Play and Space; wait 3 advancing game seconds in Ready. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Ready distance remains0 across3 advancing game seconds; allowed start hides prompt and distance begins.

**Observed:** `{"before":0.0,"after":0.0,"frames":207,"prompt":true,"snapshot":{"utc":"2026-12-14T06:45:46.7435157Z","scene":"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity","frame":26192,"time":83.89103,"width":720,"height":1280,"player":{"entity":"142461:256","x":0.0,"y":0.03000009,"z":35.3609657,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":3.268322,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"shot":"Evidence/Screenshots/04_Ready.png"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-007 — Lanes jump and roll

**Status:** PASS. **Features:** FEAT-003;FEAT-004;FEAT-005;FEAT-065. **Representative action IDs:** ACT-0557;ACT-0558;ACT-0558;ACT-0560;ACT-0561;ACT-0561;ACT-0561;ACT-0561;ACT-0562.

**Scene/preconditions/input:** Native A/D/W/S keyboard input; no transform/health/speed mutation. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** A/D change lane, W produces positive airborne y, S sets roll; no transform/health/speed mutations.

**Observed:** `{"x":0.0,"left":-1.83284569,"centre":-0.008008628,"y":1.52921748,"roll":true,"snapshot":{"utc":"2026-12-14T06:45:49.1219451Z","scene":"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity","frame":26334,"time":86.5758,"width":720,"height":1280,"player":{"entity":"142461:256","x":-7.381042e-05,"y":0.03000009,"z":54.1542931,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":true,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":22.0616589,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}}}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-008 — Pause/resume freezes distance and keeps progress

**Status:** PASS. **Features:** FEAT-008;FEAT-010;FEAT-038. **Representative action IDs:** ACT-0014;ACT-0015;ACT-0017;ACT-0019;ACT-0021;ACT-0094;ACT-0095;ACT-0097;ACT-0099;ACT-0101;ACT-0174;ACT-0175;ACT-0177;ACT-0179;ACT-0181;ACT-0205;ACT-0206;ACT-0208;ACT-0210;ACT-0212;ACT-0236;ACT-0237;ACT-0239;ACT-0241;ACT-0243;ACT-0316;ACT-0317;ACT-0322;ACT-0323;ACT-0325;ACT-0327;ACT-0329;ACT-0401;ACT-0402;ACT-0404;ACT-0406;ACT-0408;ACT-0436;ACT-0437;ACT-0439;ACT-0441;ACT-0443;ACT-0511;ACT-0560.

**Scene/preconditions/input:** Native pause/resume clicks; wait 2 advancing game seconds. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Native pause leaves distance unchanged for2 game seconds; resume continues from same progress.

**Observed:** `{"before":25.08445,"after":25.08445,"resumed":28.47504,"shot":"Evidence/Screenshots/05_Pause.png"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-009 — Board inventory activation

**Status:** PASS. **Features:** FEAT-023;FEAT-038. **Representative action IDs:** ACT-0015;ACT-0095;ACT-0175;ACT-0206;ACT-0237;ACT-0316;ACT-0317;ACT-0323;ACT-0402;ACT-0437;ACT-0511.

**Scene/preconditions/input:** Native rocket-looking board button; saved inventory from isolated profile. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Native rocket-looking button spends exactly1 board use and activates selected board.

**Observed:** `{"before":3,"after":2,"active":true,"shot":"Evidence/Screenshots/06_Board.png"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-010 — Failure/revive accounting with physical obstacle fixture

**Status:** PASS. **Features:** FEAT-006;FEAT-007;FEAT-009;FEAT-011;FEAT-018;FEAT-033;FEAT-035;FEAT-068. **Representative action IDs:** ACT-0022;ACT-0023;ACT-0044;ACT-0084;ACT-0091;ACT-0092;ACT-0102;ACT-0103;ACT-0124;ACT-0164;ACT-0171;ACT-0172;ACT-0182;ACT-0183;ACT-0213;ACT-0214;ACT-0244;ACT-0245;ACT-0266;ACT-0306;ACT-0313;ACT-0314;ACT-0330;ACT-0331;ACT-0352;ACT-0391;ACT-0398;ACT-0399;ACT-0409;ACT-0410;ACT-0444;ACT-0445.

**Scene/preconditions/input:** Native gameplay start; existing pooled obstacle placed in running lane; real trigger collision and native Save Me click. No natural-failure claim. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Physical collision ends run, record/loss routing works, native revive returns living run with retained distance; record actual persisted/cache credit changes.

**Observed:** `{"initial":5,"failedSaved":4,"failedCache":4,"revivedSaved":3,"revivedCache":4,"distance":5.00245,"snapshot":{"utc":"2026-12-14T06:49:54.2762580Z","scene":"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity","frame":33441,"time":209.450256,"width":720,"height":1280,"player":{"entity":"119058:19712","x":0.0,"y":0.03000009,"z":32.50356,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":true,"EnableControl":true},"game":{"distance":5.50600863,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":4,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"shot":"Evidence/Screenshots/07_Failure.png"}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-011 — Restart twice

**Status:** PASS. **Features:** FEAT-002;FEAT-008;FEAT-010;FEAT-069. **Representative action IDs:** ACT-0013;ACT-0014;ACT-0017;ACT-0019;ACT-0021;ACT-0044;ACT-0093;ACT-0094;ACT-0097;ACT-0099;ACT-0101;ACT-0124;ACT-0173;ACT-0174;ACT-0177;ACT-0179;ACT-0181;ACT-0204;ACT-0205;ACT-0208;ACT-0210;ACT-0212;ACT-0235;ACT-0236;ACT-0239;ACT-0241;ACT-0243;ACT-0266;ACT-0321;ACT-0322;ACT-0325;ACT-0327;ACT-0329;ACT-0352;ACT-0400;ACT-0401;ACT-0404;ACT-0406;ACT-0408;ACT-0435;ACT-0436;ACT-0439;ACT-0441;ACT-0443;ACT-0559;ACT-0560.

**Scene/preconditions/input:** Native pause/restart controls, fresh player and zero Ready distance each time. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Two native restart cycles create fresh players and Infinity Ready distance0 before next start.

**Observed:** `{"observations":[{"utc":"2026-12-14T06:50:01.5352097Z","scene":"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity","frame":33807,"time":215.8564,"width":720,"height":1280,"player":{"entity":"117979:21248","x":0.0,"y":0.0,"z":32.0,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":0.0,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":true,"life":1.0,"lifeSave":3,"isPlaying":true},"ui":{"ready":true,"pause":false,"loss":false,"win":false,"best":false}},{"utc":"2026-12-14T06:50:06.0135748Z","scene":"Assets/3D Runner Engine/SceneGame/DemoInfinityRunner/GameSceneinfintyRunner.unity","frame":34042,"time":219.895432,"width":720,"height":1280,"player":{"entity":"119956:21760","x":0.0,"y":0.0,"z":32.0,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":0.0,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":true,"life":1.0,"lifeSave":3,"isPlaying":true},"ui":{"ready":true,"pause":false,"loss":false,"win":false,"best":false}}]}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-012 — GameSceneNoEnemy representative navigation/run/pause

**Status:** PASS. **Features:** FEAT-012;FEAT-067. **Representative action IDs:** Passive/config/fixture; no separate control binding.

**Scene/preconditions/input:** Normal title/level controls; isolated level-unlock fixture only; short advancing run, no goal forcing. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** TitleNoEnemy -> game; short running/pause/resume with advancing frames, no chaser configured.

**Observed:** `{"route":"GameSceneNoEnemy","before":{"utc":"2026-12-14T06:47:17.2160459Z","scene":"Assets/3D Runner Engine/SceneGame/DemoNoEnemy/GameSceneNoEnemy.unity","frame":31096,"time":166.9824,"width":720,"height":1280,"player":{"entity":"124994:18688","x":0.0,"y":0.03000009,"z":40.87333,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":10.0998821,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"after":{"utc":"2026-12-14T06:47:25.8795757Z","scene":"Assets/3D Runner Engine/SceneGame/DemoNoEnemy/GameSceneNoEnemy.unity","frame":31205,"time":168.801285,"width":720,"height":1280,"player":{"entity":"124994:18688","x":0.0,"y":0.03000009,"z":46.5832634,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":15.8098211,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"shot":"Evidence/Screenshots/Route_GameSceneNoEnemy.png","fullProductionGoal":"NOT_RUN; thresholds source/config verified"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-013 — GamePlayCurvedVariant1 representative navigation/run/pause

**Status:** PASS. **Features:** FEAT-013;FEAT-067. **Representative action IDs:** ACT-0044;ACT-0124;ACT-0266;ACT-0315;ACT-0352;ACT-0432;ACT-0433;ACT-0434;ACT-0510.

**Scene/preconditions/input:** Normal title/level controls; isolated level-unlock fixture only; short advancing run, no goal forcing. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** TitleScene -> runtime level1 button -> V1; short run/pause/resume at configured production settings.

**Observed:** `{"route":"GamePlayCurvedVariant1","before":{"utc":"2026-12-14T06:47:33.0819005Z","scene":"Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant1.unity","frame":31452,"time":173.762985,"width":720,"height":1280,"player":{"entity":"140748:1280","x":0.0,"y":0.03000009,"z":40.64323,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":9.930039,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":372,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"after":{"utc":"2026-12-14T06:47:41.9708892Z","scene":"Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant1.unity","frame":31560,"time":175.56424,"width":720,"height":1280,"player":{"entity":"140748:1280","x":0.0,"y":0.03000009,"z":46.2519226,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":15.5387287,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":372,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"shot":"Evidence/Screenshots/Route_GamePlayCurvedVariant1.png","fullProductionGoal":"NOT_RUN; thresholds source/config verified"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-014 — GamePlayCurvedVariant2 representative navigation/run/pause

**Status:** PASS. **Features:** FEAT-013;FEAT-067. **Representative action IDs:** ACT-0044;ACT-0124;ACT-0266;ACT-0315;ACT-0352;ACT-0432;ACT-0433;ACT-0434;ACT-0510.

**Scene/preconditions/input:** Normal title/level controls; isolated level-unlock fixture only; short advancing run, no goal forcing. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** TitleScene -> fixture-unlocked level2 button -> V2; short run/pause/resume; no goal forcing.

**Observed:** `{"route":"GamePlayCurvedVariant2","before":{"utc":"2026-12-14T06:47:49.1793074Z","scene":"Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant2.unity","frame":31803,"time":180.395935,"width":720,"height":1280,"player":{"entity":"133977:19200","x":0.0,"y":0.03000009,"z":40.4117241,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":9.662208,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":608,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":600,"MaxScoreToWin":1200,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"after":{"utc":"2026-12-14T06:47:55.4989177Z","scene":"Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant2.unity","frame":31915,"time":182.264053,"width":720,"height":1280,"player":{"entity":"133977:19200","x":0.0,"y":0.03000009,"z":46.2406158,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":15.4911,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":608,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":600,"MaxScoreToWin":1200,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"shot":"Evidence/Screenshots/Route_GamePlayCurvedVariant2.png","fullProductionGoal":"NOT_RUN; thresholds source/config verified"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-015 — GamePlayCurvedVariant3 representative navigation/run/pause

**Status:** PASS. **Features:** FEAT-013;FEAT-067. **Representative action IDs:** ACT-0044;ACT-0124;ACT-0266;ACT-0315;ACT-0352;ACT-0432;ACT-0433;ACT-0434;ACT-0510.

**Scene/preconditions/input:** Normal title/level controls; isolated level-unlock fixture only; short advancing run, no goal forcing. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** TitleScene -> fixture-unlocked level3 button -> V3; short run/pause/resume; no goal forcing.

**Observed:** `{"route":"GamePlayCurvedVariant3","before":{"utc":"2026-12-14T06:48:03.9115924Z","scene":"Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant3.unity","frame":32161,"time":187.3052,"width":720,"height":1280,"player":{"entity":"71167:120064","x":0.0,"y":0.03000009,"z":40.5141869,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":9.709434,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":1538,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":1000,"MaxScoreToWin":1800,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"after":{"utc":"2026-12-14T06:48:12.6567719Z","scene":"Assets/3D Runner Engine/SceneGame/DemoRunnerLevelSystem/GamePlayCurvedVariant3.unity","frame":32270,"time":189.122391,"width":720,"height":1280,"player":{"entity":"71167:120064","x":0.0,"y":0.03000009,"z":46.1223526,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":0.0,"IsImmortality":false,"EnableControl":true},"game":{"distance":15.3175993,"coin":0.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":1538,"UseRandomScore":true,"UseSpecificScore":false,"MinScoreToWin":1000,"MaxScoreToWin":1800,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}},"shot":"Evidence/Screenshots/Route_GamePlayCurvedVariant3.png","fullProductionGoal":"NOT_RUN; thresholds source/config verified"}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-016 — Pickup branches and expiry

**Status:** PASS. **Features:** FEAT-015;FEAT-016;FEAT-017;FEAT-033;FEAT-036;FEAT-038. **Representative action IDs:** ACT-0015;ACT-0095;ACT-0175;ACT-0206;ACT-0237;ACT-0316;ACT-0317;ACT-0323;ACT-0402;ACT-0437;ACT-0511.

**Scene/preconditions/input:** Fixture invokes ItemGet on consumed pool objects; duration shortened in runtime instance only; no natural pickup-reachability claim. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Real pooled-item ItemGet fixture activates coin/magnet/double-jump/multiplier/shield; shortened1-second timers expire.

**Observed:** `{"observations":[{"type":"Coin","coinDelta":1.0,"timeMagnet":0.0,"timeJump":0.0,"timeMultiply":0.0,"_ImmortalityTime":0.0,"multiplyValue":0.0},{"type":"ItemMagnet","coinDelta":0.0,"timeMagnet":0.9264297,"timeJump":0.0,"timeMultiply":0.0,"_ImmortalityTime":0.0,"multiplyValue":0.0},{"type":"ItemJump","coinDelta":0.0,"timeMagnet":0.8996486,"timeJump":0.9550166,"timeMultiply":0.0,"_ImmortalityTime":0.0,"multiplyValue":0.0},{"type":"ItemMultiply","coinDelta":0.0,"timeMagnet":0.870311439,"timeJump":0.925679445,"timeMultiply":0.956132948,"_ImmortalityTime":0.0,"multiplyValue":2.0},{"type":"ItemShield","coinDelta":0.0,"timeMagnet":0.835580945,"timeJump":0.890948951,"timeMultiply":0.921402454,"_ImmortalityTime":0.9652695,"multiplyValue":2.0}],"expired":true,"snapshot":{"utc":"2026-12-14T06:48:17.0069697Z","scene":"Assets/3D Runner Engine/SceneGame/DemoNoEnemy/GameSceneNoEnemy.unity","frame":32494,"time":193.3095,"width":720,"height":1280,"player":{"entity":"100847:30464","x":0.0,"y":0.03000009,"z":46.9417229,"IsHoverboard":false,"isSprint":false,"IsSpecial":false,"isRoll":false,"timeMagnet":-0.0148268938,"IsImmortality":false,"EnableControl":true},"game":{"distance":16.1729183,"coin":1.0,"speed":7.0,"starterSpeed":7.0,"ScoreToWin":0,"UseRandomScore":false,"UseSpecificScore":false,"MinScoreToWin":300,"MaxScoreToWin":600,"pause":false,"life":1.0,"lifeSave":5,"isPlaying":true},"ui":{"ready":false,"pause":false,"loss":false,"win":false,"best":false}}}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-017 — Results/star boundary accounting

**Status:** PASS. **Features:** FEAT-013;FEAT-014;FEAT-029;FEAT-036. **Representative action IDs:** ACT-0022;ACT-0024;ACT-0025;ACT-0043;ACT-0044;ACT-0102;ACT-0104;ACT-0105;ACT-0123;ACT-0124;ACT-0182;ACT-0184;ACT-0185;ACT-0203;ACT-0213;ACT-0215;ACT-0216;ACT-0234;ACT-0244;ACT-0246;ACT-0247;ACT-0265;ACT-0266;ACT-0315;ACT-0330;ACT-0332;ACT-0333;ACT-0351;ACT-0352;ACT-0409;ACT-0411;ACT-0412;ACT-0430;ACT-0432;ACT-0433;ACT-0434;ACT-0444;ACT-0446;ACT-0447;ACT-0465;ACT-0510.

**Scene/preconditions/input:** Explicit results fixture: known score/coins/goal; invokes existing WinGame; does NOT complete a level through gameplay. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Explicit WinGame state fixture records handler banking and native state; NOT a gameplay completion/rating test.

**Observed:** `{"goal":478,"distance":479.0,"rating":0,"nextUnlocked":true,"first":10007,"second":10007,"repeatedHandlerCredit":0,"shot":"Evidence/Screenshots/08_Win_Fixture.png","fixture":true}`

**Evidence:** [RUNTIME_VALIDATION_Attempt1.json](Evidence/RUNTIME_VALIDATION_Attempt1.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-018 — First-time title lives and no-life saved-state refresh

**Status:** PASS. **Features:** FEAT-018;FEAT-031. **Representative action IDs:** ACT-0022;ACT-0023;ACT-0044;ACT-0084;ACT-0091;ACT-0092;ACT-0102;ACT-0103;ACT-0124;ACT-0164;ACT-0171;ACT-0172;ACT-0182;ACT-0183;ACT-0213;ACT-0214;ACT-0244;ACT-0245;ACT-0266;ACT-0306;ACT-0313;ACT-0314;ACT-0330;ACT-0331;ACT-0352;ACT-0391;ACT-0398;ACT-0399;ACT-0409;ACT-0410;ACT-0444;ACT-0445.

**Scene/preconditions/input:** Isolated cache FirstTime=0 then native title startup, upgrade defaults preseeded; no owner save data. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Isolated FirstTime0 title initializes Life to configured3 and sentinel1, with upgrade defaults preseeded.

**Observed:** `{"FirstTime":1,"initialLives":3,"configured":3}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-019 — Pause timer observation

**Status:** PASS. **Features:** FEAT-015;FEAT-070. **Representative action IDs:** Passive/config/fixture; no separate control binding.

**Scene/preconditions/input:** Magnet(2) fixture then native pause; existing game time continues; report observed countdown. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Observe actual magnet timer during native pause while distance remains fixed; desired future timer semantics undecided.

**Observed:** `{"before":1.48391128,"after":0.483268321,"timerContinued":true,"paused":true,"distanceUnchanged":true}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-020 — Runtime ownership migration

**Status:** PASS. **Features:** FEAT-032. **Representative action IDs:** Passive/config/fixture; no separate control binding.

**Scene/preconditions/input:** Isolated preference fixture, direct existing MigrateLegacyPreferences; no raw private data. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Runtime migration copies missing Karl0 ownership, clamps invalid index, preserves existing Santa0.

**Observed:** `{"migrated":true,"copied":true,"protectedDestination":true}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-021 — Revive speed-cap branch diagnostic

**Status:** PASS. **Features:** FEAT-009. **Representative action IDs:** ACT-0022;ACT-0023;ACT-0102;ACT-0103;ACT-0182;ACT-0183;ACT-0213;ACT-0214;ACT-0244;ACT-0245;ACT-0330;ACT-0331;ACT-0409;ACT-0410;ACT-0444;ACT-0445.

**Scene/preconditions/input:** Explicit counter fixture 23 increments; direct existing Revival; no natural maximum-speed reach claim. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Record actual over-cap Revival branch with explicit count23; cap18 is configured normal bound.

**Observed:** `{"countFixture":23,"starterSpeed":7.0,"speedAdd":0.5,"cap":18.0,"actual":300.0,"assignmentSource":"D3GameAttribute.Revival speedAddEveryDistance","exceedsCap":true}`

**Evidence:** [RUNTIME_FOLLOWUP_RESULTS.json](Evidence/RUNTIME_FOLLOWUP_RESULTS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-022 — Extra alternate-character/board-selection input

**Status:** BLOCKED. **Features:** FEAT-020;FEAT-021;FEAT-022. **Representative action IDs:** Passive/config/fixture; no separate control binding.

**Scene/preconditions/input:** Optional extra native shop selection attempt; tab not stabilized by the audit helper. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Extra native alternate-character/board selection was attempted; complete selection not accepted.

**Observed:** `"Two audit attempts timed out; no successful alternate-character or cosmetic-board selection claimed. Source/data/listeners inspected."`

**Evidence:** [Final_Runtime_Checks.txt](Evidence/Final_Runtime_Checks.txt); [Final_Runtime_Checks_Retry.txt](Evidence/Final_Runtime_Checks_Retry.txt). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-023 — Wait for real result-panel animations after fixture collision; capture record and settled loss.

**Status:** PASS. **Features:** FEAT-006;FEAT-029;FEAT-066;FEAT-068. **Representative action IDs:** ACT-0018;ACT-0022;ACT-0024;ACT-0025;ACT-0026;ACT-0027;ACT-0028;ACT-0029;ACT-0030;ACT-0031;ACT-0032;ACT-0033;ACT-0034;ACT-0035;ACT-0036;ACT-0037;ACT-0038;ACT-0043;ACT-0045;ACT-0059;ACT-0060;ACT-0061;ACT-0062;ACT-0063;ACT-0071;ACT-0072;ACT-0073;ACT-0074;ACT-0075;ACT-0076;ACT-0077;ACT-0078;ACT-0079;ACT-0080;ACT-0081;ACT-0082;ACT-0083;ACT-0098;ACT-0102;ACT-0104;ACT-0105;ACT-0106;ACT-0107;ACT-0108;ACT-0109;ACT-0110;ACT-0111;ACT-0112;ACT-0113;ACT-0114;ACT-0115;ACT-0116;ACT-0117;ACT-0118;ACT-0123;ACT-0125;ACT-0139;ACT-0140;ACT-0141;ACT-0142;ACT-0143;ACT-0151;ACT-0152;ACT-0153;ACT-0154;ACT-0155;ACT-0156;ACT-0157;ACT-0158;ACT-0159;ACT-0160;ACT-0161;ACT-0162;ACT-0163;ACT-0178;ACT-0182;ACT-0184;ACT-0185;ACT-0186;ACT-0187;ACT-0188;ACT-0189;ACT-0190;ACT-0191;ACT-0192;ACT-0193;ACT-0194;ACT-0195;ACT-0196;ACT-0197;ACT-0198;ACT-0203;ACT-0209;ACT-0213;ACT-0215;ACT-0216;ACT-0217;ACT-0218;ACT-0219;ACT-0220;ACT-0221;ACT-0222;ACT-0223;ACT-0224;ACT-0225;ACT-0226;ACT-0227;ACT-0228;ACT-0229;ACT-0234;ACT-0240;ACT-0244;ACT-0246;ACT-0247;ACT-0248;ACT-0249;ACT-0250;ACT-0251;ACT-0252;ACT-0253;ACT-0254;ACT-0255;ACT-0256;ACT-0257;ACT-0258;ACT-0259;ACT-0260;ACT-0265;ACT-0267;ACT-0281;ACT-0282;ACT-0283;ACT-0284;ACT-0285;ACT-0293;ACT-0294;ACT-0295;ACT-0296;ACT-0297;ACT-0298;ACT-0299;ACT-0300;ACT-0301;ACT-0302;ACT-0303;ACT-0304;ACT-0305;ACT-0326;ACT-0330;ACT-0332;ACT-0333;ACT-0334;ACT-0335;ACT-0336;ACT-0337;ACT-0338;ACT-0339;ACT-0340;ACT-0341;ACT-0342;ACT-0343;ACT-0344;ACT-0345;ACT-0346;ACT-0351;ACT-0353;ACT-0366;ACT-0367;ACT-0368;ACT-0369;ACT-0370;ACT-0378;ACT-0379;ACT-0380;ACT-0381;ACT-0382;ACT-0383;ACT-0384;ACT-0385;ACT-0386;ACT-0387;ACT-0388;ACT-0389;ACT-0390;ACT-0405;ACT-0409;ACT-0411;ACT-0412;ACT-0413;ACT-0414;ACT-0415;ACT-0416;ACT-0417;ACT-0418;ACT-0419;ACT-0420;ACT-0421;ACT-0422;ACT-0423;ACT-0424;ACT-0425;ACT-0430;ACT-0440;ACT-0444;ACT-0446;ACT-0447;ACT-0448;ACT-0449;ACT-0450;ACT-0451;ACT-0452;ACT-0453;ACT-0454;ACT-0455;ACT-0456;ACT-0457;ACT-0458;ACT-0459;ACT-0460;ACT-0465;ACT-0466;ACT-0467;ACT-0468;ACT-0469;ACT-0470;ACT-0472;ACT-0473;ACT-0474;ACT-0475;ACT-0476;ACT-0478;ACT-0479;ACT-0480;ACT-0481;ACT-0482;ACT-0484;ACT-0486;ACT-0487;ACT-0488;ACT-0489;ACT-0490;ACT-0492;ACT-0493;ACT-0494;ACT-0495;ACT-0496;ACT-0498;ACT-0499;ACT-0500;ACT-0501;ACT-0502;ACT-0504;ACT-0505;ACT-0506;ACT-0507;ACT-0508;ACT-0513;ACT-0514;ACT-0515;ACT-0516;ACT-0517;ACT-0520;ACT-0521;ACT-0522;ACT-0523;ACT-0524;ACT-0526;ACT-0527;ACT-0528;ACT-0529;ACT-0530;ACT-0532;ACT-0533;ACT-0534;ACT-0535;ACT-0536;ACT-0538;ACT-0539;ACT-0540;ACT-0541;ACT-0542;ACT-0544;ACT-0545;ACT-0546;ACT-0547;ACT-0548;ACT-0550;ACT-0551;ACT-0552;ACT-0553;ACT-0554.

**Scene/preconditions/input:** Pooled obstacle collision fixture; wait for actual result panel animation before native capture. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Wait for real result-panel animations after fixture collision; capture record and settled loss.

**Observed:** `""`

**Evidence:** [FINAL_RUNTIME_RECORDS.json](Evidence/FINAL_RUNTIME_RECORDS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

### TEST-024 — Native GameOver Exit returns configured TitleInfintyRunner.

**Status:** PASS. **Features:** FEAT-008. **Representative action IDs:** ACT-0014;ACT-0017;ACT-0019;ACT-0021;ACT-0094;ACT-0097;ACT-0099;ACT-0101;ACT-0174;ACT-0177;ACT-0179;ACT-0181;ACT-0205;ACT-0208;ACT-0210;ACT-0212;ACT-0236;ACT-0239;ACT-0241;ACT-0243;ACT-0322;ACT-0325;ACT-0327;ACT-0329;ACT-0401;ACT-0404;ACT-0406;ACT-0408;ACT-0436;ACT-0439;ACT-0441;ACT-0443;ACT-0560.

**Scene/preconditions/input:** Native GameOver Exit. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.

**Expected:** Native GameOver Exit returns configured TitleInfintyRunner.

**Observed:** `""`

**Evidence:** [FINAL_RUNTIME_RECORDS.json](Evidence/FINAL_RUNTIME_RECORDS.json). **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.

## Initial failures, corrections to audit helpers and unresolved limits

- Initial TEST-002/003/004 failed because the helper searched a component GameObject rather than the TitleGUI hierarchy. Only docs helper locators were corrected; all three reruns passed. No production fix was made.
- Initial natural TEST-010 timed out after65 seconds: the player had reached distance486, collected coins and entered IsSpecial, remaining alive. Initial TEST-011 then could not stabilize the pause/restart control during that context. A separate labelled physical obstacle fixture verified failure/revive; two fresh ordinary-run restart cycles passed. No natural-failure pass was invented.
- TEST-017 recorded goal478, fixture distance479, row0 rating0 and nextUnlocked=true. The persistent level manager retained prior CurrentLevel/locks; direct scene loading did not establish a fresh level1 progression fixture. Accept only banking10000->10007 and repeated handler not adding again from the same cached Totalcoin, plus native panel activation. Do not claim a rating/unlock or production-goal pass. Its screenshot08 captures pre-settle HUD, not visual acceptance of a Win panel.
- TEST-022 extra roster/cosmetic-selection attempts timed out on audit control/tab stabilization. They are BLOCKED coverage, not reproduced game failures. Data/ownership/listener source is mapped; other legacy character models and cosmetic board selection are not runtime-verified here.
- Follow-up detailed results initially collided with the CLI wrapper filename. They were recovered from the still-loaded assembly Results/Guards through RecoverFollowupResults.cs before domain reload, with no test rerun or invented record. Raw wrapper, compiled input hashes and recovery output are retained.
- First material restoration comparison flagged17 FX materials because JSON round-trip encoded Infinity values as strings. After normalizing both representations, all181 serialized material/instancing/dirty states matched; no material was edited to satisfy comparison.
- Full production goals, fresh rating/unlock acceptance, maximum-speed natural runs, all animation ranges, every collision/equipment combination, 1080x2400 layout, phone multitouch/background behavior and live services are NOT_RUN/SOURCE_ONLY. This is a feature audit, not a claim to repeat earlier implementation acceptance.

## Preservation and Console result

- Play stopped. Original Infinity scene remains dirty at its original path. Final native private scene copy is **byte-identical** to its starting copy.
- All29 original typed cached values matched;91 temporary keys removed. Actual-user raw registry restore/readback matched all29 values/types/bytes. No owner progress is published.
- All181 material serialized states/dirty flags and121 enabled instancing states matched. The current pipeline, shadow distance60, source textures/meshes/rig/clips and local instancing work were preserved.
- Complete fresh SHA256 comparison: all1,968 Assets/Packages/ProjectSettings inputs unchanged; no missing/added file; original UserSettings exact bytes preserved. Owner dirty-status entries retained. No game-source/import/SDK setting changed.
- Unity generated three SDK paths absent at baseline; they were removed through Editor APIs. Private scene-copy verification re-encoded TimeManager without changing native values; original bytes restored through guarded Unity FileUtil after hash/value checks. No serialization-mode change.
- Console was never cleared. Start session56a414cfddeb4046863c30322ce31981/cursor470; final cursor480. **Zero new error entries**, compilationFailed=false, native Console error count0. One new captured warning (seq471) is the Unity AI Editor Account API timeout, not a first-party gameplay/account feature; it did not block the audit. Final native warning count1; warning buffer339->340. Historical error count9 is unchanged and is not9 new failures. Audit command/helper exceptions are retained separately.
- No profiler capture or phone-performance result was generated in this task. Editor gameplay evidence is not a device performance claim.

Evidence: [backup verification](Evidence/BACKUP_VERIFICATION.json), [typed/input/view restoration](Evidence/EDITOR_STATE_RESTORATION.json), [extra-cache cleanup](Evidence/EXTRA_STATE_RESTORATION.json), [native scene/material verification](Evidence/EDITOR_RESTORATION_VERIFICATION.json), [raw saves](Evidence/SAVE_RESTORATION_FINAL_READBACK.json), [time serialization recovery](Evidence/TIME_MANAGER_SERIALIZATION_RECOVERY.json), [all file bytes](Evidence/FILE_INTEGRITY.json), [Console](Evidence/Console_Final.json), [warning classification](Evidence/Console_New_Warnings.json).

## Native image evidence

Images are unchanged Unity Game View PNGs at720x1280, captured with matched native capture helper. No AI-generated mockup, screenshot backdrop substitution or color/filter treatment was used. Fixture values shown are not owner balances. Immediate frames (notably07 and08) are retained for provenance but do not establish settled-panel acceptance.

| Evidence | What it establishes |
| --- | --- |
| [Menu](Evidence/Screenshots/01_Menu.png) | Actual current startup route selector |
| [Hero](Evidence/Screenshots/02_Hero.png) / [Shop](Evidence/Screenshots/03_Shop.png) | Existing style, Santa preview, upgrade/catalog state in isolated profile |
| [Ready](Evidence/Screenshots/04_Ready.png) / [Pause](Evidence/Screenshots/05_Pause.png) / [Board](Evidence/Screenshots/06_Board.png) | Current gameplay/UI contexts; paired with frame/value records |
| [Best Score](Evidence/Screenshots/09_BestScore.png) / [settled GameOver](Evidence/Screenshots/10_Failure_Settled.png) | Actual record and result panels after animation wait; shows stale cached GameOver best0 after record4 |
| Route_GameSceneNoEnemy / Route_GamePlayCurvedVariant1/2/3 PNGs | Each corresponding short real Editor route, not completed production goals |
