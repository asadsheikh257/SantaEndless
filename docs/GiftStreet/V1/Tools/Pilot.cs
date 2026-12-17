using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;
using Object=UnityEngine.Object;
using System.Threading.Tasks;
using System.Reflection;
public static class Pilot {
 public static async Task<string> Test(){
 if(!Application.isPlaying || GiftWallet.Ready)throw new Exception("Use a disabled permit and test profile");
 var home=Object.FindAnyObjectByType<GiftHome>();var ui=home.GetComponent<SantaMainUI>();
 var prev=PlayerPrefs.GetString("Santa.GiftStreet.v1","");var active=new List<Behaviour>();
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Generated/Pilot.prefab");
 ui.Show(home.panel.id);home.loadingCover.SetActive(false);home.backdrop.enabled=false;
 foreach(var b in Object.FindObjectsByType<Behaviour>())if((b is Camera||b is AudioListener)&&b.isActiveAndEnabled){active.Add(b);b.enabled=false;}
 var st=Object.Instantiate(prefab).GetComponent<GiftStage>();var door=st.doors[0];var p=st.packages[0];
 var rows=new List<string>();int n=0;
 try{
 Time.captureFramerate=30; PlayerPrefs.SetString("Santa.GiftStreet.v1","v1:1:0:0:0:0");
 typeof(GiftStage).GetMethod("StartVisit",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(st,new object[]{GiftWallet.Book.Read()});
 var times=new[]{-2.3f,-.5f,.68f,.89f,1.12f,3.62f,4.88f,6.35f,7.29f,8.64f,10.37f,11.87f,13f};int id=0;
 home.heading.text=door.family;home.detail.text="1 / 10     CHOCOLATES    -    FREE";
 while(!st.Complete&&n++<760){
  await Awaitable.NextFrameAsync();st.Tick(1/30f);await Awaitable.EndOfFrameAsync();
  float a=st.Elapsed;
  if(id<times.Length&&a>=times[id]){
   var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes("Temp/Pilot"+id+".jpg",shot.EncodeToJPG(92));Object.Destroy(shot);
   string Actor(GiftActor ac){
    var rig=ac.Rig;Vector3 Bone(HumanBodyBones b)=>rig.GetBoneTransform(b).position;
    return "H "+Bone(HumanBodyBones.Head).ToString("F2")+" L "+Bone(HumanBodyBones.LeftHand).ToString("F2")+" R "+Bone(HumanBodyBones.RightHand).ToString("F2")+" Toe "+Bone(HumanBodyBones.LeftToes).ToString("F2");}
   rows.Add(id+" "+a.ToString("F3")+" "+Actor(st.santa)+" / "+Actor(st.residents[0])+" pkg "+p.transform.position.ToString("F2"));
   File.WriteAllLines("Temp/Pilot.txt",rows);id++;
  }
 }
 return n+" frames, "+GiftWallet.Book.Read().Encode();
 }finally{Time.captureFramerate=0;st.gameObject.SetActive(false);Object.Destroy(st.gameObject);
 if(prev.Length==0)PlayerPrefs.DeleteKey("Santa.GiftStreet.v1");else PlayerPrefs.SetString("Santa.GiftStreet.v1",prev);
 PlayerPrefs.Save();foreach(var b in active) if(b)b.enabled=true;home.backdrop.enabled=true;ui.Show("HomePanel");}
 }
}
