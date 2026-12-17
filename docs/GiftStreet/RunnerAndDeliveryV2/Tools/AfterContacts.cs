using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUAfterContacts {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();bool back=home.backdrop.enabled,preview=ui.previewRoot.activeSelf;ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;GiftStage stage=null;int poses=0;
  var baseline=File.ReadAllLines(FU.D+"Before/HANDOFF.csv").Skip(1).Select(l=>l.Split(',')).GroupBy(r=>r[0]).Select(g=>g.First()).ToArray();Directory.CreateDirectory(FU.D+"After/Contacts");
  using(var w=new StreamWriter(FU.D+"After/HANDOFF.csv"))
  try{w.WriteLine(FUContact.Header);
   foreach(var group in baseline.GroupBy(r=>r[0].Split(new[]{"-House"},StringSplitOptions.None)[0]+"/"+r[2])){
    var first=group.First();string take=first[0].Split(new[]{"-House"},StringSplitOptions.None)[0];int house=int.Parse(first[2]);int fps=take.EndsWith("60")?60:30;float rate=take.Contains("2x")?2:1;
    FUProfile.Seed("v1:"+house+":"+(house-1)+":0:0:0");Time.captureFramerate=fps;stage=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();stage.Begin(GiftWallet.Book.Read());stage.SetRate(rate);
    foreach(var pose in group.OrderBy(r=>float.Parse(r[4],System.Globalization.CultureInfo.InvariantCulture))){float goal=float.Parse(pose[4],System.Globalization.CultureInfo.InvariantCulture);while(stage.Elapsed<goal-.0002f){await FU.Frames(1);stage.Tick(Mathf.Min(1f/fps,(goal-stage.Elapsed)/rate));}await Awaitable.EndOfFrameAsync();FUContact.Measure(stage,w,pose[0],"gift-street");FUContactViews.Save(stage,"After/Contacts/"+pose[0]);poses++;}
    stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);stage=null;await FU.Frames(2);
   }return poses+" historical candidates remeasured at the actual baseline timestamps, not the requested timestamp labels";
  }finally{Time.captureFramerate=old;if(stage){stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);}home.SendMessage("Close");home.backdrop.enabled=back;ui.previewRoot.SetActive(preview);await FU.Home();}
 }
}
