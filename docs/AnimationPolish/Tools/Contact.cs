public static class Collision {
 public static async Task<object> Run(){
   var log=new List<object>();
   for(int trial=0;trial<2;trial++){
     EditorApplication.isPaused=false;Time.timeScale=1;
     await CaptureSupport.Stable();
     if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
     await Harness.Resolution(720,1280);
     var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;ui.shop.selectPlayer=0;
     PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetInt("Life",20);ui.Show("HomePanel");
     SantaEndless.UI.SantaFlow.Select("Infinity");UnityEngine.Random.InitState(12345);
     ui.Command("play");await CaptureSupport.Stable("GameplayHUD");await Harness.Frames(8);
     var g=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
     g.Command("start");await Harness.GameSeconds(2.4f);
     var enemy=D3EnemyController.instance;var p=D3Controller.instace;
     var hit=typeof(D3EnemyController).GetField("hitPlayer",BindingFlags.NonPublic|BindingFlags.Instance);
     void Observe(string step){
        log.Add(new{trial,step,snap=Harness.Snapshot(),enemy.statusPlay,enemy.mesh,enemyPosition=enemy.transform.position.ToString(),hits=hit.GetValue(enemy),visible=(bool)enemy.GetComponentInChildren<SkinnedMeshRenderer>(),lives=D3GameData.LoadLife(),p.ColActivate});
        File.WriteAllText(Harness.Doc+"/Evidence/RuntimeTests/Contact.json",JsonConvert.SerializeObject(log,Formatting.Indented));
     }
     Observe("settled");
     p.ItemImmortality(6);
     for(int j=0;j<3;j++){
       var obstacle=GameplayChecks.Spawn(D3Item.TypeItem.Obstacle);obstacle.transform.position=p.transform.position+new Vector3(0,.3f,2);
       await Harness.GameSeconds(.45f);Observe("contact"+j);
     }
     await Harness.GameSeconds(.6f);Observe("pursuit");
     if(D3GameAttribute.gameAttribute.life>0){
       p._ImmortalityTime=0;p.IsImmortality=false;
       var obstacle=GameplayChecks.Spawn(D3Item.TypeItem.Obstacle);obstacle.transform.position=p.transform.position+new Vector3(0,.3f,2);
     }
     await Harness.Until(()=>g.CurrentPanel=="FailPanel"||g.CurrentPanel=="ExistingFeedback",12);
     if(g.CurrentPanel=="ExistingFeedback")g.Command("feedbackDone");
     await CaptureSupport.Stable("FailPanel");Observe("failed");int wallet=D3GameData.LoadLife();
     g.Command("revive");await CaptureSupport.Stable("GameplayHUD");await Harness.Delay(.65f);Observe("revived");
     if(D3GameData.LoadLife()!=wallet-1||D3GameAttribute.gameAttribute.life<=0)throw new Exception("revive");
     g.Command("pause");g.Command("retry");await CaptureSupport.Stable("GameplayHUD");log.Add(new{trial,step="retry",snap=Harness.Snapshot(),previousEnemyReleased=!enemy,previousPlayerReleased=!p});
     File.WriteAllText(Harness.Doc+"/Evidence/RuntimeTests/Contact.json",JsonConvert.SerializeObject(log,Formatting.Indented));
     if(D3GameAttribute.gameAttribute.distance!=0)throw new Exception("distance");
   }
   SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");EditorApplication.isPaused=true;return log.Count;
 }
}
