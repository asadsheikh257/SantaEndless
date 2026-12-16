public static class Film {
 static string folder=Harness.Doc+"/Evidence/Videos/";
 static Key key;
 static void Keys(){
    if(InputState.currentUpdateType==InputUpdateType.Dynamic)
      InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));
 }
 static int count;
 static bool done;
 static readonly List<object> rows=new List<object>();
 static System.Collections.IEnumerator Record(string name,int n,Action<int> drive){
    var baked=new Mesh();var points=new List<Vector3>();var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
    var end=new WaitForEndOfFrame();
    var watch=System.Diagnostics.Stopwatch.StartNew();
    rows.Clear();count=0;
    try{
     using(var stream=File.Create("Temp/"+name+".rgb")){
      for(int i=0;i<n;i++){
        key=Key.None;drive(i);
        yield return end;
        tex.ReadPixels(new Rect(0,0,tex.width,tex.height),0,0,false);
        var pixels=tex.GetRawTextureData();
        stream.Write(pixels,0,pixels.Length);
        var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;
        var e=D3EnemyController.instance;
        var f=D3CameraFollow.Instance;
        var anim=p?p.GetComponent<Animator>():null;
        float minY=0;Vector3 foot=Vector3.zero,head=Vector3.zero;
        if(f&&p){
           Camera c=f.GetComponent<Camera>();
           if(name.StartsWith("Run")||name=="Slide"){
              var skin=p.GetComponentInChildren<SkinnedMeshRenderer>();skin.BakeMesh(baked);baked.GetVertices(points);
              var matrix=skin.transform.localToWorldMatrix;minY=1000;
              foreach(var v in points) minY=Mathf.Min(minY,matrix.MultiplyPoint3x4(v).y);
           }
           foot=c.WorldToViewportPoint(p.transform.position);
           head=c.WorldToViewportPoint(anim.GetBoneTransform(HumanBodyBones.Head).position);
        }
        rows.Add(new{i,minY,frame=Time.frameCount,render=Time.renderedFrameCount,gameTime=Time.timeAsDouble,dt=Time.deltaTime,
          panel=CaptureSupport.Screen.CurrentPanel,input=key.ToString(),speed=a?a.speed:0,metres=a?a.distance:0,
          life=a?a.life:0,roll=p&&p.isRoll,shield=p&&p.IsImmortality,bike=p&&p.isSprint,
          grounded=p&&p.characterController.isGrounded,state=anim?anim.GetCurrentAnimatorStateInfo(0).shortNameHash:0,
          clip=anim?string.Join("+",anim.GetCurrentAnimatorClipInfo(0).Where(x=>x.weight>.1f).Select(x=>x.clip.name)):"",
          runner=p?p.transform.position.ToString("F3"):"",camera=f?f.transform.position.ToString("F3"):"",
          foot=foot.ToString("F4"),head=head.ToString("F4"),chaser=e&&e.GetComponentInChildren<SkinnedMeshRenderer>()!=null,enemyStopped=e&&!e.statusPlay});
        count++;
      }
     }
    }finally{
       Object.Destroy(baked);Object.Destroy(tex);key=Key.None;done=true;
       File.WriteAllText(folder+name+".json",JsonConvert.SerializeObject(new{name,count,width=Screen.width,height=Screen.height,wallSeconds=watch.Elapsed.TotalSeconds,rows}));
    }
 }
 static async Task Take(string name,int n,Action<int> drive){
    done=false;Time.captureFramerate=30;await Harness.Frames(3);
    InputSystem.onAfterUpdate+=Keys;
    try{
      CaptureSupport.Screen.StartCoroutine(Record(name,n,drive));
      await Harness.Until(()=>done,420);
      if(count!=n)throw new Exception(name+" stopped at "+count);
    }finally{Time.captureFramerate=0;InputSystem.onAfterUpdate-=Keys;InputState.Change(Keyboard.current,new KeyboardState());}
 }
 static async Task Main(int w=720,int h=1280){
    EditorApplication.isPaused=false;Time.timeScale=1;
    await CaptureSupport.Stable();
    if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
    await Harness.Resolution(w,h);
    var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
    ui.shop.selectPlayer=0;PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetInt("Life",20);ui.Show("HomePanel");
 }
 static async Task Game(float speed=7){
    await Main();SantaEndless.UI.SantaFlow.Select("Infinity");UnityEngine.Random.InitState(12345);
    ((SantaEndless.UI.SantaMainUI)CaptureSupport.Screen).Command("play");await CaptureSupport.Stable("GameplayHUD");
    await Harness.Frames(5);((SantaEndless.UI.SantaGameUI)CaptureSupport.Screen).Command("start");
    D3GameAttribute.gameAttribute.speed=speed;await Harness.Frames(3);
 }
 public static async Task<object> Short(){
    await Game();var p=D3Controller.instace;p.JumpDouble(6);
    await Take("Double",115,i=>{if(i==7||i==13)key=Key.W;});
    EditorApplication.isPaused=true;return count;
 }
 public static async Task<object> Mixed(){
    await Game();var p=D3Controller.instace;
    await Take("Mixed",1800,i=>{
        if(i>90&&p._ImmortalityTime<1)p.ItemImmortality(10);
        int t=i%210;
        if(t==6||t==57)key=Key.A;
        if(t==22||t==42)key=Key.D;
        if(t==70||t==150||t==156)key=Key.W;
        if(t==104)key=Key.S;
        if(t==144)p.JumpDouble(4);
    });
    EditorApplication.isPaused=true;return Harness.Snapshot();
 }
 public static async Task<object> Clips(){
    await Main();var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
    await Take("Menu",180,i=>{if(i==52)ui.Command("characters");if(i==80)ui.Command("browse",1);if(i==105)ui.Command("browse",0);if(i==130)ui.Command("home");});
    foreach(float speed in new[]{7f,12.5f,18f}){
       await Game(speed);await Take("Run"+(int)(speed*10),86,i=>{});
    }
    await Game();await Take("Lanes",120,i=>{if(i%48==0||i%48==36)key=Key.A;if(i%48==12||i%48==24)key=Key.D;});
    await Game();await Take("Jump",98,i=>{if(i==5||i==49)key=Key.W;});
    await Game();GameplayChecks.Spawn(D3Item.TypeItem.ItemSprint);await Take("Boost",100,i=>{});
    await Game();await Take("Slide",105,i=>{if(i==7||i==54){key=Key.S;var obstacle=GameplayChecks.Spawn(D3Item.TypeItem.Obstacle_Roll);obstacle.transform.position=D3Controller.instace.transform.position+Vector3.forward*3;}});
    await Game();await Take("Chase",138,i=>{var e=D3EnemyController.instance;if(i==63||i==78||i==93)e.ResetCount();});
    EditorApplication.isPaused=true;return count;
 }
}
