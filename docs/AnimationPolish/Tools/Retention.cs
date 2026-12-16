public static class Retention {
 static readonly List<object> records=new List<object>();
 static void Sample(int cycle,string panel){
    var owners=Object.FindObjectsByType<Animator>(FindObjectsInactive.Include);
    var skins=Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include);
    var actor=((SantaEndless.UI.SantaMainUI)CaptureSupport.Screen).shop.PlayerCam;
    var anim=actor.GetComponent<Animator>();
    var materials=Resources.FindObjectsOfTypeAll<Material>();
    var clips=Resources.FindObjectsOfTypeAll<AnimationClip>();
    var data=new{cycle,panel,actor=actor.name,avatar=anim.avatar.name,frame=Time.frameCount,
       state=anim.GetCurrentAnimatorStateInfo(0).shortNameHash,normalized=anim.GetCurrentAnimatorStateInfo(0).normalizedTime,
       active=owners.Count(a=>a.isActiveAndEnabled),retained=owners.Length,skins=skins.Length,
       activeSkins=skins.Count(s=>s.enabled&&s.gameObject.activeInHierarchy),
       materials=materials.Length,instances=materials.Count(m=>m.name.Contains("(Instance)")),
       clips=clips.Length,overrides=Resources.FindObjectsOfTypeAll<AnimatorOverrideController>().Length,
       rt=Resources.FindObjectsOfTypeAll<RenderTexture>().Length,
       scenes=SceneManager.sceneCount,gameOwner=(bool)D3GameController.instace,
       managed=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(),
       allocated=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(),
       objects=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Length};
    records.Add(data);
    File.WriteAllText(Harness.Doc+"/Evidence/RuntimeTests/Retention.json",JsonConvert.SerializeObject(records,Formatting.Indented));
 }
 public static async Task<object> Run(){
    EditorApplication.isPaused=false;Time.timeScale=1;
    await CaptureSupport.Stable();
    if(CaptureSupport.Screen is SantaEndless.UI.SantaGameUI){SantaEndless.UI.SantaFlow.Home();await CaptureSupport.Stable("HomePanel");}
    await Harness.Resolution(720,1280);
    for(int i=0;i<10;i++){
       var ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
       int id=i%8;
       var item=ui.shop.ListItemShop[ui.characters[id].catalogIndex];
       PlayerPrefs.SetInt(item.Name+item.ID,1);
       ui.Command("characters");ui.Command("browse",id);if(ui.shop.selectPlayer!=id)ui.Command("confirmCharacter");
       foreach(string panel in new[]{"characters","settings","shop","upgrades","boards","modes","levels","gameplay"}){
          ui.Command("home");
          await Harness.Frames(3);
          if(panel=="gameplay"){
             PlayerPrefs.SetInt("Life",20);
             SantaEndless.UI.SantaFlow.Select("Infinity");
             ui.Command("play");await CaptureSupport.Stable("GameplayHUD");
             var game=(SantaEndless.UI.SantaGameUI)CaptureSupport.Screen;
             game.Command("start");await Harness.Frames(36);
             game.Command("pause");await Harness.Frames(5);game.Command("resume");await Harness.Frames(12);
             game.Command("pause");game.Command("home");
             await CaptureSupport.Stable("HomePanel");ui=(SantaEndless.UI.SantaMainUI)CaptureSupport.Screen;
          }else{
             ui.Command(panel);await Harness.Frames(5);
             if(ui.CurrentPanel=="HomePanel")throw new Exception(panel);
             ui.Command(panel=="settings"||panel=="upgrades"?panel+"Done":"home");
          }
          await Harness.Frames(8);
          var a=ui.shop.PlayerCam.GetComponent<Animator>();
          float initial=a.GetCurrentAnimatorStateInfo(0).normalizedTime;
          await Harness.Frames(panel=="gameplay"?40:12);
          Sample(i,panel);
          if(!a.GetCurrentAnimatorStateInfo(0).IsName("PauseUI")||a.GetCurrentAnimatorStateInfo(0).normalizedTime<=initial||!a.GetCurrentAnimatorClipInfo(0).Any(c=>c.clip.name=="Santa_Happy_Idle")||ui.CurrentPanel!="HomePanel"||ui.shop.selectPlayer!=id)throw new Exception("Idle "+i+panel);
       }
    }
    EditorApplication.isPaused=true;return records.Count;
 }
}
