using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Newtonsoft.Json;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;
using UnityEditorInternal;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using TMPro;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;

// Editor-only harness. It never becomes a production component.
public static partial class OptionBVerify
{
    const string Folder="docs/UI/ScrollRedesign/";
    static SantaScreen ScreenOwner=>Object.FindAnyObjectByType<SantaScreen>();
    static SantaMainUI Main=>Object.FindAnyObjectByType<SantaMainUI>();
    static SantaGameUI Game=>Object.FindAnyObjectByType<SantaGameUI>();
    static GiftHome Gift=>Object.FindAnyObjectByType<GiftHome>();
    static D3Controller Player=>D3Controller.instace;
    static D3GameAttribute Attributes=>D3GameAttribute.gameAttribute;
    static string Panel=>ScreenOwner?.CurrentPanel;
    static readonly List<object> Results=new List<object>();
    static string suite="Preparation";
    static NativeClip recording;
    static bool autoDrive;
    static void Save(string relative,object data)
    {
        var path=Folder+relative; Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path,JsonConvert.SerializeObject(data,Formatting.Indented));
    }
    static void Safe()
    {
        if(!Application.isPlaying||!File.Exists("Temp/OptionBQA/OwnerProfile.active")||
            Application.dataPath.Replace('\\','/')!="D:/Projects/SheruKiAseiTesi/Assets")
            throw new InvalidOperationException("The isolated owner test profile must be active.");
    }
    static void Require(bool pass,string name,object observation=null)
    {
        Results.Add(new{test=name,pass,frame=Time.frameCount,panel=Panel,observation});
        Save("Traces/"+suite+".json",Results);
        if(!pass) throw new Exception(name+" at "+Panel);
    }
    static void BeginSuite(string name){Safe();suite=name;Results.Clear();}
    static async Task Frames(int n)
    {
        for(int i=0;i<n;i++)
        {
            if(autoDrive)driveKey=PilotDirection();
            await Awaitable.NextFrameAsync();
            if(recording!=null){await Awaitable.EndOfFrameAsync();recording.Capture();}
        }
    }
    static async Task Until(Func<bool> test,int seconds=70)
    {
        double end=Time.realtimeSinceStartupAsDouble+seconds;
        while(!test()){if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("Wait at "+Panel);await Frames(1);}
    }
    static async Task Home()
    {
        Safe();
        if(Game) Game.Command("home");
        await Until(()=>Main&&Main.Ready&&!SantaFlow.Busy);
        if(Gift&&Gift.Showing) Gift.skip.onClick.Invoke();
        Main.Command("home"); await Until(()=>Panel=="HomePanel");await Frames(4);
    }
    static async Task Resolution(int w,int h)
    {
        var f=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        var asm=typeof(EditorWindow).Assembly;var gv=asm.GetType("UnityEditor.GameView");var sizes=asm.GetType("UnityEditor.GameViewSizes");
        var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();
        var singleton=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
        var group=sizes.GetProperty("currentGroup",f).GetValue(singleton);var gt=group.GetType();
        int count=(int)gt.GetMethod("GetTotalCount",f).Invoke(group,null),chosen=-1;
        for(int i=0;i<count;i++)
        {
            var s=gt.GetMethod("GetGameViewSize",f).Invoke(group,new object[]{i});
            if((int)s.GetType().GetProperty("width",f).GetValue(s)==w&&(int)s.GetType().GetProperty("height",f).GetValue(s)==h){chosen=i;break;}
        }
        if(chosen<0)
        {
            var sizeType=asm.GetType("UnityEditor.GameViewSize");var mode=asm.GetType("UnityEditor.GameViewSizeType");
            var ctor=sizeType.GetConstructors(f).Single(c=>c.GetParameters().Length==4);
            gt.GetMethod("AddCustomSize",f).Invoke(group,new[]{ctor.Invoke(new object[]{Enum.ToObject(mode,1),w,h,"OptionB-"+w+"x"+h})});
            chosen=count;
        }
        gv.GetProperty("selectedSizeIndex",f).SetValue(view,chosen);view.Repaint();
        await Until(()=>UnityEngine.Screen.width==w&&UnityEngine.Screen.height==h,20);await Frames(3);
    }
    static async Task Shot(string relative,string panel)
    {
        await Until(()=>Panel==panel&&!SantaFlow.Busy,30);
        Canvas.ForceUpdateCanvases();await Frames(6);
        // A first-use Editor shader variant can briefly render cyan stand-in
        // glyph quads. Wait for the actual completed material/layout and frame.
        await Until(()=>!ShaderUtil.anythingCompiling,20);
        await Frames(3);await Awaitable.EndOfFrameAsync();
        if(Panel!=panel||SantaFlow.Busy)throw new Exception("Panel changed before completed render: "+Panel);
        var image=ScreenCapture.CaptureScreenshotAsTexture();
        try
        {
            byte[] bytes=image.EncodeToPNG();Directory.CreateDirectory(Path.GetDirectoryName(Folder+relative));File.WriteAllBytes(Folder+relative,bytes);
            var active=ScreenOwner.panels.Where(p=>p&&p.gameObject.activeInHierarchy).Select(p=>p.id).ToArray();
            Save(relative+".json",new{panel,active,frame=Time.frameCount,utc=DateTime.UtcNow,width=image.width,height=image.height,
                safeArea=UnityEngine.Screen.safeArea.ToString(),scale=ScreenOwner.canvas.scaleFactor,
                scene=SceneManager.GetActiveScene().path,screenCount=SceneManager.sceneCount,
                activeLevel=Game?Game.ActiveDistanceLevel:0,paused=Attributes&&Attributes.pause,
                sha256=BitConverter.ToString(SHA256.Create().ComputeHash(bytes)).Replace("-","").ToLowerInvariant(),
                distance=Attributes?Attributes.distance:0,completed=SantaDistanceLevels.Completed,bank=D3GameData.LoadCoin(),
                data=ScreenOwner.Panel(panel).GetComponentsInChildren<TMP_Text>(false).Select(t=>new{name=t.name,value=t.text}).ToArray()});
        }
        finally{Object.Destroy(image);}
    }
    static void SampleGift()
    {
        if(!GiftWallet.Ready)throw new Exception("Gift Street presentation is not available in isolated profile.");
        var book=GiftWallet.Book;
        D3GameData.SaveCoin(10000);
        while(book.Read().Purchased<8)
        {
            if(!book.TryBuy(book.QuoteNext()))throw new Exception("Fixture purchase failed.");
            book.FinishPaid();
        }
        var p=book.Read();
        if(p.Saved==0&&p.Purchased==8)
        {
            var run=new GiftRun();run.Begin(book);run.Result(book,"Infinity",90,true);
        }
        D3GameData.SaveCoin(48);D3GameData.SaveLife(3);D3GameData.SaveHoveBoard(8);
        D3GameData.SaveBestScore(2940);PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,1);PlayerPrefs.Save();Main.Refresh();
    }
    struct ProfileFrame
    {
        public float ms;
        public long gc,main,batches,draws,canvas,layout,uiBatches,subbatchCalls,willRender;
    }
    static async Task Profile(string name,int count,Action<int> action=null)
    {
        var handles=new List<ProfilerRecorderHandle>();ProfilerRecorderHandle.GetAvailable(handles);
        var descriptions=handles.Select(h=>(handle:h,description:ProfilerRecorderHandle.GetDescription(h))).ToArray();
        var wanted=new[]{"GC Allocated In Frame","Main Thread","Batches Count","Draw Calls Count","Canvas.BuildBatch","Layout","UI Batches","Canvas.RenderSubBatch","UIEvents.WillRenderCanvases"};
        var recorders=wanted.Select(n=>{
            var item=descriptions.FirstOrDefault(d=>d.description.Name==n);
            return item.handle.Valid?ProfilerRecorder.StartNew(item.description.Category,n,1):default(ProfilerRecorder);
        }).ToArray();
        var frames=new ProfileFrame[count];
        await Frames(20);
        try
        {
            long V(int i)=>recorders[i].Valid?recorders[i].LastValue:-1;
            for(int i=0;i<count;i++)
            {
                action?.Invoke(i);await Frames(1);
                    frames[i]=new ProfileFrame{ms=Time.unscaledDeltaTime*1000,gc=V(0),main=V(1),batches=V(2),
                        draws=name.StartsWith("Before")?V(3):UnityStats.drawCalls,canvas=V(4),layout=V(5),uiBatches=V(6),
                        subbatchCalls=recorders[7].Valid&&recorders[7].Count>0?recorders[7].GetSample(0).Count:-1,willRender=V(8)};
            }
        }
        finally{foreach(var recorder in recorders)if(recorder.Valid)recorder.Dispose();}
        Directory.CreateDirectory(Folder+"Profiles");
        using(var writer=new StreamWriter(Folder+"Profiles/"+name+".csv"))
        {
            writer.WriteLine("ms,gc_bytes,main_ns,batches,draw_calls,canvas_build_ns,layout_ns,ui_batches,canvas_render_subbatch_calls,will_render_canvases_ns");
            foreach(var f in frames)writer.WriteLine(FormattableString.Invariant($"{f.ms:F4},{f.gc},{f.main},{f.batches},{f.draws},{f.canvas},{f.layout},{f.uiBatches},{f.subbatchCalls},{f.willRender}"));
        }
        Save("Profiles/"+name+".json",new{count,width=UnityEngine.Screen.width,height=UnityEngine.Screen.height,panel=Panel,
            quality=QualitySettings.names[QualitySettings.GetQualityLevel()],QualitySettings.vSyncCount,Application.targetFrameRate,
            Time.captureFramerate,unity=Application.unityVersion,gpu=SystemInfo.graphicsDeviceName,
            activeButtons=ScreenOwner.Panel(Panel).GetComponentsInChildren<Button>(false).Length,
            allButtons=ScreenOwner.Panel(Panel).GetComponentsInChildren<Button>(true).Length,
            activeText=ScreenOwner.Panel(Panel).GetComponentsInChildren<TMP_Text>(false).Length,
            counters=wanted.Select((n,i)=>new{name=n,available=descriptions.Any(d=>d.description.Name==n),unit=descriptions.Where(d=>d.description.Name==n).Select(d=>d.description.UnitType.ToString()).FirstOrDefault(),category=descriptions.Where(d=>d.description.Name==n).Select(d=>d.description.Category.ToString()).FirstOrDefault()}).ToArray(),
            possibleUiCounters=descriptions.Where(d=>d.description.Name.Contains("Canvas")||d.description.Name.Contains("UI Batch")||d.description.Name.Contains("Layout")).Select(d=>d.description.Name).Distinct().ToArray(),
            meanMs=frames.Average(f=>f.ms),meanGc=frames.Average(f=>f.gc),meanDraws=frames.Average(f=>f.draws),meanBatches=frames.Average(f=>f.batches),
            meanBuildNs=frames.Average(f=>f.canvas),meanLayoutNs=frames.Average(f=>f.layout),meanUiBatches=frames.Average(f=>f.uiBatches),
            meanCanvasRenderSubbatchCalls=frames.Average(f=>f.subbatchCalls),meanWillRenderNs=frames.Average(f=>f.willRender)});
    }
    static async Task Enter(int level)
    {
        await Home();D3GameData.SaveLife(3);D3GameData.SaveHoveBoard(8);
        UnityEngine.Random.InitState(12345);SantaFlow.RequestDistanceLevel(level);
        await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD");
        await Until(()=>Game.gui.AutoRun&&!Attributes.pause,12);
    }
    static async Task HudProfile(string name)
    {
        await Enter(2);
        var a=Attributes;var p=Player;var g=D3GameController.instace;
        g.speedAddEveryDistance=100000000;a.speed=7;p.speedMove=7;
        // Matched isolated timing window. Render and move the production world, with
        // no variable obstacle deaths or pickups. Functional tests use real collisions.
        a.ageless=true;p.ColActivate=false;
        await Until(()=>a.distance>=10,15);
        await Profile(name,180);
        await Home();
    }
    public static async Task<string> Baseline()
    {
        Safe();await Home();SampleGift();await Resolution(720,1280);
        QualitySettings.vSyncCount=1;Application.targetFrameRate=60;Time.captureFramerate=0;
        await Shot("Before/Home_720x1280.png","HomePanel");
        Main.Command("levels");await Until(()=>Panel=="LevelSelectionPanel");
        await Shot("Before/Levels_720x1280.png","LevelSelectionPanel");
        await Profile("Before_LevelsIdle",180);
        await Profile("Before_LevelPaging",180,i=>{if(i%10==0)Main.Command(i<90?"distanceNext":"distancePrevious");});
        await Home();Main.Command("giftStreet");await Shot("Before/Gifts_720x1280.png","GiftProgressPanel");
        await Enter(2);await Until(()=>Attributes.distance>=22,20);
        await Shot("Before/HUD_720x1280.png","GameplayHUD");
        await HudProfile("Before_HUD");
        return "Captured four original production panels and three native Editor timing windows.";
    }
    public static async Task<string> VisualReview()
    {
        Safe();await Home();SampleGift();await Resolution(720,1280);
        await Shot("Review1/Home.png","HomePanel");
        Main.Command("levels");await Shot("Review1/Levels.png","LevelSelectionPanel");
        await Home();Main.Command("giftStreet");await Shot("Review1/Gifts.png","GiftProgressPanel");
        await Enter(2);await Until(()=>Attributes.distance>=22,20);
        await Shot("Review1/HUD.png","GameplayHUD");await Home();
        return "First Native Option B review at 720×1280.";
    }

    sealed class MemoryGiftStore : IGiftStore
    {
        public int Bank {get;set;}
        public string State {get;set;}="";
        public string Journal {get;set;}="";
        public void Flush(){}
    }
    static void ResetGift()
    {
        Safe();
        if(!Main||Gift.Showing||GiftWallet.Blocked)throw new Exception("Gift fixture requires isolated idle Home.");
        var empty=new GiftBook(new MemoryGiftStore());
        PlayerPrefs.SetString(GiftWallet.StateKey,empty.Encode());
        PlayerPrefs.DeleteKey(GiftWallet.PendingKey);
        GiftWallet.RestorePresentation();GiftWallet.Book.Recover();PlayerPrefs.Save();
        Main.Refresh();
    }
    static void SeedFirst(int purchased,int delivered,int saved,int bank)
    {
        ResetGift();var book=GiftWallet.Book;D3GameData.SaveCoin(100000);
        for(int i=0;i<purchased;i++)
        {
            if(!book.TryBuy(book.QuoteNext()))throw new Exception("Gift fixture purchase "+i);
            if(i<delivered&&!book.Confirm(i))throw new Exception("Gift fixture delivery "+i);
        }
        if(saved>0){var run=new GiftRun();run.Begin(book);run.Result(book,"Infinity",saved*2,true);}
        D3GameData.SaveCoin(bank);PlayerPrefs.Save();Main.Refresh();
    }
    static Button Action(string id,int arg=-1)
    {
        var match=ScreenOwner.Panel(Panel).GetComponentsInChildren<SantaAction>(false)
            .Where(a=>a.action==id&&(arg<0||a.argument==arg)).ToArray();
        if(match.Length!=1)throw new Exception("Expected one "+id+"/"+arg+" at "+Panel+"; got "+match.Length);
        return match[0].GetComponent<Button>();
    }
    static Vector2 Center(RectTransform r)=>RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(r.rect.center));
    static Button RayButton(Vector2 point)
    {
        var hits=new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);
        return hits.Count==0?null:hits[0].gameObject.GetComponentInParent<Button>();
    }
    static Touchscreen touch;
    static Mouse mouse;
    static Keyboard keyboard;
    static int touchId;
    static async Task InputTest(Func<Task> run)
    {
        var original=InputSystem.settings;
        bool transient=original.hideFlags==HideFlags.HideAndDontSave;
        var background=original.backgroundBehavior;
        var editorBehavior=original.editorInputBehaviorInPlayMode;
        var temporary=transient?original:Object.Instantiate(original);
        if(!transient)temporary.hideFlags=HideFlags.HideAndDontSave;
        temporary.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        temporary.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        if(!transient)InputSystem.settings=temporary;
        touch=InputSystem.AddDevice<Touchscreen>();InputSystem.EnableDevice(touch);
        mouse=InputSystem.AddDevice<Mouse>();InputSystem.EnableDevice(mouse);
        keyboard=InputSystem.AddDevice<Keyboard>();InputSystem.EnableDevice(keyboard);
        try{await Frames(3);await run();}
        finally
        {
            if(touch!=null&&touch.added)InputSystem.RemoveDevice(touch);
            if(mouse!=null&&mouse.added)InputSystem.RemoveDevice(mouse);
            if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
            touch=null;mouse=null;keyboard=null;
            if(transient)
            {
                temporary.backgroundBehavior=background;
                temporary.editorInputBehaviorInPlayMode=editorBehavior;
            }
            else{InputSystem.settings=original;Object.Destroy(temporary);}
        }
    }
    static void Touch(Vector2 point,UnityEngine.InputSystem.TouchPhase phase,Vector2 delta)
    {
        touch.MakeCurrent();
        if(phase==UnityEngine.InputSystem.TouchPhase.Began)touchId++;
        InputSystem.QueueStateEvent(touch,new TouchState{touchId=touchId,position=point,delta=delta,phase=phase,
            pressure=phase==UnityEngine.InputSystem.TouchPhase.Ended?0:1});
    }
    static async Task<bool> TapButton(Button b,string label,bool enabled=true)
    {
        await Frames(2);Canvas.ForceUpdateCanvases();var point=Center((RectTransform)b.transform);
        Require(b&&RayButton(point)==b&&b.IsInteractable()==enabled,"Native hit bounds: "+label,new{point=point.ToString(),enabled});
        int count=0;void Clicked(){count++;}
        b.onClick.AddListener(Clicked);string input="synthetic touchscreen via InputSystem";
        try
        {
            Touch(point,UnityEngine.InputSystem.TouchPhase.Began,Vector2.zero);await Frames(3);
            Touch(point,UnityEngine.InputSystem.TouchPhase.Ended,Vector2.zero);await Frames(4);
            if(enabled&&count==0&&b&&b.gameObject.activeInHierarchy&&RayButton(point)==b)
            {
                // Alternate actual Editor pointer device. Never invoke a callback
                // to convert an undelivered pointer into a passing input test.
                input="synthetic mouse via InputSystem";
                mouse.MakeCurrent();InputSystem.QueueStateEvent(mouse,new MouseState{position=point});await Frames(2);
                InputSystem.QueueStateEvent(mouse,new MouseState{position=point,buttons=1});await Frames(3);
                InputSystem.QueueStateEvent(mouse,new MouseState{position=point});await Frames(4);
            }
        }
        finally{if(b)b.onClick.RemoveListener(Clicked);}
        Require(count==(enabled?1:0),"Actual pointer callback: "+label,new{input,count});
        return count==1;
    }
    static Task<bool> Tap(string id,int arg=-1,bool enabled=true)=>TapButton(Action(id,arg),id+(arg<0?"":"/"+arg),enabled);
    static async Task Drag(Vector2 from,Vector2 to,int moves=12,bool useMouse=false)
    {
        if(useMouse)
        {
            mouse.MakeCurrent();InputSystem.QueueStateEvent(mouse,new MouseState{position=from});await Frames(2);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=from,buttons=1});await Frames(2);
        }
        else{Touch(from,UnityEngine.InputSystem.TouchPhase.Began,Vector2.zero);await Frames(2);}
        var previous=from;
        for(int i=1;i<=moves;i++)
        {
            Vector2 point=Vector2.Lerp(from,to,i/(float)moves);
            if(useMouse)InputSystem.QueueStateEvent(mouse,new MouseState{position=point,delta=point-previous,buttons=1});
            else Touch(point,UnityEngine.InputSystem.TouchPhase.Moved,point-previous);
            previous=point;await Frames(1);
        }
        if(useMouse)InputSystem.QueueStateEvent(mouse,new MouseState{position=to});
        else Touch(to,UnityEngine.InputSystem.TouchPhase.Ended,Vector2.zero);
        await Frames(3);
    }
    static async Task HeldKey(Key key,int frames=2)
    {
        keyboard.MakeCurrent();InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));await Frames(frames);
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());await Frames(3);
    }
    static Rect ScreenRect(RectTransform r)
    {
        var corners=new Vector3[4];r.GetWorldCorners(corners);
        var a=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var b=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
        return Rect.MinMaxRect(a.x,a.y,b.x,b.y);
    }
    static bool Contains(Rect a,Rect b,float tolerance=2)
        =>b.xMin>=a.xMin-tolerance&&b.xMax<=a.xMax+tolerance&&b.yMin>=a.yMin-tolerance&&b.yMax<=a.yMax+tolerance;
    static Rect Ink(TMP_Text text)
    {
        text.ForceMeshUpdate();
        float x0=float.PositiveInfinity,y0=float.PositiveInfinity,x1=float.NegativeInfinity,y1=float.NegativeInfinity;
        for(int i=0;i<text.textInfo.characterCount;i++)
        {
            var c=text.textInfo.characterInfo[i];if(!c.isVisible)continue;
            var a=RectTransformUtility.WorldToScreenPoint(null,text.transform.TransformPoint(c.bottomLeft));
            var b=RectTransformUtility.WorldToScreenPoint(null,text.transform.TransformPoint(c.topRight));
            x0=Mathf.Min(x0,a.x);y0=Mathf.Min(y0,a.y);x1=Mathf.Max(x1,b.x);y1=Mathf.Max(y1,b.y);
        }
        return float.IsInfinity(x0)?new Rect():Rect.MinMaxRect(x0,y0,x1,y1);
    }
    static void Layout(string suffix="")
    {
        Canvas.ForceUpdateCanvases();
        var owner=ScreenOwner;var panel=owner.Panel(Panel);var safe=owner.GetComponentInChildren<SantaSafeArea>(true);
        if(!safe)safe=owner.canvas.GetComponentInChildren<SantaSafeArea>(true);
        if(!safe)safe=Object.FindAnyObjectByType<SantaSafeArea>();
        var safeRect=ScreenRect(safe.safeAreaRoot);var content=ScreenRect(safe.contentRoot);
        var errors=new List<string>();var textRows=new List<object>();
        float scale=owner.canvas.scaleFactor,tolerance=Mathf.Max(2,scale*2);
        if(Mathf.Abs(safeRect.yMax-content.yMax-safe.reservedTop*scale)>tolerance)errors.Add("Top reservation is not applied exactly once");
        if(!Contains(safeRect,content,tolerance))errors.Add("Content outside safe area");
        var active=owner.panels.Where(p=>p&&p.gameObject.activeInHierarchy).Select(p=>p.id).ToArray();
        if(active.Length!=1||active[0]!=Panel||SceneManager.sceneCount!=1)errors.Add("Foreground/scene count");
        foreach(var text in panel.GetComponentsInChildren<TMP_Text>(false))
        {
            if(!text.enabled||string.IsNullOrWhiteSpace(text.text))continue;
            var rect=ScreenRect(text.rectTransform);
            var mask=text.GetComponentInParent<RectMask2D>();
            if(mask&&!ScreenRect((RectTransform)mask.transform).Overlaps(rect))continue;
            var ink=Ink(text);
            bool fits=ink.width>0&&ink.height>0&&Contains(rect,ink,tolerance);
            if(!fits)errors.Add("Text ink overflow or absent: "+text.name+" '"+text.text+"' "+rect+" "+ink);
            textRows.Add(new{text.name,text.text,rect=rect.ToString("F2"),ink=ink.ToString("F2"),text.fontSize,fit=fits,partOfScroll=!!mask});
        }
        var controls=new List<object>();
        foreach(var button in panel.GetComponentsInChildren<Button>(false))
        {
            var rect=ScreenRect((RectTransform)button.transform);
            bool clipped=button.GetComponentInParent<RectMask2D>();
            if(!clipped&&!Contains(content,rect,tolerance))errors.Add("Control outside content: "+button.name);
            if(!clipped&&(rect.width/scale<43||rect.height/scale<43))errors.Add("Small fixed control: "+button.name);
            controls.Add(new{button.name,rect=rect.ToString("F2"),interactable=button.IsInteractable(),clipped});
        }
        if(Panel=="GameplayHUD")
        {
            var names=new[]{"RunCard","BankCard","DistanceCard","Pause","StatusCard"};
            var bounds=names.Select(n=>ScreenRect(panel.GetComponentsInChildren<RectTransform>(false).Single(r=>r.name==n))).ToArray();
            for(int i=0;i<bounds.Length;i++)for(int j=i+1;j<bounds.Length;j++)
                if(bounds[i].Overlaps(bounds[j]))errors.Add("HUD overlap: "+names[i]+"/"+names[j]);
            if(panel.GetComponentsInChildren<Graphic>(false).Any(g=>g.raycastTarget&&!g.GetComponent<Button>()))
                errors.Add("Decorative graphics block input");
            if(Game.hudBranding.activeInHierarchy)errors.Add("Legacy logo visible in gameplay");
        }
        if(Panel=="HomePanel")
        {
            var level=panel.transform.Find("Levels");var cap=level.Find("Caption").GetComponent<TMP_Text>();
            var current=level.Find("CurrentLevel").GetComponent<TMP_Text>();
            if(Ink(cap).Overlaps(Ink(current)))errors.Add("Home level labels overlap");
            if(ScreenRect((RectTransform)panel.transform.Find("wallet_pill")).Overlaps(ScreenRect((RectTransform)panel.transform.Find("Play"))))errors.Add("Best overlaps Play");
            if(panel.GetComponentsInChildren<SantaAction>(false).Count(a=>a.action=="giftStreet")!=1||
               panel.GetComponentsInChildren<SantaAction>(false).Any(a=>a.action=="modes"||a.action=="buySendGift"))errors.Add("Duplicate/legacy Home action");
        }
        if(Panel=="LevelSelectionPanel"&&SantaDistanceLevels.Current==500)
        {
            var tile=Tiles().SingleOrDefault(a=>a.argument==500);
            if(!tile||!Contains(ScreenRect(Main.distanceMenu.scroll.viewport),ScreenRect((RectTransform)tile.transform),tolerance))
                errors.Add("Focused last level not completely inside resized viewport");
        }
        string tag=Panel+"_"+UnityEngine.Screen.width+"x"+UnityEngine.Screen.height+suffix;
        Save("Layout/"+tag+".json",new{panel=Panel,frame=Time.frameCount,scale,safe=safeRect.ToString(),content=content.ToString(),
            reserve=safe.reservedTop,active,controls,textRows,errors});
        Require(errors.Count==0,"Layout "+tag,new{errors,labels=textRows.Count,controls=controls.Count});
    }
    static async Task LayoutShot(string tag,string panel,string suffix="")
    {
        await Shot("After/"+tag+"_"+UnityEngine.Screen.width+"x"+UnityEngine.Screen.height+suffix+".png",panel);
        Layout(suffix);
    }

    static async Task InsetShot(string tag,string panel)
    {
        var safe=Object.FindAnyObjectByType<SantaSafeArea>();
        safe.enabled=false;
        try
        {
            safe.safeAreaRoot.anchorMin=new Vector2(.04f,.025f);
            safe.safeAreaRoot.anchorMax=new Vector2(.96f,.94f);
            safe.safeAreaRoot.offsetMin=safe.safeAreaRoot.offsetMax=Vector2.zero;
            await Frames(4);
            await LayoutShot(tag,panel,"-InsetFixture");
        }
        finally{safe.enabled=true;await Frames(4);}
    }
    public static async Task<string> LayoutMatrix()
    {
        BeginSuite("LayoutMatrix");
        foreach(var size in new[]{new Vector2Int(720,1280),new Vector2Int(360,640),new Vector2Int(768,1024),new Vector2Int(1080,2400)})
        {
            await Home();await Resolution(size.x,size.y);
            bool normal=size.x==720;
            SeedFirst(normal?8:6,normal?8:6,45,normal?48:999999);
            D3GameData.SaveBestScore(normal?2940:25350);D3GameData.SaveLife(3);
            PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,normal?1:499);PlayerPrefs.Save();Main.Refresh();
            await LayoutShot("Home","HomePanel");
            if(size.x==360)await InsetShot("Home","HomePanel");
            Main.Command("levels");await LayoutShot("Levels","LevelSelectionPanel");
            if(size.x==360)await InsetShot("Levels","LevelSelectionPanel");
            Main.Command("home");Main.Command("giftStreet");await LayoutShot("Gifts","GiftProgressPanel");
            if(size.x==360)await InsetShot("Gifts","GiftProgressPanel");
            if(size.x==768)
            {
                var scroll=Gift.progressScroll;
                Require(scroll.content.rect.height>scroll.viewport.rect.height,"Gift content genuinely overflows tablet viewport");
                scroll.verticalNormalizedPosition=0;await Frames(6);await LayoutShot("Gifts","GiftProgressPanel","-Scrolled");
            }
            await Enter(normal?2:500);
            if(normal)await Until(()=>Attributes.distance>=22,20);
            else
            {
                // Extreme values are an isolated test fixture; the UI reads the
                // actual existing providers. The final-level crossing is tested
                // separately with movement and scoring enabled.
                Attributes.pause=true;Attributes.distance=25349;Attributes.coin=999999;
                Attributes.lifeSave=12;D3GameData.SaveLife(12);Game.Refresh();
            }
            await LayoutShot("HUD","GameplayHUD");
            if(size.x==360)await InsetShot("HUD","GameplayHUD");
            await Home();
        }
        await Resolution(720,1280);
        return "All native layout samples completed: "+Results.Count;
    }
    public static async Task<string> AfterProfiles()
    {
        BeginSuite("AfterProfiles");await Home();SeedFirst(8,8,45,48);
        PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,1);Main.Refresh();
        await Resolution(720,1280);QualitySettings.vSyncCount=1;Application.targetFrameRate=60;
        Main.Command("levels");await Frames(60);
        await Profile("After_LevelsIdle",180);
        var scroll=Main.distanceMenu.scroll;
        // The paged baseline changes by 20 levels per action. This sample
        // measures actual continuous content rebinding over the comparable range.
        await Profile("After_LevelScroll",180,i=>scroll.verticalNormalizedPosition=1-Mathf.PingPong(i/90f,1)*.36f);
        Save("Profiles/Pool.json",new{pooled=Main.distanceMenu.PooledTileCount,logical=SantaDistanceLevels.Count,
            rows=167,contentHeight=scroll.content.rect.height,viewportHeight=scroll.viewport.rect.height,
            active=scroll.content.GetComponentsInChildren<SantaAction>(false).Length});
        await HudProfile("After_HUD");
        return "Three native Editor timing windows and virtual tile inventory recorded.";
    }
    public static async Task<string> HudRefreshAllocation()
    {
        BeginSuite("HudRefreshAllocation");await Home();PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,1);
        await Enter(2);Attributes.pause=true;Game.Refresh();await Frames(5);
        var stable=new ProfilerMarker("OptionBQA.StableRefresh");var changed=new ProfilerMarker("OptionBQA.ChangedRefresh");
        var receiver=Game;var attributes=Attributes;
        bool oldEnabled=ProfilerDriver.enabled,oldEditor=ProfilerDriver.profileEditor,oldStacks=Profiler.enableAllocationCallstacks;
        var totals=new Dictionary<string,long>{{"OptionBQA.StableRefresh",0},{"OptionBQA.ChangedRefresh",0}};
        var samples=new Dictionary<string,int>{{"OptionBQA.StableRefresh",0},{"OptionBQA.ChangedRefresh",0}};
        var timings=new Dictionary<string,double>{{"OptionBQA.StableRefresh",0},{"OptionBQA.ChangedRefresh",0}};
        var stacks=new Dictionary<string,long>();
        try
        {
            ProfilerDriver.enabled=false;ProfilerDriver.profileEditor=false;Profiler.enableAllocationCallstacks=true;
            // Retain the owner's existing profiler frames.
            ProfilerDriver.enabled=true;await Frames(5);
            using(stable.Auto())for(int i=0;i<256;i++)receiver.Refresh();
            using(changed.Auto())for(int i=0;i<256;i++){attributes.distance++;attributes.coin++;receiver.Refresh();}
            await Frames(5);ProfilerDriver.enabled=false;
            for(int f=Mathf.Max(ProfilerDriver.lastFrameIndex-20,ProfilerDriver.firstFrameIndex);f<=ProfilerDriver.lastFrameIndex;f++)
            using(var raw=ProfilerDriver.GetRawFrameDataView(f,0))
            {
                if(!raw.valid)continue;
                var parents=new List<(string name,int count)>();
                for(int i=0;i<raw.sampleCount;i++)
                {
                    while(parents.Count>0&&parents[parents.Count-1].count<=0)parents.RemoveAt(parents.Count-1);
                    string name=raw.GetMarkerName(raw.GetSampleMarkerId(i));
                    if(samples.ContainsKey(name)){samples[name]++;timings[name]+=raw.GetSampleTimeNs(i)/1000000.0;}
                    if(name=="GC.Alloc"&&raw.GetSampleMetadataCount(i)>0)
                    {
                        string control=parents.Select(p=>p.name).FirstOrDefault(p=>totals.ContainsKey(p));
                        if(control!=null)
                        {
                            long bytes=raw.GetSampleMetadataAsLong(i,0);totals[control]+=bytes;
                            var addresses=new List<ulong>();raw.GetSampleCallstack(i,addresses);
                            string path=control+" | "+string.Join(" > ",addresses.Take(12).Select(a=>{
                                object info=raw.ResolveMethodInfo(a);
                                return string.Join(" ",info.GetType().GetFields().Where(field=>field.Name.IndexOf("name",StringComparison.OrdinalIgnoreCase)>=0)
                                    .Select(field=>field.GetValue(info)?.ToString()));
                            }));
                            stacks.TryGetValue(path,out long total);stacks[path]=total+bytes;
                        }
                    }
                    if(parents.Count>0){var p=parents[parents.Count-1];parents[parents.Count-1]=(p.name,p.count-1);}
                    parents.Add((name,raw.GetSampleChildrenCount(i)));
                }
            }
        }
        finally{ProfilerDriver.enabled=false;ProfilerDriver.profileEditor=oldEditor;Profiler.enableAllocationCallstacks=oldStacks;ProfilerDriver.enabled=oldEnabled;}
        Save("Profiles/NativeHudRefresh.json",new{callsPerControl=256,samples,managedAllocationBytes=totals,elapsedMs=timings,stacks,
            scope="Native player-thread samples under marked repeated calls to the production SantaGameUI.Refresh; values held stable or specifically changed. No frame-performance inference."});
        Require(samples.Values.All(n=>n==1),"Native HUD refresh control samples captured",new{samples,totals,timings});
        await Home();
        return "Native stable and changed HUD refresh allocation controls captured.";
    }
    static SantaAction[] Tiles()=>Main.distanceMenu.scroll.content.GetComponentsInChildren<SantaAction>(false)
        .Where(a=>a.action=="selectDistanceLevel").ToArray();
    static SantaAction VisibleTile(bool playable)
    {
        var viewport=ScreenRect(Main.distanceMenu.scroll.viewport);
        return Tiles().First(a=>a.GetComponent<Button>().IsInteractable()==playable&&Contains(viewport,ScreenRect((RectTransform)a.transform)));
    }
    static async Task TileDrag(bool playable,bool down)
    {
        var menu=Main.distanceMenu;var scroll=menu.scroll;
        var tile=VisibleTile(playable);var b=tile.GetComponent<Button>();
        var from=Center((RectTransform)b.transform);var view=ScreenRect(scroll.viewport);
        var to=new Vector2(from.x,Mathf.Clamp(from.y+(down?270:-270),view.yMin+18,view.yMax-18));
        float old=scroll.content.anchoredPosition.y;int clicks=0;void Click(){clicks++;}
        b.onClick.AddListener(Click);
        string input="synthetic touch";
        try
        {
            await Drag(from,to);
            if(Mathf.Abs(scroll.content.anchoredPosition.y-old)<8&&Panel=="LevelSelectionPanel")
            {input="synthetic mouse";await Drag(from,to,12,true);}
        }
        finally{if(b)b.onClick.RemoveListener(Click);}
        Require(Panel=="LevelSelectionPanel"&&!SantaFlow.Busy&&clicks==0&&
            (down?scroll.content.anchoredPosition.y>old+8:scroll.content.anchoredPosition.y<old-8),
            "Scroll drag over "+(playable?"playable":"locked")+" tile",new{input,old,offset=scroll.content.anchoredPosition.y,clicks});
    }
    static async Task DragScrollbar(bool bottom)
    {
        var scroll=Main.distanceMenu.scroll;var bar=scroll.verticalScrollbar;
        var outer=ScreenRect((RectTransform)bar.transform);var handle=ScreenRect(bar.handleRect);
        var from=handle.center;var to=new Vector2(from.x,bottom?outer.yMin+handle.height/2:outer.yMax-handle.height/2);
        await Drag(from,to,20);
        string mode="synthetic touch";
        if(bottom?scroll.verticalNormalizedPosition>.0005f:scroll.verticalNormalizedPosition<.9995f)
        {
            mode="synthetic mouse";from=ScreenRect(bar.handleRect).center;await Drag(from,to,20,true);
        }
        Require(bottom?scroll.verticalNormalizedPosition<.0005f:scroll.verticalNormalizedPosition>.9995f,
            "Drag native scrollbar "+(bottom?"to level 500":"back to level 1"),new{mode,scroll.verticalNormalizedPosition});
    }
    public static async Task<string> LevelsFunctional()
    {
        BeginSuite("LevelsFunctional");await Home();await Resolution(720,1280);
        PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,1);D3GameData.SaveLife(3);Main.Refresh();
        await InputTest(async()=>{
            await Tap("levels");await Frames(10);var menu=Main.distanceMenu;var scroll=menu.scroll;
            Require(!scroll.horizontal&&scroll.vertical&&scroll.inertia&&scroll.movementType==ScrollRect.MovementType.Clamped&&
                scroll.viewport.GetComponent<RectMask2D>()&&!Main.Panel(Panel).GetComponentsInChildren<SantaAction>(true).Any(a=>a.action.StartsWith("distancePrevious")||a.action.StartsWith("distanceNext")),
                "Single saved continuous vertical grid");
            var seen=new HashSet<int>();
            for(int row=0;row<167;row++)
            {
                float max=scroll.content.rect.height-scroll.viewport.rect.height;
                scroll.verticalNormalizedPosition=1-Mathf.Min(max,row*132)/max;
                await Frames(1);var all=Tiles();
                if(all.Select(t=>t.argument).Distinct().Count()!=all.Length)throw new Exception("Duplicate recycled level slot.");
                foreach(var tile in all)
                {
                    int level=tile.argument;if(level<1||level>500)throw new Exception("Invalid level "+level);
                    int expected=level==1?300:level==2?450:500+(level-3)*50;
                    if(SantaDistanceLevels.Target(level)!=expected||
                       tile.transform.Find("Number").GetComponent<TMP_Text>().text!=level.ToString()||
                       tile.transform.Find("Target").GetComponent<TMP_Text>().text!=expected.ToString("N0")+" m"||
                       tile.GetComponent<Button>().IsInteractable()!=(level<=2))
                        throw new Exception("Bad recycled state for "+level);
                    seen.Add(level);
                }
            }
            Require(seen.Count==500&&menu.PooledTileCount<45,"All 500 exact targets/states reachable through recycled controls",
                new{tested=seen.Count,menu.PooledTileCount,first=SantaDistanceLevels.Target(1),second=SantaDistanceLevels.Target(2),
                    third=SantaDistanceLevels.Target(3),lastButOne=SantaDistanceLevels.Target(499),last=SantaDistanceLevels.Target(500)});
            scroll.verticalNormalizedPosition=0;await Frames(5);
            await Shot("After/Levels-LastLocked.png","LevelSelectionPanel");
            await Tap("selectDistanceLevel",500,false);
            Require(Panel=="LevelSelectionPanel"&&!SantaFlow.Busy,"Locked level 500 cannot launch");
            await Tap("distanceCurrent");await Frames(5);
            Require(scroll.content.anchoredPosition.y<2,"Go to current row");
            var mousePoint=ScreenRect(scroll.viewport).center;mouse.MakeCurrent();
            InputSystem.QueueStateEvent(mouse,new MouseState{position=mousePoint});await Frames(2);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=mousePoint,scroll=new Vector2(0,-120)});await Frames(3);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=mousePoint});await Frames(3);
            Require(scroll.content.anchoredPosition.y>8&&Panel=="LevelSelectionPanel","Actual Editor mouse wheel scrolls vertically");
            await Tap("distanceCurrent");await Frames(4);
            recording=new NativeClip("Levels_ContinuousScroll");
            try
            {
                await Frames(12);await TileDrag(true,true);await TileDrag(false,false);await Frames(12);
                await DragScrollbar(true);await Frames(12);await Tap("selectDistanceLevel",500,false);
                await DragScrollbar(false);await Frames(12);
                await Tap("distanceCurrent");await Frames(12);
            }
            finally{var clip=recording;recording=null;clip.Dispose();}
            int pool=menu.PooledTileCount;
            Main.Command("home");await Tap("levels");await Frames(3);
            Require(menu.PooledTileCount==pool&&scroll.content.anchoredPosition.y<2,"Reopen focuses current without pool/listener duplication");
            await Tap("selectDistanceLevel",2);await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy);
            Require(Game.Route=="Infinity"&&Game.DistanceLevel==2&&Game.ActiveDistanceLevel==2,"Selected current level launches actual Endless");
            await Home();await Tap("levels");await Tap("selectDistanceLevel",1);
            await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy);
            Require(Game.DistanceLevel==1&&SantaDistanceLevels.Completed==1,"Passed level can replay without changing saved progress");
            await Home();
        });
        return "Continuous level selection and all 500 logical bindings checked.";
    }
    static async Task WaitStage()
    {
        await Until(()=>Main&&Gift&&Gift.Showing&&!Gift.loadingCover.activeSelf,45);
        Require(Object.FindAnyObjectByType<GiftStage>()!=null,"Actual local Gift Street stage loaded");
    }
    static async Task Delivered(int count,string street)
    {
        await Until(()=>GiftWallet.Book.ReadStreet(street).Delivered>=count,55);
        await Until(()=>Main&&Gift&&!Gift.Showing&&Panel=="HomePanel",55);
    }
    public static async Task<string> GiftFunctional()
    {
        BeginSuite("GiftFunctional");await Home();await Resolution(720,1280);
        await InputTest(async()=>{
            var book=GiftWallet.Book;
            ResetGift();D3GameData.SaveCoin(48);Main.Refresh();
            await Tap("giftStreet");string prior=book.Encode();int balance=D3GameData.LoadCoin();
            await Tap("buyAndSendGifts");
            Require(Gift.purchaseConfirmation.activeInHierarchy&&book.Encode()==prior&&D3GameData.LoadCoin()==balance,
                "Free gift confirmation is manual and non-mutating");
            await Tap("cancelGiftPurchase");
            Require(!Gift.purchaseConfirmation.activeInHierarchy&&book.Encode()==prior&&D3GameData.LoadCoin()==balance,"Cancel leaves free gift and bank intact");
            await Tap("buyAndSendGifts");await Tap("laterGifts");
            Require(Panel=="HomePanel"&&book.Encode()==prior&&D3GameData.LoadCoin()==balance,"Later during confirmation has no charge or dispatch");
            await Tap("giftStreet");await Tap("buyAndSendGifts");await Tap("confirmGiftPurchase");
            await WaitStage();await Delivered(1,WishList.FirstStreet);
            Require(book.Read().Purchased==1&&book.Read().Delivered==1&&D3GameData.LoadCoin()==balance,"Actual free first delivery charges zero");

            SeedFirst(8,8,45,48);await Tap("giftStreet");
            var quote=book.QuoteNext();
            Require(quote.Price==200&&quote.Savings==45&&quote.Due==155&&!quote.Affordable,"Real insufficient quote",new{quote.Price,quote.Savings,quote.Due,quote.Balance});
            prior=book.Encode();balance=D3GameData.LoadCoin();
            await Tap("buyAndSendGifts",-1,false);
            Require(book.Encode()==prior&&D3GameData.LoadCoin()==balance&&Gift.progressPanel.values.Any(v=>v&&v.name=="BuyCaption"&&v.text=="NEED 107 MORE COINS"),
                "Unaffordable disabled action displays exact shortfall");
            await Tap("giftNeighborhood",1);
            Require(!book.Unlocked(WishList.SecondStreet)&&Gift.streetLocks[1].gameObject.activeInHierarchy,"Second street is visibly locked");
            await Tap("sendGifts",-1,false);await Tap("giftBack");
            Require(Panel=="HomePanel"&&book.Encode()==prior&&D3GameData.LoadCoin()==balance,"Back and locked tab do not mutate progress");

            SeedFirst(2,1,0,48);
            Require(Gift.homeBadge.gameObject.activeInHierarchy&&Gift.homeBadge.text=="1 READY","Home live gift-ready badge");
            await Tap("giftStreet");balance=D3GameData.LoadCoin();await Tap("sendGifts");await WaitStage();
            await Delivered(2,WishList.FirstStreet);
            Require(book.Read().Purchased==2&&book.Read().Delivered==2&&D3GameData.LoadCoin()==balance,"Paid ready gift sends without a new debit");

            SeedFirst(8,8,45,200);await Tap("giftStreet");quote=book.QuoteNext();prior=book.Encode();
            await Tap("buyAndSendGifts");
            var detail=Gift.progressPanel.values.Single(v=>v&&v.name=="PurchaseDetail");
            Require(detail.text.Contains("45 coins")&&detail.text.Contains("155 coins")&&
                book.Encode()==prior&&D3GameData.LoadCoin()==200,"Confirmation displays exact savings and balance contribution");
            await LayoutShot("GiftConfirmation","GiftProgressPanel","-Affordable");
            await Resolution(768,1024);await LayoutShot("GiftConfirmation","GiftProgressPanel","-Affordable");
            await Resolution(720,1280);await Tap("cancelGiftPurchase");
            Require(book.Encode()==prior&&D3GameData.LoadCoin()==200,"Cancel affordable purchase leaves state unchanged");
            await Tap("buyAndSendGifts");await Tap("confirmGiftPurchase");await WaitStage();
            Require(book.Read().Purchased==9&&D3GameData.LoadCoin()==45,"Purchase uses saved 45 and charges bank 155 once");
            Gift.ConfirmPurchase();
            Require(D3GameData.LoadCoin()==45&&book.Read().Purchased==9,"Repeated confirmation cannot debit again");
            await Delivered(9,WishList.FirstStreet);

            ResetGift();D3GameData.SaveCoin(0);int total=0,reserved=0;
            foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"})
            {
                int old=D3GameData.LoadCoin();var run=new GiftRun();run.Begin(book);
                Require(run.Result(book,route,101,true),"Existing economy accepts "+route);
                total+=101;int correct=total/2-reserved;reserved+=correct;
                Require(run.ForGifts==correct&&D3GameData.LoadCoin()==old+101-correct,"Exact 50/50 with carry: "+route,
                    new{earned=101,forGifts=run.ForGifts,kept=D3GameData.LoadCoin()-old});
                old=D3GameData.LoadCoin();Require(!run.Result(book,route,101,true)&&D3GameData.LoadCoin()==old,"Duplicate result is idempotent: "+route);
            }
            SeedFirst(10,0,0,5000);await Tap("giftStreet");balance=D3GameData.LoadCoin();
            await Tap("sendGifts");await WaitStage();await TapButton(Gift.skip,"existing Skip paid first street");
            await Until(()=>Panel=="HomePanel"&&!Gift.Showing);
            Require(book.CompletedStreets==1&&book.Unlocked(WishList.SecondStreet)&&book.ActiveStreetId==WishList.SecondStreet&&D3GameData.LoadCoin()==balance,
                "Manual Send Santa plus approved Skip completes first neighborhood and unlocks the second");
            await Tap("giftStreet");await Shot("After/Gifts-LanternLane.png","GiftProgressPanel");
            Require(!Gift.streetLocks[1].gameObject.activeInHierarchy&&book.QuoteNext().Price==50,"Lantern Lane unlocked with real next wish");
            await Tap("buyAndSendGifts");await Tap("confirmGiftPurchase");await WaitStage();await Delivered(1,WishList.SecondStreet);
            Require(D3GameData.LoadCoin()==balance-50,"Actual second neighborhood delivery charges the real 50 coin price");
            await Home();D3GameData.SaveCoin(10000);
            while(book.Read().Purchased<10)Require(book.TryBuy(book.QuoteNext()),"Fixture funds next existing second-street wish");
            balance=D3GameData.LoadCoin();Main.Refresh();await Tap("giftStreet");await Tap("sendGifts");
            await WaitStage();await TapButton(Gift.skip,"existing Skip paid second street");await Until(()=>Panel=="HomePanel"&&!Gift.Showing);
            Require(book.CompletedStreets==2&&book.ReadStreet(WishList.FirstStreet).Delivered==10&&book.ReadStreet(WishList.SecondStreet).Delivered==10&&
                D3GameData.LoadCoin()==balance,"All twenty existing homes complete with no send charge");
            await Tap("giftStreet");await LayoutShot("Gifts","GiftProgressPanel","-Complete");
            await Tap("sendGifts",-1,false);await Tap("laterGifts");
            var finished=new GiftRun();finished.Begin(book);balance=D3GameData.LoadCoin();
            Require(finished.Result(book,"Infinity",101,true)&&finished.ForGifts==0&&D3GameData.LoadCoin()==balance+101,"After twenty funded/delivered gifts, 100% goes to bank");
            PlayerPrefs.Save();Require(PlayerPrefs.GetString(GiftWallet.StateKey)==book.Encode(),"Completed gift ledger persisted with exact typed destination");
            Main.Refresh();await Tap("giftStreet");await Tap("giftBack");
            Require(book.CompletedStreets==2&&D3GameData.LoadCoin()==balance+101,"Completed street navigation does not debit or auto-deliver");
        });
        return "Manual gifts, both neighborhoods, confirmation and real ledger settlement checked.";
    }
    public static async Task<string> GiftSummaryStates()
    {
        BeginSuite("GiftSummaryStates");await Home();await Resolution(720,1280);
        SeedFirst(8,8,45,48);Main.Command("giftStreet");Main.Command("giftNeighborhood",1);
        Require(Gift.progressPanel.values.Single(t=>t&&t.name=="StreetTitle").text=="NEIGHBORHOOD","Locked street uses its actual status heading");
        await LayoutShot("Gifts","GiftProgressPanel","-Locked");
        await Home();SeedFirst(10,10,0,10000);var book=GiftWallet.Book;book.FinishPaid(WishList.FirstStreet);
        while(book.Read().Purchased<10)Require(book.TryBuy(book.QuoteNext()),"Isolated fixture funds existing second-street wish");
        book.FinishPaid(WishList.SecondStreet);Main.Refresh();Main.Command("giftStreet");
        Require(book.CompletedStreets==2&&Gift.progressPanel.values.Single(t=>t&&t.name=="StreetTitle").text=="GIFT STATUS",
            "Completion uses the funded status heading");
        await LayoutShot("Gifts","GiftProgressPanel","-Complete");await Home();
        return "Final locked/funded presentation rechecked after label correction.";
    }
    static D3Item PlaceItem(D3Item.TypeItem type,float ahead=.2f,float y=.45f)
    {
        var item=Game.World.GetComponentsInChildren<D3Item>(true)
            .Where(i=>i.typeItem==type&&i.TryGetComponent<Collider>(out var c)&&c.enabled&&i.gameObject.activeInHierarchy)
            .OrderBy(i=>i.itemActive?1:0).ThenByDescending(i=>Mathf.Abs(i.transform.position.z-Player.transform.position.z)).FirstOrDefault();
        if(!item)throw new Exception("No actual local pooled "+type);
        item.itemActive=true;item.useAbsorb=false;item.statusPlay=true;item.ShowMesh();
        var collider=item.GetComponent<Collider>();
        var point=Player.transform.position+new Vector3(0,y,Mathf.Max(.65f,Attributes.speed*ahead));
        item.transform.position+=point-collider.bounds.center;Physics.SyncTransforms();
        return item;
    }
    static async Task Collect(D3Item.TypeItem type,Func<bool> success)
    {
        var item=PlaceItem(type);await Until(()=>success()||Attributes.life<=0,5);
        Require(success()&&Attributes.life>0,"Actual pooled trigger: "+type,new{item=item.name,Attributes.coin,Attributes.life});
    }
    static int Numeric(TMP_Text text,bool meters=false)
    {
        var value=text.text;
        if(meters)value=value.Replace(" m","");
        return int.Parse(value,System.Globalization.NumberStyles.AllowThousands|System.Globalization.NumberStyles.AllowLeadingSign);
    }
    static void HudData(string phase)
    {
        var g=Game;var a=Attributes;int displayed=Numeric(g.distance,true);
        int target=g.ActiveDistanceLevel>0?SantaDistanceLevels.Target(g.ActiveDistanceLevel):0;
        Require(displayed<=Mathf.FloorToInt(a.distance)&&a.distance-displayed<Mathf.Max(3,a.speed*.25f)&&
            Numeric(g.runCoins)==Mathf.RoundToInt(a.coin)&&Numeric(g.bankCoins)==D3GameData.LoadCoin()&&
            Numeric(g.lives)==D3GameData.LoadLife()&&Numeric(g.health)==Mathf.RoundToInt(a.life)&&Numeric(g.boards)==a.HoveBoard&&
            (target==0||Mathf.Abs(g.goalProgress.Fraction-Mathf.Clamp01(displayed/(float)target))<.0005f),
            "HUD matches real engine/wallet: "+phase,new{displayed,a.distance,a.coin,bank=D3GameData.LoadCoin(),
                life=D3GameData.LoadLife(),cachedLife=a.lifeSave,health=a.life,boards=a.HoveBoard,activeLevel=g.ActiveDistanceLevel,target,fill=g.goalProgress.Fraction,
                label=g.levelLabel.text,goal=g.goal.text});
    }
    static async Task SwipeRunner(Vector2 from,Vector2 to,Func<bool> success,string name)
    {
        Require(!RayButton(from),"Gameplay gesture begins outside interactive hit bounds: "+name);
        await Drag(from,to,5);await Frames(3);
        if(!success())await Drag(from,to,5,true);
        Require(success(),"Actual gameplay swipe: "+name,new{root=Player.transform.position.ToString("F3"),Player.isRoll});
    }
    static async Task Fail()
    {
        await Until(()=>Player&&Player.ColActivate&&!Player.IsHoverboard&&!Player.IsImmortality,20);
        PlaceItem(D3Item.TypeItem.Obstacle,.18f);await Until(()=>Attributes.life<=0,5);
        await Until(()=>Panel=="FailPanel"||Panel=="ExistingFeedback",20);
        if(Panel=="ExistingFeedback"){await Tap("feedbackDone");await Until(()=>Panel=="FailPanel",10);}
        Require(Attributes.life<=0&&Panel=="FailPanel","Genuine obstacle collision reaches existing failure panel");
    }
    public static async Task<string> GameplayFunctional()
    {
        BeginSuite("GameplayFunctional");await Home();await Resolution(720,1280);
        ResetGift();D3GameData.SaveCoin(48);D3GameData.SaveLife(12);D3GameData.SaveHoveBoard(8);
        D3GameData.SaveBestScore(999999);PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,1);PlayerPrefs.Save();Main.Refresh();
        await InputTest(async()=>{
            UnityEngine.Random.InitState(12345);
            recording=new NativeClip("HUD_OptionB_Continuous");
            try
            {
                await Frames(8);await Tap("play");await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD");
                var original=Game;var runner=Player;var world=Game.World;
                Require(Game.DistanceLevel==2&&Game.ActiveDistanceLevel==2&&Attributes.distance<1,"Endless ready/start with selected real level and zero-based distance");
                await Until(()=>Game.gui.AutoRun&&!Attributes.pause&&Player.ColActivate,12);
                Require(Game.gui.TouchInput,"Existing production touch input is enabled");
                await Frames(6);HudData("run start");
                float coins=Attributes.coin;
                await Collect(D3Item.TypeItem.Coin,()=>Attributes.coin>coins);
                await Frames(7);HudData("coin pickup");
                Require(D3GameData.LoadCoin()==48,"Run pickup does not prematurely change persistent bank");
                var distanceCard=Game.Panel("GameplayHUD").GetComponentsInChildren<RectTransform>(false).Single(r=>r.name=="DistanceCard");
                var point=Center(distanceCard);float x=Player.transform.position.x;
                await SwipeRunner(point,point-new Vector2(125,0),()=>Player.transform.position.x<x-.2f,"left from central stat card");
                await Frames(8);x=Player.transform.position.x;
                await SwipeRunner(point,point+new Vector2(125,0),()=>Player.transform.position.x>x+.2f,"right from central stat card");
                await Until(()=>Player.characterController.isGrounded,5);
                float floor=Player.transform.position.y;
                await SwipeRunner(new Vector2(353,995),new Vector2(356,1130),()=>!Player.characterController.isGrounded||Player.transform.position.y>floor+.06f,"jump under stat cards");
                await Until(()=>Player.characterController.isGrounded,6);
                await SwipeRunner(new Vector2(351,1010),new Vector2(355,850),()=>Player.isRoll,"slide beneath HUD");
                await Until(()=>!Player.isRoll,5);
                await Collect(D3Item.TypeItem.ItemMagnet,()=>Player.timeMagnet>0);
                await Frames(7);Require(Game.effectRoots[0].activeInHierarchy&&Game.effectFills[0].enabled,"Real magnet timer visible");
                await Tap("pause");await Until(()=>Panel=="PausePanel");float paused=Attributes.distance,timer=Player.timeMagnet;await Frames(22);
                Require(Attributes.distance==paused&&Mathf.Abs(Player.timeMagnet-timer)<.001f&&Game==original&&Game.hudBranding.activeInHierarchy,
                    "Pause freezes the same run and existing power timer");
                await Tap("resume");await Until(()=>Panel=="GameplayHUD"&&!Attributes.pause);await Frames(5);HudData("resume");
                int uses=Attributes.HoveBoard;await Tap("board");await Until(()=>Player.IsHoverboard,5);await Frames(7);
                Require(Attributes.HoveBoard==uses-1&&Numeric(Game.boards)==uses-1,"Existing board hit target consumes one inventory use");
                await Frames(10);PlaceItem(D3Item.TypeItem.Obstacle,.2f);await Until(()=>!Player.IsHoverboard||Attributes.life<=0,6);
                Require(Attributes.life>0&&!Player.IsHoverboard,"Actual obstacle consumes board protection");
                await Fail();float finalDistance=Attributes.distance;int finalCoins=Mathf.RoundToInt(Attributes.coin);
                int kept=finalCoins-finalCoins/2;
                Require(D3GameData.LoadCoin()==48+kept&&D3GameData.LoadLife()==11,"Actual failure settles original coin split and life consumption",new{finalCoins,kept,bank=D3GameData.LoadCoin(),life=D3GameData.LoadLife()});
                await Frames(12);await Tap("retry");await Until(()=>Game&&Game!=original&&Game.Ready&&!SantaFlow.Busy);
                Require(Game.DistanceLevel==2&&Game.ActiveDistanceLevel==2&&Game.World!=world&&Attributes.distance<1&&Attributes.coin==0&&D3GameData.LoadCoin()==48+kept,
                    "Actual retry has fresh run values and persistent settled bank",new{oldDistance=finalDistance});
                await Until(()=>Game.gui.AutoRun&&!Attributes.pause,12);await Frames(18);HudData("after failure retry");
            }
            finally{var clip=recording;recording=null;clip.Dispose();}
            for(int i=0;i<2;i++)
            {
                var old=Game;await Tap("pause");await Tap("retry");
                await Until(()=>Game&&Game!=old&&Game.Ready&&!SantaFlow.Busy);
                Require(SceneManager.sceneCount==1&&Object.FindObjectsByType<SantaGameUI>().Length==1&&
                    Object.FindObjectsByType<EventSystem>().Length==1&&Attributes.coin==0&&Game.DistanceLevel==2,
                    "Retry cycle "+(i+1)+" retains one foreground owner/event system");
                await Until(()=>Game.gui.AutoRun&&!Attributes.pause,12);
            }
            await Fail();var previous=Game;var player=Player;int oldLife=D3GameData.LoadLife();float oldDistance=Attributes.distance;int oldBank=D3GameData.LoadCoin();
            await Tap("revive");await Until(()=>Panel=="GameplayHUD"&&Attributes.life>0&&Player.ColActivate,16);
            await Frames(6);HudData("revive");
            Require(Game==previous&&Player==player&&D3GameData.LoadLife()==oldLife-1&&Numeric(Game.lives)==D3GameData.LoadLife()&&
                Attributes.distance>=oldDistance&&D3GameData.LoadCoin()==oldBank,"Revive preserves run, independent LIFE and HEALTH, and settled bank",
                new{oldLife,actualLife=D3GameData.LoadLife(),cachedLife=Attributes.lifeSave,oldDistance,distance=Attributes.distance,oldBank,bank=D3GameData.LoadCoin()});
            await Shot("After/HUD-Revived.png","GameplayHUD");
            await Home();
        });
        return "Actual gameplay gestures, pickups, board, pause, failure, multiple retries and revive checked.";
    }
    public static async Task<string> Milestones()
    {
        BeginSuite("Milestones");await Home();await Resolution(720,1280);
        PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,0);D3GameData.SaveCoin(48);D3GameData.SaveLife(5);
        D3GameData.SaveBestScore(999999);Main.Refresh();UnityEngine.Random.InitState(12345);
        SantaFlow.RequestDistanceLevel(1);
        await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD");
        var original=Game;var player=Player;var world=Game.World;
        await Shot("After/HUD-Start.png","GameplayHUD");
        await Until(()=>Game.gui.AutoRun&&!Attributes.pause,12);
        // Collision isolation for this distance-only check. The real movement,
        // score accumulator and world/chaser remain active. The recorded
        // gameplay functional take separately exercises real impacts/pickups.
        Attributes.ageless=true;Player.ColActivate=false;
        await Until(()=>Attributes.distance>=295,80);await Shot("After/HUD-Before300.png","GameplayHUD");
        Require(Game.ActiveDistanceLevel==1&&SantaDistanceLevels.Completed==0,"Native accumulated distance immediately before target",Attributes.distance);
        await Until(()=>Game.ActiveDistanceLevel==2&&SantaDistanceLevels.Completed==1,10);
        await Shot("After/HUD-After300.png","GameplayHUD");HudData("target advances to 450");
        Require(Game==original&&Player==player&&Game.World==world&&Attributes.isPlaying&&!Attributes.pause&&D3GameData.LoadCoin()==48,
            "300 m completion saves and advances in the original Endless world");
        await Until(()=>Game.ActiveDistanceLevel==3&&SantaDistanceLevels.Completed==2,60);
        await Shot("After/HUD-After450.png","GameplayHUD");HudData("target advances to 500");
        Require(Game==original&&Player==player&&Game.World==world&&Attributes.isPlaying&&!Attributes.pause,"450 m completion continues same actual run");
        await Home();PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,499);D3GameData.SaveCoin(999999);Main.Refresh();
        await Enter(500);Attributes.ageless=true;Player.ColActivate=false;
        Attributes.distance=25340;Attributes.coin=999999;Attributes.lifeSave=12;D3GameData.SaveLife(12);Game.Refresh();
        await Shot("After/HUD-500-Before.png","GameplayHUD");HudData("near final level");
        await Until(()=>SantaDistanceLevels.Completed==500,10);
        await Shot("After/HUD-500-Complete.png","GameplayHUD");HudData("final level");
        float meter=Attributes.distance;await Frames(30);
        Require(Game.ActiveDistanceLevel==500&&Game.levelLabel.text=="LEVEL 500 PASSED"&&Game.goalProgress.Fraction==1&&
            Attributes.distance>meter&&Attributes.isPlaying&&!Attributes.pause&&SantaDistanceLevels.Completed==500,"Level 500 completes without level 501 or ending Endless");
        await Home();Main.Command("play");await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy);
        await Until(()=>Game.gui.AutoRun&&!Attributes.pause,12);await Frames(6);
        Require(Game.Route=="Infinity"&&Game.DistanceLevel==0&&Game.levelLabel.text=="ENDLESS"&&Game.goal.text=="ALL 500 LEVELS PASSED",
            "Completed campaign Home Play continues ordinary Endless");
        await Shot("After/HUD-AllLevelsEndless.png","GameplayHUD");await Home();
        return "Actual 300/450 movement milestones and final 25,350 m boundary verified.";
    }
    // The same native obstacle-aware pilot methodology used in the earlier
    // runner verification. No production collision, speed or scenery edits.
    static readonly Collider[] scan=new Collider[512];
    static readonly float[] clear=new float[3],impact=new float[3],lead=new float[3];
    static readonly int[] obstacleAction=new int[3];
    static readonly FieldInfo laneField=typeof(D3Controller).GetField("positionStand",BindingFlags.Instance|BindingFlags.NonPublic);
    static Key driveKey;
    static double nextInput;
    static int automaticBoards;
    static void DriveInput()
    {
        if(InputState.currentUpdateType==InputUpdateType.Dynamic&&keyboard!=null)
        {
            keyboard.MakeCurrent();
            InputState.Change(keyboard,driveKey==Key.None?new KeyboardState():new KeyboardState(driveKey));
        }
    }
    static Key PilotDirection()
    {
        var p=Player;var a=Attributes;var g=Game;
        if(!p||!a||!g||a.pause||!p.EnableControl||a.life<=0||Panel!="GameplayHUD")return Key.None;
        var pos=p.transform.position;float v=Mathf.Max(6,a.speed);int forced=-1;float until=.68f;
        int n=Physics.OverlapBoxNonAlloc(pos+new Vector3(-pos.x,1-pos.y,17),new Vector3(3.4f,2.1f,18),scan,
            Quaternion.identity,1<<9,QueryTriggerInteraction.Collide);
        for(int j=0;j<3;j++){clear[j]=impact[j]=100;obstacleAction[j]=0;lead[j]=.43f;}
        bool immediate=false;
        for(int i=0;i<n;i++)
        {
            var col=scan[i];if(!col.TryGetComponent<D3Item>(out var item)||!item.itemActive)continue;
            var kind=item.typeItem;
            int cmd=kind==D3Item.TypeItem.Obstacle_Roll?2:kind==D3Item.TypeItem.Moving_Obstacle||kind==D3Item.TypeItem.Obstacle?1:
                (kind==D3Item.TypeItem.ItemSprint||kind==D3Item.TypeItem.ItemSpecial)?3:0;
            if(cmd==0)continue;
            var b=col.bounds;float z=b.center.z-pos.z;
            if(b.max.z<pos.z-.2f||b.min.y>2.8f)continue;
            float relative=v+(kind==D3Item.TypeItem.Moving_Obstacle&&item.statusPlay?Mathf.Abs(item.speedMove):0);
            float eta=(b.min.z-pos.z-.26f)/relative;
            if(cmd==1&&b.size.y>2.5f&&eta<until){forced=b.center.x>0?0:2;until=eta;}
            for(int j=0;j<3;j++)if(Mathf.Abs(b.center.x-1.8f*(j-1))<b.extents.x+.33f&&eta<clear[j])
            {clear[j]=eta;impact[j]=z/relative;obstacleAction[j]=cmd;lead[j]=b.max.y<=1f?.33f:.45f;}
            if(cmd<=2&&eta>=-.14f&&eta<.10f&&Mathf.Abs(b.center.x-pos.x)<b.extents.x+.25f&&
                pos.y<b.max.y-.025f&&pos.y+p.characterController.height>b.min.y&&(cmd!=2||!p.isRoll))immediate=true;
        }
        Array.Clear(scan,0,n);
        if(immediate&&!p.IsHoverboard&&!p.IsImmortality&&!p.isSprint&&!p.IsSpecial&&g.boardButton.interactable)
        {g.Command("board");automaticBoards++;}
        var lane=(D3Controller.Position)laneField.GetValue(p);
        int at=lane==D3Controller.Position.Left?0:lane==D3Controller.Position.Right?2:1;
        if(Time.timeAsDouble<nextInput)return Key.None;
        if(forced>=0)
        {
            int dest=at+Math.Sign(forced-at);
            if(dest!=at&&obstacleAction[dest]==2&&impact[dest]<.58f&&!p.isRoll){nextInput=Time.timeAsDouble+.11;return Key.S;}
            if(dest!=at&&(clear[dest]>.28f||pos.y>1.05f||until<.56f)){nextInput=Time.timeAsDouble+.24;return dest<at?Key.A:Key.D;}
            if(impact[dest]<lead[dest]&&obstacleAction[dest]==1&&p.characterController.isGrounded){nextInput=Time.timeAsDouble+.14;return Key.W;}
            if(impact[dest]<.42f&&obstacleAction[dest]==2&&!p.isRoll){nextInput=Time.timeAsDouble+.11;return Key.S;}
        }
        int best=at;
        for(int j=0;j<3;j++)if(Math.Abs(at-j)==1&&clear[j]>clear[best]+.16f)best=j;
        if(clear[at]<1.12f&&clear[best]>.62f&&best!=at&&clear[at]>.20f)
        {nextInput=Time.timeAsDouble+.24;return best<at?Key.A:Key.D;}
        if(obstacleAction[at]==2&&impact[at]<.42f&&!p.isRoll){nextInput=Time.timeAsDouble+.12;return Key.S;}
        if((obstacleAction[at]==1||obstacleAction[at]==3)&&impact[at]<lead[at]&&p.characterController.isGrounded)
        {nextInput=Time.timeAsDouble+.16;return Key.W;}
        return Key.None;
    }
    public static async Task<string> NaturalMilestones()
    {
        BeginSuite("NaturalMilestones");await Home();await Resolution(720,1280);
        await InputTest(async()=>{
            InputSystem.onAfterUpdate+=DriveInput;
            try
            {
                bool reached=false;var attempts=new List<object>();
                for(int attempt=0;attempt<1&&!reached;attempt++)
                {
                    await Home();PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,0);
                    D3GameData.SaveLife(12);D3GameData.SaveHoveBoard(30);D3GameData.SaveCoin(48);D3GameData.SaveBestScore(999999);Main.Refresh();
                    UnityEngine.Random.InitState(12345+attempt);await Tap("play");
                    await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD");
                    await Until(()=>Game.gui.AutoRun&&!Attributes.pause&&Player.ColActivate,15);
                    var original=Game;var actor=Player;var world=Game.World;float begin=Time.time;
                    nextInput=0;automaticBoards=0;driveKey=Key.None;autoDrive=true;
                    bool before=false,after=false,second=false;
                    try
                    {
                        while(Attributes.life>0&&Panel=="GameplayHUD"&&Time.time-begin<90)
                        {
                            if(!before&&Attributes.distance>=293&&Attributes.distance<300)
                            {
                                await Shot("After/HUD-NaturalBefore300.png","GameplayHUD");
                                before=Game.ActiveDistanceLevel==1&&Attributes.distance<300;
                            }
                            if(!after&&Game.ActiveDistanceLevel==2)
                            {
                                await Shot("After/HUD-NaturalAfter300.png","GameplayHUD");
                                after=SantaDistanceLevels.Completed==1&&Game==original&&Player==actor&&Game.World==world;
                            }
                            if(Game.ActiveDistanceLevel==3)
                            {
                                await Shot("After/HUD-NaturalAfter450.png","GameplayHUD");
                                second=SantaDistanceLevels.Completed==2&&Game==original&&Player==actor&&Game.World==world&&
                                    Attributes.isPlaying&&!Attributes.pause&&!Attributes.ageless&&Player.ColActivate&&D3GameData.LoadCoin()==48;
                                break;
                            }
                            await Frames(1);
                        }
                        reached=before&&after&&second;
                    }
                    catch(TimeoutException){reached=false;}
                    finally{autoDrive=false;driveKey=Key.None;}
                    attempts.Add(new{attempt,seed=12345+attempt,met=before&&after&&second,before,after,second,distance=Attributes.distance,
                        life=Attributes.life,automaticBoards,coin=Attributes.coin,collisionEnabled=Player.ColActivate,ageless=Attributes.ageless});
                    Save("Traces/NaturalMilestoneAttempts.json",attempts);
                    if(reached)Require(true,"Natural collision-enabled route accrues 300 and 450, advances two saved targets in the same world",attempts.Last());
                }
                Require(reached,"Uninterrupted collision-enabled natural milestone run",attempts);
            }
            finally{autoDrive=false;driveKey=Key.None;InputSystem.onAfterUpdate-=DriveInput;}
            await Home();
        });
        return "Natural milestone screenshots with real obstacles, steering, collisions and unchanged camera.";
    }
    public static async Task<string> BoundaryVisuals()
    {
        BeginSuite("BoundaryVisuals");await Home();await Resolution(720,1280);
        PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,0);D3GameData.SaveCoin(48);Main.Refresh();
        await Enter(1);var original=Game;var actor=Player;var world=Game.World;
        // Only the starting distance is seeded to shorten the visual retest.
        // Real distance accumulation, collisions, camera and progression stay active.
        Require(actor.ColActivate&&!Attributes.ageless,"Boundary fixture uses ordinary collision-enabled gameplay");
        Attributes.distance=293;Game.Refresh();
        await Shot("After/HUD-BoundaryBefore300.png","GameplayHUD");
        await Until(()=>Game.ActiveDistanceLevel==2&&SantaDistanceLevels.Completed==1,12);
        await Shot("After/HUD-BoundaryAfter300.png","GameplayHUD");HudData("collision-enabled first threshold");
        Attributes.distance=443;Game.Refresh();
        await Shot("After/HUD-BoundaryBefore450.png","GameplayHUD");
        await Until(()=>Game.ActiveDistanceLevel==3&&SantaDistanceLevels.Completed==2,12);
        await Shot("After/HUD-BoundaryAfter450.png","GameplayHUD");HudData("collision-enabled second threshold");
        Require(Game==original&&Player==actor&&Game.World==world&&Attributes.isPlaying&&!Attributes.pause&&actor.ColActivate&&
            !Attributes.ageless&&D3GameData.LoadCoin()==48,"Both seeded near-boundary targets advance through real movement in the same world");
        await Home();return "Collision-enabled short boundary visual fixture completed.";
    }
    public static async Task<string> LegacyRouteSmokes()
    {
        BeginSuite("LegacyRouteSmokes");await Home();await Resolution(720,1280);
        PlayerPrefs.SetInt(SantaDistanceLevels.CompletedKey,2);
        foreach(string route in new[]{"NoEnemy","Levels1","Levels2","Levels3"})
        {
            await Home();D3GameData.SaveLife(8);D3GameData.SaveHoveBoard(8);UnityEngine.Random.InitState(12345);
            SantaFlow.RequestGame(route);
            await Until(()=>Game&&Game.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD");await Until(()=>Game.gui.AutoRun&&!Attributes.pause,15);
            var g=Game;var p=Player;float d=Attributes.distance;await Frames(20);
            bool finite=Attributes.UseRandomScore||Attributes.UseSpecificScore;
            Require(g.Route==route&&g.DistanceLevel==0&&Attributes.distance>d&&Attributes.isPlaying&&
                g.stars.All(s=>s.gameObject.activeSelf==finite)&&(!finite||!g.goalTrack.activeSelf),
                "Preserved legacy route "+route,new{finite,Attributes.ScoreToWin,goal=g.goal.text,level=g.levelLabel.text,distance=Attributes.distance});
            g.Pause();await Until(()=>Panel=="PausePanel");float paused=Attributes.distance;await Frames(8);
            g.Resume();await Until(()=>Panel=="GameplayHUD"&&!Attributes.pause);await Frames(10);
            Require(Game==g&&Player==p&&Attributes.distance>paused,"Legacy pause/resume "+route);
        }
        await Home();return "NoEnemy and all three existing internal legacy route entry/pause smokes passed.";
    }

    sealed class NativeClip : IDisposable
    {
        readonly string name;
        readonly System.Diagnostics.Process encoder;
        readonly Texture2D texture;
        readonly byte[] rgb;
        readonly StreamWriter trace;
        readonly int previousClock;
        int previousFrame,frames,skipped;
        public NativeClip(string tag)
        {
            Safe();if(UnityEngine.Screen.width!=720||UnityEngine.Screen.height!=1280||Time.captureFramerate!=0)throw new Exception("Clip requires native portrait and fresh capture clock.");
            name=tag;Directory.CreateDirectory(Folder+"Videos");
            string exe=File.ReadAllText("Temp/OptionBQA/Encoder.txt").Trim();
            encoder=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe,
                "-v error -y -f rawvideo -pixel_format rgb24 -video_size 720x1280 -framerate 30 -i pipe:0 -an -vf vflip,scale=out_color_matrix=bt709,format=yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 19 -maxrate 3000k -bufsize 5000k -colorspace bt709 -color_trc bt709 -color_primaries bt709 "+Folder+"Videos/"+tag+".mp4")
                {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
            texture=new Texture2D(720,1280,TextureFormat.RGB24,false);rgb=new byte[720*1280*3];
            trace=new StreamWriter(Folder+"Videos/"+tag+".csv");
            trace.WriteLine("unity_frame,panel,active_level,completed,distance,run,bank,health,lives,boards,cached_lives");
            previousClock=Time.captureFramerate;Time.captureFramerate=30;
        }
        public void Capture()
        {
            if(Time.frameCount==previousFrame)return;
            if(previousFrame>0)skipped+=Mathf.Max(0,Time.frameCount-previousFrame-1);
            previousFrame=Time.frameCount;
            texture.ReadPixels(new Rect(0,0,720,1280),0,0,false);
            texture.GetRawTextureData<byte>().CopyTo(rgb);encoder.StandardInput.BaseStream.Write(rgb,0,rgb.Length);
            trace.WriteLine(FormattableString.Invariant($"{Time.frameCount},{Panel},{(Game?Game.ActiveDistanceLevel:0)},{SantaDistanceLevels.Completed},{(Attributes?Attributes.distance:0):F4},{(Attributes?Attributes.coin:0)},{D3GameData.LoadCoin()},{(Attributes?Attributes.life:0)},{D3GameData.LoadLife()},{(Attributes?Attributes.HoveBoard:0)},{(Attributes?Attributes.lifeSave:0)}"));
            frames++;
        }
        public void Dispose()
        {
            Time.captureFramerate=previousClock;trace.Dispose();encoder.StandardInput.Close();
            bool closed=encoder.WaitForExit(30000);int exit=closed?encoder.ExitCode:-1;encoder.Dispose();Object.Destroy(texture);
            Save("Videos/"+name+".json",new{name,fps=30,frames,skipped,closed,exit,seconds=frames/30.0,
                method="Actual native Editor backbuffer frames at fixed capture clock. No retiming or mock content; no audio track."});
            if(!closed||exit!=0||skipped>0)throw new Exception("Clip capture incomplete: "+name+" skipped="+skipped);
        }
    }
}
