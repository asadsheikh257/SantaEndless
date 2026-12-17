using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using static FUGeometry;
using Object=UnityEngine.Object;
public static class FUSantaPole {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;GiftStage st=null;Directory.CreateDirectory(FU.D+"Tuning/SantaPole");
  using(var w=new StreamWriter(FU.D+"Tuning/SantaPole/Trials.csv"))
  using(var crossings=new StreamWriter(FU.D+"Tuning/SantaPole/Locations.csv"))
  try{w.WriteLine(FUContact.Header);crossings.WriteLine("label,armTriangle,bodyTriangle,armLocalCenter,bodyLocalCenter,elbowDistance");Time.captureFramerate=60;
   foreach(int house in new[]{2,7})foreach(int trial in new[]{0,1,2,3,4}){
    FUProfile.Seed("v1:"+house+":"+(house-1)+":0:0:0");st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();
    st.santa.elbowPole=new[]{new Vector3(.42f,-.42f,0),new Vector3(.6f,-.25f,.15f),new Vector3(.8f,-.1f,.25f),new Vector3(.9f,.05f,.3f),new Vector3(1f,-.2f,-.2f)}[trial];
    st.Begin(GiftWallet.Book.Read());foreach(float t in new[]{-1f,.71f,1.15f,5.6f,6.35f}){while(st.Elapsed<t-1e-5f){await FU.Frames(1);st.Tick(Mathf.Min(1/60f,t-st.Elapsed));}await FU.Frames(2);await Awaitable.EndOfFrameAsync();string label="H"+house+"Trial"+trial+"T"+t.ToString("F4",System.Globalization.CultureInfo.InvariantCulture);FUContact.Measure(st,w,label,"gift-street");if(t<0||t>5)FUContactViews.Save(st,"Tuning/SantaPole/"+label);
     if(trial==0){var actor=st.residents[st.doors[st.CurrentHouse].resident];var dt=typeof(FUContact).GetNestedType("ActorData",BindingFlags.NonPublic);var data=Activator.CreateInstance(dt,new object[]{actor});var regions=(Surface[])dt.GetField("regions").GetValue(data);var torso=(Surface)dt.GetField("torsoCore").GetValue(data);var elbow=actor.Rig.GetBoneTransform(HumanBodyBones.RightLowerArm).position;foreach(var tri in regions[3].tris)foreach(var q in torso.Near(tri.bounds))if(Cross(tri,q,true)){var c=(tri.a+tri.b+tri.c)/3;crossings.WriteLine(label+","+tri.id+","+q.id+","+actor.transform.InverseTransformPoint(c).ToString("F4").Replace(",","/")+","+actor.transform.InverseTransformPoint((q.a+q.b+q.c)/3).ToString("F4").Replace(",","/")+","+Vector3.Distance(c,elbow));}crossings.Flush();}
    }
    st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await FU.Frames(2);
   }return "Actual receiver forearm/torso intersections located and independent elbow/free-palm candidates measured";
  }finally{Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
