public static class FinalValidation {
 public static async Task<object> Run(){var completed=new List<string>();
  for(int i=0;i<2;i++){await ScenarioProfiles.Capture("retained60_repeat"+i,"Ordinary",180);completed.Add("Repeated ordinary profile "+i);}
  foreach(string scene in new[]{"GameSceneinfintyRunner","GamePlayCurvedVariant2","GamePlayCurvedVariant3"}){await FunctionalValidation.Gameplay(scene);completed.Add(scene+" functional checks");}
  await QualityMotionChecks.Run();completed.Add("Five-route normal/maximum readability fixture");
  File.WriteAllText(Harness.Doc+"/Evidence/FINAL60_FUNCTIONAL_BATCH.json",JsonConvert.SerializeObject(new{completed,shadowDistance=QualitySettings.shadowDistance,conditions=ScenarioProfiles.Conditions(),completedSuccessfully=true,utc=DateTime.UtcNow.ToString("o")},Formatting.Indented));
  return new{completed};
 }
}
