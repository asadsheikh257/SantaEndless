using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;
using UnityEngine.SceneManagement;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;

public static class OptionBSavedValidation
{
    static void Check(bool test,string description)
    {
        if(!test)throw new InvalidOperationException(description);
    }
    public static string Run()
    {
        Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Saved native inspection requires Edit Mode");
        var original=SceneManager.GetActiveScene();bool dirty=original.isDirty;
        var results=new List<object>();
        foreach(string name in new[]{"MainScene","GameScene"})
        {
            string path="Assets/SantaUI/Scenes/"+name+".unity";
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var roots=scene.GetRootGameObjects();
                var ui=roots.SelectMany(r=>r.GetComponentsInChildren<SantaScreen>(true)).Single();
                var missing=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true))
                    .Where(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0).Select(t=>t.name).ToArray();
                Check(missing.Length==0,"Missing script in "+name);
                Check(ui.canvas&&ui.events&&ui.panels.All(p=>p)&&ui.panels.Select(p=>p.id).Distinct().Count()==ui.panels.Length,
                    "Panel and input ownership in "+name);
                var safe=roots.SelectMany(r=>r.GetComponentsInChildren<SantaSafeArea>(true)).Single();
                Check(safe.reservedTop==90&&safe.safeAreaRoot&&safe.contentRoot,"Existing 90 reference unit reservation");
                if(ui is SantaMainUI main)
                {
                    var menu=main.distanceMenu;
                    Check(menu&&menu.tileTemplate&&!menu.tileTemplate.gameObject.activeSelf&&menu.scroll&&menu.scroll.vertical&&!menu.scroll.horizontal&&
                        menu.scroll.viewport.GetComponent<RectMask2D>(),"Saved level scroll bindings");
                    var home=ui.Panel("HomePanel");
                    Check(home.GetComponentsInChildren<SantaAction>(true).Count(a=>a.action=="giftStreet")==1&&
                        !home.GetComponentsInChildren<SantaAction>(true).Any(a=>a.action=="buySendGift"),"Single Gift Street Home action");
                    var gift=main.GetComponent<GiftHome>();
                    Check(gift&&gift.Bound,"Saved gift presentation bindings");
                    GiftAuthoring.ValidateMenu(); // actual existing native stage, ledger and Home validation
                    results.Add(new{name,pass=true,missing,menu=menu.name,prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(menu.gameObject),
                        giftBound=gift.Bound,homeActionCount=home.GetComponentsInChildren<SantaAction>(true).Count(a=>a.action=="giftStreet"),
                        panelCount=ui.panels.Length,canvas=ui.canvas.name,safe.reservedTop});
                }
                else if(ui is SantaGameUI game)
                {
                    var hud=game.Panel("GameplayHUD");
                    Check(game.distance&&game.runCoins&&game.bankCoins&&game.lives&&game.health&&game.boards&&game.goal&&
                        game.levelLabel&&game.goalTrack&&game.goalProgress&&game.hudBranding&&game.boardButton&&game.readyPrompt,
                        "All Option B HUD fields serialized");
                    Check(game.effectRoots.Length==6&&game.effectFills.All(f=>f)&&game.effectTimes.All(t=>t),"All effect views retained");
                    Check(!game.hudBranding.activeSelf&&hud.GetComponentsInChildren<Graphic>(true).Where(g=>g.raycastTarget)
                        .All(g=>g.GetComponent<Button>()),"Local HUD artwork has no decorative raycast blockers");
                    results.Add(new{name,pass=true,missing,prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(hud.gameObject),
                        panelCount=ui.panels.Length,canvas=ui.canvas.name,safe.reservedTop,effects=game.effectRoots.Length,board=game.boardButton.name});
                }
            }
            finally
            {
                SceneManager.SetActiveScene(original);EditorSceneManager.CloseScene(scene,true);
                Check(SceneManager.GetActiveScene()==original&&original.isDirty==dirty,"Original owner scene preserved");
            }
        }
        var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        Check(scenes.SequenceEqual(new[]{"Assets/SantaUI/Scenes/LoadingScene.unity","Assets/SantaUI/Scenes/MainScene.unity","Assets/SantaUI/Scenes/GameScene.unity"}),"Existing three production scenes remain registered");
        var loaders=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/SantaUI"}).Select(AssetDatabase.GUIDToAssetPath)
            .Select(p=>new{path=p,loader=AssetDatabase.LoadAssetAtPath<GameObject>(p)?.GetComponent<SantaLoader>()})
            .Where(p=>p.loader).Select(p=>new{p.path,p.loader.minimumDuration,guid=AssetDatabase.AssetPathToGUID(p.path)}).ToArray();
        Check(loaders.Length==2,"Exactly two existing loader prefab assets");
        var atlas=AssetDatabase.LoadAssetAtPath<SpriteAtlas>("Assets/SantaUI/Generated/Atlases/Santa_icons.spriteatlasv2");
        var parcel=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/SantaUI/Art/Sprites/icons/icon_gift_parcel.png");
        Check(atlas&&parcel&&atlas.CanBindTo(parcel),"Real parcel sprite is in existing icon atlas");
        File.WriteAllText("docs/UI/ScrollRedesign/NativeSavedValidation.json",JsonConvert.SerializeObject(new{
            results,scenes,loaders,iconAtlasGuid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(atlas)),
            iconAtlasCount=atlas.spriteCount,parcelGuid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(parcel)),
            originalScene=original.path,originalDirtyPreserved=original.isDirty==dirty,pass=true
        },Formatting.Indented));
        return "Saved scene, actual GiftAuthoring validation, loaders, atlas and UI bindings verified.";
    }
}
