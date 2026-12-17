using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUReceiverShoulder {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;GiftStage st=null;var temporary=new List<Object>();Directory.CreateDirectory(FU.D+"Tuning/Shoulder");
  using(var w=new StreamWriter(FU.D+"Tuning/Shoulder/Trials.csv"))
  try{w.WriteLine(FUContact.Header);Time.captureFramerate=60;
   foreach(int house in new[]{1,7})foreach(float trial in new[]{-.4f,0f,.4f,.8f}){
    FUProfile.Seed("v1:"+house+":"+(house-1)+":0:0:0");st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();
    foreach(var r in st.residents){r.elbowPole=new Vector3(.46f,-.27f,.16f);r.restLeft.localPosition=new Vector3(-.32f,.80f,.18f);r.restRight.localPosition=new Vector3(.32f,.80f,.18f);var ac=new AnimatorOverrideController(r.Rig.runtimeAnimatorController);temporary.Add(ac);var pairs=new List<KeyValuePair<AnimationClip,AnimationClip>>();ac.GetOverrides(pairs);for(int i=0;i<pairs.Count;i++){var c=Object.Instantiate(pairs[i].Key);temporary.Add(c);foreach(string side in new[]{"Left","Right"}){AnimationUtility.SetEditorCurve(c,EditorCurveBinding.FloatCurve("",typeof(Animator),side+" Shoulder Front-Back"),AnimationCurve.Constant(0,c.length,trial));}pairs[i]=new KeyValuePair<AnimationClip,AnimationClip>(pairs[i].Key,c);}ac.ApplyOverrides(pairs);r.Rig.runtimeAnimatorController=ac;}
    st.Begin(GiftWallet.Book.Read());foreach(float t in new[]{3.6047f,6.6047f,8.8708f}){while(st.Elapsed<t-1e-5f){await FU.Frames(1);st.Tick(Mathf.Min(1/60f,t-st.Elapsed));}await FU.Frames(2);await Awaitable.EndOfFrameAsync();string label="H"+house+"Shoulder"+trial.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+"T"+t.ToString("F4",System.Globalization.CultureInfo.InvariantCulture);FUContact.Measure(st,w,label,"gift-street");FUContactViews.Save(st,"Tuning/Shoulder/"+label);}
    st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await FU.Frames(2);foreach(var o in temporary)if(o)Object.DestroyImmediate(o);temporary.Clear();
   }return "Receiver shoulder opening curves trialed on actual dressed meshes without editing sources";
  }finally{Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}foreach(var o in temporary)if(o)Object.DestroyImmediate(o);home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
