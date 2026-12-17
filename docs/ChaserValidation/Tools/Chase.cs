public static partial class Chase {
 static string folder=File.ReadAllText("Temp/root.txt").Trim()+"/";
 static string setting=>File.ReadAllText("Temp/job.txt").Trim();
 static string seq;
 static int seed=12345;
 static SantaEndless.UI.SantaGameUI ui;
 static D3Controller p;
 static D3GameAttribute a;
 static D3GameController game;
 static D3EnemyController enemy;
 static Transform rig;
 static Animator anim;
 static Key key;
 static int lane,iteration;static float next;
 static readonly Collider[] hits=new Collider[512];
 static void Input(){
  if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Keyboard.current,key==Key.None?new KeyboardState():new KeyboardState(key));
 }
 static void Save(string file,object value)=>File.WriteAllText(folder+file,JsonConvert.SerializeObject(value,Formatting.Indented));
 static async Task Home(int w=720,int h=1280){
  EditorApplication.isPaused=false;Time.timeScale=1;Time.captureFramerate=0;QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
  await CaptureSupport.Stable();
  if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
  if(Screen.width!=w||Screen.height!=h)await Harness.Resolution(w,h);
 }
 static async Task Enter(float speed,int fps,string route="Infinity",int id=0,int w=720,int h=1280){
  await Home(w,h);
  var menu=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
  var item=menu.shop.ListItemShop[menu.characters[id].catalogIndex];PlayerPrefs.SetInt(item.Name+item.ID,1);
  menu.Command("characters");menu.Command("browse",id);if(menu.shop.selectPlayer!=id)menu.Command("confirmCharacter");menu.Command("home");
  PlayerPrefs.SetInt("Life",20);PlayerPrefs.SetInt("HoveBoard",20);
  if(route.StartsWith("Levels")){
   // Isolated test progress unlocks the existing level controls.
   foreach(var level in D3LevelSystemManager.Instance.LevelSystenData)level.LevelLocked=false;
   D3LevelSystemManager.Instance.SaveToMemory();
   menu.Command("levels");menu.Command("selectLevel",int.Parse(route.Substring(6))-1);
  }else{menu.Command("modes");menu.Command("selectMode",route=="Infinity"?0:1);}
  if(SantaEndless.UI.SantaFlow.SelectedRoute!=route)throw new Exception("Menu selection failed "+route);
  UnityEngine.Random.InitState(seed);menu.Command("play");
  await CaptureSupport.Stable("GameplayHUD");ui=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
  await Harness.Frames(12);p=D3Controller.instace;a=D3GameAttribute.gameAttribute;game=D3GameController.instace;anim=p.GetComponent<Animator>();
  if(ui.Route!=route||game.selectPlayer!=id)throw new Exception("Route "+ui.Route+" selected "+game.selectPlayer);
  if(!File.Exists(folder+"Verification/RouteSettings_"+route+".json"))
   Save("Verification/RouteSettings_"+route+".json",new{route,game.UseEnemyFollower,game.speedAddEveryDistance,game.speedAdd,game.speedMax,game.countAddSpeed,Time.maximumDeltaTime,Time.fixedDeltaTime,Application.unityVersion,quality=QualitySettings.names[QualitySettings.GetQualityLevel()],QualitySettings.shadowDistance,SystemInfo.graphicsDeviceName,SystemInfo.graphicsDeviceVersion,SystemInfo.processorType,SystemInfo.systemMemorySize,p.characterController.height,p.characterController.radius,scale=p.transform.lossyScale.ToString()});
  if(speed>0){game.speedAddEveryDistance=1000000;a.speed=speed;p.speedMove=speed;}
  lane=iteration=0;next=0;key=Key.None;enemy=null;rig=null;Time.captureFramerate=fps;UnityEngine.Random.InitState(seed);
  if(fps>0&&!ui.gui.AutoRun)await Awaitable.EndOfFrameAsync();
  if(!ui.gui.AutoRun)ui.Command("start");
 }
 static void Bind(){
  if(!enemy&&D3EnemyController.instance){enemy=D3EnemyController.instance;rig=enemy.GetComponentsInChildren<Transform>(true).First(x=>x.name=="Bip001 Spine");}
 }
 static void Inventory(string label){
  Bind();
  var all=Object.FindObjectsByType<D3Item>().Where(x=>x.itemActive&&x.typeItem!=D3Item.TypeItem.Coin&&x.GetComponent<Collider>()).Select(x=>{var c=x.GetComponent<Collider>();return new{x.name,x.itemActive,type=x.typeItem.ToString(),x.decreaseLife,c.isTrigger,center=c.bounds.center.ToString("F3"),size=c.bounds.size.ToString("F3")};}).ToArray();
  object Info(D3EnemyController e){if(!e)return null;var c=e.GetComponent<CapsuleCollider>();return new{e.name,e.DistanceEnemy,e.FirsHitPlayerDistanceEnemy,e.SecondHitPlayerDistanceEnemy,e.ThirdHitPlayerDistanceEnemy,e.ResetTime,e.decreaseLife,c.radius,c.height,c.isTrigger,center=c.center.ToString(),scale=c.transform.lossyScale.ToString(),tag=c.tag};}
  Save("Verification/"+label+".json",new{game.UseEnemyFollower,game.selectPlayer,ui.Route,p.jumpValue,p.gravity,p.characterController.radius,player=p.transform.position.ToString(),start=game.posStart.ToString(),officers=Object.FindObjectsByType<D3EnemyController>().Length,live=Info(enemy),prefab=Info(game.Enemy),all});
 }
 static float Read(string name){
  if(!enemy)return -1;
  var f=typeof(D3EnemyController).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);
  return f==null?-1:Convert.ToSingle(f.GetValue(enemy));
 }
 static void Finish(){
  InputSystem.onAfterUpdate-=Input;key=Key.None;InputState.Change(Keyboard.current,new KeyboardState());Time.captureFramerate=0;Time.timeScale=1;EditorApplication.isPaused=true;
 }
 static Key Opening(float t){
  float[] when={.22f,.71f,1.18f,1.62f,1.82f,2.08f,2.74f,4.02f};
  Key[] which={Key.A,Key.D,Key.D,Key.A,Key.D,Key.A,Key.W,Key.S};
  return iteration<when.Length&&t>=when[iteration]?which[iteration++]:Key.None;
 }
 static string xyz(Vector3 v)=>v.x+","+v.y+","+v.z;
 static void Trace(StreamWriter w,int i,float t){
  Bind();var x=p.transform.position;var e=enemy?enemy.transform.position:Vector3.zero;
  var s=anim.GetCurrentAnimatorStateInfo(0);var l=anim.GetBoneTransform(HumanBodyBones.LeftToes);var r=anim.GetBoneTransform(HumanBodyBones.RightToes);
  var b=enemy?enemy.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0):default;
  w.WriteLine(string.Join(",",i,Time.frameCount,Time.renderedFrameCount,t,Time.deltaTime,key,a.speed,p.speedMove,a.distance,xyz(x),Mathf.RoundToInt(x.x/1.8f),xyz(e),xyz(rig?rig.position:Vector3.zero),x.z-e.z,Read("distance"),Read("hitPlayer"),Read("presentationRemaining"),rig&&rig.gameObject.activeInHierarchy,enemy&&enemy.mesh,enemy&&enemy.statusPlay,Read("armed"),a.life,p.IsArrest,p.IsImmortality,p.IsHoverboard,p.isSprint,p.IsSpecial,p.isRoll,p.characterController.isGrounded,ui.CurrentPanel,s.shortNameHash,s.normalizedTime,xyz(l.position),xyz(r.position),xyz(anim.GetBoneTransform(HumanBodyBones.LeftFoot).position),xyz(anim.GetBoneTransform(HumanBodyBones.RightFoot).position),xyz(anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg).position),xyz(anim.GetBoneTransform(HumanBodyBones.RightLowerLeg).position),b.shortNameHash,Read("reason"),a.pause,D3GameData.LoadLife(),D3CameraFollow.Instance.distance));
 }
 const string Header="i,frame,render,t,dt,key,speed,move,metres,x,y,z,lane,ex,ey,ez,bx,by,bz,gap,target,hits,cue,visible,mesh,playing,armed,life,arrest,immune,board,bike,jet,roll,ground,panel,state,phase,lx,ly,lz,rx,ry,rz,lax,lay,laz,rax,ray,raz,lkx,lky,lkz,rkx,rky,rkz,enemyState,reason,pause,wallet,camera";
 public static async Task<object> Take(){
  var args=setting.Split(' ');seq=args[0];float speed=float.Parse(args[1]);int fps=int.Parse(args[2]);int n=int.Parse(args[3]);string mode=args[4];seed=int.Parse(args[5]);
  guard=false;await Enter(speed,fps);InputSystem.onAfterUpdate+=Input;
  int broken=0;bool equipped=false,revived=false;
  bool record=mode!="dry";var texture=record?new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false):null;
  var watch=System.Diagnostics.Stopwatch.StartNew();int count=0;float t=0;
  try{
   using(var w=new StreamWriter(folder+"Videos/"+seq+".csv"))
   using(var stream=record?File.Create("Temp/"+seq+".rgb"):null){
    w.WriteLine(Header);
    for(int i=0;i<n;i++){
     if(mode=="board"||mode=="recover"||mode=="arrest"){
      if(equipped&&!p.IsHoverboard)broken++;
      if(ui.CurrentPanel=="ExistingFeedback")ui.Command("feedbackDone");
      if(!revived&&ui.CurrentPanel=="FailPanel"){ui.Command("revive");revived=true;}
      if(!revived&&broken<(mode=="board"?4:mode=="arrest"?3:1)&&!p.IsHoverboard&&ui.boardButton.interactable&&a.life>0)ui.Command("board");
      equipped=p.IsHoverboard;
      key=revived||mode=="recover"&&broken>0?Drive():Key.None;
      if(mode=="arrest"&&broken==2&&iteration==0&&p.transform.position.z>131){iteration++;key=Key.A;}
     }else if(mode=="base")key=Opening(t);
     else if(t<2.34f)key=Opening(t);
     else if(iteration==6&&t>=2.4f){iteration++;key=Key.W;}
     else if(iteration==7&&t>=3.48f){iteration++;key=Key.S;}
     else key=t<3.58f?Key.None:Drive();
     await Awaitable.EndOfFrameAsync();
     if(record){texture.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0,false);var bytes=texture.GetRawTextureData();stream.Write(bytes,0,bytes.Length);}
     Trace(w,i,t);count++;t+=Time.deltaTime;
     if(i==5||i==145||a.life<=0&&mode=="dry")Inventory(seq+"_"+i);
     if((mode=="dry"||mode=="full")&&(a.life<=0||p.isSprint||p.IsSpecial||a.pause||!ui.gui.AutoRun))break;
    }
   }
  }finally{if(texture)Object.Destroy(texture);texture=null;Finish();}
  var result=new{seq,speed,fps,seed,count,t,wall=watch.Elapsed.TotalSeconds,ui.CurrentPanel,a.life,a.distance};Save("Videos/"+seq+".json",result);ReleaseReferences();return result;
 }
}
public static partial class Chase{
 static bool guard;
 static int guards;
 static float[] clear=new float[3],impact=new float[3],lead=new float[3];static int[] action=new int[3];
 static Key Drive(){
  if(!p||a.pause||!p.EnableControl)return Key.None;
  var pos=p.transform.position;float v=Mathf.Max(6,a.speed);
  int forced=-1;float until=.65f;
  int n=Physics.OverlapBoxNonAlloc(pos+new Vector3(-pos.x,1-pos.y,16),new Vector3(3,1.8f,17),hits,Quaternion.identity,1<<9,QueryTriggerInteraction.Collide);
  for(int k=0;k<3;k++){clear[k]=impact[k]=100;action[k]=0;lead[k]=.43f;}
  for(int k=0;k<n;k++){
   var col=hits[k];if(!col.TryGetComponent<D3Item>(out var item)||!item.itemActive)continue;
   var kind=item.typeItem;
   int cmd=kind==D3Item.TypeItem.Obstacle_Roll?2:kind==D3Item.TypeItem.Moving_Obstacle||kind==D3Item.TypeItem.Obstacle?1:kind==D3Item.TypeItem.ItemSprint||kind==D3Item.TypeItem.ItemSpecial?3:0;
   if(cmd==0)continue;
   var b=col.bounds;float z=b.center.z-pos.z;if(z<-.1f||b.min.y>2.8f)continue;
   if(b.size.y>2.5f&&z/v<until){forced=b.center.x>0?0:2;until=z/v;}
   var relative=v+(kind==D3Item.TypeItem.Moving_Obstacle&&item.statusPlay?Mathf.Abs(item.speedMove):0);
   for(int j=0;j<3;j++)if(Mathf.Abs(b.center.x-1.8f*(j-1))<b.extents.x+.33f){
    float eta=(z-b.extents.z-.25f)/relative;
    if(eta<clear[j]){clear[j]=eta;impact[j]=z/relative;action[j]=cmd;lead[j]=b.max.y<=1f?.31f:.43f;}
   }
  }
  int at=Mathf.Clamp(1+Mathf.RoundToInt(pos.x/1.8f),0,2);
  // Rehearsed ordinary left taps before the seed-12345 two-lane wall.
  // Leave time to cross both lanes before its preceding moving cars.
  if(v>17.9f&&pos.z>1040&&pos.z<1058&&pos.x> -1.7f&&Time.time>=next){
   next=Time.time+.32f;return Key.A;
  }
  if(guard && clear[at] < .115f && impact[at] > 0 && action[at]!=3 && !p.IsHoverboard && !p.IsImmortality && ((action[at]==1 && pos.y<1.0f) || (action[at]==2 && !p.isRoll)) && ui.boardButton.interactable){
   ui.Command("board");guards++;
  }
  if(forced>=0){
   int dest=at+Math.Sign(forced-at);
   if(dest!=at&&action[dest]==2&&impact[dest]<.65f&&!p.isRoll)return Key.S;
   if(dest!=at&&Time.time>=next&&(clear[dest]>.36f||pos.y>1.15f||until<.58f)){
    next=Time.time+.29f;return dest<at?Key.A:Key.D;
   }
   if(impact[dest]<lead[dest]&&action[dest]==1&&p.characterController.isGrounded)return Key.W;
   if(impact[dest]<.42f&&action[dest]==2&&!p.isRoll)return Key.S;
   if(at==forced)return Key.None;
  }
  if(Time.time<next-.2f)return Key.None;
  int best=at;
  for(int j=0;j<3;j++)if(Math.Abs(at-j)==1&&clear[j]>clear[best]+.12f)best=j;
  if(forced<0&&Time.time>=next&&clear[at]<.88f&&clear[best]>.53f&&best!=at&&clear[at]>.23f){
   next=Time.time+.32f;return best<at?Key.A:Key.D;
  }
  if(action[at]==2&&impact[at]<.42f&&!p.isRoll){next=Time.time+.1f;return Key.S;}
  if((action[at]==1||action[at]==3)&&impact[at]<lead[at]&&p.characterController.isGrounded){next=Time.time+.15f;return Key.W;}
  return Key.None;
 }
}
public static partial class Chase{
 struct Sample {
  public float ms,dist,speed,gap;
  public int frame,draws,passes,tris,verts,collections,active,board;
  public long main,render,gc,bat,phys,animation,camera,canvas,wait;
 }
 static async Task Trial(float speed,int target,string label,int seconds,int warm){
  if(speed==0)await Home();else await Enter(speed,0);
  guards=0;guard=label.Contains("guard")||speed>7;Application.targetFrameRate=target;Time.captureFramerate=0;Time.timeScale=1;
  UnityEditorInternal.ProfilerDriver.enabled=false;UnityEditorInternal.ProfilerDriver.ClearAllFrames();
  var data=new Sample[seconds*160];int count=0;bool measuring=false;
  var process=System.Diagnostics.Process.GetCurrentProcess();
  float elapsed=0;double start=0,previous=0,now=0;
  var marker=Unity.Profiling.ProfilerCategory.Internal;
  var names=new[]{"CPU Main Thread Frame Time","CPU Render Thread Frame Time","GC Allocated In Frame","Batches Count","Physics.Simulate","Animator.ProcessAnimations","Camera.Render","Canvas.BuildBatch","WaitForTargetFPS"};
  var categories=new[]{Unity.Profiling.ProfilerCategory.Render,Unity.Profiling.ProfilerCategory.Render,Unity.Profiling.ProfilerCategory.Memory,Unity.Profiling.ProfilerCategory.Render,Unity.Profiling.ProfilerCategory.Physics,Unity.Profiling.ProfilerCategory.Animation,Unity.Profiling.ProfilerCategory.Render,Unity.Profiling.ProfilerCategory.Gui,new Unity.Profiling.ProfilerCategory("VSync")};
  var rec=names.Select((n,j)=>Unity.Profiling.ProfilerRecorder.StartNew(categories[j],n,1)).ToArray();
  var status=rec.Select((r,j)=>new{marker=names[j],r.Valid}).ToArray();
  int collection=GC.CollectionCount(0);
  var focus=EditorWindow.focusedWindow?EditorWindow.focusedWindow.GetType().Name:"none";
  long Value(int i)=>rec[i].Valid?rec[i].LastValue:-1;
  var result="ok";
  InputSystem.onAfterUpdate+=Input;
  try{
   while(count<data.Length){
    key=speed>0?Drive():Key.None;
    await Awaitable.EndOfFrameAsync();
    if(speed>0){
     Bind();
     if(a.life<=0||!ui.gui.AutoRun||a.pause||p.isSprint||p.IsSpecial||Mathf.Abs(a.speed-speed)>.05f){
      result="interrupted "+a.distance+"m speed "+a.speed+" life "+a.life+" pause "+a.pause;break;
     }
    }
    elapsed+=Time.deltaTime;
    if(elapsed<warm)continue;
    now=Time.realtimeSinceStartupAsDouble;
    if(!measuring){start=previous=now;measuring=true;collection=GC.CollectionCount(0);continue;}
    int c=GC.CollectionCount(0);
    data[count++]=new Sample{ms=(float)((now-previous)*1000),frame=Time.frameCount,dist=speed>0?a.distance:0,speed=speed>0?a.speed:0,
     gap=enemy&&p?p.transform.position.z-enemy.transform.position.z:0,active=rig&&rig.gameObject.activeInHierarchy?1:0,
     draws=UnityStats.drawCalls,passes=UnityStats.setPassCalls,tris=UnityStats.triangles,verts=UnityStats.vertices,collections=c-collection,board=p&&p.IsHoverboard?1:0,
     main=Value(0),render=Value(1),gc=Value(2),bat=Value(3),phys=Value(4),animation=Value(5),camera=Value(6),canvas=Value(7),wait=Value(8)};
    previous=now;collection=c;if(now-start>=seconds)break;
   }
  }finally{foreach(var r in rec)r.Dispose();process.Dispose();Finish();}
  using(var w=new StreamWriter(folder+"Profiling/"+label+".csv")){
   w.WriteLine("frame,ms,metres,speed,gap,visible,draws,passes,triangles,vertices,collections,main,render,gc,batches,physics,animation,camera,canvas,wait,board");
   for(int j=0;j<count;j++){var v=data[j];w.WriteLine(string.Join(",",v.frame,v.ms,v.dist,v.speed,v.gap,v.active,v.draws,v.passes,v.tris,v.verts,v.collections,v.main,v.render,v.gc,v.bat,v.phys,v.animation,v.camera,v.canvas,v.wait,v.board));}
  }
  var meta=new{label,speed,target,seconds,warm,seed,count,guards,elapsed=now-start,sim=elapsed,result,focus,status,QualitySettings.shadowDistance,Time.captureFramerate,Time.timeScale,Screen.width,Screen.height};
  Save("Profiling/"+label+".json",meta);
  if(result!="ok"){Inventory(label+"Interrupted");throw new Exception(result);}
 }
 public static async Task<object> Perf(){
  var args=setting.Split(' ');seed=int.Parse(args[5]);
  try{await Trial(float.Parse(args[1]),int.Parse(args[2]),args[0],int.Parse(args[3]),int.Parse(args[4]));return args[0];}finally{ReleaseReferences();}
 }
}
public static partial class Chase{
 static List<object> memory=new List<object>();
 static WeakReference oldEnemy;
 static void Snap(string label,bool deep=true){
  var proc=System.Diagnostics.Process.GetCurrentProcess();var rss=proc.WorkingSet64;var pid=proc.Id;proc.Dispose();
  var types=new[]{typeof(Animator),typeof(GameObject),typeof(Mesh),typeof(AnimationClip),typeof(Material),typeof(Texture2D),typeof(RenderTexture),typeof(AudioClip),typeof(Canvas),typeof(D3EnemyController),typeof(D3Controller),typeof(D3Item),typeof(RuntimeAnimatorController)};
  var owners=Object.FindObjectsByType<D3EnemyController>(FindObjectsInactive.Include);
  var row=new{guards,label,utc=DateTime.UtcNow,seconds=Time.realtimeSinceStartupAsDouble,rss,pid,assemblies=AppDomain.CurrentDomain.GetAssemblies().Length,harnessAssemblies=AppDomain.CurrentDomain.GetAssemblies().Count(x=>x.GetName().Name.StartsWith("PipelineRunScript")),
   scene=SceneManager.GetActiveScene().name,scenes=SceneManager.sceneCount,officers=owners.Length,live=owners.Count(o=>o.isActiveAndEnabled),singleton=D3EnemyController.instance!=null,wrapper=!ReferenceEquals(D3EnemyController.instance,null),
   weak=oldEnemy!=null&&oldEnemy.IsAlive,bytes=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),reserved=UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong(),
   gc=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(),heap=UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong(),
   gfx=UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver(),profiler=UnityEditorInternal.ProfilerDriver.enabled,frames=UnityEditorInternal.ProfilerDriver.lastFrameIndex,
   life=a?a.life:0,distance=a?a.distance:0,materials=Resources.FindObjectsOfTypeAll<Material>().Count(m=>m.name.Contains("(Instance)")),
   assets=deep?types.Select(type=>{var loaded=Resources.FindObjectsOfTypeAll(type);return new{type.Name,count=loaded.Length,bytes=loaded.Sum(x=>UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(x))};}).ToArray():null};
  memory.Add(row);
 }
 static async Task Return(){
  if(enemy)oldEnemy=new WeakReference(enemy);
  enemy=null;rig=null;p=null;a=null;game=null;anim=null;ui=null;Array.Clear(hits,0,hits.Length);
  await Home();await Harness.Frames(90);
 }
 public static async Task<object> Memory(){
  var args=setting.Split(' ');seq=args[0];int cycles=int.Parse(args[1]);int seconds=int.Parse(args[2]);seed=int.Parse(args[3]);
  guard=true;guards=0;memory.Clear();await Home();UnityEditorInternal.ProfilerDriver.enabled=false;UnityEditorInternal.ProfilerDriver.ClearAllFrames();await Harness.Frames(90);
  Snap("home");if(seconds>0)await Heap("home");InputSystem.onAfterUpdate+=Input;
  try{
   if(seconds>0){
    await Enter(7,0);Snap("entry");float active=0;int nextAt=30,failures=0;
    while(active<seconds){
     key=Drive();await Awaitable.EndOfFrameAsync();Bind();
     if(a.life<=0||p.IsSpecial||p.isSprint){
      Snap("interrupted"+(++failures),false);
      if(failures>10)throw new Exception("soak interrupted "+a.distance);
      key=Key.None;await Return();await Enter(7,0);continue;
     }
     active+=Time.deltaTime;
     if(active>=nextAt){Snap("run"+nextAt,nextAt==30||nextAt==seconds);if(nextAt==30||nextAt==seconds)await Heap("run"+nextAt);nextAt+=30;}
    }
    key=Key.None;await Return();Snap("return");await Heap("return");Save("Memory/"+seq+".json",memory);
   }
   for(int i=1;i<=cycles;i++){
    await Enter(7,0);await Harness.Frames(50);Bind();Snap("entry"+i,false);
    if(i%5==0){
     key=Key.None;
     await Harness.Until(()=>ui.CurrentPanel=="FailPanel"||ui.CurrentPanel=="ExistingFeedback",65);
     if(ui.CurrentPanel=="ExistingFeedback"){ui.Command("feedbackDone");await CaptureSupport.Stable("FailPanel");}
     ui.Command("revive");await CaptureSupport.Stable("GameplayHUD");await Harness.Until(()=>!a.pause,10);await Harness.Frames(15);
     Snap("revive"+i,false);
    }
    var old=ui;ui.Command("retry");await Harness.Until(()=>!old,30);old=null;await CaptureSupport.Stable("GameplayHUD");ui=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;a=D3GameAttribute.gameAttribute;p=D3Controller.instace;await Harness.Frames(18);if(!ui.gui.AutoRun)ui.Command("start");await Harness.Frames(30);Bind();Snap("retry"+i,false);
    await Return();Snap("home"+i);Save("Memory/"+seq+".json",memory);
   }
  }finally{Finish();Save("Memory/"+seq+".json",memory);ReleaseReferences();}
  return memory.Count;
 }
}
public static partial class Chase{
 public static async Task<object> Smoke(){
  var result=new List<object>();
  try{
   for(int i=0;i<12;i++){
    int id=i<5?0:i-4;
    string route=i<5?new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}[i]:"Infinity";
    await Enter(0,0,route,id,i==2?1080:i==3?768:720,i==2?2400:i==3?1024:1280);
    await Harness.Frames(32);Bind();
    var x=enemy?enemy.transform.position:Vector3.zero;
    var first=p.transform.position;
    int count=Object.FindObjectsByType<D3EnemyController>().Length;
    if(i<5){
     await Awaitable.EndOfFrameAsync();
     var tex=ScreenCapture.CaptureScreenshotAsTexture();
     File.WriteAllBytes(folder+"Verification/"+route+".png",tex.EncodeToPNG());Object.Destroy(tex);
    }
    float drift=-1;
    if(i==0){
     ui.Command("pause");await Harness.Frames(5);var paused=enemy.transform.position;
     await Harness.Frames(25);drift=Vector3.Distance(paused,enemy.transform.position);ui.Command("resume");await Harness.Until(()=>!a.pause,12);
    }
    await Harness.Frames(40);
    var enabled=game.UseEnemyFollower;var name=p.name;var delta=p.transform.position.z-first.z;
    var gap=first.z-x.z;
    await Return();
    result.Add(new{id,name,route,Screen.width,Screen.height,enabled,count,gap,delta,drift,after=Object.FindObjectsByType<D3EnemyController>().Length,wrapper=!ReferenceEquals(D3EnemyController.instance,null)});
    Save("Verification/Smoke.json",result);
   }
  }finally{Finish();ReleaseReferences();}
  return result.Count;
 }
}


public static partial class Chase {
 public static async Task<object> Native(){
  string label=setting;
  await Enter(7,0);
  memory.Clear();
  try{
   UnityEditorInternal.ProfilerDriver.profileEditor=false;
   UnityEditorInternal.ProfilerDriver.enabled=false;
   UnityEditorInternal.ProfilerDriver.ClearAllFrames();
   await Harness.Frames(10);
   for(int i=0;i<4;i++){
    bool record=i%2==1;
    UnityEditorInternal.ProfilerDriver.enabled=record;
    for(int k=0;k<48;k++)await Awaitable.EndOfFrameAsync();
    Bind();Snap("block"+i,false);
    UnityEditorInternal.ProfilerDriver.enabled=false;
    if(i==1)UnityEditorInternal.ProfilerDriver.SaveProfile(Path.GetFullPath(folder+"Profiling/"+label+".data"));
    if(i==1||i==3){UnityEditorInternal.ProfilerDriver.ClearAllFrames();Snap("clear"+i,false);}
   }
  }finally{UnityEditorInternal.ProfilerDriver.enabled=false;Finish();Save("Memory/"+label+".json",memory);ReleaseReferences();}
  return memory.Count;
 }
}
public static partial class Chase {
 public static async Task<object> Feet(){
  seq=setting;seed=12345;
  foreach(float speed in new[]{7f,12.5f,18f}){
   await Enter(speed,120);
   var skin=p.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(s=>s.sharedMesh.vertexCount).First();
   var mesh=new Mesh();var vertices=new List<Vector3>();int[] heel={-1,-1};
   var ankle=new[]{anim.GetBoneTransform(HumanBodyBones.LeftFoot),anim.GetBoneTransform(HumanBodyBones.RightFoot)};
   var toe=new[]{anim.GetBoneTransform(HumanBodyBones.LeftToes),anim.GetBoneTransform(HumanBodyBones.RightToes)};
   guard=false;InputSystem.onAfterUpdate+=Input;
   try{
    using(var trace=new StreamWriter(folder+"Verification/"+seq+"_"+speed+"_Feet.csv"))
    using(var ground=new StreamWriter(folder+"Verification/"+seq+"_"+speed+"_Ground.csv")){
     trace.WriteLine(Header);ground.WriteLine("frame,t,leftMin,rightMin,leftHeelX,leftHeelY,leftHeelZ,rightHeelX,rightHeelY,rightHeelZ");
     for(int i=0;i<720;i++){
      float t=i/120f;
      if(t<2.34f)key=Opening(t);
      else if(iteration==6&&t>=2.4f){iteration++;key=Key.W;}
      else if(iteration==7&&t>=3.48f){iteration++;key=Key.S;}
      else key=t<3.58f?Key.None:Drive();
      await Awaitable.EndOfFrameAsync();
      skin.BakeMesh(mesh);mesh.GetVertices(vertices);var matrix=skin.transform.localToWorldMatrix;
      float left=999,right=999;var root=p.transform.position;
      if(heel[0]<0)for(int foot=0;foot<2;foot++){
       var target=ankle[foot].position-(toe[foot].position-ankle[foot].position).normalized*.07f-Vector3.up*.05f;
       float best=999;
       for(int j=0;j<vertices.Count;j++){var q=matrix.MultiplyPoint3x4(vertices[j]);float dist=(q-target).sqrMagnitude;if(dist<best){best=dist;heel[foot]=j;}}
      }
      foreach(var v in vertices){var q=matrix.MultiplyPoint3x4(v);if(q.x<root.x)left=Mathf.Min(left,q.y);else right=Mathf.Min(right,q.y);}
      Trace(trace,i,t);
      ground.WriteLine(string.Join(",",Time.frameCount,t,left,right,xyz(matrix.MultiplyPoint3x4(vertices[heel[0]])),xyz(matrix.MultiplyPoint3x4(vertices[heel[1]]))));
      if(a.life<=0)throw new Exception("Feet run failed");
     }
    }
   }finally{Object.Destroy(mesh);Finish();}
  }
  ReleaseReferences();return "Three six-second diagnostics at 120 Hz; heel vertices selected nearest a rear-ankle estimate on first frame; minima partitioned by root X";
 }
}
public static partial class Chase {
 static async Task Heap(string label){
  string dir=Path.Combine(Path.GetTempPath(),"ChaserHeaps4840");Directory.CreateDirectory(dir);
  bool done=false,success=false,paused=EditorApplication.isPaused;EditorApplication.isPaused=true;
  string path=Path.Combine(dir,seq+"_"+label+".snap");
  try{
   Unity.Profiling.Memory.MemoryProfiler.TakeSnapshot(path,(file,ok)=>{done=true;success=ok;},Unity.Profiling.Memory.CaptureFlags.ManagedObjects|Unity.Profiling.Memory.CaptureFlags.NativeObjects);
   await Harness.Until(()=>done,180);
   Save("Memory/"+seq+"_"+label+"_heap.json",new{label,success,bytes=File.Exists(path)?new FileInfo(path).Length:0,privateFile=Path.GetFileName(path),utc=DateTime.UtcNow,method="Built-in MemoryProfiler.TakeSnapshot; no explicit GC; Editor paused only for snapshot; excluded from timing tests"});
  }finally{EditorApplication.isPaused=paused;}
 }
}


public static partial class Chase {
 public static async Task<object> Controls(){
  seq=setting;await Enter(7,0);await Harness.Frames(25);memory.Clear();
  bool paused=EditorApplication.isPaused;Time.timeScale=0;
  try{
   UnityEditorInternal.ProfilerDriver.profileEditor=false;
   UnityEditorInternal.ProfilerDriver.enabled=false;UnityEditorInternal.ProfilerDriver.ClearAllFrames();
   for(int i=0;i<4;i++){
    UnityEditorInternal.ProfilerDriver.enabled=i%2==1;
    await Harness.Frames(80);Bind();Snap("block"+i);
    UnityEditorInternal.ProfilerDriver.enabled=false;
    if(i%2==1){UnityEditorInternal.ProfilerDriver.ClearAllFrames();Snap("clear"+i);}
   }
  }finally{UnityEditorInternal.ProfilerDriver.enabled=false;Time.timeScale=1;Save("Memory/"+seq+".json",memory);Finish();ReleaseReferences();}
  return memory.Count;
 }
}
public static partial class Chase {
 static async Task Travel(float seconds){
  float elapsed=0;
  while(elapsed<seconds&&a.life>0&&!a.pause){key=Drive();await Awaitable.EndOfFrameAsync();elapsed+=Time.deltaTime;}
  key=Key.None;
 }
 public static async Task<object> Routes(){
  var data=new List<object>();InputSystem.onAfterUpdate+=Input;guard=false;
  void Put(string route,string test,bool pass,object observation){data.Add(new{route,test,pass,observation});Save("Verification/Routes.json",data);}
  try{
   foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}){
    await Enter(0,0,route,0,route=="Levels2"?1080:route=="Levels3"?768:720,route=="Levels2"?2400:route=="Levels3"?1024:1280);
    await Travel(.6f);Bind();int count=Object.FindObjectsByType<D3EnemyController>().Length;
    Put(route,"spawn",count==(game.UseEnemyFollower?1:0)&&(!game.UseEnemyFollower||p.transform.position.z>enemy.transform.position.z),new{game.UseEnemyFollower,count,a.speed,ui.Route});
    if(route=="NoEnemy")Put(route,"no pursuit",!game.UseEnemyFollower&&count==0,new{camera=D3CameraFollow.Instance.distance});
    ui.Command("pause");await Harness.Frames(8);
    var before=p.transform.position;var cop=enemy?enemy.transform.position:Vector3.zero;var distance=a.distance;var health=a.life;
    await Harness.Frames(25);
    Put(route,"pause",a.pause&&ui.CurrentPanel=="PausePanel"&&Vector3.Distance(before,p.transform.position)<.0001&&Mathf.Abs(a.distance-distance)<.0001&&(!enemy||Vector3.Distance(cop,enemy.transform.position)<.0001),new{before=before.ToString(),after=p.transform.position.ToString(),distance,afterDistance=a.distance,health,afterHealth=a.life});
    ui.Command("settings");await CaptureSupport.Stable("SettingsPanel");ui.Command("settingsDone");await CaptureSupport.Stable("PausePanel");
    ui.Command("resume");await Harness.Until(()=>!a.pause,15);await Travel(2);
    Put(route,"resume",a.life>0&&a.distance>distance,new{a.life,a.distance,ui.CurrentPanel});
    var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(folder+"Verification/"+route+"_Run.png",tex.EncodeToPNG());Object.Destroy(tex);
    key=Key.None;
    await Harness.Until(()=>ui.CurrentPanel=="FailPanel"||ui.CurrentPanel=="ExistingFeedback",90);
    if(ui.CurrentPanel=="ExistingFeedback"){ui.Command("feedbackDone");await CaptureSupport.Stable("FailPanel");}
    var failed=a.distance;var wallet=D3GameData.LoadLife();var arrest=p.IsArrest;
    Put(route,"failure",a.life<=0,new{a.life,failed,wallet,arrest,ui.CurrentPanel});
    ui.Command("revive");await CaptureSupport.Stable("GameplayHUD");await Harness.Until(()=>!a.pause,15);await Travel(2);Bind();
    Put(route,"revive",a.life>0&&a.distance>=failed&&D3GameData.LoadLife()==wallet-1&&Object.FindObjectsByType<D3EnemyController>().Length==(game.UseEnemyFollower?1:0),new{a.life,a.distance,wallet=D3GameData.LoadLife(),a.speed,count=Object.FindObjectsByType<D3EnemyController>().Length,gap=enemy?p.transform.position.z-enemy.transform.position.z:-1});
    var old=ui;ui.Command("retry");await Harness.Until(()=>!old,30);old=null;await CaptureSupport.Stable("GameplayHUD");ui=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;a=D3GameAttribute.gameAttribute;p=D3Controller.instace;game=D3GameController.instace;anim=p.GetComponent<Animator>();enemy=null;rig=null;
    await Harness.Frames(12);if(!ui.gui.AutoRun)ui.Command("start");await Travel(2);Bind();
    Put(route,"retry",a.life>0&&Object.FindObjectsByType<D3EnemyController>().Length==(game.UseEnemyFollower?1:0),new{a.life,a.distance,ui.Route,count=Object.FindObjectsByType<D3EnemyController>().Length});
    await Return();
    Put(route,"home cleanup",Object.FindObjectsByType<D3EnemyController>().Length==0&&ReferenceEquals(D3EnemyController.instance,null),new{panel=CaptureSupport.Screen.CurrentPanel});
    await Enter(0,0,route);await Travel(1);await Return();
    Put(route,"re-entry",CaptureSupport.Screen.CurrentPanel=="HomePanel",new{SceneManager.sceneCount});
   }
  }finally{Finish();ReleaseReferences();}
  return data.Count;
 }
}
public static partial class Chase {
 public static async Task<object> Stalls(){
  seq=setting;await Enter(18,0);InputSystem.onAfterUpdate+=Input;guard=false;
  var data=new List<object>();
  void Row(string state){Bind();data.Add(new{state,Time.frameCount,Time.deltaTime,Time.maximumDeltaTime,a.life,a.pause,z=p.transform.position.z,ex=enemy.transform.position.x,ez=enemy.transform.position.z,gap=p.transform.position.z-enemy.transform.position.z,clean=Read("clean"),target=Read("distance"),visible=rig&&rig.gameObject.activeInHierarchy});}
  try{
   await Travel(4.8f);Row("before");
   System.Threading.Thread.Sleep(350);
   for(int i=0;i<12;i++){key=Drive();await Awaitable.EndOfFrameAsync();Row("after"+i);}
  }finally{Finish();Save("Verification/"+seq+".json",data);ReleaseReferences();}
  return data;
 }
}
public static partial class Chase {
 static void ReleaseReferences(){
  enemy=null;rig=null;p=null;a=null;game=null;anim=null;ui=null;oldEnemy=null;
  Array.Clear(hits,0,hits.Length);
 }
 public static object RetainerSurvey(){
  var rows=new List<object>();
  foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){
   var type=assembly.GetType("Chase",false);
   if(type==null)continue;
   foreach(var f in type.GetFields(BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public)){
    if(!typeof(Object).IsAssignableFrom(f.FieldType))continue;
    var v=f.GetValue(null) as Object;
    if(ReferenceEquals(v,null))continue;
    var assets=new List<object>();
    foreach(var field in v.GetType().GetFields(BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)){
     object value=field.GetValue(v);
     if(value is Object target && target){var path=AssetDatabase.GetAssetPath(target);if(path!="")assets.Add(new{field=field.Name,path});}
     else if(value is not Object && value is System.Collections.IEnumerable collection && value is not string){
      int n=0;foreach(var item in collection){if(n++>=32)break;if(item is Object o && o){var path=AssetDatabase.GetAssetPath(o);if(path!="")assets.Add(new{field=field.Name,path});}}
     }
    }
    rows.Add(new{assembly=assembly.GetName().Name,field=f.Name,type=v.GetType().FullName,alive=v!=null,assets});
   }
  }
  Save("Memory/RetainedHarnessReferences.json",rows);
  return rows;
 }
 public static async Task<object> ClearOldHarness(){
  EditorApplication.isPaused=false;Time.timeScale=1;
  if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
  var before=RetainerSurvey();
  foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){
   var type=assembly.GetType("Chase",false);if(type==null)continue;
   foreach(var f in type.GetFields(BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public)){
    if(f.IsInitOnly)continue;
    if(typeof(Object).IsAssignableFrom(f.FieldType))f.SetValue(null,null);
    else if(f.GetValue(null) is Collider[] array)Array.Clear(array,0,array.Length);
   }
  }
  memory.Clear();await Harness.Frames(90);Snap("clearedNoUnload");
  await Enter(7,0);await Harness.Frames(30);await Return();Snap("clearedNormalRoundtrip");Save("Memory/HarnessReleaseControl.json",memory);
  Finish();ReleaseReferences();return before;
 }
}
