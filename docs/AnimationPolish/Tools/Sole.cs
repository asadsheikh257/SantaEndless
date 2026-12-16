public static class Sole {
 public static async Task Probe(){
   EditorApplication.isPaused=false;
   var p=D3Controller.instace;
   var skin=p.GetComponentInChildren<SkinnedMeshRenderer>();var animator=p.GetComponent<Animator>();
   var mesh=new Mesh();var vertices=new List<Vector3>();var visual=p.transform.Find("SantaVisual");
   var rows=new List<object>();var a=D3GameAttribute.gameAttribute;
   try{
     Time.captureFramerate=60;a.speed=12.5f;
     for(int j=0;j<222;j++){
       if(j==149)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.S));
       if(j==150)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
       await Awaitable.EndOfFrameAsync();
       var s=animator.GetCurrentAnimatorStateInfo(0);
       float floor(){
         skin.BakeMesh(mesh);mesh.GetVertices(vertices);var mat=skin.transform.localToWorldMatrix;float min=999;
         foreach(var v in vertices)min=Math.Min(min,mat.MultiplyPoint3x4(v).y);
         return min;
       }
       var rest=visual.localPosition;
       float y=floor();
       visual.localPosition=rest+Vector3.up*.022f;float adjusted=floor();visual.localPosition=rest;
       rows.Add(new{j,s.normalizedTime,run=s.IsName("Rum"),slide=s.IsName("Sliding"),rest=rest.y,y,adjusted,ground=p.characterController.isGrounded,
        left=animator.GetBoneTransform(HumanBodyBones.LeftFoot).position.ToString("F5"),right=animator.GetBoneTransform(HumanBodyBones.RightFoot).position.ToString("F5")});
       await Awaitable.NextFrameAsync();
     }
   }finally{Time.captureFramerate=0;Object.Destroy(mesh);EditorApplication.isPaused=true;}
   File.WriteAllText(Harness.Doc+"/Evidence/RuntimeTests/SoleProbe.json",JsonConvert.SerializeObject(rows,Formatting.Indented));
 }
}
