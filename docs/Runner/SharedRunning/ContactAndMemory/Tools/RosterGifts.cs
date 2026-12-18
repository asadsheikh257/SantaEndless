using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    public static Task<string> Roster()=>Test("Roster",async()=>{
        await ToHome();int[] ids=M.characters.Select(r=>M.shop.ListItemShop[r.catalogIndex].ID).ToArray();
        var rows=new List<object>();int clock=Time.captureFramerate;Time.captureFramerate=60;
        try
        {
            foreach(int id in ids)
            {
                await ToHome();D3GameData.SaveHoveBoard(8);D3GameData.SaveLife(100);
                PlayerPrefs.SetInt("SelectPlayer",id);PlayerPrefs.Save();M.shop.selectPlayer=id;M.Refresh();
                await ReadyAt(7,12345);StartDriver();A.ageless=true;
                var skin=Skin();var a=Anim;var p=P;
                Is(Game.selectPlayer==id&&a&&a.isHuman&&a.avatar.isValid&&skin.sharedMesh&&skin.sharedMaterials.All(m=>m),
                    "Native playable character "+id,new{p.name,avatar=a.avatar.name,controller=a.runtimeAnimatorController.name,skin=skin.sharedMesh.name});
                Photo("Roster/Character-"+id+"-Run",new Vector3(1.85f,.75f,.2f),new Vector3(0,.68f,0));
                A.speed=18;P.speedMove=18;await Pilot(.55f,false);
                Photo("Roster/Character-"+id+"-FastRun",new Vector3(1.85f,.75f,.2f),new Vector3(0,.68f,0));
                A.speed=7;P.speedMove=7;await Pilot(.25f,false);
                await Press(Key.W);await Pilot(.15f,false);Photo("Roster/Character-"+id+"-Jump",new Vector3(1.9f,.75f,.2f),new Vector3(0,.68f,0));
                await FU.Until(()=>P.characterController.isGrounded,6);await Press(Key.S);await Pilot(.15f,false);
                Is(P.isRoll,"Playable "+id+" slide");Photo("Roster/Character-"+id+"-Slide",new Vector3(1.85f,.6f,.2f),new Vector3(0,.55f,0));
                await FU.Until(()=>!P.isRoll,4);
                await Collect(D3Item.TypeItem.ItemMagnet,()=>P.timeMagnet>0);
                await Pilot(.2f,false);Photo("Roster/Character-"+id+"-Magnet",new Vector3(0,.78f,2.1f),new Vector3(0,.7f,0));
                P.timeMagnet=.35f;await FU.Until(()=>P.timeMagnet<=0&&Anim.GetFloat("IsMagnet")<.01f,5);
                Is(!P.magnetCollider.activeSelf,"Playable "+id+" actual magnet expiry");
                int boards=(int)A.HoveBoard;await Tap("board");await FU.Until(()=>P.IsHoverboard,5);
                await Pilot(.20f,false);Photo("Roster/Character-"+id+"-Board",new Vector3(2.0f,.70f,.25f),new Vector3(0,.65f,0));
                A.ageless=false;PlaceItem(D3Item.TypeItem.Obstacle,.20f,.45f);await FU.Until(()=>!P.IsHoverboard,5);A.ageless=true;
                Is((int)A.HoveBoard==boards-1&&A.life>0,"Playable "+id+" actual board entry, one use and impact exit");
                await Collect(D3Item.TypeItem.ItemSprint,()=>P.IsPowerMounting);
                await FU.Until(()=>P.isSprint,8);await Pilot(.25f,false);
                Photo("Roster/Character-"+id+"-Rocket",new Vector3(2.25f,.8f,.35f),new Vector3(0,.65f,0));
                // Full production ride timers are covered in the separate
                // Santa power tests/films. Approach expiry for each avatar.
                P.timeSprint=.35f;
                while(P.isSprint&&A.life>0)await Pilot(.12f);
                await FU.Until(()=>P.characterController.isGrounded,7);
                await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
                Is(A.life>0&&!P.IsPowerMounting&&!P.HoverBike.activeSelf,"Playable "+id+" lands after actual ride");
                await Collect(D3Item.TypeItem.ItemSpecial,()=>P.IsPowerMounting);
                await FU.Until(()=>P.IsSpecial&&!P.IsPowerMounting,8);await Pilot(.25f,false);
                Photo("Roster/Character-"+id+"-Special",new Vector3(2.25f,.8f,.35f),new Vector3(0,.65f,0));
                P.timeSpecial=.35f;await FU.Until(()=>!P.IsSpecial,5);
                await FU.Until(()=>P.characterController.isGrounded&&StateName(Anim)=="Rum",8);
                Is(!P.SpecialItem.activeSelf&&A.life>0,"Playable "+id+" special ride exits to native grounded Rum");
                rows.Add(new{id,p.name,avatar=a.avatar.name,controller=a.runtimeAnimatorController.name,
                    skin=AssetDatabase.GetAssetPath(skin.sharedMesh),health=A.life,landing=StateName(a),nearExpiryFixtureSeconds=.35f,unrelatedObstacleProtection=true});
                FU.Save("Roster/Results.json",rows);
            }
        }
        finally{Time.captureFramerate=clock;await ToHome();PlayerPrefs.SetInt("SelectPlayer",ids[0]);PlayerPrefs.Save();M.shop.selectPlayer=ids[0];M.Refresh();}
    });

    public static Task<string> RosterGroundRecovery()=>Test("RosterGroundRecovery",async()=>{
        await ToHome();int[] ids=M.characters.Select(r=>M.shop.ListItemShop[r.catalogIndex].ID).ToArray();
        var rows=new List<object>();int clock=Time.captureFramerate;Time.captureFramerate=60;
        try
        {
            foreach(int id in ids)
            {
                await ToHome();D3GameData.SaveLife(100);D3GameData.SaveHoveBoard(8);
                PlayerPrefs.SetInt("SelectPlayer",id);PlayerPrefs.Save();M.shop.selectPlayer=id;M.Refresh();
                await ReadyAt(7);StartDriver();
                await Collect(D3Item.TypeItem.ItemSprint,()=>P.IsPowerMounting);
                await FU.Until(()=>P.isSprint,8);
                // The earlier roster pass waited for the complete pickup duration.
                // This second fixture approaches the last timer frame directly
                // to inspect each actual common-controller landing transition.
                P.timeSprint=.25f;
                await FU.Until(()=>!P.isSprint,5);
                bool airborne=!P.characterController.isGrounded;
                await FU.Until(()=>P.characterController.isGrounded,6);
                await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),5);
                Is(A.life>0&&airborne&&StateName(Anim)=="Rum","Playable "+id+" exits Floating into normal Rum only after landing");
                rows.Add(new{id,airborne,landed=P.characterController.isGrounded,state=StateName(Anim),
                    animator=Anim.runtimeAnimatorController.name,fixtureTimer=.25f});
                FU.Save("Roster/GroundedRecovery.json",rows);
                Photo("Roster/Character-"+id+"-Recovered",new Vector3(1.85f,.75f,.2f),new Vector3(0,.68f,0));
            }
        }
        finally{Time.captureFramerate=clock;await ToHome();PlayerPrefs.SetInt("SelectPlayer",ids[0]);PlayerPrefs.Save();M.shop.selectPlayer=ids[0];M.Refresh();}
    });

    sealed class GiftMemory:IGiftStore
    {
        public int Bank{get;set;}
        public string State{get;set;}="";
        public string Journal{get;set;}="";
        public void Flush(){}
    }
    static GiftBook PrepareStreet(int street,GiftMemory memory)
    {
        var book=new GiftBook(memory);
        new GiftRun("qa-intro").Result(book,"Infinity",0,true);
        if(street>0)
        {
            while(book.Read().Purchased<WishList.Count)
                if(!book.TryBuy(book.QuoteNext()))throw new Exception("Gift fixture purchase");
            var visit=new GiftVisit(book,book.ActiveStreetId,1);
            for(int i=0;i<WishList.Count;i++)if(!visit.Confirm(i))throw new Exception("Gift fixture first street");
            if(!visit.FinishPaid())throw new Exception("Gift fixture finale");
            if(!book.TryBuy(book.QuoteNext()))throw new Exception("Gift fixture second first purchase");
        }
        return book;
    }
    static async Task TapButton(Button b,string label)
    {
        Canvas.ForceUpdateCanvases();await FU.Frames(2);var pos=Center(b);
        Is(Hit(pos)==b&&b.IsInteractable(),label+" real pointer bounds");
        int clicks=0;void Seen()=>clicks++;
        b.onClick.AddListener(Seen);
        try{Down(pos);await FU.Frames(2);Up(pos);await FU.Frames(3);}
        finally{if(b)b.onClick.RemoveListener(Seen);}
        Is(clicks==1,label+" actual callback");
    }

    public static Task<string> GiftRegression()=>Test("GiftRegression",async()=>{
        await ToHome();var rows=new List<object>();
        foreach(string route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"})
        {
            var memory=new GiftMemory{Bank=100};var book=new GiftBook(memory);
            var odd=new GiftRun("odd-"+route);bool a=odd.Result(book,route,5,true);
            int afterOdd=memory.Bank;bool duplicate=odd.Result(book,route,5,true);
            var even=new GiftRun("even-"+route);bool b=even.Result(book,route,6,true);
            int afterEven=memory.Bank;var carry=new GiftRun("carry-"+route);bool c=carry.Result(book,route,1,true);
            Is(a&&b&&c&&!duplicate&&odd.ForGifts==2&&even.ForGifts==3&&carry.ForGifts==1&&
                afterOdd==103&&afterEven==106&&memory.Bank==106,"Real GiftBook 50/50 odd/even/carry and duplicate receipt "+route);
            rows.Add(new{route,odd=odd.ForGifts,even=even.ForGifts,carry=carry.ForGifts,bank=memory.Bank,duplicate});
        }
        var full=new GiftMemory{Bank=1000000};var funded=new GiftBook(full);
        new GiftRun("intro").Result(funded,"Infinity",0,true);
        for(int street=0;street<WishList.StreetCount;street++)
        {
            while(funded.Read().Purchased<WishList.Count)
                if(!funded.TryBuy(funded.QuoteNext()))throw new Exception("Full route buy failed");
            var visit=new GiftVisit(funded,funded.ActiveStreetId,street+1);
            for(int house=0;house<WishList.Count;house++)
                if(!visit.Confirm(house))throw new Exception("Full route confirm failed "+house);
            if(!visit.FinishPaid())throw new Exception("Full route finale failed");
        }
        int before=full.Bank;var final=new GiftRun("all-funded");
        bool settled=final.Result(funded,"Infinity",11,true);bool again=final.Result(funded,"Infinity",11,true);
        Is(funded.CompletedStreets==2&&settled&&!again&&full.Bank==before+11&&final.ForGifts==0,"All 20 delivered, subsequent coins entirely to balance, no duplicate receipt");
        FU.Save("Gift/Accounting.json",new{rows,allStreets=funded.CompletedStreets,finalCoins=11,bankDelta=full.Bank-before,duplicate=again});

        // Exercise one actual local delivery in each unchanged neighborhood.
        for(int street=0;street<2;street++)
        {
            await ToHome();var m=new GiftMemory{Bank=1000000};var fixture=PrepareStreet(street,m);
            PlayerPrefs.SetString(GiftWallet.StateKey,fixture.Encode());PlayerPrefs.DeleteKey(GiftWallet.PendingKey);
            D3GameData.SaveCoin(m.Bank);PlayerPrefs.Save();GiftWallet.RestorePresentation();
            var home=FU.Find<GiftHome>();home.Schedule();M.Refresh();await FU.Resolution(720,1280);
            await Tap("giftStreet");await FU.Until(()=>Panel=="GiftProgressPanel");await FU.Shot("Screens/Gift-Progress-"+street+".png");
            int clock=Time.captureFramerate;Time.captureFramerate=60;
            try
            {
                Is(!Object.FindAnyObjectByType<GiftStage>(),"Street "+street+" waits for player's Send tap");
                int bank=D3GameData.LoadCoin();await TapButton(home.send,"Send Santa "+street);
                await FU.Until(()=>Object.FindAnyObjectByType<GiftStage>()&&!home.loadingCover.activeSelf,45);
                var stage=Object.FindAnyObjectByType<GiftStage>();
                Is(stage.Problem()==null,"Local street "+street+" native stage bindings");
                await FU.Until(()=>stage.Elapsed>GiftTiming.Touch+.1f&&stage.CurrentHouse==0,30);
                await FU.Shot("Gift/Street-"+street+"-Shared.png");
                var parcel=stage.packages.First(p=>p.gameObject.activeInHierarchy);
                var guest=stage.residents.First(a=>a.gameObject.activeInHierarchy);
                float left=Vector3.Distance(guest.leftPad.position,parcel.residentLeft.position)*1000;
                float right=Vector3.Distance(guest.rightPad.position,parcel.residentRight.position)*1000;
                Log("Existing calibrated receiver shared hold "+street,new{leftMarkerMm=left,rightMarkerMm=right,
                    santaMesh=stage.santa.GetComponentsInChildren<SkinnedMeshRenderer>().Select(r=>AssetDatabase.GetAssetPath(r.sharedMesh)).ToArray()});
                await FU.Until(()=>stage.Elapsed>GiftTiming.Wave+.3f&&stage.CurrentHouse==0,20);
                await FU.Shot("Gift/Street-"+street+"-Receiver.png");
                await FU.Until(()=>GiftWallet.Book.Read().Delivered>=1,12);
                Is(GiftWallet.Book.Read().Delivered==1&&D3GameData.LoadCoin()==bank,
                    "Already paid gift delivered exactly once and without additional charges "+street);
                await FU.Until(()=>!home.Showing,25);
            }
            finally{Time.captureFramerate=clock;}
        }
    });
}
