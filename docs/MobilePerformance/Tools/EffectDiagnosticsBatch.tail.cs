public static class EffectDiagnosticsBatch {
 public static async Task<object> Run(){var results=new List<object>();foreach(string scenario in new[]{"Shield","Magnet","Bike","Jetpack"})results.Add(await EffectAttribution.Capture(scenario));return results;}
}
