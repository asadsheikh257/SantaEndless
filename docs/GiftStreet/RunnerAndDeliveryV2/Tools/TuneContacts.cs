using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUTuneContacts {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var h=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");h.loadingCover.SetActive(false);h.backdrop.enabled=false;ui.previewRoot.SetActive(false);PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:7:6:0:0:0");var st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();int old=Time.captureFramerate;
  Directory.CreateDirectory(FU.D+"Tuning");using(var w=new StreamWriter(FU.D+"Tuning/Elbows.csv"))
  try{
   w.WriteLine(FUContact.Header);Time.captureFramerate=60;st.Begin(GiftWallet.Book.Read());while(st.Elapsed<3.65f){await FU.Frames(1);st.Tick(1/60f);}await Awaitable.EndOfFrameAsync();
   var poles=new[]{new Vector3(.30f,-.25f,-.07f),new Vector3(.40f,-.45f,0),new Vector3(.40f,-.50f,-.10f),new Vector3(.38f,-.48f,.12f),new Vector3(.42f,-.42f,0),new Vector3(.40f,-.45f,0),new Vector3(.42f,-.40f,0),new Vector3(.42f,-.40f,0)};
   var shifts=new[]{new Vector3(.075f,0,.055f),new Vector3(.075f,0,.055f),new Vector3(.075f,0,.055f),new Vector3(.075f,0,.055f),new Vector3(.055f,0,-.025f),new Vector3(.075f,0,-.035f),new Vector3(.05f,0,.005f),new Vector3(.05f,0,.005f)};
   var carry=st.santa.carry.localPosition;
   for(int i=0;i<poles.Length;i++){
    st.santa.elbowPole=poles[i];st.santa.elbowWeight=i==0?.75f:1f;st.knockSupportShift=shifts[i];st.santa.carry.localPosition=carry+(i==6?new Vector3(0,0,-.025f):i==7?new Vector3(0,.04f,-.05f):Vector3.zero);st.Tick(0);st.santa.Rig.Update(0);st.residents[st.doors[6].resident].Rig.Update(0);
    await FU.Frames(2);await Awaitable.EndOfFrameAsync();FUContact.Measure(st,w,"Candidate"+i,"gift-street");FUContactViews.Save(st,"Tuning/Elbow"+i);
   }return "Eight isolated elbow/contact candidates measured without saving production assets";
  }finally{Time.captureFramerate=old;st.gameObject.SetActive(false);Object.Destroy(st.gameObject);h.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
