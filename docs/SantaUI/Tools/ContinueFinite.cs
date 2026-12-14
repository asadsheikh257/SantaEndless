public static class ContinueFinite
{
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;var rows=new System.Collections.Generic.List<object>();
  // This isolated test profile exhausted its five profiling credits. Refill only the fixture wallet, then use the real paid revive control.
  UnityEngine.PlayerPrefs.SetInt("Life",80);
  try{
   for(int level=2;level<=3;level++){
    var game=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>();var a=D3GameAttribute.gameAttribute;int q=a.ScoreToWin;float start=UnityEngine.Time.realtimeSinceStartup;int revives=0;var samples=new System.Collections.Generic.List<object>();float next=0;
    while(game.CurrentPanel!="CompletePanel"){
     if(UnityEngine.Time.realtimeSinceStartup-start>450)throw new System.TimeoutException("Finite continuation450s");
     if(game.CurrentPanel=="ExistingFeedback"){game.Command("feedbackDone");await Harness.Frames(2);continue;}
     if(game.CurrentPanel=="FailPanel"){revives++;await Harness.Click(game.reviveButton);await Harness.Until(()=>a.life>0&&!a.pause,15);}
     UnityEngine.Time.timeScale=4;
     while(game.CurrentPanel=="GameplayHUD"&&a.life>0&&a.isPlaying){if(a.distance>=next){samples.Add(new{a.distance,a.speed,a.coin});next=a.distance+100;}await UiAutopilot.Drive();await Harness.Frames(1);}
     UnityEngine.Time.timeScale=1;await Harness.Until(()=>game.CurrentPanel!="GameplayHUD",20);
    }
    rows.Add(new{level,route=game.Route,status="PASS",q,a.distance,automaticThresholdReached=a.distance>4*q,revives,samples,shot=Harness.Shot("Final_Level"+level+"_Actual_Complete"),nextVisible=game.nextButton.gameObject.activeInHierarchy,scope="Same original goal and run progress; normal keyboard input, real paid revive, isolated fixture Life refill80 before continuation; clock4x is not performance evidence"});System.IO.File.WriteAllText(Harness.Doc+"/Evidence/FINAL_FINITE_CONTINUATION.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));
    if(a.ScoreToWin!=q||a.distance<q)throw new System.Exception("Goal mutated or incomplete");
    if(level<3){await Harness.Click(game.nextButton);await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>().Route=="Levels3",80);}
    else {game.Command("next");await Harness.Frames(3);if(game.nextButton.gameObject.activeInHierarchy||SantaEndless.UI.SantaFlow.Busy)throw new System.Exception("Final bound");}
   }return new{levels=rows.Count,status="PASS"};
  }finally{UnityEngine.Time.timeScale=1;UnityEditor.EditorApplication.isPaused=true;}
 }
}
