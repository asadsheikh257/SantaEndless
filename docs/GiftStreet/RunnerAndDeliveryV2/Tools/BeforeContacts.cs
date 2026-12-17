using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUBeforeContacts {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;
  var reference=File.ReadAllLines(File.ReadAllText("Temp/FullUpdate/KitPath.txt").Trim()+"/Reference/SantaEndless_29e7fb9_ContactFrames.csv").Skip(1).Select(l=>l.Split(',')).ToArray();GiftStage stage=null;int poses=0;
  Directory.CreateDirectory(FU.D+"Before/Contacts");
  using(var w=new StreamWriter(FU.D+"Before/HANDOFF.csv"))
  try{w.WriteLine(FUContact.Header);
   foreach(var group in reference.GroupBy(r=>r[0]+"/"+r[1])){
    var first=group.First();string take=first[0];int house=int.Parse(first[1]);int fps=take.EndsWith("60")?60:30;float rate=take.Contains("2x")?2:1;
    PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:"+house+":"+(house-1)+":0:0:0");Time.captureFramerate=fps;
    stage=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();stage.Begin(GiftWallet.Book.Read());stage.SetRate(rate);
    foreach(float goal in group.Select(r=>float.Parse(r[10],System.Globalization.CultureInfo.InvariantCulture)).Distinct().OrderBy(t=>t)){
     while(stage.Elapsed<goal){await FU.Frames(1);stage.Tick(1f/fps);}await Awaitable.EndOfFrameAsync();string label=take+"-House"+house+"-"+goal.ToString("F4",System.Globalization.CultureInfo.InvariantCulture);
     FUContact.Measure(stage,w,label,"gift-street");FUContactViews.Save(stage,"Before/Contacts/"+label);poses++;
    }
    stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);stage=null;await FU.Frames(2);
   }return poses+" historical candidate poses measured against posed gift triangles";
  }finally{Time.captureFramerate=old;if(stage){stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);}home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
