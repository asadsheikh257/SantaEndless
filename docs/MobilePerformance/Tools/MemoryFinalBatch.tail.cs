public static class MemoryFinalBatch {
 public static async Task<object> Run(){var endurance=await MemoryChecks.Endurance("retained60_final",300);var cycles=await MemoryChecks.Cycles("retained60_final",5);return new{endurance,cycles,conditions=ScenarioProfiles.Conditions()};}
}
