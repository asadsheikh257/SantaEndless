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
            foreach(string damaged in new[]{"v3:1",good.Replace("v2:1:","v2:2:"),good+":0","v1:0:0:0:1:0","v1:2:1:150:0:0"}){var m=new Memory{Bank=432,State=damaged};Reject(()=>new GiftBook(m).Read(),"malformed schema");Is(m.Bank==432&&m.State==damaged,"Malformed state preserved");}
            var conflict=new Memory{Bank=10,State=good,Journal="j2|10|10||"+good+"|bad"};Reject(()=>new GiftBook(conflict).Recover(),"tampered journal");Is(conflict.Bank==10&&conflict.State==good&&conflict.Journal.EndsWith("|bad"),"Tampered recovery preserves all bytes");
            var noArt=new Memory();var noBook=new GiftBook(noArt);new GiftRun().Result(noBook,"Infinity",100,false);Is(noArt.Bank==100&&!noBook.IntroGranted&&noBook.Read().Saved==0,"Unavailable presentation banks full result");
            var retained=new GiftRun("stale");retained.Result(noBook,"Infinity",100,true);var newer=new GiftRun("new");newer.Result(noBook,"Infinity",80,true);string state=noArt.State;bank=noArt.Bank;Is(!retained.Result(noBook,"Infinity",500,true)&&noArt.State==state&&noArt.Bank==bank,"Stale run cannot replace current receipt");
            return "PASS "+checks+" two-street migration, crash-boundary, protection, lease and receipt assertions";
        }
    }
}
