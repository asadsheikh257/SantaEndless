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
using Object=UnityEngine.Object;

// Called explicitly in Edit Mode. All runtime screens and the scroll template
// are saved using native Unity APIs, preserving the existing prefab GUIDs.
public static class OptionBAuthoring
{
    const string Panels="Assets/SantaUI/Prefabs/Panels/";
    const string Scenes="Assets/SantaUI/Scenes/";
    const string Parcel="Assets/SantaUI/Art/Sprites/icons/icon_gift_parcel.png";
    static readonly Color Cream=new Color32(255,240,208,255);
    static readonly Color Muted=new Color32(175,216,223,255);
    static readonly Color Gold=new Color32(255,214,129,255);
    static readonly Color Brown=new Color32(67,34,0,255);
    static SantaUIAssets Catalog=>AssetDatabase.LoadAssetAtPath<SantaUIAssets>("Assets/SantaUI/Generated/SantaUIAssets.asset");
    static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    static Sprite S(string key)
    {
        var s=key=="parcel"?AssetDatabase.LoadAssetAtPath<Sprite>(Parcel):Catalog.Find(key);
        Check(s,"Missing reused sprite "+key);return s;
    }
    static RectTransform R(Transform t)=>(RectTransform)t;
    static RectTransform Child(Transform parent,string name)
    {
        var t=parent.Find(name);Check(t && t is RectTransform,"Missing "+parent.name+"/"+name);return R(t);
    }
    static T Named<T>(Transform root,string name) where T:Component
    {
        var matches=root.GetComponentsInChildren<T>(true).Where(t=>t.name==name).ToArray();
        Check(matches.Length==1,root.name+" must contain exactly one "+typeof(T).Name+" "+name);
        return matches[0];
    }
    static RectTransform Rect(Transform parent,string name)
    {
        Check(!parent.Find(name),"Existing object "+parent.name+"/"+name);
        var go=new GameObject(name,typeof(RectTransform));go.layer=parent.gameObject.layer;
        var r=R(go.transform);r.SetParent(parent,false);return r;
    }
    static void Place(RectTransform r,Vector2 min,Vector2 max,Vector2 padMin,Vector2 padMax)
    {
        r.localScale=Vector3.one;r.localRotation=Quaternion.identity;r.pivot=new Vector2(.5f,.5f);
        r.anchorMin=min;r.anchorMax=max;r.offsetMin=padMin;r.offsetMax=padMax;
    }
    static void Fraction(RectTransform r,float x0,float y0,float x1,float y1)
        =>Place(r,new Vector2(x0,y0),new Vector2(x1,y1),Vector2.zero,Vector2.zero);
    static void Top(RectTransform r,float x0,float x1,float top,float height)
        =>Place(r,new Vector2(x0,1),new Vector2(x1,1),new Vector2(0,-top-height),new Vector2(0,-top));
    static void Bottom(RectTransform r,float x0,float x1,float bottom,float height)
        =>Place(r,new Vector2(x0,0),new Vector2(x1,0),new Vector2(0,bottom),new Vector2(0,bottom+height));
    static void Inset(RectTransform r,float x0,float x1,float top,float bottom)
        =>Place(r,new Vector2(x0,0),new Vector2(x1,1),new Vector2(0,bottom),new Vector2(0,-top));
    static void Move(RectTransform r,Transform parent){r.SetParent(parent,false);}
    static void SetImage(Image image,Sprite sprite,bool sliced,float pixels=3,Color? color=null)
    {
        image.sprite=sprite;image.type=sliced?Image.Type.Sliced:Image.Type.Simple;
        image.pixelsPerUnitMultiplier=pixels;image.color=color??Color.white;
        image.preserveAspect=!sliced;image.raycastTarget=false;
    }
    static Image Picture(Transform parent,string name,string key,bool sliced=false,float pixels=3,Color? color=null)
    {
        var im=Rect(parent,name).gameObject.AddComponent<Image>();
        SetImage(im,S(key),sliced,pixels,color);return im;
    }
    static void Style(TMP_Text t,string value,float size,float minimum,bool body,Color color,
                       TextAlignmentOptions align=TextAlignmentOptions.Center,bool wrap=false)
    {
        t.font=body?Catalog.bodyFont:Catalog.displayFont;
        t.fontSharedMaterial=t.font.material;
        t.color=color;t.fontStyle=FontStyles.Normal;t.alignment=align;
        t.enableAutoSizing=true;t.fontSizeMax=size;t.fontSizeMin=minimum;t.fontSize=size;
        t.margin=Vector4.zero;t.textWrappingMode=wrap?TextWrappingModes.Normal:TextWrappingModes.NoWrap;
        t.overflowMode=TextOverflowModes.Overflow;t.raycastTarget=false;t.text=value;
    }
    static TMP_Text Label(Transform parent,string name,string value,float size,float minimum,bool body=false,
                          Color? color=null,TextAlignmentOptions align=TextAlignmentOptions.Center,bool wrap=false)
    {
        var t=Rect(parent,name).gameObject.AddComponent<TextMeshProUGUI>();
        Style(t,value,size,minimum,body,color??Cream,align,wrap);return t;
    }
    static Button Control(Transform parent,string name,string sprite,string action,string caption=null,string icon=null)
    {
        var image=Picture(parent,name,sprite,true,3);
        image.raycastTarget=true;
        var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;
        var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.96f,.98f,1);
        colors.pressedColor=new Color(.73f,.82f,.85f);colors.selectedColor=Color.white;colors.disabledColor=new Color(.68f,.72f,.72f);
        colors.colorMultiplier=1;b.colors=colors;
        var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;
        var cmd=b.gameObject.AddComponent<SantaAction>();cmd.action=action;
        if(caption!=null)
        {
            var label=Label(b.transform,"Caption",caption,28,18,false,sprite=="button_primary"?Brown:Cream);
            Fraction(R(label.transform),.06f,.1f,.94f,.9f);
        }
        if(icon!=null)
        {
            var im=Picture(b.transform,"Icon",icon);
            Fraction(R(im.transform),.15f,.15f,.85f,.85f);
        }
        return b;
    }
    static void Values(SantaPanel panel,params TMP_Text[] add)
    {
        panel.values=panel.values.Where(v=>v).Concat(add).Distinct().ToArray();
        EditorUtility.SetDirty(panel);
        if(PrefabUtility.IsPartOfPrefabInstance(panel))PrefabUtility.RecordPrefabInstancePropertyModifications(panel);
    }
    static void SavePrefab(string name,Action<GameObject> action)
    {
        Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Edit Mode required");
        string path=Panels+name+".prefab";string guid=AssetDatabase.AssetPathToGUID(path);
        Check(!string.IsNullOrEmpty(guid),"Missing existing prefab "+path);
        var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            Check(root.GetComponent<SantaPanel>()?.id==name,"Unexpected prefab root "+path);
            action(root);
            PrefabUtility.SaveAsPrefabAsset(root,path,out bool success);
            Check(success && AssetDatabase.AssetPathToGUID(path)==guid,"Failed save/GUID preservation "+path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
    static void SaveScene(string name,Action<Scene> action)
    {
        Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Edit Mode required");
        var original=SceneManager.GetActiveScene();bool dirty=original.isDirty;
        string path=Scenes+name+".unity";
        Check(!SceneManager.GetSceneByPath(path).isLoaded,"Expected owner scene to remain open separately.");
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
        try
        {
            action(scene);EditorSceneManager.MarkSceneDirty(scene);
            Check(EditorSceneManager.SaveScene(scene),"Failed to save "+path);
        }
        finally
        {
            SceneManager.SetActiveScene(original);EditorSceneManager.CloseScene(scene,true);
            Check(original.isDirty==dirty && SceneManager.GetActiveScene()==original,"Owner scene state changed");
        }
    }
    static T Owner<T>(Scene scene) where T:Component
        =>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).Single();
    static void Record(Component c)
    {
        EditorUtility.SetDirty(c);
        if(PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
    }
    static void Delete(Transform root,string name)
    {
        var child=root.Find(name);if(child)Object.DestroyImmediate(child.gameObject);
    }
    static void RetargetTile(RectTransform tile)
    {
        SetImage(tile.GetComponent<Image>(),S("card_inset"),true,3);
        tile.GetComponent<Image>().raycastTarget=true;
    }
    public static string BuildHome()
    {
        SavePrefab("HomePanel",root=>{
            var t=root.transform;var levels=Child(t,"Levels");var icon=Child(levels,"Icon");
            Fraction(levels,.74f,.42f,.955f,.55f);RetargetTile(levels);
            SetImage(icon.GetComponent<Image>(),S("icon_victory_laurel"),false);
            Fraction(icon,.13f,.47f,.87f,.95f);
            foreach(var old in levels.Cast<Transform>().Where(x=>x.name=="icon_star_on").ToArray())Object.DestroyImmediate(old.gameObject);
            var caption=Child(levels,"Caption").GetComponent<TMP_Text>();
            Style(caption,"LEVELS",23,18,false,Cream);Fraction(R(caption.transform),.04f,.27f,.96f,.48f);
            var current=Label(levels,"CurrentLevel","",21,16,true,Gold);
            Fraction(R(current.transform),.06f,.07f,.94f,.28f);
            Values(root.GetComponent<SantaPanel>(),current);
            Fraction(Child(t,"wallet_pill"),.22f,.227f,.78f,.28f);
            Fraction(Child(t,"icon_trophy"),.25f,.231f,.325f,.276f);
            Fraction(Child(t,"Best"),.33f,.230f,.75f,.277f);
        });
        return "Existing Home prefab updated.";
    }

    static ScrollRect Scroll(Transform parent,string name,float x0,float x1,float top,float bottom,float height,bool alwaysShow)
    {
        var root=Rect(parent,name);Inset(root,x0,x1,top,bottom);
        var view=Rect(root,"Viewport");
        Place(view,Vector2.zero,Vector2.one,Vector2.zero,new Vector2(-18,0));
        var surface=view.gameObject.AddComponent<Image>();surface.color=Color.clear;surface.raycastTarget=true;
        view.gameObject.AddComponent<RectMask2D>();
        var content=Rect(view,"Content");
        content.anchorMin=new Vector2(0,1);content.anchorMax=new Vector2(1,1);content.pivot=new Vector2(.5f,1);
        content.sizeDelta=new Vector2(0,height);content.anchoredPosition=Vector2.zero;
        var bar=Picture(root,"Scrollbar","solid_white",false,1,new Color32(20,71,88,210));
        bar.preserveAspect=false;bar.raycastTarget=true;
        Place(R(bar.transform),new Vector2(1,0),Vector2.one,new Vector2(-11,1),new Vector2(-2,-1));
        var sliding=Rect(bar.transform,"SlidingArea");Fraction(sliding,0,0,1,1);
        var handle=Picture(sliding,"Handle","solid_white",false,1,new Color32(95,208,217,255));
        handle.preserveAspect=false;handle.raycastTarget=true;Fraction(R(handle.transform),0,0,1,1);
        var scrollbar=bar.gameObject.AddComponent<Scrollbar>();scrollbar.handleRect=R(handle.transform);
        scrollbar.targetGraphic=handle;scrollbar.direction=Scrollbar.Direction.BottomToTop;
        var nav=scrollbar.navigation;nav.mode=Navigation.Mode.None;scrollbar.navigation=nav;
        var scroll=root.gameObject.AddComponent<ScrollRect>();scroll.viewport=view;scroll.content=content;
        scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;
        scroll.inertia=true;scroll.decelerationRate=.135f;scroll.scrollSensitivity=132;
        scroll.verticalScrollbar=scrollbar;
        scroll.verticalScrollbarVisibility=alwaysShow?ScrollRect.ScrollbarVisibility.Permanent:ScrollRect.ScrollbarVisibility.AutoHide;
        return scroll;
    }
    public static string BuildLevels()
    {
        SavePrefab("LevelSelectionPanel",root=>{
            var t=root.transform;var panel=root.GetComponent<SantaPanel>();
            Inset(Child(t,"panel_base"),.035f,.965f,86,22);
            Delete(t,"title_banner");Delete(t,"Subtitle");
            foreach(var old in t.Cast<Transform>().Where(x=>x.name.StartsWith("Level")||x.name.StartsWith("Rating")).ToArray())
                Object.DestroyImmediate(old.gameObject);
            Top(Child(t,"Back"),.035f,.145f,8,67);
            Top(Child(t,"CoinsWallet"),.16f,.51f,10,59);
            Top(Child(t,"LivesWallet"),.535f,.855f,10,59);
            Top(Child(t,"GetLives"),.88f,.965f,12,57);
            var heading=Child(t,"Heading").GetComponent<TMP_Text>();
            Style(heading,"LEVELS",45,32,false,Gold,TextAlignmentOptions.Left);Top(R(heading.transform),.07f,.47f,96,57);
            var passed=Label(t,"PassedCount","",27,20,true,Muted,TextAlignmentOptions.Right);
            Top(R(passed.transform),.48f,.93f,100,48);
            var summary=Picture(t,"CurrentSummary","card_inset",true,4);
            Top(R(summary.transform),.063f,.937f,160,76);
            var key=Label(summary.transform,"CurrentLabel","CURRENT LEVEL",19,16,true,Muted,TextAlignmentOptions.Left);
            Top(R(key.transform),.025f,.58f,4,25);
            var current=Label(summary.transform,"CurrentTarget","",30,23,false,Gold,TextAlignmentOptions.Left);
            Top(R(current.transform),.025f,.58f,30,39);
            var go=Control(summary.transform,"GoToCurrent","button_secondary","distanceCurrent","GO TO CURRENT");
            Top(R(go.transform),.64f,.975f,12,52);
            var goLabel=go.GetComponentInChildren<TMP_Text>(true);Style(goLabel,"",24,18,true,Cream);
            var scroll=Scroll(t,"LevelsScroll",.063f,.94f,248,58,167*132-18,true);
            var template=Control(scroll.content,"LevelTileTemplate","card_inset","selectDistanceLevel");
            Top(R(template.transform),0,1f/3,0,114);
            var num=Label(template.transform,"Number","",43,32,false);Top(R(num.transform),.06f,.94f,9,55);
            var target=Label(template.transform,"Target","",25,20,true);Top(R(target.transform),.035f,.965f,67,35);
            var status=Picture(template.transform,"StatusIcon","icon_lock");Top(R(status.transform),.81f,.97f,8,27);
            template.gameObject.SetActive(false);
            var footer=Label(t,"VisibleRange","",21,17,true,Muted,TextAlignmentOptions.Left);
            Bottom(R(footer.transform),.069f,.64f,25,31);
            var hint=Label(t,"ScrollHint","Swipe to scroll",21,17,true,Gold,TextAlignmentOptions.Right);
            Bottom(R(hint.transform),.65f,.932f,25,31);
            var menu=root.AddComponent<SantaDistanceLevelMenu>();menu.scroll=scroll;menu.tileTemplate=template;
            menu.passedCount=passed;menu.currentTarget=current;menu.goCaption=goLabel;menu.visibleRange=footer;
            menu.passedTile=S("card_inset");menu.currentTile=S("button_primary");menu.lockedTile=S("card_inset");
            menu.check=S("icon_check");menu.play=S("icon_play");menu.locked=S("icon_lock");
            Values(panel,passed,current,goLabel,footer);
        });
        return "Existing Level Selection prefab now has a saved vertical viewport and a single reusable tile template.";
    }

    static void MoveText(Transform source,string name,Transform destination,float x0,float x1,float top,float height,
                         string value,float size,float minimum,bool body=false,Color? color=null,
                         TextAlignmentOptions alignment=TextAlignmentOptions.Center,bool wrap=false)
    {
        var r=Child(source,name);Move(r,destination);Top(r,x0,x1,top,height);
        Style(r.GetComponent<TMP_Text>(),value,size,minimum,body,color??Cream,alignment,wrap);
    }
    public static string BuildHud()
    {
        SavePrefab("GameplayHUD",root=>{
            var t=root.transform;var panel=root.GetComponent<SantaPanel>();
            foreach(var old in t.Cast<Transform>().Where(x=>x.name=="wallet_pill"||x.name=="icon_distance"||x.name=="icon_coin").ToArray())
                Object.DestroyImmediate(old.gameObject);
            var top=Rect(t,"TopHUD");Top(top,0,1,0,160);
            top.SetAsFirstSibling();
            var left=Rect(top,"LeftStats");Top(left,.026f,.242f,3,124);
            var run=Picture(left,"RunCard","card_inset",true,5);
            Top(R(run.transform),0,1,0,69);
            var coin=Picture(run.transform,"CoinIcon","icon_coin");
            Top(R(coin.transform),.05f,.29f,5,27);
            var runLabel=Label(run.transform,"RunLabel","RUN",18,16,true,Muted);
            Top(R(runLabel.transform),.31f,.96f,4,23);
            MoveText(t,"RunCoins",run.transform,.05f,.95f,27,37,"0",34,20);
            var bank=Picture(left,"BankCard","card_inset",true,5);
            Top(R(bank.transform),0,1,76,47);
            var stack=Picture(bank.transform,"StackIcon","icon_coin_stack");
            Top(R(stack.transform),.055f,.28f,3,23);
            var bankLabel=Label(bank.transform,"BankLabel","BANK",17,15,true,Muted);
            Top(R(bankLabel.transform),.30f,.96f,3,17);
            MoveText(t,"BankCoins",bank.transform,.05f,.95f,20,24,"0",25,18);

            var center=Picture(top,"DistanceCard","card_inset",true,5,new Color32(200,228,233,255));
            Top(R(center.transform),.26f,.737f,3,124);
            var edge=Picture(center.transform,"GoldEdge","portrait_selected_border",true,9,new Color32(255,225,160,255));
            Fraction(R(edge.transform),0,0,1,1);
            var level=Label(center.transform,"LevelLabel","LEVEL",23,18,false,Gold);
            Top(R(level.transform),.04f,.96f,6,25);
            MoveText(t,"Distance",center.transform,.035f,.965f,29,55,"0 m",58,40);
            MoveText(t,"Goals",center.transform,.035f,.965f,83,21,"",21,16,true,Muted);
            var track=Picture(center.transform,"GoalTrack","progress_track",true,8);
            Top(R(track.transform),.06f,.94f,108,11);
            var area=Rect(track.transform,"FillArea");
            Place(area,Vector2.zero,Vector2.one,new Vector2(2,2),new Vector2(-2,-2));
            var fill=Picture(area,"GoalProgress","progress_fill",true,8);
            Fraction(R(fill.transform),0,0,1,1);
            var sliced=fill.gameObject.AddComponent<SantaSlicedFill>();sliced.image=fill;sliced.SetFraction(0);
            for(int i=0;i<3;i++)
            {
                var star=Child(t,"GoalStar"+i);Move(star,center.transform);
                Top(star,.34f+i*.11f,.44f+i*.11f,105,18);star.gameObject.SetActive(false);
            }

            var right=Rect(top,"RightControls");Top(right,.755f,.973f,1,155);
            var pause=Child(t,"Pause");Move(pause,right);Top(pause,.46f,1,0,84);
            var status=Picture(right,"StatusCard","card_inset",true,5);
            Top(R(status.transform),0,1,92,63);
            for(int i=0;i<2;i++)
            {
                var cell=Rect(status.transform,i==0?"LifeCell":"HealthCell");
                Fraction(cell,i*.5f,0,(i+1)*.5f,1);
                var im=Picture(cell,i==0?"HeartIcon":"ShieldIcon",i==0?"icon_heart":"icon_shield");
                Top(R(im.transform),.08f,.43f,5,29);
                MoveText(t,i==0?"Lives":"Health",cell,.43f,.94f,5,32,i==0?"0":"1",29,16);
                var caption=Label(cell,i==0?"LifeLabel":"HealthLabel",i==0?"LIFE":"HEALTH",16,14,true,Cream);
                Top(R(caption.transform),.04f,.96f,40,18);
            }
            // Leave the existing ready, board and six effect controls in their
            // original independent bottom positions. Only real buttons can raycast.
            foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))
            {
                var button=graphic.GetComponent<Button>();
                graphic.raycastTarget=button&&button.targetGraphic==graphic;
            }
            Values(panel,level);
        });
        return "Saved existing GameplayHUD prefab with local Option B cards.";
    }
    static void HomeGift(SantaMainUI ui,GiftHome gift)
    {
        var home=ui.Panel("HomePanel");
        var entry=Child(home.transform,"GiftStreet");
        Check(entry.GetComponent<SantaAction>().action=="giftStreet","Existing Gift Street entry required.");
        Fraction(entry,.045f,.42f,.26f,.55f);RetargetTile(entry);
        var icon=Child(entry,"Icon");
        SetImage(icon.GetComponent<Image>(),S("parcel"),false);
        Fraction(icon,.17f,.47f,.83f,.96f);
        var caption=Child(entry,"Caption").GetComponent<TMP_Text>();
        Style(caption,"GIFT STREET",22,17,false,Cream);Fraction(R(caption.transform),.035f,.27f,.965f,.48f);
        Style(gift.homeDelivered,"",20,16,true,Gold);Fraction(R(gift.homeDelivered.transform),.05f,.10f,.95f,.28f);
        var badge=R(gift.homeBadge.transform.parent);Fraction(badge,.44f,.77f,1.02f,1);
        Style(gift.homeBadge,"",15,12,false,Cream);Fraction(R(gift.homeBadge.transform),.02f,.08f,.98f,.92f);
        var strip=Rect(entry,"HomeProgress");Fraction(strip,.06f,.037f,.94f,.092f);
        gift.homeProgress=new Image[10];gift.progressOn=S("level_segment_on");gift.progressOff=S("level_segment_off");
        for(int i=0;i<10;i++)
        {
            var im=Picture(strip,"Segment"+(i+1),"level_segment_off",true,8);
            Fraction(R(im.transform),i*.1f+.004f,0,(i+1)*.1f-.004f,1);gift.homeProgress[i]=im;
        }
        foreach(var c in new Component[]{entry,entry.GetComponent<Image>(),icon,icon.GetComponent<Image>(),
            caption,caption.rectTransform,gift.homeDelivered,gift.homeDelivered.rectTransform,badge,gift.homeBadge,gift.homeBadge.rectTransform})
            Record(c);
        var current=Named<TMP_Text>(home.transform,"CurrentLevel");
        Values(home,current);
    }
    static void GiftProgress(SantaMainUI ui,GiftHome gift)
    {
        var p=gift.progressPanel;var t=p.transform;
        Check(p.id=="GiftProgressPanel"&&gift.send&&gift.buyAndSend&&gift.savingsFill,"Expected native gift controls.");
        Inset(Child(t,"panel_base"),.035f,.965f,84,22);
        Delete(t,"title_banner");Delete(t,"Subtitle");
        var heading=Child(t,"Heading").GetComponent<TMP_Text>();
        Style(heading,"GIFT STREET",38,28,false,Gold);Top(R(heading.transform),.15f,.73f,8,67);
        var back=Control(t,"GiftBack","button_square","giftBack",icon:"icon_back");
        Top(R(back.transform),.035f,.145f,8,67);
        var wallet=Picture(t,"BankWallet","wallet_pill",true,3);
        Top(R(wallet.transform),.76f,.966f,12,58);
        var coin=Picture(wallet.transform,"CoinIcon","icon_coin");
        Fraction(R(coin.transform),.03f,.12f,.31f,.88f);
        var coins=Label(wallet.transform,"Coins","0",31,19,false,Cream);
        Fraction(R(coins.transform),.31f,.06f,.96f,.94f);
        gift.selectedTabSprite=S("button_primary");gift.streetLocks=new Image[2];
        for(int i=0;i<gift.streetButtons.Length;i++)
        {
            var b=gift.streetButtons[i];Top(R(b.transform),i==0?.07f:.515f,i==0?.485f:.93f,99,62);
            b.image.type=Image.Type.Sliced;b.image.pixelsPerUnitMultiplier=3;
            var cap=b.GetComponentInChildren<TMP_Text>(true);
            Style(cap,i==0?"GIFT STREET":"LANTERN LANE",29,21,false,Cream);
            Fraction(R(cap.transform),.12f,.08f,.97f,.92f);
            var oldIcon=b.transform.Find("Icon");if(oldIcon)oldIcon.gameObject.SetActive(false);
            var lockIcon=Picture(b.transform,"LockIcon","icon_lock",false,1,new Color32(175,182,164,255));
            Fraction(R(lockIcon.transform),.035f,.24f,.15f,.76f);gift.streetLocks[i]=lockIcon;
        }
        var scroll=Scroll(t,"GiftContentScroll",.07f,.94f,176,198,686,false);
        gift.progressScroll=scroll;scroll.scrollSensitivity=90;
        var content=scroll.content;
        var homes=Picture(content,"HomesCard","card_inset",true,3);
        Top(R(homes.transform),0,1,0,148);
        var count=Label(homes.transform,"HomesCount","",48,38,false,Gold,TextAlignmentOptions.Left);
        Top(R(count.transform),.036f,.53f,6,53);
        MoveText(t,"StreetStatus",homes.transform,.037f,.70f,57,27,"Homes lit",23,16,true,Muted,TextAlignmentOptions.Left);
        var ready=Label(homes.transform,"ReadyCount","",28,20,false,Gold,TextAlignmentOptions.Right);
        Top(R(ready.transform),.51f,.965f,14,42);
        gift.houseLights=new Image[10];
        for(int i=0;i<10;i++)
        {
            var house=Picture(homes.transform,"House"+(i+1),"icon_home");
            Top(R(house.transform),.035f+i*.093f,.116f+i*.093f,92,43);gift.houseLights[i]=house;
        }
        var wish=Picture(content,"WishCard","card_inset",true,3);
        Top(R(wish.transform),0,1,166,164);
        var parcel=Picture(wish.transform,"ParcelImage","parcel");
        Fraction(R(parcel.transform),.023f,.05f,.29f,.95f);
        MoveText(t,"StreetTitle",wish.transform,.325f,.96f,10,31,"NEXT WISH",22,18,true,Muted,TextAlignmentOptions.Left);
        MoveText(t,"StreetSavings",wish.transform,.325f,.965f,44,62,"",38,24,false,Cream,TextAlignmentOptions.Left,true);
        var wishCoin=Picture(wish.transform,"WishCoin","icon_coin");
        Top(R(wishCoin.transform),.326f,.383f,114,33);
        gift.wishPriceIcon=wishCoin.gameObject;
        var price=Label(wish.transform,"WishPrice","",30,23,false,Gold,TextAlignmentOptions.Left);
        Top(R(price.transform),.405f,.96f,113,37);
        var saveLabel=Label(content,"GiftSavingsLabel","Gift savings",29,24,true,Cream,TextAlignmentOptions.Left);
        Top(R(saveLabel.transform),.018f,.52f,349,45);
        var savings=Label(content,"SavingsAmount","",32,24,false,Gold,TextAlignmentOptions.Right);
        Top(R(savings.transform),.52f,.98f,349,45);
        var track=Child(t,"SavingsTrack");Move(track,content);Top(track,.018f,.982f,400,24);
        track.GetComponent<Image>().pixelsPerUnitMultiplier=6;
        gift.savingsFill.image.pixelsPerUnitMultiplier=6;
        var needLabel=Label(content,"StillNeededLabel","Still needed",27,22,true,Muted,TextAlignmentOptions.Left);
        Top(R(needLabel.transform),.018f,.53f,436,49);
        var needed=Label(content,"StillNeeded","",29,22,false,Cream,TextAlignmentOptions.Right);
        Top(R(needed.transform),.53f,.982f,436,49);
        var line=Picture(content,"Divider","solid_white",false,1,new Color32(75,149,160,180));
        line.preserveAspect=false;Top(R(line.transform),.018f,.982f,490,2);
        var bankLabel=Label(content,"BankLabel","Your balance",27,22,true,Muted,TextAlignmentOptions.Left);
        Top(R(bankLabel.transform),.018f,.45f,502,49);
        var bank=Label(content,"AvailableBank","",29,21,false,Cream,TextAlignmentOptions.Right);
        Top(R(bank.transform),.45f,.982f,502,49);
        MoveText(t,"StreetRule",content,.025f,.975f,564,112,"",25,21,true,Cream,TextAlignmentOptions.Center,true);

        var send=gift.send;var buy=gift.buyAndSend;var later=Named<SantaAction>(t,"Later").GetComponent<Button>();
        Bottom(R(send.transform),.07f,.48f,96,77);
        Bottom(R(buy.transform),.52f,.93f,96,77);
        Bottom(R(later.transform),.25f,.75f,25,59);
        foreach(var button in new[]{send,buy,later})
        {
            button.image.pixelsPerUnitMultiplier=3;
            var cap=button.GetComponentInChildren<TMP_Text>(true);
            Style(cap,cap.text,31,19,false,Cream,TextAlignmentOptions.Center,true);
        }
        var confirm=Picture(t,"PurchaseConfirmation","card_inset",true,3);
        Inset(R(confirm.transform),.075f,.925f,100,100);
        gift.purchaseConfirmation=confirm.gameObject;
        var confirmTitle=Label(confirm.transform,"PurchaseTitle","",42,30,false,Gold);
        Top(R(confirmTitle.transform),.06f,.94f,22,62);
        var details=Label(confirm.transform,"PurchaseDetail","",31,23,true,Cream,TextAlignmentOptions.Center,true);
        Inset(R(details.transform),.07f,.93f,103,106);
        var cancel=Control(confirm.transform,"CancelPurchase","button_secondary","cancelGiftPurchase","CANCEL");
        Bottom(R(cancel.transform),.06f,.47f,22,69);
        var pay=Control(confirm.transform,"ConfirmPurchase","button_primary","confirmGiftPurchase","CONFIRM & SEND");
        Bottom(R(pay.transform),.5f,.94f,22,69);gift.confirmPurchase=pay;
        confirm.gameObject.SetActive(false);
        Values(p,coins,count,ready,price,savings,needed,bank,confirmTitle,details);
        Record(gift);
        Check(gift.Bound,"New Gift Progress controls failed binding.");
    }
    public static string BindMain()
    {
        SaveScene("MainScene",scene=>{
            var ui=Owner<SantaMainUI>(scene);var gift=Owner<GiftHome>(scene);
            ui.distanceMenu=ui.Panel("LevelSelectionPanel").GetComponent<SantaDistanceLevelMenu>();
            Check(ui.distanceMenu && ui.distanceMenu.scroll && ui.distanceMenu.tileTemplate,"Saved Level Selection prefab did not propagate.");
            HomeGift(ui,gift);GiftProgress(ui,gift);Record(ui);
        });
        return "Saved native MainScene instances and gift actions.";
    }
    public static string BindGame()
    {
        SaveScene("GameScene",scene=>{
            var ui=Owner<SantaGameUI>(scene);var hud=ui.Panel("GameplayHUD");var t=hud.transform;
            ui.distance=Named<TMP_Text>(t,"Distance");ui.runCoins=Named<TMP_Text>(t,"RunCoins");
            ui.bankCoins=Named<TMP_Text>(t,"BankCoins");ui.lives=Named<TMP_Text>(t,"Lives");ui.health=Named<TMP_Text>(t,"Health");
            ui.boards=Named<TMP_Text>(t,"Boards");ui.goal=Named<TMP_Text>(t,"Goals");ui.levelLabel=Named<TMP_Text>(t,"LevelLabel");
            ui.goalTrack=Named<Image>(t,"GoalTrack").gameObject;ui.goalProgress=Named<SantaSlicedFill>(t,"GoalProgress");
            ui.boardButton=Named<Button>(t,"Board");ui.readyPrompt=Named<RectTransform>(t,"ReadyPrompt").gameObject;
            ui.stars=Enumerable.Range(0,3).Select(i=>Named<Image>(t,"GoalStar"+i)).ToArray();
            ui.effectRoots=Enumerable.Range(0,6).Select(i=>Named<RectTransform>(t,"Effect"+i).gameObject).ToArray();
            ui.effectTimes=ui.effectRoots.Select(r=>Named<TMP_Text>(r.transform,"Timer")).ToArray();
            ui.effectFills=ui.effectRoots.Select(r=>r.GetComponentInChildren<SantaSlicedFill>(true).image).ToArray();
            var brand=ui.canvas.GetComponentsInChildren<Image>(true).Where(im=>im.sprite==S("branding_top")&&!im.transform.IsChildOf(t)).ToArray();
            Check(brand.Length==1,"Expected one existing external gameplay logo. Found "+brand.Length);
            ui.hudBranding=brand[0].gameObject;ui.hudBranding.SetActive(false);
            Record(ui);Values(hud,ui.levelLabel);
            Check(hud.GetComponentsInChildren<Graphic>(true).Where(g=>g.raycastTarget).All(g=>g.GetComponent<Button>()),
                "Decorative gameplay graphics still raycast.");
        });
        return "Saved GameScene with real HUD bindings and panel-specific branding.";
    }
    public static string Run()
    {
        Check(AssetDatabase.LoadAssetAtPath<Sprite>(Parcel),"Render/reuse actual parcel sprite first.");
        BuildHome();BuildLevels();BuildHud();BindMain();BindGame();AssetDatabase.SaveAssets();
        return "All four native panel layouts saved.";
    }
    public static string Refine()
    {
        // The first live review found two scene-level overrides of the nested
        // Levels control and two older added star objects. Correct those exact
        // instances while retaining the existing character preview/camera.
        SaveScene("MainScene",scene=>{
            var ui=Owner<SantaMainUI>(scene);var home=ui.Panel("HomePanel");
            var levels=Child(home.transform,"Levels");var icon=Child(levels,"Icon");
            Fraction(icon,.13f,.47f,.87f,.95f);Record(icon);
            var caption=Child(levels,"Caption");Fraction(caption,.04f,.27f,.96f,.48f);Record(caption);
            foreach(var old in levels.Cast<Transform>().Where(x=>x.name=="icon_star_on").ToArray())
                Object.DestroyImmediate(old.gameObject);
            foreach(var button in new[]{levels,Child(home.transform,"GiftStreet")})
            {
                button.GetComponent<Image>().pixelsPerUnitMultiplier=2.2f;
                Record(button.GetComponent<Image>());
            }
            var parcel=Child(Child(home.transform,"GiftStreet"),"Icon");
            Fraction(parcel,.08f,.44f,.92f,.98f);Record(parcel);
            var gift=ui.GetComponent<GiftHome>();
            foreach(string card in new[]{"HomesCard","WishCard"})
                Named<Image>(gift.progressPanel.transform,card).pixelsPerUnitMultiplier=2.3f;
        });
        SavePrefab("HomePanel",root=>Child(root.transform,"Levels").GetComponent<Image>().pixelsPerUnitMultiplier=2.2f);
        SavePrefab("LevelSelectionPanel",root=>{
            var menu=root.GetComponent<SantaDistanceLevelMenu>();
            menu.tileTemplate.image.pixelsPerUnitMultiplier=2.3f;
            Named<Image>(root.transform,"CurrentSummary").pixelsPerUnitMultiplier=2.7f;
        });
        SavePrefab("GameplayHUD",root=>{
            var t=root.transform;
            foreach(string name in new[]{"RunCard","BankCard","StatusCard","DistanceCard"})
                Named<Image>(t,name).pixelsPerUnitMultiplier=3.2f;
            Named<Image>(t,"GoldEdge").pixelsPerUnitMultiplier=4.6f;
            var run=Named<Image>(t,"RunCard").transform;
            Top(Child(run,"CoinIcon"),.045f,.31f,4,33);
            Top(Child(run,"RunLabel"),.34f,.96f,4,23);
            Top(Child(run,"RunCoins"),.05f,.95f,31,34);
            var bank=Named<Image>(t,"BankCard").transform;
            Top(Child(bank,"StackIcon"),.045f,.29f,2,23);
            Top(Child(bank,"BankLabel"),.31f,.96f,2,18);
            var value=Child(bank,"BankCoins").GetComponent<TMP_Text>();
            value.alignment=TextAlignmentOptions.Right;
            Top(R(value.transform),.06f,.92f,20,24);
            Named<TMP_Text>(t,"Distance").fontSizeMax=64;
        });
        BindGame();AssetDatabase.SaveAssets();
        return "Corrected first-review nested scene overrides and restored softly rounded card edges.";
    }
}
