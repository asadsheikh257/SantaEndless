public static class GameLayouts
{
 static SantaEndless.UI.SantaGameUI Game=>UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>();
 public static async System.Threading.Tasks.Task<object> Run()
 {
  UnityEditor.EditorApplication.isPaused=false;
  try{
   if(!Game||Game.CurrentPanel!="CompletePanel")throw new System.Exception("Capture actual completed result before retry");
   foreach(var size in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400}}){await Harness.Resolution(size[0],size[1]);await Harness.Frames(2);FullChecks.Layout("Layout_"+size[0]+"_ActualComplete");}
   Game.Command("retry");await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&Game&&Game.Ready,100);Game.Command("pause");
   foreach(var size in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400}}){
    await Harness.Resolution(size[0],size[1]);Game.Command("resume");await Harness.Frames(3);FullChecks.Layout("Layout_"+size[0]+"_HUD");Game.Command("pause");FullChecks.Layout("Layout_"+size[0]+"_Pause");Game.Command("settings");FullChecks.Layout("Layout_"+size[0]+"_GameSettings");Game.Command("settingsDone");Game.Command("upgrades");FullChecks.Layout("Layout_"+size[0]+"_GameUpgrades");Game.Command("upgradesDone");
   }
   await Harness.Resolution(720,1280);var a=D3GameAttribute.gameAttribute;float speed=a.speed;try{a.speed=D3GameController.instace.speedMax;Game.Command("resume");await Harness.Frames(4);Harness.Shot("HUD_MaximumSpeed_Visibility_Fixture");Game.Command("pause");}finally{a.speed=speed;}
   return new{layouts=15,maximumSpeedFixture=18,scope="Actual completed result and actual running HUD captured; one temporary maximum-speed input for layout visibility only, restored immediately"};
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
}
