using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUReleaseTrial {
 public static async Task<string> Run(){FU.Safe();await FU.Home();await FU.Resolution(720,1280);var ui=FU.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();bool back=h.backdrop.enabled,preview=ui.previewRoot.activeSelf;int clock=Time.captureFramerate;GiftStage s=null;
  try{Time.captureFramerate=60;ui.Show("GiftStreetPanel");h.loadingCover.SetActive(false);typeof(GiftHome).GetMethod("MutePreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(h,null);h.backdrop.enabled=false;ui.previewRoot.SetActive(false);FUProfile.Full(0,6);s=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();s.Begin(GiftWallet.Book.Read());float rate=1;int sw=0;float[] marks={5.30412531f,6.30412436f};while(s.Elapsed<6.8541317f-.00001f){await FU.Frames(1);s.Tick(Mathf.Min(1/60f,(6.8541317f-s.Elapsed)/rate));if(sw<2&&s.Elapsed>=marks[sw]){rate=rate==1?2:1;s.SetRate(rate);sw++;}}
   s.santa.Rig.speed=0;s.residents[s.doors[6].resident].Rig.speed=0;await Awaitable.EndOfFrameAsync();using(var w=new StreamWriter(FU.D+"Tuning/ReleaseArcCandidates.csv")){w.WriteLine(FUContact.Header);FUContact.Measure(s,w,"unmodified-native","gift-street");int n=0;foreach(float x in new[]{.18f,.22f,.28f})foreach(float z in new[]{.027f,-.03f,-.08f,-.15f}){s.santa.clearance=new Vector3(x,.079f,z);s.Tick(0);s.santa.Rig.Update(0);s.residents[s.doors[6].resident].Rig.Update(0);await FU.Frames(1);await Awaitable.EndOfFrameAsync();string label="X"+x.ToString("F2")+"Z"+z.ToString("F3");FUContact.Measure(s,w,label,"gift-street");FUContactViews.Save(s,"Tuning/ReleaseArcCandidate"+n);n++;}}return "Actual release pose and twelve native withdrawal candidates measured without changing saved assets";
  }finally{Time.captureFramerate=clock;if(s){s.gameObject.SetActive(false);Object.Destroy(s.gameObject);}h.SendMessage("Close");h.backdrop.enabled=back;ui.previewRoot.SetActive(preview);await FU.Home();}
 }
}
