using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUTuneShared {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;GiftStage st=null;
  using(var w=new StreamWriter(FU.D+"Tuning/SharedGrip.csv"))
  try{w.WriteLine(FUContact.Header);Time.captureFramerate=60;
   foreach(int house in new[]{1,7,10}){
    PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:"+house+":"+(house-1)+":0:0:0");st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();st.Begin(GiftWallet.Book.Read());while(st.Elapsed<6.35f){await FU.Frames(1);st.Tick(1/60f);}await Awaitable.EndOfFrameAsync();
    var parcel=st.packages[(int)WishList.At(house-1)];var sl=parcel.santaLeft.localPosition;var sr=parcel.santaRight.localPosition;var rl=parcel.residentLeft.localPosition;var rr=parcel.residentRight.localPosition;
    for(int i=0;i<7;i++){
     float donor=i==0?sl.z:i==1?parcel.body.min.z+.025f:i==2?parcel.body.min.z-.005f:i==3?parcel.body.min.z+.015f:i==4?parcel.body.min.z+.005f:i==5?parcel.body.min.z+.035f:parcel.body.min.z+.015f;
     float receive=i==0?rl.z:i==1?parcel.body.max.z-.025f:i==2?parcel.body.max.z+.005f:i==3?parcel.body.max.z+.040f:i==4?parcel.body.max.z+.055f:i==5?parcel.body.max.z+.015f:parcel.body.max.z+.065f;
     parcel.santaLeft.localPosition=new Vector3(sl.x,sl.y,donor);parcel.santaRight.localPosition=new Vector3(sr.x,sr.y,donor);parcel.residentLeft.localPosition=new Vector3(rl.x,rl.y,receive);parcel.residentRight.localPosition=new Vector3(rr.x,rr.y,receive);
     st.santa.elbowPole=new Vector3(.42f,-.42f,0);st.santa.elbowWeight=1;st.santa.clearance=new Vector3(.18f,.079f,.027f);st.Tick(0);st.santa.Rig.Update(0);st.residents[st.doors[house-1].resident].Rig.Update(0);
     await FU.Frames(2);await Awaitable.EndOfFrameAsync();
     string tag="H"+house+"Grip"+i;FUContact.Measure(st,w,tag,"gift-street");FUContactViews.Save(st,"Tuning/"+tag);
    }
    var guest=st.residents[st.doors[house-1].resident];guest.carry.localRotation=Quaternion.Euler(0,180,0);while(st.Elapsed<8.84f){await FU.Frames(1);st.Tick(1/60f);}await Awaitable.EndOfFrameAsync();FUContact.Measure(st,w,"H"+house+"CarryOrientation","gift-street");FUContactViews.Save(st,"Tuning/H"+house+"CarryOrientation");
    st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await FU.Frames(2);
   }return "Three parcel types, seven separated grip candidates and constant-orientation receiving poses measured";
  }finally{Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
