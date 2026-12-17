using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUTuneMore {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");h.loadingCover.SetActive(false);h.backdrop.enabled=false;ui.previewRoot.SetActive(false);PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:7:6:0:0:0");var st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();int old=Time.captureFramerate;
  using(var w=new StreamWriter(FU.D+"Tuning/ContactPaths.csv"))
  try{w.WriteLine(FUContact.Header);Time.captureFramerate=60;st.Begin(GiftWallet.Book.Read());while(st.Elapsed<3.65f){await FU.Frames(1);st.Tick(1/60f);}await Awaitable.EndOfFrameAsync();
   var p=st.packages[(int)WishList.At(6)];var rotation=p.santaLeft.localRotation;var carry=st.santa.carry.localPosition;
   float[] yaw={0,0,0,90,90,90,45,45,90,90,90,90};
   var shifts=new[]{new Vector3(.075f,0,-.07f),new Vector3(.075f,0,-.09f),new Vector3(.075f,0,-.11f),new Vector3(0,0,.02f),new Vector3(-.02f,0,0),new Vector3(-.035f,0,0),new Vector3(-.01f,0,-.05f),new Vector3(-.02f,0,-.07f),new Vector3(-.02f,0,0),new Vector3(-.02f,0,0),new Vector3(-.02f,0,0),new Vector3(-.035f,0,.01f)};
   for(int i=0;i<yaw.Length;i++){
    p.santaLeft.localRotation=rotation*Quaternion.Euler(0,yaw[i],0);st.knockSupportShift=shifts[i];st.santa.elbowPole=new Vector3(.42f,-.42f,0);st.santa.elbowWeight=1;st.santa.carry.localPosition=carry;
    st.santa.clearance=i<8?new Vector3(.084f,.079f,.027f):i==8?new Vector3(.18f,.079f,.027f):i==9?new Vector3(.18f,.04f,-.06f):i==10?new Vector3(.20f,.07f,-.05f):new Vector3(.22f,.07f,-.05f);
    st.Tick(0);st.santa.Rig.Update(0);st.residents[st.doors[6].resident].Rig.Update(0);await FU.Frames(2);await Awaitable.EndOfFrameAsync();FUContact.Measure(st,w,"Path"+i,"gift-street");FUContactViews.Save(st,"Tuning/Path"+i);
   }return "Twelve actual-mesh support/withdrawal path candidates sampled";
  }finally{Time.captureFramerate=old;st.gameObject.SetActive(false);Object.Destroy(st.gameObject);h.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
