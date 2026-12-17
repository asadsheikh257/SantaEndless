using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using SantaEndless.UI;
using System.IO;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FUTuneFinal {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();var home=ui.GetComponent<GiftHome>();ui.Show("GiftStreetPanel");home.loadingCover.SetActive(false);home.backdrop.enabled=false;ui.previewRoot.SetActive(false);int old=Time.captureFramerate;GiftStage st=null;
  using(var w=new StreamWriter(FU.D+"Tuning/FinalPaths.csv"))
  try{w.WriteLine(FUContact.Header);Time.captureFramerate=60;
   foreach(int house in new[]{1,7,10})foreach(int trial in new[]{0,1,2}){
    PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:"+house+":"+(house-1)+":0:0:0");st=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab")).GetComponent<GiftStage>();
    var p=st.packages[(int)WishList.At(house-1)];float x=p.body.extents.x+(trial==0?.005f:trial==1?.025f:.045f);
    p.santaLeft.localPosition=new Vector3(p.santaLeft.localPosition.x,p.santaLeft.localPosition.y,p.body.min.z-.005f);p.santaRight.localPosition=new Vector3(p.santaRight.localPosition.x,p.santaRight.localPosition.y,p.body.min.z-.005f);
    p.residentLeft.localPosition=new Vector3(x,p.residentLeft.localPosition.y,p.body.max.z+.005f);p.residentRight.localPosition=new Vector3(-x,p.residentRight.localPosition.y,p.body.max.z+.005f);
    st.knockSupportShift=new Vector3(.075f,0,-.045f);st.santa.elbowPole=new Vector3(.42f,-.42f,0);st.santa.elbowWeight=1;st.santa.clearance=new Vector3(.18f,.079f,.027f);
    foreach(var r in st.residents){r.carry.localRotation=Quaternion.Euler(0,180,0);r.carry.localPosition=new Vector3(r.carry.localPosition.x,r.carry.localPosition.y,.54f);r.elbowPole=new Vector3(.40f,-.38f,.03f);r.elbowWeight=1;r.clearance=new Vector3(.18f,.079f,.027f);}
    st.Begin(GiftWallet.Book.Read());
    foreach(float t in new[]{3.65f,6.35f,7.35f,8.85f,11.5f}){while(st.Elapsed<t-1e-5f){await FU.Frames(1);st.Tick(Mathf.Min(1/60f,t-st.Elapsed));}await FU.Frames(2);await Awaitable.EndOfFrameAsync();string tag="H"+house+"Final"+trial+"T"+t.ToString("F2",System.Globalization.CultureInfo.InvariantCulture);FUContact.Measure(st,w,tag,"gift-street");if(trial==1)FUContactViews.Save(st,"Tuning/"+tag);}
    st.gameObject.SetActive(false);Object.Destroy(st.gameObject);st=null;await FU.Frames(2);
   }return "Final palm separation and receiving carry candidates measured";
  }finally{Time.captureFramerate=old;if(st){st.gameObject.SetActive(false);Object.Destroy(st.gameObject);}home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
