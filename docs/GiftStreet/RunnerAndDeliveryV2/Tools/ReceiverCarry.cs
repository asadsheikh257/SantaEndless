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
public static class FUReceiverCarry {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;GiftStage st=null;Directory.CreateDirectory(FU.D+"Tuning/ReceiverCarry");
  using(var w=new StreamWriter(FU.D+"Tuning/ReceiverCarry/Trials.csv"))
  using(var crossings=new StreamWriter(FU.D+"Tuning/ReceiverCarry/Locations.csv"))
  try{w.WriteLine(FUContact.Header);crossings.WriteLine("label,armTriangle,bodyTriangle,armLocalCenter,bodyLocalCenter,elbowDistance");Time.captureFramerate=60;
   foreach(int house in new[]{1,7})foreach(int trial in new[]{0,1,2,3,4}){
    FUProfile.Seed("v1:"+house+":"+(house-1)+":0:0:0");st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();
    foreach(var r in st.residents){r.elbowPole=new Vector3(.46f,-.27f,.16f);r.restLeft.localPosition=new Vector3(-.32f,.80f,.18f);r.restRight.localPosition=new Vector3(.32f,.80f,.18f);if(trial>0){var p=r.carry.localPosition;p.y-=new[]{0f,.15f,.15f,.25f,.10f}[trial];p.z=new[]{.54f,.54f,.70f,.60f,.80f}[trial];r.carry.localPosition=p;}}
    st.Begin(GiftWallet.Book.Read());foreach(float t in new[]{3.6047f,6.6047f,8.8708f}){while(st.Elapsed<t-1e-5f){await FU.Frames(1);st.Tick(Mathf.Min(1/60f,t-st.Elapsed));}await FU.Frames(2);await Awaitable.EndOfFrameAsync();string label="H"+house+"Trial"+trial+"T"+t.ToString("F4",System.Globalization.CultureInfo.InvariantCulture);FUContact.Measure(st,w,label,"gift-street");FUContactViews.Save(st,"Tuning/ReceiverCarry/"+label);
     if(trial==0){var actor=st.residents[st.doors[st.CurrentHouse].resident];var dt=typeof(FUContact).GetNestedType("ActorData",BindingFlags.NonPublic);var data=Activator.CreateInstance(dt,new object[]{actor});var regions=(Surface[])dt.GetField("regions").GetValue(data);var torso=(Surface)dt.GetField("torsoCore").GetValue(data);var elbow=actor.Rig.GetBoneTransform(HumanBodyBones.RightLowerArm).position;foreach(var tri in regions[3].tris)foreach(var q in torso.Near(tri.bounds))if(Cross(tri,q,true)){var c=(tri.a+tri.b+tri.c)/3;crossings.WriteLine(label+","+tri.id+","+q.id+","+actor.transform.InverseTransformPoint(c).ToString("F4").Replace(",","/")+","+actor.transform.InverseTransformPoint((q.a+q.b+q.c)/3).ToString("F4").Replace(",","/")+","+Vector3.Distance(c,elbow));}crossings.Flush();}
    }
    st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await FU.Frames(2);
   }return "Actual receiver forearm/torso intersections located and independent elbow/free-palm candidates measured";
  }finally{Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
