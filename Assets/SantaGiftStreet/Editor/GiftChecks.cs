using System;
using System.IO;

namespace SantaEndless.Gifts.Tests
{
    public static class GiftChecks
    {
        sealed class Memory : IGiftStore
        {
            public int Bank { get; set; }
            public string Journal { get; set; } = "";
            public string State { get; set; } = "";
            public Action Saved;
            public void Flush() { Saved?.Invoke(); }
            public Memory Copy() => new Memory {Bank = Bank, State = State, Journal = Journal};
        }
        static int checks;
        static void Is(bool ok, string reason)
        {
            checks++;
            if (!ok) throw new InvalidOperationException(reason);
        }
        static void Reject(Action action, string label)
        {
            try { action(); }
            catch (InvalidDataException) { Is(true,label); return; }
            throw new Exception("Accepted bad data: " + label);
        }
#if UNITY_EDITOR
        [UnityEditor.MenuItem("Tools/Santa/Gift Street/1  Test accounting without player saves")]
        public static void EditorRun() { UnityEngine.Debug.Log(Run()); }
#endif
        public static string Run()
        {
            checks = 0;
            var m = new Memory {Bank = 321};
            var book = new GiftBook(m);
            var run = new GiftRun();
            foreach (string route in new[] {"Levels0","Levels4","Levels123", "", null, "Other"})
                Is(!run.Result(book,route,777,true) && m.Bank==321 && !book.Read().Pending, "Unsupported route");
            Is(run.Result(book,"Infinity",0,true) && book.Read().Purchased==1, "First present free");
            Is(!run.Result(book,"Infinity",0,true) && m.Bank==321, "Duplicate zero");
            Is(book.Confirm(0) && !book.Confirm(0) && !book.Read().Pending, "Confirm once");
            Is(!book.Confirm(2), "Cannot skip unpaid houses");
            Is(run.Result(book,"Infinity",120,true) && m.Bank==381 && book.Read().Saved==60, "First loss");
            Is(!run.Result(book,"Infinity",120,true), "Record then fail duplicate");
            m.Bank -= 25;
            Is(run.Result(book,"Infinity",400,true) && m.Bank==496, "Revive uses delta and current bank");
            Is(!run.Result(book,"Infinity",120,true) && run.ForGifts==200, "Stale result");
            Is(book.Read().Purchased==2 && book.Read().Delivered==1, "Purchased persists across retry");
            var reboot = new GiftBook(m.Copy());
            Is(reboot.Read().Pending && reboot.Confirm(1) && !reboot.Read().Pending, "Resume before handoff");
            book.FinishPaid(); book.FinishPaid();
            Is(book.Read().Delivered==2 && !book.Read().Pending && m.Bank==496, "Skip idempotent");
            Is(new GiftRun().Result(book,"NoEnemy",404,true) && m.Bank==698 && book.Read().Saved==152, "NoEnemy");
            var cold = new Memory();
            var coldBook = new GiftBook(cold);
            new GiftRun().Result(coldBook,"Infinity",121,false);
            Is(cold.Bank==121 && !coldBook.Read().Pending, "City disabled preserves earnings");
            var small = new Memory();
            var b = new GiftBook(small);
            for (int i=0; i<4; i++) new GiftRun().Result(b,"Infinity",1,true);
            Is(small.Bank==2 && b.Read().Saved==2 && b.Read().Quarter==0, "Rounding across runs");
            int cost=0;
            for(int i=0;i<WishList.Count;i++) cost+=WishList.Cost(i);
            Is(cost==1750 && WishList.Count==10,"Versioned price table");
            new GiftRun().Result(b,"Infinity",20000,true);
            Is(small.Bank==20004-cost-1800 && b.WaitingCoins==1800 && b.Read().Saved==0 && b.Read().Purchased==10,"No excess reservation");
            for (int i=0;i<10;i++) Is(b.Confirm(i) && !b.Confirm(i),"Single handoff " + i);
            Is(b.Read().Pending && !b.Read().FinaleSeen, "Finale survives restart");
            b.FinishPaid();
            new GiftRun().Result(b,"Infinity",500,true);
            Is(b.ReadStreet(WishList.FirstStreet).FinaleSeen && b.Read().StreetIndex==1 && b.Read().Purchased==10 && b.Read().Saved==0 && small.Bank==20504-cost-1800, "Completed first street unlocks the second without a second intro gift");
            foreach (string damaged in new[]{"v2:0:0:0:0:0","v1:1:0:-1:0:0","v1:1:2:0:0:0","v1:1:0:100:0:0",
                "v1:11:0:0:0:0","v1:0:0:0:0:1","v1:10:10:3:2:0","v1:0:0:0:0:2","invalid"})
                Reject(()=>GiftProgress.Parse(damaged),"Unexpected save " + damaged);
            // Stop after the journal was persisted. Simulate either, both or neither final write landing.
            var src = new Memory{Bank=141}; Memory snapshot=null;
            var crashBook=new GiftBook(src);crashBook.Read();var crashRun=new GiftRun();crashRun.Begin(crashBook);
            src.Saved=()=> { if (snapshot==null) snapshot=src.Copy(); };
            crashRun.Result(crashBook,"Infinity",801,true);
            for(int mask=0;mask<4;mask++)
            {
                var torn=snapshot.Copy();
                if ((mask&1)!=0) torn.State=src.State;
                if ((mask&2)!=0) torn.Bank=src.Bank;
                var recovered=new GiftBook(torn);
                recovered.Recover(); recovered.Recover();
                Is(torn.State==src.State && torn.Bank==src.Bank && torn.Journal=="","Recovery "+mask);
            }
            snapshot.Bank=19;
            Reject(()=>new GiftBook(snapshot).Recover(),"Conflict");
            Is(snapshot.Bank==19 && snapshot.Journal!="","Protect other purchases");
            var rng=new Random(1409);
            int tail=0, sum=0;
            var stream=new Memory{Bank=1000}; var ledger=new GiftBook(stream);
            for (int i=0;i<500;i++)
            {
                int add=rng.Next(0,52);
                var current=new GiftRun();
                current.Result(ledger,"Infinity",add,true);
                current.Result(ledger,"Infinity",add,true);
                int extra=rng.Next(0,10);
                current.Result(ledger,"Infinity",add+extra,true);
                sum+=add+extra;
                var p=ledger.Read();
                int consumed=p.Saved;
                for(int j=0;j<p.Purchased;j++) consumed+=WishList.Cost(j);
                Is(stream.Bank+consumed+ledger.WaitingCoins==1000+sum && consumed+ledger.WaitingCoins==Math.Min(cost+1800,sum/2),"Conservation "+i);
                if (p.Delivered<p.Purchased && rng.Next(3)==0) ledger.Confirm(tail++);
                stream=stream.Copy(); ledger=new GiftBook(stream);
            }
            foreach (int fps in new[]{30,60})
            foreach (int speed in new[]{1,2})
            {
                float t=-4; int hits=0, bells=0, queued=0;
                bool[] shots=new bool[5];
                while (t<GiftTiming.Next)
                {
                    float old=t;
                    t+=(float)speed/fps;
                    shots[GiftTiming.Shot(t)]=true;
                    if (GiftTiming.Cross(old,t,GiftTiming.Handoff)) hits++;
                    if (GiftTiming.Cross(old,t,GiftTiming.Light)) bells++;
                    if (GiftTiming.Cross(old,t,GiftTiming.Next)) queued++;
                }
                Is(hits==1 && bells==1 && queued==1 && Array.TrueForAll(shots,x=>x),"Timing "+fps+" / "+speed);
            }
            return "PASS  " + checks + " accounting, recovery, conservation and timing assertions";
        }
    }
}
