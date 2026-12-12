public static class SupplementaryNativeChecks {
 public static async Task<object> Run(){var effects=await EffectDiagnosticsBatch.Run();await ScenarioProfiles.Setup("Ordinary");EditorApplication.isPaused=true;var finalRenderEvents=await MobileFrameDebug.Capture("ordinary_objects_retained60",0);ScenarioProfiles.Cleanup();EditorApplication.isPaused=true;var threads=AllThreadAnalysis.Run();return new{effects,finalRenderEvents,threads};}
}
