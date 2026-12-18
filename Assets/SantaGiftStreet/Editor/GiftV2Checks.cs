using System;
using System.Collections.Generic;
using System.IO;

namespace SantaEndless.Gifts.Tests
{
    // Isolated stores only. Never reads or writes the owner's PlayerPrefs.
    public static class GiftV2Checks
    {
        sealed class Memory : IGiftStore
        {
            public int Bank {get;set;}
            public string State {get;set;}="";
            public string Journal {get;set;}="";
            public Action FlushAction;
            public void Flush()=>FlushAction?.Invoke();
            public Memory Copy()=>new Memory{Bank=Bank,State=State,Journal=Journal};
        }
        sealed class PowerLoss : Exception { }
        static int checks;
        static void Is(bool value,string why){checks++;if(!value)throw new Exception(why);}
        static void Reject(Action f,string why){try{f();}catch(InvalidDataException){checks++;return;}throw new Exception("Unprotected "+why);}
        public static string Run()
        {
            checks=0;
            int first=0,second=0;for(int i=0;i<10;i++){first+=WishList.Street(0).Cost(i);second+=WishList.Street(1).Cost(i);}Is(first==1750&&second==1800,"Stable street costs");
            foreach(string legacy in new[]{"", "v1:1:0:23:3:0","v1:7:3:9:1:0","v1:10:10:0:0:0","v1:10:10:0:0:1"}){
                var m=new Memory{Bank=777,State=legacy};var book=new GiftBook(m);var old=GiftProgress.Parse(legacy);book.Read();string migrated=m.State;
                var p=book.ReadStreet(WishList.FirstStreet);Is(p.Encode()==old.Encode()&&m.Bank==777,"Lossless migration "+legacy);book.Read();Is(m.State==migrated,"Repeat migration");Is(book.Unlocked(WishList.SecondStreet)==old.FinaleSeen,"Finale unlock semantics");
                for(int crash=1;crash<=3;crash++){
                    var torn=new Memory{Bank=777,State=legacy};int flushes=0;torn.FlushAction=()=>{if(++flushes==crash)throw new PowerLoss();};try{new GiftBook(torn).Read();}catch(PowerLoss){}torn.FlushAction=null;new GiftBook(torn).Read();Is(torn.Bank==777&&torn.State==migrated&&torn.Journal=="","Migration power loss "+crash);
                }
            }
            foreach(int amount in new[]{0,1,3,4,99,100,801,7000,20000}){
                var origin=new Memory{Bank=941};var b=new GiftBook(origin);b.Read();var run=new GiftRun("crash/"+amount);run.Begin(b);var before=origin.Copy();var checkpoints=new List<Memory>();origin.FlushAction=()=>checkpoints.Add(origin.Copy());run.Result(b,"Infinity",amount,true);origin.FlushAction=null;
                for(int i=0;i<checkpoints.Count;i++){
                    var torn=checkpoints[i].Copy();var recovered=new GiftBook(torn);recovered.Read();new GiftRun(run.Id).Result(recovered,"Infinity",amount,true);Is(torn.State==origin.State&&torn.Bank==origin.Bank&&torn.Journal=="","Result boundary "+amount+"/"+i);
                }
                if(checkpoints.Count>0&&!string.IsNullOrEmpty(checkpoints[0].Journal))for(int mask=0;mask<4;mask++){
                    var torn=checkpoints[0].Copy();if((mask&1)>0)torn.State=origin.State;if((mask&2)>0)torn.Bank=origin.Bank;new GiftBook(torn).Recover();Is(torn.State==origin.State&&torn.Bank==origin.Bank,"Independent bank/state writes");
                }
            }
            var all=new Memory();var ledger=new GiftBook(all);new GiftRun().Result(ledger,"Infinity",20000,true);var oldVisit=new GiftVisit(ledger,WishList.FirstStreet,1);oldVisit.FinishPaid();new GiftRun().Result(ledger,"NoEnemy",7200,true);var next=new GiftVisit(ledger,WishList.SecondStreet,2);Is(!oldVisit.Confirm(0)&&!oldVisit.FinishPaid()&&next.Progress.Delivered==0,"Old completed callback cannot touch second street");
            var cancelled=new GiftVisit(ledger,WishList.SecondStreet,3);cancelled.Cancel();Is(!cancelled.Confirm(0)&&!cancelled.FinishPaid(),"Cancellation never finishes paid queue");
            Is(!next.Confirm(0),"Superseded generation cannot confirm within the same street");next=new GiftVisit(ledger,WishList.SecondStreet,4);
            for(int i=0;i<10;i++){Is(next.Confirm(i)&&!next.Confirm(i),"Second street exact handoff "+i);var clone=all.Copy();var reloaded=new GiftBook(clone);Is(reloaded.ReadStreet(WishList.SecondStreet).Delivered==i+1,"Persistent second lights");}
            next.FinishPaid();int bank=all.Bank;new GiftRun().Result(ledger,"Infinity",400,true);Is(ledger.CompletedStreets==2&&all.Bank==bank+400&&!ledger.Read().Pending,"Funding ends after second finale");
            string good=all.State;
            foreach(string damaged in new[]{"v3:1",good.Replace("v3:1:","v3:2:"),good+":0","v1:0:0:0:1:0","v1:2:1:150:0:0"}){var m=new Memory{Bank=432,State=damaged};Reject(()=>new GiftBook(m).Read(),"malformed schema");Is(m.Bank==432&&m.State==damaged,"Malformed state preserved");}
            var conflict=new Memory{Bank=10,State=good,Journal="j2|10|10||"+good+"|bad"};Reject(()=>new GiftBook(conflict).Recover(),"tampered journal");Is(conflict.Bank==10&&conflict.State==good&&conflict.Journal.EndsWith("|bad"),"Tampered recovery preserves all bytes");
            var noArt=new Memory();var noBook=new GiftBook(noArt);new GiftRun().Result(noBook,"Infinity",100,false);Is(noArt.Bank==100&&!noBook.IntroGranted&&noBook.Read().Saved==0,"Unavailable presentation banks full result");
            var retained=new GiftRun("stale");retained.Result(noBook,"Infinity",100,true);var newer=new GiftRun("new");newer.Result(noBook,"Infinity",80,true);string state=noArt.State;bank=noArt.Bank;Is(!retained.Result(noBook,"Infinity",500,true)&&noArt.State==state&&noArt.Bank==bank,"Stale run cannot replace current receipt");

            foreach (var route in new[]{"Infinity","NoEnemy","Levels1","Levels2","Levels3"})
            {
                var m = new Memory {Bank=600};
                var b = new GiftBook(m);
                var r = new GiftRun("route/"+route);
                Is(r.Result(b,route,101,true) && m.Bank==651 && b.Read().Saved==50 && b.Read().Quarter==2,"Odd split "+route);
                Is(!r.Result(b,route,101,true) && m.Bank==651,"Record and result "+route);
                Is(r.Result(b,route,102,true) && b.Read().Saved==51 && m.Bank==651 && r.ForGifts==51,"Revive delta "+route);
                Is(b.Confirm(0) && !b.Read().Pending,"Free delivered");
                var q = b.QuoteNext();
                Is(q.Price==100 && q.Savings==51 && q.Due==49 && m.Bank==651,"Quote without debit");
                m.Bank--;
                Is(!b.TryBuy(q) && m.Bank==650,"Stale balance");
                q=b.QuoteNext();
                Is(b.TryBuy(q) && m.Bank==601 && b.Read().Ready==1 && b.Read().Saved==0,"Pay only shortfall");
                Is(!b.TryBuy(q) && m.Bank==601 && b.Read().Ready==1,"Double tap");
                var reload=new GiftBook(m.Copy());
                Is(reload.Read().Ready==1 && !reload.TryBuy(q),"Paid wish survives restart");
                Is(reload.Confirm(1)&&!reload.Confirm(1),"Exactly one handoff");
            }
            {
                var m=new Memory {Bank=3};
                var b=new GiftBook(m);
                var q=b.QuoteNext();
                Is(q.Due==0 && b.TryBuy(q) && b.IntroGranted && m.Bank==3 && !b.TryBuy(q),"Free intro once before first run");
                Is(!b.TryBuy(b.QuoteNext()) && m.Bank==3 && b.Read().Ready==1,"Insufficient balance protects existing gifts");
                new GiftRun().Result(b,"Levels1",0,true);
                Is(b.Read().Ready==1,"First result cannot repeat intro");
                var locked=new GiftVisit(b,WishList.FirstStreet,9);
                m.Bank=1000;
                Is(!b.TryBuy(b.QuoteNext()),"Active visit rejects purchase");
                locked.Cancel();
                var q2=b.QuoteNext();
                b.Confirm(0);
                Is(!b.TryBuy(q2) && m.Bank==1000,"Stale quote with same balance rejected");
            }
            {
                var m=new Memory {Bank=0}; var b=new GiftBook(m);
                new GiftRun().Result(b,"Levels1",3500,true);
                Is(m.Bank==1750 && b.Read().Purchased==10 && b.WaitingCoins==0,"First street funding");
                new GiftRun().Result(b,"Levels2",101,true);
                Is(m.Bank==1801 && b.WaitingCoins==50 && b.QuoteNext()==null && b.ReadStreet(WishList.SecondStreet).Purchased==0,"Savings held until unlock");
                b.FinishPaid();
                Is(b.Read().Purchased==1 && b.Read().Quarter==2 && m.Bank==1801 && b.WaitingCoins==0,"Unlock spends savings once");
                new GiftRun().Result(b,"NoEnemy",3499,true);
                Is(m.Bank==3550 && b.Read().Purchased==10,"All gifts funded");
                new GiftRun().Result(b,"Levels3",61,true); b.FinishPaid();
                new GiftRun().Result(b,"Infinity",101,true);
                Is(b.CompletedStreets==2 && m.Bank==3712 && b.QuoteNext()==null,"All remaining earnings return to bank");
            }
            {
                // Old 3/4 credit is carried, never presented as 3/4 of a new half-coin.
                var m=new Memory {Bank=87, State="v2:1:2:Z2lmdC1zdHJlZXQ=:1:1:25:3:0:bGFudGVybi1sYW5l:0:0:0:0:0::0:0:0"};
                var b=new GiftBook(m);
                Is(b.Read().Quarter==3 && b.Read().Saved==25 && m.Bank==87 && m.State.StartsWith("v3:"),"v2 migration");
                new GiftRun().Result(b,"Levels2",1,true);
                Is(b.Read().Quarter==1 && b.Read().Saved==26 && m.Bank==87,"v2 remainder");
                var snapshots=new List<Memory>();
                m.FlushAction=()=>snapshots.Add(m.Copy());
                Is(b.TryBuy(b.QuoteNext()) && m.Bank==13 && b.Read().Ready==1,"Manual transaction");
                m.FlushAction=null;
                Is(snapshots.Count==3,"Three transaction boundaries");
                foreach(var snap in snapshots)
                {
                    var torn=snap.Copy(); var recovered=new GiftBook(torn);
                    recovered.Read();recovered.Read();
                    Is(torn.Bank==13 && torn.State==m.State && torn.Journal=="","Manual debit survives each flush");
                }
                for(int mask=0;mask<4;mask++)
                {
                    var torn=snapshots[0].Copy();
                    if ((mask&1)>0)torn.Bank=m.Bank;
                    if ((mask&2)>0)torn.State=m.State;
                    new GiftBook(torn).Read();
                    Is(torn.Bank==13 && torn.State==m.State && torn.Journal=="","Independent manual bank/state writes");
                }
                var bad=snapshots[0].Copy();bad.Bank=86;
                Reject(()=>new GiftBook(bad).Read(),"changed bank during purchase");
                Is(bad.Bank==86 && !string.IsNullOrEmpty(bad.Journal),"Conflicting transaction is protected");
                bad=snapshots[0].Copy();bad.Journal=bad.Journal.Replace("buy3|87|13","buy3|87|12");
                Reject(()=>new GiftBook(bad).Read(),"forged payment");
            }
            return "PASS "+checks+" two-street migration, crash-boundary, protection, lease and receipt assertions";
        }
    }
}
