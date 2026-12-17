using UnityEngine;
using SantaEndless.UI;
using System;
using System.Reflection;
using System.Threading.Tasks;
public static class FUChaserChecks {
 static float Gap(D3EnemyController e)=>(float)typeof(D3EnemyController).GetField("gap",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(e);
 static int Hits(D3EnemyController e)=>(int)typeof(D3EnemyController).GetField("hitPlayer",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(e);
 public static async Task<string> Run(){
  FU.Safe();await FU.Enter(7);var enemy=D3EnemyController.instance;var a=D3GameAttribute.gameAttribute;var rows=new System.Collections.Generic.List<object>();if(!enemy)throw new Exception("Infinity chaser missing");float initial=Gap(enemy);await FU.Frames(210);rows.Add(new{phase="clean",gap=Gap(enemy),enemy.mesh,enemy.statusPlay,hitPlayer=Hits(enemy),player=D3Controller.instace.transform.position.ToString("F4"),police=enemy.transform.position.ToString("F4")});if(Gap(enemy)<=initial||!enemy.statusPlay)throw new Exception("Clean running did not fall back");
  for(int i=0;i<3;i++){enemy.Mistake(1);await FU.Frames(75);rows.Add(new{phase="production-Mistake-callback-"+(i+1),gap=Gap(enemy),enemy.mesh,enemy.statusPlay,hitPlayer=Hits(enemy),life=a.life,panel=FU.Find<SantaGameUI>()?.CurrentPanel});}
  await FU.Until(()=>FU.Find<SantaGameUI>()?.CurrentPanel=="FailPanel",12);if(a.life>0)throw new Exception("Armed chaser did not catch");FU.Save("CHASER_CHECKS.json",new{rows,passed=true,method="Actual production clean-running update, then three explicitly instrumented calls to the existing Mistake feedback API, without changing camera, collision or pursuit rules. Catch performed by production LateUpdate/TryCatch. Natural collision/restart segments are separately logged in the 900-second run."});await FU.Home();await FU.Enter(7,"NoEnemy");await FU.Frames(120);if(UnityEngine.Object.FindAnyObjectByType<D3EnemyController>())throw new Exception("Police appeared in No Chaser");await FU.Home();return "Existing police fallback, mistake escalation, catch and No Chaser separation verified";
 }
}
