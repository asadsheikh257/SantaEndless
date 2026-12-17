using System;
using System.IO;
using System.Threading.Tasks;
using SantaEndless.Gifts.Tests;
public static class FUVerifyCore {
 public static async Task<string> Run(){
  FU.Safe();var checks=new System.Collections.Generic.List<object>();
  void Add(string label,string result){checks.Add(new{label,result,utc=DateTime.UtcNow});FU.Save("CORE_RESULTS.json",checks);}
  Add("production-accounting",GiftChecks.Run());Add("production-v2-protection",GiftV2Checks.Run());Add("98-independent-input-states",FUEconomyCases.Run());Add("native-migration",FUNativeMigration.Run());
  Add("native-boot-motion",await FUGaitReview.Run());Add("frozen-original-final-instancing",await FURenderAB.Run());Add("actual-cpu-allocation-stacks",await FUAllocations.Run());await FU.Home();return "Core observations recorded; visual and long-running acceptance remain separate";
 }
}
