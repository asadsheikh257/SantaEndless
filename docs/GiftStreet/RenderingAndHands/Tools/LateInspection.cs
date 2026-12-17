using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class RHLate {
 public static Task<string> Normal()=>Run(1);
 public static Task<string> Fast()=>Run(2);
 static async Task<string> Run(int rate){
  RHReview.Safe();await RHReview.Home();var ui=RHReview.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();
  ui.Show("GiftStreetPanel");h.backdrop.enabled=false;h.loadingCover.SetActive(false);ui.previewRoot.SetActive(false);
  int old=Time.captureFramerate;GiftStage st=null;int captures=0;
  string dir=RHReview.D+"LateInspection/"+(rate==1?"TenHomes":"TenHomes2x")+"/";
  try { Time.captureFramerate=60;
   for(int id=0;id<10;id++){
    PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:"+(id+1)+":"+id+":0:0:0");
    st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(RHAuthor.Target)).GetComponent<GiftStage>();
    st.Begin(GiftWallet.Book.Read());st.SetRate(rate);bool torso=false;
    while(st.Elapsed<11.65f){
     await Awaitable.NextFrameAsync();st.Tick(1/60f);await Awaitable.EndOfFrameAsync();
     if(id==1&&rate==1&&!torso&&st.Elapsed>=2.40f){
      RHFit.Inspect(st,RHReview.D+"FlagReview/House2-TorsoProxyKnock");torso=true;
     }
    }
    RHFit.Inspect(st,dir+"House"+(id+1)+"-Retreat");captures+=2;
    st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await RHReview.Frames(2);
   }
   return "Captured "+captures+" unoccluded inspection angles at "+rate+"x. Diagnostic replay only.";
  } finally {Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}h.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
