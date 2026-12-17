using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
public static class FUUIProof {
 static readonly List<object> rows=new List<object>();
 static void Assert(SantaMainUI ui,string label){
  Canvas.ForceUpdateCanvases();var panel=ui.Panel(ui.CurrentPanel);var issues=new List<string>();var details=new List<object>();
  foreach(var text in panel.GetComponentsInChildren<TMP_Text>(false)){
   text.ForceMeshUpdate();var rect=text.rectTransform;var corners=new Vector3[4];rect.GetWorldCorners(corners);bool outside=corners.Any(p=>p.x<-.8f||p.x>Screen.width+.8f||p.y<-.8f||p.y>Screen.height+.8f);bool overflow=text.isTextOverflowing;if(outside||overflow)issues.Add(text.name+" outside="+outside+" overflow="+overflow);details.Add(new{text.name,text.text,text.fontSize,overflow,outside,rectW=rect.rect.width,rectH=rect.rect.height});
  }
  var safe=ui.canvas.GetComponent<SantaSafeArea>();var a=new Vector3[4];var b=new Vector3[4];safe.safeAreaRoot.GetWorldCorners(a);safe.contentRoot.GetWorldCorners(b);float top=(a[1].y-b[1].y)/ui.canvas.scaleFactor;if(Mathf.Abs(top-90)>.25f)issues.Add("Top reservation "+top);
  int foreground=ui.panels.Count(p=>p.gameObject.activeInHierarchy);if(foreground!=1)issues.Add("Foreground panels "+foreground);
  var gifts=ui.GetComponent<GiftHome>();if(panel.id=="HomePanel"&&(!gifts.homeDelivered||!gifts.homeBadge||!gifts.homeDelivered.text.Contains("/ 10")))issues.Add("Missing separate delivered count and ready badge");if(panel.id=="GiftProgressPanel"){var fill=gifts.savingsFill;var fr=fill.image.rectTransform;var parent=(RectTransform)fr.parent;float expected=parent.rect.width*fill.Fraction;if(fr.rect.width>parent.rect.width+.1f||Mathf.Abs(fr.rect.width-expected)>.2f)issues.Add("Savings fill width escaped its shared sliced track");}
  foreach(var button in panel.GetComponentsInChildren<Button>(false)){var c=new Vector3[4];button.GetComponent<RectTransform>().GetWorldCorners(c);if(c.Any(p=>p.x<-.8f||p.x>Screen.width+.8f||p.y<-.8f||p.y>Screen.height+.8f))issues.Add("Control outside viewport: "+button.name);details.Add(new{button=button.name,button.interactable,width=c[2].x-c[0].x,height=c[2].y-c[0].y});}
  rows.Add(new{label,width=Screen.width,height=Screen.height,panel=ui.CurrentPanel,frame=Time.frameCount,actualSafeArea=Screen.safeArea.ToString(),topReferenceUnits=top,foreground,issues,details});FU.Save("UI_LAYOUT_CHECKS.json",rows);if(issues.Count>0)throw new Exception(label+": "+string.Join("; ",issues));
 }
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();FUProfile.Seed("v1:2:0:149:3:0");var ui=FU.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();h.Schedule();
  foreach(var size in new[]{new[]{720,1280},new[]{768,1024},new[]{1080,2400},new[]{360,640}}){
   await FU.Resolution(size[0],size[1]);ui.Command("home");await FU.Frames(5);Assert(ui,"Home");await FU.Shot("After/UI/Home-"+size[0]+".png");h.Open();await FU.Frames(5);Assert(ui,"Ready progress");await FU.Shot("After/UI/Progress-"+size[0]+".png");h.Choose(1);await FU.Frames(5);Assert(ui,"Locked second");await FU.Shot("After/UI/Locked-"+size[0]+".png");h.Later();
  }
  await FU.Resolution(720,1280);h.Open();var safe=ui.canvas.GetComponent<SantaSafeArea>();var min=safe.safeAreaRoot.anchorMin;var max=safe.safeAreaRoot.anchorMax;safe.enabled=false;
  try{safe.safeAreaRoot.anchorMin=new Vector2(.04f,.03f);safe.safeAreaRoot.anchorMax=new Vector2(.96f,.92f);await FU.Frames(5);Assert(ui,"Synthetic tight safe-area root (not a phone test)");await FU.Shot("After/UI/SyntheticInsets720.png");}
  finally{safe.safeAreaRoot.anchorMin=min;safe.safeAreaRoot.anchorMax=max;safe.enabled=true;}
  h.Later();FUProfile.Seed("v1:10:10:0:0:0");ui.Command("home");await FU.Frames(5);Assert(ui,"Home pending finale");await FU.Shot("After/UI/HomePendingFinale.png");h.Open();await FU.Frames(5);Assert(ui,"Pending finale");await FU.Shot("After/UI/PendingFinale.png");h.Later();FUProfile.Full(1);GiftWallet.Book.FinishPaid(WishList.SecondStreet);ui.Command("home");await FU.Frames(5);Assert(ui,"Home both complete");await FU.Shot("After/UI/HomeBothComplete.png");h.Open();await FU.Frames(5);Assert(ui,"Both complete");await FU.Shot("After/UI/BothComplete.png");h.Later();
  return rows.Count+" saved native layout/state checks passed; actual Editor safe area plus explicitly synthetic inset case";
 }
}
