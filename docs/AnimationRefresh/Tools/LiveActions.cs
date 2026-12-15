public static class LiveActions {
 static System.Collections.Generic.List<object> rows=new System.Collections.Generic.List<object>();
 static object State(string label){var p=D3Controller.instace;var a=p.GetComponent<UnityEngine.Animator>();var s=a.GetCurrentAnimatorStateInfo(0);var next=a.GetNextAnimatorStateInfo(0);var hip=a.GetBoneTransform(UnityEngine.HumanBodyBones.Hips);var cc=p.GetComponent<UnityEngine.CharacterController>();return new{label,frame=UnityEngine.Time.frameCount,time=UnityEngine.Time.time,render=UnityEngine.Time.renderedFrameCount,root=p.transform.position.ToString("F5"),hips=hip.position.ToString("F5"),left=a.GetBoneTransform(UnityEngine.HumanBodyBones.LeftFoot).position.ToString("F5"),right=a.GetBoneTransform(UnityEngine.HumanBodyBones.RightFoot).position.ToString("F5"),cc.isGrounded,p.isRoll,p.isDoubleJump,timesliding=p.GetComponent<D3AnimationManager>().timesliding,state=s.shortNameHash,s.normalizedTime,s.speed,s.speedMultiplier,next=next.shortNameHash,clips=a.GetCurrentAnimatorClipInfo(0).Select(x=>new{clip=x.clip.name,x.weight}),jumpRate=a.GetFloat("JumpSpeed"),ground=a.GetBool("AnimationGrounded"),cadence=a.GetFloat("NormalRunCadence"),stride=a.GetFloat("GroundedRunStride"),game=Harness.Snapshot()};}
 public static async System.Threading.Tasks.Task<object> First(){
  UnityEditor.EditorApplication.isPaused=false;UnityEngine.Time.timeScale=1;await CaptureSupport.Stable("HomePanel");await Harness.Resolution(720,1280);await CaptureSupport.Shot("Integrated_Home_First","HomePanel");
  UnityEngine.Random.InitState(12345);SantaEndless.UI.SantaFlow.Select("Infinity");await CaptureSupport.Click("play");await CaptureSupport.Stable("GameplayHUD");await Harness.Delay(.2f);rows.Add(State("Ready"));await CaptureSupport.Shot("Integrated_Ready_First","GameplayHUD");
  await CaptureSupport.Click("start");await Harness.Delay(.25f);rows.Add(State("Run"));await CaptureSupport.Shot("Integrated_Run_First","GameplayHUD");
  foreach(var action in new[]{"Jump","Roll","Double"}){
   NormalRunDriver.Stop();if(action=="Double") D3Controller.instace.JumpDouble(10); await Harness.Tap(action=="Roll"?UnityEngine.InputSystem.Key.S:UnityEngine.InputSystem.Key.W);
   for(int i=0;i<12;i++){await Harness.Delay(.08f);if(action=="Double"&&i==0)await Harness.Tap(UnityEngine.InputSystem.Key.W);rows.Add(State(action+"_"+i));await CaptureSupport.Shot("Integrated_"+action+"_"+i.ToString("D2"),"GameplayHUD");}
  }
  System.IO.File.WriteAllText(Harness.Doc+"/Evidence/FIRST_LIVE_ACTIONS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));UnityEditor.EditorApplication.isPaused=true;return new{frames=rows.Count,snapshot=Harness.Snapshot()};
 }
}
