public static class ReleaseChecks
{
 public static async System.Threading.Tasks.Task<object> CatalogGuards()
 {
  UnityEditor.EditorApplication.isPaused=false;await Harness.Until(()=>!SantaEndless.UI.SantaFlow.Busy&&UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>(),40);var ui=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaMainUI>();
  try{
   ui.Command("home");ui.Command("shop");UnityEngine.PlayerPrefs.SetInt("Life0",1);ui.Refresh();
   int slot=System.Array.FindIndex(ui.offers,row=>row.GetComponentInParent<SantaEndless.UI.SantaPanel>(true).id=="ShopPanel"&&ui.shop.ListItemShop[row.catalogIndex].TypeItem==D3ItemShop.TypeItemShop.Life&&ui.shop.ListItemShop[row.catalogIndex].ProductType==D3ItemShop.D3ProductType.RealMoneyConsumable);
   int life=D3GameData.LoadLife(),coin=D3GameData.LoadCoin();bool disabled=!ui.offers[slot].button.interactable;
   ui.Command("buyOffer",slot);bool safe=disabled&&D3GameData.LoadLife()==life&&D3GameData.LoadCoin()==coin;
   ui.Command("feedbackDone");var scroll=ui.offers[slot].GetComponentInParent<UnityEngine.UI.ScrollRect>();scroll.verticalNormalizedPosition=0;await Harness.Frames(3);string shop=Harness.Shot("Shop_50Life_Unavailable");
   ui.Command("home");UnityEngine.PlayerPrefs.SetInt("Life",0);ui.Refresh();ui.Command("play");bool noLife=ui.CurrentPanel=="GetLivesPanel"&&!D3Controller.instace;
   int free=System.Array.FindIndex(ui.offers,row=>row.GetComponentInParent<SantaEndless.UI.SantaPanel>(true).id=="GetLivesPanel"&&ui.shop.ListItemShop[row.catalogIndex].ProductType==D3ItemShop.D3ProductType.VirtualMoney&&ui.shop.ListItemShop[row.catalogIndex].Price==0);
   await Harness.Click(ui.offers[free].button);bool gained=D3GameData.LoadLife()==1;ui.Command("feedbackDone");ui.Command("home");
   var result=new{paidLifeSlot=slot,paidLifeSafe=safe,staleOwnedFlagCannotGrantOrCharge=safe,noLifeGate=noLife,nativeFreeLife=gained,shop,storeInitialized=false};System.IO.File.WriteAllText(Harness.Doc+"/Evidence/FINAL_CATALOG_GUARDS.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));if(!safe||!noLife||!gained)throw new System.Exception("Catalog guard regression");return result;
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
 public static async System.Threading.Tasks.Task<object> Resources()
 {
  UnityEditor.EditorApplication.isPaused=false;
  try{
   await Harness.Delay(2);
   object Inventory()=>UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.Texture2D>().Where(t=>UnityEditor.AssetDatabase.GetAssetPath(t).StartsWith("Assets/SantaUI/")||UnityEditor.AssetDatabase.GetAssetPath(t).Contains("New Gui/Player")||UnityEditor.AssetDatabase.GetAssetPath(t).Contains("New Gui/HoverBoard")||UnityEditor.AssetDatabase.GetAssetPath(t).Contains("SantaPortrait")).Select(t=>new{path=UnityEditor.AssetDatabase.GetAssetPath(t),t.name,bytes=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t)}).ToArray();
   var before=Inventory();await UnityEngine.Resources.UnloadUnusedAssets();await Harness.Frames(2);var after=Inventory();
   var result=new{before,after,menuOwnerStaticCleared=ReferenceEquals(D3ShopCharacter.instace,null)&&ReferenceEquals(D3TitleCharacter.instance,null),hiddenPreviewRigs=UnityEngine.Object.FindObjectsByType<SantaEndlessRunner.SantaPreviewCamera>(UnityEngine.FindObjectsInactive.Include).Length,scope="Real connected Editor texture inventory, before/after an explicit unused-asset sweep; no loader-prefab fixture reference held by this method. Does not establish phone memory."};
   System.IO.File.WriteAllText(Harness.Doc+"/Evidence/FINAL_GAME_RESOURCE_RELEASE.json",Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));return result;
  }finally{UnityEditor.EditorApplication.isPaused=true;}
 }
}
