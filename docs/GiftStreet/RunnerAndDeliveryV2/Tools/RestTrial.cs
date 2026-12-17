using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Threading.Tasks;
using SantaEndless.Gifts;
using SantaEndless.UI;
using Object=UnityEngine.Object;
public static class FURestTrial {
 static Transform Rest(GiftActor a,bool left){var t=new GameObject("Temporary free-palm fit").transform;t.SetParent(a.transform,false);t.localPosition=new Vector3(left?-.35f:.35f,.80f,.075f);t.localRotation=Quaternion.LookRotation(Vector3.down,left?Vector3.right:Vector3.left);return t;}
 public static async Task<string> Run(){FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.backdrop.enabled=false;home.loadingCover.SetActive(false);ui.previewRoot.SetActive(false);int clock=Time.captureFramerate;GiftStage st=null;
  using(var w=new StreamWriter(FU.D+"Tuning/FreeArms.csv"))try{Time.captureFramerate=60;w.WriteLine(FUContact.Header);foreach(int house in new[]{1,7,10})foreach(int trial in new[]{0,1,2}){
   FUProfile.Seed("v1:10:"+(house-1)+":0:0:0");st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();foreach(var r in st.residents){r.elbowPole=trial==0?new Vector3(.4f,-.38f,.03f):trial==1?new Vector3(.42f,-.20f,.30f):new Vector3(.60f,-.25f,.15f);r.elbowWeight=1;}
   st.Begin(GiftWallet.Book.Read());while(st.Elapsed<8.85f-1e-5f){await FU.Frames(1);st.Tick(Mathf.Min(1/60f,8.85f-st.Elapsed));}
   st.santa.Pose(Rest(st.santa,true),1,Rest(st.santa,false),1,Vector3.zero,true,true);st.santa.Rig.Update(0);st.residents[st.doors[house-1].resident].Rig.Update(0);await FU.Frames(2);await Awaitable.EndOfFrameAsync();string label="H"+house+"Rest"+trial;FUContact.Measure(st,w,label,"gift-street");FUContactViews.Save(st,"Tuning/"+label);st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await FU.Frames(2);
  }return "Actual dressed free-arm and receiver elbow candidates measured";}finally{Time.captureFramerate=clock;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
