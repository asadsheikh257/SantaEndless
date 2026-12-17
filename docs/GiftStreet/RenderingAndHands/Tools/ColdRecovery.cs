using UnityEngine;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
public static class RHRecovery {
 public static async Task<string> Cold(){
  RHReview.Safe();int bank=D3GameData.LoadCoin();bool observed=RHReview.Find<GiftStage>();
  await RHReview.Until(()=>RHReview.Find<SantaMainUI>()?.Ready==true&&!SantaFlow.Busy);
  if(RHReview.Find<GiftHome>().Showing){observed=true;await RHReview.Until(()=>!RHReview.Find<GiftHome>().Showing);}
  await RHReview.Frames(10);var p=GiftWallet.Book.Read();var r=new{observedPlayback=observed,delivered=p.Delivered,p.Pending,bankUnchanged=bank==D3GameData.LoadCoin(),panel=RHReview.Find<SantaMainUI>().CurrentPanel,screenCameras=Camera.allCameras.Count(c=>!c.targetTexture&&c.isActiveAndEnabled),listeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled),scenes=UnityEngine.SceneManagement.SceneManager.sceneCount};
  File.WriteAllText(RHReview.D+"COLD_RECOVERY.json",JsonConvert.SerializeObject(r,Formatting.Indented));if(p.Delivered!=1||p.Pending||!r.bankUnchanged||r.listeners!=1||r.screenCameras!=1)throw new System.Exception("Cold recovery failed");return JsonConvert.SerializeObject(r);
 }
}
