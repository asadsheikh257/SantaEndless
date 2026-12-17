using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;
public static class FUCityValidation {
 public static string Prepare(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists("COPY_MANIFEST.json")||Directory.Exists("Assets/RequiredAssets/Environment City")||File.Exists("Assets/RequiredAssets/Environment City.meta"))throw new Exception("Fresh city-free validation copy required");
  PlayerSettings.companyName="CodexIsolatedTests";PlayerSettings.productName="SantaCityIndependentTest";AssetDatabase.SaveAssets();EditorSceneManager.OpenScene("Assets/SantaUI/Scenes/LoadingScene.unity",OpenSceneMode.Single);string rebuilt=FUAuthorNative.Run();FUAssetAudit.Run();File.WriteAllText("Temp/FullUpdate/Fixture.flag","Isolated company/product namespace in a disposable city-free project.");PlayerPrefs.SetInt("Coin",10000);PlayerPrefs.SetInt("Life",10000);PlayerPrefs.SetInt("HoveBoard",50);PlayerPrefs.SetInt("BestScore",100000);PlayerPrefs.SetInt("SelectPlayer",0);PlayerPrefs.SetString(GiftWallet.LegacyState,"v1:10:10:0:0:1");PlayerPrefs.Save();return rebuilt;
 }
 public static async Task<string> Play(){
  FU.Safe();if(!File.Exists("COPY_MANIFEST.json")||Directory.Exists("Assets/RequiredAssets/Environment City"))throw new Exception("City-free copy required");await FU.Home();await FU.Resolution(720,1280);await FU.Shot("CityCopy/Home.png");var rows=new System.Collections.Generic.List<object>();
  foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"}){await FU.Enter(7,route);await FU.Frames(100);var ui=FU.Find<SantaGameUI>();var a=D3GameAttribute.gameAttribute;rows.Add(new{route,ui.CurrentPanel,a.distance,a.life,camera=Camera.allCameras.Length,listeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled)});await FU.Shot("CityCopy/"+route+".png");await FU.Home();}
  foreach(int street in new[]{0,1}){FUProfile.Full(street);var h=FU.Find<GiftHome>();h.Open();h.Dispatch();await FU.Until(()=>Object.FindAnyObjectByType<GiftStage>()&&!h.loadingCover.activeSelf);h.speed.onClick.Invoke();var stage=Object.FindAnyObjectByType<GiftStage>();bool[] visited=new bool[10];bool finale=false;while(h.Showing){stage=Object.FindAnyObjectByType<GiftStage>();if(stage){if(stage.CurrentHouse<10)visited[stage.CurrentHouse]=true;if(stage.Parade&&!finale){finale=true;await FU.Shot("CityCopy/Street"+street+"-Finale.png");}if(stage.CurrentHouse==6&&stage.Elapsed>6.35f&&stage.Elapsed<6.55f)await FU.Shot("CityCopy/Street"+street+"-H7.png");}await FU.Frames(1);}var p=GiftWallet.Book.ReadStreet(WishList.Street(street).Id);if(!p.FinaleSeen||visited.Any(v=>!v)||!finale)throw new Exception("Incomplete rebuilt city-free street");rows.Add(new{street=WishList.Street(street).Id,visited,finale,state=p.Encode()});await FU.Frames(120);}
  FU.Save("CITY_COPY_RESULTS.json",new{cityAbsent=!Directory.Exists("Assets/RequiredAssets/Environment City"),observations=rows,note="Separate private project; both production street prefabs absent before initial import and rebuilt from the independent private seed. Functional/visual validation, not performance evidence."});return "All five routes and both rebuilt ten-home streets/finales completed with city and meta absent";
 }
}
