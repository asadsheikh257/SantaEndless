public static class GoalChecks
{
 static readonly System.Collections.Generic.List<object> rows=new System.Collections.Generic.List<object>();
 static SantaEndless.UI.SantaGameUI Game=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>();
 static void Save(){System.IO.File.WriteAllText(Harness.Doc+"/Evidence/FINITE_GOAL_RUNS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));}
 static async System.Threading.Tasks.Task Stable(){await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Game&&Game.Ready,100);}
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;
  try{
   SantaEndless.UI.SantaFlow.RequestGame("Levels1");await Stable();
   for(int level=1;level<=3;level++){
    var game=Game;var a=D3GameAttribute.gameAttribute;int q=a.ScoreToWin;float start=UnityEngine.Time.realtimeSinceStartup;float sample=0;int revives=0;var samples=new System.Collections.Generic.List<object>();
    UnityEngine.Time.timeScale=4;
    while(game.CurrentPanel=="GameplayHUD" && a.life>0 && a.isPlaying){
     if(UnityEngine.Time.realtimeSinceStartup-start>450)throw new System.TimeoutException("Production goal runtime exceeded450s");
     if(a.distance>=sample){samples.Add(new{a.distance,a.coin,a.speed,a.life,time=UnityEngine.Time.time,real=UnityEngine.Time.realtimeSinceStartup});sample=a.distance+100;}
     await UiAutopilot.Drive();await Harness.Frames(1);
     if(game.CurrentPanel=="FailPanel" || game.CurrentPanel=="ExistingFeedback")break;
    }
    UnityEngine.Time.timeScale=1;
    await Harness.Until(()=>game.CurrentPanel!="GameplayHUD",20);
    if(game.CurrentPanel=="ExistingFeedback")game.Command("feedbackDone");
    await Harness.Frames(3);
    if(game.CurrentPanel=="FailPanel" && a.distance<q){
     // A native failure is evidence, not an automatic success. Resume the same preserved progress through paid revive.
     rows.Add(new{level,status="ATTEMPT_FAILED_BELOW_GOAL",q,a.distance,samples});Save();
     game.Command("revive");revives++;await Harness.Until(()=>a.life>0&&!a.pause,15);
     UnityEngine.Time.timeScale=4;
     while(a.life>0&&a.isPlaying&&game.CurrentPanel=="GameplayHUD"){if(UnityEngine.Time.realtimeSinceStartup-start>450)throw new System.TimeoutException();await UiAutopilot.Drive();await Harness.Frames(1);}
     UnityEngine.Time.timeScale=1;await Harness.Until(()=>game.CurrentPanel!="GameplayHUD",20);if(game.CurrentPanel=="ExistingFeedback")game.Command("feedbackDone");await Harness.Frames(3);
    }
    bool complete=game.CurrentPanel=="CompletePanel"&&a.distance>=q;
    var result=new{level,route=game.Route,status=complete?"PASS":"FAIL",q,automaticTarget=q*4,a.distance,automaticThresholdReached=a.distance>q*4,revives,elapsedReal=UnityEngine.Time.realtimeSinceStartup-start,gameClockMultiplier=4,method="Original production goals, speeds, collision and generated obstacles; normal keyboard avoidance. Editor clock4x for duration only; not a performance sample or phone result.",samples,shot=Harness.Shot("Level"+level+"_Actual_Complete"),rating=D3LevelSystemManager.Instance.LevelSystenData[level-1].LevelRating,nextVisible=game.nextButton.gameObject.activeInHierarchy};rows.Add(result);Save();
    if(!complete)throw new System.Exception("Level "+level+" did not complete");
    if(level<3){var next=game.nextButton;await Harness.Click(next);await Stable();if(Game.Route!="Levels"+(level+1))throw new System.Exception("Next route mismatch");}
    else{int previous=UnityEngine.SceneManagement.SceneManager.sceneCount;game.Command("next");await Harness.Frames(3);if(game.nextButton.gameObject.activeInHierarchy||Game!=game||previous!=UnityEngine.SceneManagement.SceneManager.sceneCount)throw new System.Exception("Final level Next bounds");}
   }
   return new{levels=3,status="PASS"};
  }finally{UnityEngine.Time.timeScale=1;UnityEditor.EditorApplication.isPaused=true;}
 }
}
