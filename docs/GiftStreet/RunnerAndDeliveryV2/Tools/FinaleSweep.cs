using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUFinaleSweep {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();await FU.Resolution(720,1280);var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();bool back=home.backdrop.enabled,preview=ui.previewRoot.activeSelf;int clock=Time.captureFramerate;GiftStage stage=null;var rows=new List<object>();var problems=new List<string>();
  try{Time.captureFramerate=60;ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);typeof(GiftHome).GetMethod("MutePreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(home,null);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);
   foreach(int rate in new[]{1,2}){
    FUProfile.Full(1,10);stage=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/LanternLane.prefab")).GetComponent<GiftStage>();stage.Begin(GiftWallet.Book.ReadStreet(WishList.SecondStreet));stage.SetRate(rate);stage.FitPortrait(720f/1280);if(!stage.Parade)throw new Exception("Pending finale required");
    foreach(float t in new[]{0f,.5f,1f,2f,3f,4f,5.4f}){
     while(stage.Elapsed<t-.0001f){stage.Tick(Mathf.Min(.01f,(t-stage.Elapsed)/rate));await FU.Frames(1);}home.heading.text="LANTERN LANE IS AGLOW";home.detail.text="10 / 10 HOMES";await FU.Frames(4);await Awaitable.EndOfFrameAsync();
     var renderers=stage.transform.Find("Community tree").GetComponentsInChildren<MeshRenderer>().Where(r=>r.enabled).ToArray();var points=renderers.SelectMany(r=>{var b=r.bounds;return from x in new[]{-1,1} from y in new[]{-1,1} from z in new[]{-1,1} select stage.output.WorldToViewportPoint(b.center+Vector3.Scale(b.extents,new Vector3(x,y,z)));}).ToArray();float x0=points.Min(p=>p.x),x1=points.Max(p=>p.x),y0=points.Min(p=>p.y),y1=points.Max(p=>p.y);bool fit=points.All(p=>p.z>0)&&x0>=.025f&&x1<=.975f&&y0>=.11f&&y1<=.81f;string file="Finale/Rate"+rate+"-T"+t.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+".png";await FU.Shot(file);rows.Add(new{rate,time=stage.Elapsed,fit,x0,x1,y0,y1,meshes=renderers.Length,image=file,camera=stage.output.transform.position.ToString("F4")});if(!fit)problems.Add(file+" tree extent overlaps UI/viewport");
    }
    stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);stage=null;await FU.Frames(2);
   }
   FU.Save("FINALE_FIT.json",new{rows,problems,method="Actual production finale dolly at both rates; eight corners of every active tree mesh renderer, excluding particle bounds, checked against viewport and existing top/bottom UI bands. No runner camera edit."});if(problems.Count>0)throw new Exception(string.Join(";",problems));return "Fourteen native finale frames fit both trees at both playback rates";
  }finally{Time.captureFramerate=clock;if(stage){stage.gameObject.SetActive(false);Object.Destroy(stage.gameObject);}home.SendMessage("Close");home.backdrop.enabled=back;ui.previewRoot.SetActive(preview);await FU.Home();}
 }
}
