public static class Routes {
 const string Dir=Harness.Doc+"/Evidence/RuntimeTests/";
 static async Task Home(){
   EditorApplication.isPaused=false;Time.timeScale=1;
   await CaptureSupport.Stable();
   if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
   var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
   ui.shop.selectPlayer=0;PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetInt("Life",20);ui.Show("HomePanel");
 }
 static async Task Enter(string route){
   var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
   if(route.StartsWith("Levels")){
     int id=int.Parse(route.Substring(6))-1;
     D3LevelSystemManager.Instance.LevelSystenData[id].LevelLocked=false;ui.Command("levels");ui.Command("selectLevel",id);
   }else{ui.Command("modes");ui.Command("selectMode",route=="Infinity"?0:1);}
   UnityEngine.Random.InitState(12345);ui.Command("play");await CaptureSupport.Stable("GameplayHUD");
 }
 static async Task Start(string route){
   var g=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
   if(g.Route!=route)throw new Exception(g.Route);
   await Harness.Frames(5);if(!g.gui.AutoRun)g.Command("start");
   await Harness.Frames(5);
 }
 public static async Task<object> Inspect(){
   var rows=new List<object>();
   int index=0;
   foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}){
     await Home();int w=new[]{720,1080,768,720,1080}[index];int h=new[]{1280,2400,1024,1280,2400}[index++];
     await Harness.Resolution(w,h);await Enter(route);await Start(route);
     var p=D3Controller.instace;var c=D3CameraFollow.Instance.GetComponent<Camera>();
     var anim=p.GetComponent<Animator>();var a=D3GameAttribute.gameAttribute;
     var skin=p.GetComponentInChildren<SkinnedMeshRenderer>();var mesh=new Mesh();
     var vertices=new List<Vector3>();var samples=new List<object>();
     bool flip=false;float low=1,high=0,xmin=1,xmax=0;
     p.JumpDouble(6);Time.captureFramerate=30;
     try{
       for(int i=0;i<86;i++){
          if(i==2||i==8)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.W));
          if(i==3||i==9)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
          await Awaitable.EndOfFrameAsync();
          skin.BakeMesh(mesh);mesh.GetVertices(vertices);
          var mat=skin.transform.localToWorldMatrix;
          var vp=c.projectionMatrix*c.worldToCameraMatrix*mat;
          float l=1,r=0,b=1,t=0,minY=999;
          foreach(var v in vertices){var q=vp.MultiplyPoint(v)*.5f+Vector3.one*.5f;l=Mathf.Min(l,q.x);r=Mathf.Max(r,q.x);b=Mathf.Min(b,q.y);t=Mathf.Max(t,q.y);minY=Mathf.Min(minY,mat.MultiplyPoint3x4(v).y);}
          low=Mathf.Min(low,b);high=Mathf.Max(high,t);xmin=Mathf.Min(xmin,l);xmax=Mathf.Max(xmax,r);
          var s=anim.GetCurrentAnimatorStateInfo(0);flip|=s.IsName("JumpSecond");
          samples.Add(new{i,frame=Time.frameCount,l,r,b,t,minY,ground=p.characterController.isGrounded,root=p.transform.position.ToString(),cam=c.transform.position.ToString(),s.shortNameHash,skin.isVisible});
          if(i==24||i==77)await CaptureSupport.Shot(route+"_"+w+"_"+(i==24?"Air":"Land"),"GameplayHUD");
          await Awaitable.NextFrameAsync();
       }
     }finally{Time.captureFramerate=0;Object.Destroy(mesh);}
     var game=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
     game.Command("pause");float score=a.distance;await Harness.Frames(10);bool held=a.distance==score;game.Command("resume");await Harness.Frames(8);
     rows.Add(new{route,w,h,low,high,xmin,xmax,flip,held,resumed=a.distance>score,ground=p.characterController.isGrounded,skins=p.GetComponentsInChildren<SkinnedMeshRenderer>().Length,materials=skin.sharedMaterials.Select(m=>new{m.name,m.renderQueue,shader=m.shader.name}),anim.applyRootMotion,anim.cullingMode,samples});
     File.WriteAllText(Dir+"Framing.json",JsonConvert.SerializeObject(rows,Formatting.Indented));
   }
   await Home();EditorApplication.isPaused=true;return rows.Count;
 }
 public static async Task<object> Levels(){
   await Home();await Harness.Resolution(720,1280);await Enter("Levels1");
   var rows=new List<object>();
   try{
     for(int i=1;i<=3;i++){
       await Start("Levels"+i);var p=D3Controller.instace;var g=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
       var a=D3GameAttribute.gameAttribute;int bank=D3GameData.LoadCoin();int lives=D3GameData.LoadLife();
       int frame=Time.frameCount;var start=Harness.Snapshot();int boosts=0;int shields=0;
       Time.timeScale=10;
       await Harness.Until(()=>{
          if(Time.frameCount%120==0) File.WriteAllText("Temp/finite.txt",i+" "+a.distance+" / "+a.ScoreToWin*4+" "+g.CurrentPanel+" "+a.pause+" "+a.UseStartSystem);
          if(p&&p.EnableControl&&!p.isSprint&&!p.IsSpecial&&p.characterController.isGrounded&&p.timeSprint<=0&&a.isPlaying&&!a.pause){p.Sprint(20,15);boosts++;}
          if(p&&p._ImmortalityTime<1){p.ItemImmortality(7);shields++;}
          if(g.CurrentPanel=="ExistingFeedback")g.Command("feedbackDone");
          return g.CurrentPanel=="CompletePanel"||g.CurrentPanel=="FailPanel";
       },400);
       Time.timeScale=1;await Harness.Frames(10);
       rows.Add(new{i,start,end=Harness.Snapshot(),frames=Time.frameCount-frame,boosts,shields,bank,bankAfter=D3GameData.LoadCoin(),lives,livesAfter=D3GameData.LoadLife(),stars=SantaEndless.UI.SantaGameUI.Rating(a.distance,a.ScoreToWin),next=g.nextButton.gameObject.activeInHierarchy,locks=D3LevelSystemManager.Instance.LevelSystenData.Select(l=>l.LevelLocked).ToArray()});
       File.WriteAllText(Dir+"Levels.json",JsonConvert.SerializeObject(rows,Formatting.Indented));
       await CaptureSupport.Shot("Goal"+i,g.CurrentPanel);if(g.CurrentPanel!="CompletePanel")throw new Exception("Failed "+i);
       if(i<3){g.Command("next");await CaptureSupport.Stable("GameplayHUD");}
     }
     await Home();return rows.Count;
   }finally{Time.timeScale=1;EditorApplication.isPaused=true;}
 }
}
