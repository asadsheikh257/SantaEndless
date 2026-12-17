using UnityEngine;
using UnityEditor;
using SantaEndless.Gifts;
using System;
public static class FURefitRelease {
 public static string Run(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Save native fit in Edit Mode");foreach(string name in new[]{"Street","LanternLane"}){string path="Assets/SantaGiftStreet/Resources/GiftStreet/"+name+".prefab";var go=PrefabUtility.LoadPrefabContents(path);try{var st=go.GetComponent<GiftStage>();var c=st.santa.clearance;c.x=.22f;st.santa.clearance=c;PrefabUtility.SaveAsPrefabAsset(go,path);}finally{PrefabUtility.UnloadPrefabContents(go);}}return "Saved four-centimetre wider smooth Santa withdrawal arc only; pole, grip, clips and receiver fits unchanged";}
}
