public static class UiChecks
{
 static readonly System.Collections.Generic.List<object> events=new System.Collections.Generic.List<object>();
 public static void Log(string id,bool pass,object evidence){events.Add(new{id,status=pass?"PASS":"FAIL",evidence,utc=System.DateTime.UtcNow.ToString("o")});System.IO.File.WriteAllText(Harness.Doc+"/Evidence/TEST_EVENTS.json",Newtonsoft.Json.JsonConvert.SerializeObject(events,Newtonsoft.Json.Formatting.Indented));if(!pass)throw new System.Exception(id+" failed");}
 public static async System.Threading.Tasks.Task Click(SantaEndless.UI.SantaScreen s,string action,int arg=0){var a=s.GetComponentsInChildren<SantaEndless.UI.SantaAction>(true).First(x=>x.action==action&&x.argument==arg&&x.gameObject.activeInHierarchy);await Harness.Click(a.GetComponent<UnityEngine.UI.Button>());await Harness.Frames(2);}
 public static async System.Threading.Tasks.Task<object> SmokeGame()
 {
  UnityEditor.EditorApplication.isPaused=false;
  await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>().Ready,60);
  var ui=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>();
  await Harness.Delay(5);
  Log("cold_home_5s",ui.CurrentPanel=="HomePanel"&&!D3Controller.instace&&!D3GameAttribute.gameAttribute,new{state=Harness.Snapshot()});
  foreach(var action in new[]{"characters","home","shop","home","settings","settingsDone","upgrades","upgradesDone","modes","home","levels","home"}){await Click(ui,action);await Harness.Delay(.12f);Harness.Shot("After_720_"+ui.CurrentPanel);}
  await Click(ui,"play");
  await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>()&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>().Ready,95);
  var game=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaGameUI>();
  await Harness.Delay(5);Log("infinity_ready_5s",D3GameAttribute.gameAttribute.distance==0&&!game.gui.AutoRun,new{state=Harness.Snapshot()});
  Harness.Shot("After_HUD_Ready_First");
  await Click(game,"start");await Harness.Delay(1);Log("explicit_start",game.gui.AutoRun&&D3GameAttribute.gameAttribute.distance>0,Harness.Snapshot());
  await Click(game,"pause");float distance=D3GameAttribute.gameAttribute.distance;await Harness.Delay(2);Log("pause_distance",D3GameAttribute.gameAttribute.distance==distance,Harness.Snapshot());Harness.Shot("After_Pause_First");
  await Click(game,"settings");await Click(game,"settingsDone");Log("settings_return_pause",game.CurrentPanel=="PausePanel"&&D3GameAttribute.gameAttribute.pause,Harness.Snapshot());
  await Click(game,"upgrades");await Click(game,"upgradesDone");await Click(game,"resume");await Harness.Delay(.5f);Harness.Shot("After_HUD_Running_First");
  UnityEditor.EditorApplication.isPaused=true;
  return new{state=Harness.Snapshot(),log=SantaEndless.UI.SantaFlow.TransitionLog.ToArray()};
 }
}
