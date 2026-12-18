using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    public static Task<string> Menus()=>Test("Menus",async()=>{
        await ToHome();SetLevel(0);
        var dims=new[]{new Vector2Int(360,640),new Vector2Int(720,1280),new Vector2Int(768,1024),new Vector2Int(1080,2400)};
        Directory.CreateDirectory(Folder+"Levels");
        using(var csv=new StreamWriter(Folder+"Levels/Layout.csv"))
        {
            csv.WriteLine("width,height,page,level,target,status,instance,font_size,lines,overflow,fit,hit,top_reserved");
            foreach(var dim in dims)
            {
                await FU.Resolution(dim.x,dim.y);
                await Tap("levels"); await FU.Until(()=>Panel=="LevelSelectionPanel");
                var panel=M.Panel(Panel);
                string[] original=null;
                for(int page=0;page<25;page++)
                {
                    Canvas.ForceUpdateCanvases();await FU.Frames(2);await Awaitable.EndOfFrameAsync();
                    var tiles=panel.GetComponentsInChildren<SantaAction>(false).Where(a=>a.action=="selectDistanceLevel").OrderBy(a=>a.argument).ToArray();
                    if(tiles.Length!=20)throw new Exception("Unexpected tile count "+tiles.Length);
                    var ids=tiles.Select(a=>a.GetEntityId().ToString()).OrderBy(x=>x).ToArray();
                    if(original==null)original=ids; else if(!ids.SequenceEqual(original))throw new Exception("Page allocated different tile controls");
                    if(M.panels.Count(p=>p&&p.gameObject.activeInHierarchy)!=1)throw new Exception("Multiple foreground panels");
                    for(int j=0;j<20;j++)
                    {
                        int level=20*page+j+1;var tile=tiles[j];var b=tile.GetComponent<Button>();
                        var label=tile.GetComponentInChildren<TMP_Text>();
                        label.ForceMeshUpdate(false,true);
                        var rect=label.rectTransform.rect;
                        bool fit=label.textInfo.lineCount==3;
                        for(int c=0;c<label.textInfo.characterCount;c++)
                        {
                            var ch=label.textInfo.characterInfo[c];if(!ch.isVisible)continue;
                            fit&=ch.bottomLeft.x>=rect.xMin-.7f&&ch.topRight.x<=rect.xMax+.7f&&
                                ch.bottomLeft.y>=rect.yMin-.7f&&ch.topRight.y<=rect.yMax+.7f;
                        }
                        var corners=new Vector3[4];((RectTransform)b.transform).GetWorldCorners(corners);
                        var lower=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var upper=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
                        var area=Screen.safeArea;bool reserved=upper.y<=area.yMax-90*M.canvas.scaleFactor+1f&&
                            lower.x>=area.xMin-1f&&upper.x<=area.xMax+1f&&lower.y>=area.yMin-1f;
                        string status=level==1?"PLAY":"LOCKED";
                        bool hit=Hit(Center(b))==b;
                        string expected=level+"\n"+SantaDistanceLevels.Target(level).ToString("N0")+" m\n"+status;
                        csv.WriteLine(FormattableString.Invariant($"{dim.x},{dim.y},{page+1},{level},{SantaDistanceLevels.Target(level)},{status},{tile.GetEntityId()},{label.fontSize:F2},{label.textInfo.lineCount},{label.isTextOverflowing},{fit},{hit},{reserved}"));
                        if(!fit||!hit||!reserved||label.isTextOverflowing||tile.argument!=level||label.text!=expected||b.interactable!=(level==1))
                            throw new Exception($"Layout/status failure {dim} page {page+1} level {level} rect={rect}, text={label.text}, font {label.fontSize}, fit={fit}, hit={hit}, reserved={reserved}, overflow={label.isTextOverflowing}");
                    }
                    if(page==0)
                    {
                        await Tap("distancePrevious",-1,false);
                        await Tap("selectDistanceLevel",2,false);
                        await FU.Shot("Screens/Levels-"+dim.x+"x"+dim.y+"-first.png");
                    }
                    if(page==24)
                    {
                        await Tap("distanceNext",-1,false);
                        await Tap("selectDistanceLevel",500,false);
                        await FU.Shot("Screens/Levels-"+dim.x+"x"+dim.y+"-last.png");
                    }
                    else await Tap("distanceNext");
                    csv.Flush();
                }
                await Tap("distancePrevious");await Tap("distanceNext");
                await Tap("home"); await FU.Until(()=>Panel=="HomePanel");
                await Tap("levels"); await FU.Until(()=>Panel=="LevelSelectionPanel");
                Is(Button("selectDistanceLevel",1).interactable,"Reopening restores current page "+dim);
                await Tap("home");await FU.Until(()=>Panel=="HomePanel");
                Log("All 500 rendered controls checked",new{dim.x,dim.y,stableTiles=original.Length});
            }
        }
        await FU.Resolution(720,1280);await FU.Shot("Screens/Home-Final.png");
    });

    public static Task<string> Boundaries()=>Test("Boundaries",async()=>{
        await ToHome();SetLevel(0);D3GameData.SaveLife(100);D3GameData.SaveCoin(500);
        Directory.CreateDirectory(Folder+"Levels");
        await EnterLevel(1,7,true);
        var chosen=typeof(SantaGameUI).GetProperty("DistanceLevel");
        var flag=typeof(SantaGameUI).GetField("levelReached",BindingFlags.NonPublic|BindingFlags.Instance);
        int bank=D3GameData.LoadCoin(),lives=D3GameData.LoadLife();float coins=A.coin;var player=P;var world=G.World;
        using(var writer=new StreamWriter(Folder+"Levels/Boundaries.csv"))
        {
            writer.WriteLine("level,target,below,below_completed,exact,passed,repeated,coins,lives,route,live_panel");
            for(int level=1;level<=500;level++)
            {
                chosen.SetValue(G,level);flag.SetValue(G,false);
                int target=SantaDistanceLevels.Target(level);A.distance=target-.01f;
                G.EngineTick();int below=Level;
                A.distance=target;G.EngineTick();int passed=Level;
                G.EngineTick();int repeated=Level;
                writer.WriteLine(FormattableString.Invariant($"{level},{target},{target-.01f:F2},{below},{target:F2},{passed},{repeated},{A.coin},{D3GameData.LoadLife()},{G.Route},{Panel}"));
                if(below!=level-1||passed!=level||repeated!=level||Panel!="GameplayHUD"||G.World!=world||P!=player||
                    !G.gui.AutoRun||A.pause||A.life<=0||bank!=D3GameData.LoadCoin()||lives!=D3GameData.LoadLife()||coins!=A.coin)
                    throw new Exception("Boundary or milestone side effect at "+level);
            }
        }
        Is(Level==500,"All 500 sequential exact boundary checks",new{target=SantaDistanceLevels.Target(500),progress=Level});
        await ToHome();Is(Level==500,"500 persisted after scene reload");
        await Tap("levels");await FU.Until(()=>Panel=="LevelSelectionPanel");
        Is(Button("selectDistanceLevel",500).interactable,"Final page replay still available");
        await FU.Shot("Screens/Levels-AllPassed.png");
        await Tap("home");await Tap("play");
        await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy);
        Is(G.DistanceLevel==0&&G.Route=="Infinity"&&!G.gui.AutoRun,"After all targets Home Play is ordinary Endless");
        await ToHome();
    });
}
