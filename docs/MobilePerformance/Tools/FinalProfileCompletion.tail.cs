public static class FinalProfileCompletion {
 public static async Task<object> Run(){
  // Game scenes have already applied the unchanged native 60 target. Re-record menu/title with that same inherited cap.
  if(Application.targetFrameRate!=60)throw new Exception("Expected native game cap before matched menu repetition");
  await ScenarioProfiles.Capture("retained60","Menu");await ScenarioProfiles.Capture("retained60","Hero");
  await ScenarioProfiles.Matrix("retained60",0);await ScenarioProfiles.Matrix("retained60",5);
  await AdditionalProfiles.Run("retained60");await AdditionalProfiles.Startup("retained60");
  NativeAnalysis.Analyze("Temp/MobilePerformance/before_Startup_720.data","before_Startup_720");
  return new{completed=true,phase="retained60",conditions=ScenarioProfiles.Conditions()};
 }
}
