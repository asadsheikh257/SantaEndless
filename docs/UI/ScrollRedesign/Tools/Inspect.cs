using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using SantaEndless.UI;
using SantaEndless.Gifts;

public static class OptionBInspect
{
    static string PathOf(Transform t) => t.parent ? PathOf(t.parent)+"/"+t.name : t.name;
    static string Ref(UnityEngine.Object o) => o ? PathOf(o is Component c ? c.transform : ((GameObject)o).transform) : "";
    static object Node(Transform t)
    {
        var r=t as RectTransform;
        var im=t.GetComponent<Image>(); var label=t.GetComponent<TMP_Text>();
        var a=t.GetComponent<SantaAction>(); var b=t.GetComponent<Button>();
        var raw=t.GetComponent<RawImage>();
        return new {
            path=PathOf(t), active=t.gameObject.activeSelf,
            source=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject),
            rect=r?new {min=r.anchorMin.ToString("F3"),max=r.anchorMax.ToString("F3"),pivot=r.pivot.ToString("F3"),pos=r.anchoredPosition.ToString("F2"),size=r.sizeDelta.ToString("F2"),bounds=r.rect.ToString("F2")}:null,
            image=im?new {sprite=im.sprite?im.sprite.name:"",asset=im.sprite?AssetDatabase.GetAssetPath(im.sprite):"",type=im.type.ToString(),color=ColorUtility.ToHtmlStringRGBA(im.color),border=im.sprite?im.sprite.border.ToString("F1"):"",ppm=im.pixelsPerUnitMultiplier,raycast=im.raycastTarget}:null,
            text=label?new {value=label.text,font=label.font?label.font.name:"",size=label.fontSize,min=label.fontSizeMin,max=label.fontSizeMax,autosize=label.enableAutoSizing,color=ColorUtility.ToHtmlStringRGBA(label.color),material=label.fontSharedMaterial?label.fontSharedMaterial.name:"",alignment=label.alignment.ToString(),raycast=label.raycastTarget}:null,
            raw=raw?new {texture=raw.texture?raw.texture.name:"",raycast=raw.raycastTarget}:null,
            action=a?a.action:"", argument=a?a.argument:0, button=b?new {enabled=b.interactable,events=b.onClick.GetPersistentEventCount()}:null,
            components=t.GetComponents<Component>().Select(c=>c?c.GetType().Name:"MISSING").ToArray()
        };
    }
    public static string Run(string phase="After")
    {
        var reports=new List<object>();
        var original=SceneManager.GetActiveScene(); bool dirty=original.isDirty;
        foreach(string name in new[]{"MainScene","GameScene"})
        {
            string path="Assets/SantaUI/Scenes/"+name+".unity";
            var scene=EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var ui=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SantaScreen>(true)).Single();
                var scaler=ui.canvas.GetComponent<CanvasScaler>();
                var safe=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SantaSafeArea>(true)).Single();
                var main=ui as SantaMainUI; var game=ui as SantaGameUI; var gift=ui.GetComponent<GiftHome>();
                reports.Add(new {scene=path,
                    scaler=new{reference=scaler.referenceResolution.ToString(),scaler.matchWidthOrHeight,matchMode=scaler.screenMatchMode.ToString(),canvasMode=ui.canvas.renderMode.ToString(),safe.reservedTop,content=Ref(safe.contentRoot),safeRoot=Ref(safe.safeAreaRoot)},
                    panelIndex=ui.panels.Select(p=>new{id=p.id,path=Ref(p),prefab=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p.gameObject),values=p.values.Select(Ref).ToArray()}).ToArray(),
                    main=main?new{preview=Ref(main.homePreview),scroll=main.distanceMenu?Ref(main.distanceMenu.scroll):"",template=main.distanceMenu?Ref(main.distanceMenu.tileTemplate):""}:null,
                    game=game?new{distance=Ref(game.distance),runCoins=Ref(game.runCoins),bank=Ref(game.bankCoins),lives=Ref(game.lives),health=Ref(game.health),goal=Ref(game.goal),boards=Ref(game.boards),pause=Ref(game.readyPrompt),boardButton=Ref(game.boardButton),stars=game.stars.Select(Ref).ToArray(),effectRoots=game.effectRoots.Select(Ref).ToArray()}:null,
                    gift=gift?new {entry=Ref(gift.homeBadge),delivered=Ref(gift.homeDelivered),send=Ref(gift.send),buy=Ref(gift.buyAndSend),savings=Ref(gift.savingsFill),tabs=gift.streetButtons.Select(Ref).ToArray(),bound=gift.Bound}:null,
                    nodes=ui.panels.Where(p=>new[]{"HomePanel","LevelSelectionPanel","GiftProgressPanel","GameplayHUD"}.Contains(p.id)).SelectMany(p=>p.GetComponentsInChildren<Transform>(true).Select(Node)).ToArray()});
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
        var catalog=AssetDatabase.LoadAssetAtPath<SantaUIAssets>("Assets/SantaUI/Generated/SantaUIAssets.asset");
        var sprites=catalog.sprites.Select(s=>new{s.key,name=s.sprite.name,path=AssetDatabase.GetAssetPath(s.sprite),guid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(s.sprite)),border=s.sprite.border.ToString("F1"),rect=s.sprite.rect.ToString("F1")}).ToArray();
        var result=new{scenes=reports,sprites,fonts=new[]{AssetDatabase.GetAssetPath(catalog.displayFont),AssetDatabase.GetAssetPath(catalog.bodyFont)},original=original.path,dirtyPreserved=original.isDirty==dirty,activePreserved=SceneManager.GetActiveScene()==original};
        File.WriteAllText("docs/UI/ScrollRedesign/"+phase+"Hierarchy.json",JsonConvert.SerializeObject(result,Formatting.Indented));
        return "Saved UI inventory for both production scenes.";
    }
}
