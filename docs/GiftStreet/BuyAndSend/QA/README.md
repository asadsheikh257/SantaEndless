# Isolated accounting and menu checks

Use Python 3 and the .NET 8 SDK. From the repository root on this review branch, run the following.

```text
python docs/GiftStreet/BuyAndSend/QA/run.py
```

When using the local kit, pass the Unity project root with the --project option after applying the patch. The script compiles the working copy in a temporary directory. It reads the existing street catalog and links the actual ledger, wallet, Home, panel, timing, permit, game data and accounting checks. It runs 553 core assertions, 206 protection and purchase assertions and 104 simulated wallet and Home flow assertions.

The small stand-ins for engine types in Doubles.cs.txt isolate the wallet and UI state machine. The harness supplies fake input and a fake stage, controls completion of loading and uses an in-memory preference store. It never opens Unity or any real save. The test doubles stay outside Assets. It cannot test real prefab loading, raycasts, Animator state, platform save durability, Editor authoring or native level events. Follow UNITY_HANDOFF.md in the parent folder to finish those checks.
