// Engine-independent ledger. Runtime and QA use these same operations.
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Security.Cryptography;

namespace SantaEndless.Gifts
{
    public enum Present { Chocolates, Teddy, ToyCar, Football, ToyTrain, Bicycle }

    public sealed class GiftStreetDefinition
    {
        public readonly string Id, Name, Resource;
        public readonly bool FirstGiftFree;
        readonly Present[] wishes;
        readonly int[] prices;
        public GiftStreetDefinition(string id, string name, string resource, bool free,Present[] gifts=null,int[] costs=null)
        { Id=id; Name=name; Resource=resource; FirstGiftFree=free;wishes=gifts==null?null:(Present[])gifts.Clone();prices=costs==null?null:(int[])costs.Clone();if((wishes!=null&&wishes.Length!=10)||(prices!=null&&prices.Length!=10))throw new InvalidDataException("Each street needs ten wishes"); }
        public Present At(int house)=>wishes==null?WishList.At(house):wishes[house];
        public int Cost(int house) => FirstGiftFree && house==0 ? 0 : prices==null?WishList.Price(At(house)):prices[house];
    }

    public static class WishList
    {
        public const string FirstStreet="gift-street", SecondStreet="lantern-lane";
        static GiftStreetDefinition[] Streets={
            new GiftStreetDefinition(FirstStreet,"SANTA'S GIFT STREET","GiftStreet/Street",true),
            new GiftStreetDefinition(SecondStreet,"LANTERN LANE","GiftStreet/LanternLane",false)
        };
        // Existing v1 indices retain their exact identity and order.
        static readonly Present[] Order={Present.Chocolates,Present.Teddy,Present.ToyCar,Present.Football,Present.ToyTrain,Present.Chocolates,Present.Teddy,Present.ToyCar,Present.Football,Present.Bicycle};
        static readonly int[] Prices={50,100,150,200,300,500};
        public static int Count=>Order.Length;
        public static int StreetCount=>Streets.Length;
        public static void Configure(GiftStreetDefinition[] definitions)
        {
            if(definitions==null||definitions.Length<2||definitions[0].Id!=FirstStreet||definitions[1].Id!=SecondStreet)throw new InvalidDataException("Stable initial street IDs required");
            for(int i=0;i<definitions.Length;i++){if(definitions[i]==null||string.IsNullOrWhiteSpace(definitions[i].Id)||string.IsNullOrWhiteSpace(definitions[i].Name)||string.IsNullOrWhiteSpace(definitions[i].Resource)||definitions[i].FirstGiftFree!=(i==0))throw new InvalidDataException("Street data missing/invalid");for(int j=0;j<i;j++)if(definitions[j].Id==definitions[i].Id)throw new InvalidDataException("Duplicate street ID");for(int h=0;h<Count;h++)if(definitions[i].Cost(h)<0||(definitions[i].Cost(h)==0&&!(i==0&&h==0)))throw new InvalidDataException("Invalid wish price");}
            Streets=(GiftStreetDefinition[])definitions.Clone();
        }
        public static GiftStreetDefinition Street(int index)
        { if(index<0||index>=Streets.Length)throw new InvalidDataException("Unknown Gift Street");return Streets[index]; }
        public static int StreetIndex(string id)
        { for(int i=0;i<Streets.Length;i++)if(Streets[i].Id==id)return i;throw new InvalidDataException("Unknown Gift Street ID"); }
        public static Present At(int house)=>Order[house];
        public static Present At(int street,int house)=>Street(street).At(house);
        public static int Price(Present present)=>Prices[(int)present];
        public static int Cost(int house)=>Street(0).Cost(house);
        public static string HouseId(string street,int house)
        { StreetIndex(street);if(house<0||house>=Count)throw new ArgumentOutOfRangeException(nameof(house));return street+"/house-"+(house+1).ToString(CultureInfo.InvariantCulture); }
        public static string Name(int house)
        { switch(At(house)){case Present.ToyCar:return "TOY CAR";case Present.ToyTrain:return "TOY TRAIN";case Present.Teddy:return "TEDDY BEAR";default:return At(house).ToString().ToUpperInvariant();} }
    }

    public struct GiftProgress
    {
        public int Purchased { get; internal set; }
        public int Delivered { get; internal set; }
        public int Saved { get; internal set; }
        public int Quarter { get; internal set; }
        public bool FinaleSeen { get; internal set; }
        public int StreetIndex { get; internal set; }
        public string StreetId=>WishList.Street(StreetIndex).Id;
        public int Ready=>Purchased-Delivered;
        public bool FinalePending=>Delivered==WishList.Count&&!FinaleSeen;
        public bool Pending=>Ready>0||FinalePending;
        public int NextCost=>Purchased==WishList.Count?0:WishList.Street(StreetIndex).Cost(Purchased);
        // Units remain quarters for exact migration of old fractional progress.
        // Return whole coins that did not fit on this street.
        internal int SpendSavings(int available)
        {
            if (available < 0) throw new ArgumentOutOfRangeException(nameof(available));
            while (Purchased < WishList.Count)
            {
                int take = Math.Min(available, NextCost - Saved);
                available -= take;
                Saved += take;
                if (Saved < NextCost) break;
                Purchased++;
                Saved = 0;
            }
            return available;
        }
        internal bool Confirm(int index)
        { if(index!=Delivered||Delivered>=Purchased)return false;Delivered++;return true; }
        internal void SkipPaidRoute(){Delivered=Purchased;FinaleSeen=Delivered==WishList.Count;}
        public string Encode()=>string.Format(CultureInfo.InvariantCulture,"{0}:{1}:{2}:{3}:{4}:{5}",StreetIndex==0?"v1":"view/"+StreetId,Purchased,Delivered,Saved,Quarter,FinaleSeen?1:0);
        internal static int Number(string s)
        { if(!int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out int n)||n.ToString(CultureInfo.InvariantCulture)!=s)throw new InvalidDataException("Invalid Gift Street number");return n; }
        internal void Validate()
        {
            if(Purchased<0||Purchased>WishList.Count||Delivered<0||Delivered>Purchased||Saved<0||Quarter<0||Quarter>3||(FinaleSeen&&Delivered!=WishList.Count)||(Purchased==WishList.Count&&(Saved!=0||Quarter!=0))||(Purchased<WishList.Count&&NextCost>0&&Saved>=NextCost)||(StreetIndex==0&&Purchased==0&&(Saved!=0||Quarter!=0)))
                throw new InvalidDataException("Inconsistent Gift Street progress");
        }
        public static GiftProgress Parse(string text)
        {
            if(string.IsNullOrEmpty(text))return default;var a=text.Split(':');if(a.Length!=6||a[0]!="v1")throw new InvalidDataException("Unknown Gift Street progress");
            var p=new GiftProgress{StreetIndex=0,Purchased=Number(a[1]),Delivered=Number(a[2]),Saved=Number(a[3]),Quarter=Number(a[4]),FinaleSeen=Number(a[5])==1};
            p.Validate();if(p.Encode()!=text)throw new InvalidDataException("Noncanonical Gift Street progress");return p;
        }
    }

    public interface IGiftStore
    {
        int Bank { get; set; }
        string State { get; set; }
        string Journal { get; set; }
        void Flush();
    }

    // A quote is bound to one exact ledger and spendable balance. Never trust a UI price.
    public sealed class GiftQuote
    {
        public string StreetId { get; }
        public int House { get; }
        public int Price { get; }
        public int Savings { get; }
        public int Balance { get; }
        public int Due => Price - Savings;
        public bool Affordable => Balance >= Due;
        internal string Snapshot { get; }
        internal GiftQuote(GiftProgress p, int bank, string snapshot)
        {
            StreetId = p.StreetId;
            House = p.Purchased;
            Price = p.NextCost;
            Savings = p.Saved;
            Balance = bank;
            Snapshot = snapshot;
        }
    }

    // Each transaction journals absolute values. Migration never changes the bank.
    public sealed class GiftBook
    {
        sealed class Save
        {
            static GiftProgress[] Empty(){var p=new GiftProgress[WishList.StreetCount];for(int i=0;i<p.Length;i++)p[i]=new GiftProgress{StreetIndex=i};return p;}
            public GiftProgress[] Streets=Empty();
            public bool Intro,Settled;
            public string Run="";
            public int Credited,Reserved;
            // Unspent savings held while the next street is still locked. No locked purchases.
            public int HeldQuarters;
            public int FutureCost()
            {
                int sum = 0;
                for (int i = Active + 1; i < Streets.Length; i++)
                    for (int j = 0; j < WishList.Count; j++)
                        sum = checked(sum + WishList.Street(i).Cost(j));
                return sum;
            }
            public void Allocate(long units, bool reserveAhead)
            {
                var p = Streets[Active];
                HeldQuarters = 0;
                p.Quarter = 0;
                int left = p.SpendSavings(checked((int)(units / 4)));
                if (p.Purchased < WishList.Count) p.Quarter = (int)(units % 4);
                else if (reserveAhead)
                    HeldQuarters = checked((int)Math.Min(4L * FutureCost(), 4L * left + units % 4));
                Streets[Active] = p;
            }
            public int Reserve(int earned, bool reserveAhead)
            {
                // An old 1/4 or 3/4 is preserved. Each NEW coin adds two quarters.
                var p = Streets[Active];
                int oldHeld = HeldQuarters;
                if (p.Purchased == WishList.Count && !reserveAhead) return 0;
                long units = 2L * earned + p.Quarter + oldHeld;
                int limit = checked(-p.Saved + (reserveAhead ? FutureCost() : 0));
                for (int i = p.Purchased; i < WishList.Count; i++)
                    limit = checked(limit + WishList.Street(Active).Cost(i));
                units = Math.Min(units, 4L * limit);
                Allocate(units, reserveAhead);
                return checked((int)(units / 4) - oldHeld / 4);
            }
            public int BuyNext()
            {
                int index = Active;
                var p = Streets[index];
                if (p.Purchased == WishList.Count) throw new InvalidDataException("Every active wish is funded.");
                int debit = p.NextCost - p.Saved;
                if (index == 0 && !Intro) Intro = true;
                p.Saved = 0;
                p.Purchased++;
                if (p.Purchased == WishList.Count)
                {
                    HeldQuarters = FutureCost() > 0 ? p.Quarter : 0;
                    p.Quarter = 0;
                }
                Streets[index] = p;
                return debit;
            }
            public int Active{get{for(int i=0;i<Streets.Length-1;i++)if(!Streets[i].FinaleSeen)return i;return Streets.Length-1;}}
            public int Completed{get{int n=0;foreach(var p in Streets)if(p.FinaleSeen)n++;return n;}}
            public Save Copy()=>new Save{Streets=(GiftProgress[])Streets.Clone(),Intro=Intro,Settled=Settled,Run=Run,Credited=Credited,Reserved=Reserved,HeldQuarters=HeldQuarters};
            public string Encode()
            {
                var text=new StringBuilder("v3:").Append(Intro?1:0).Append(':').Append(Streets.Length);
                foreach(var p in Streets)text.Append(':').Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(p.StreetId))).Append(':').Append(p.Purchased).Append(':').Append(p.Delivered).Append(':').Append(p.Saved).Append(':').Append(p.Quarter).Append(':').Append(p.FinaleSeen?1:0);
                return text.Append(':').Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(Run))).Append(':').Append(Credited).Append(':').Append(Reserved).Append(':').Append(Settled?1:0).Append(':').Append(HeldQuarters).ToString();
            }
            public static Save Parse(string text)
            {
                if(string.IsNullOrEmpty(text)||text.StartsWith("v1:",StringComparison.Ordinal)){var p=GiftProgress.Parse(text);var legacy=new Save{Intro=p.Purchased>0};legacy.Streets[0]=p;return legacy;}
                var a=text.Split(':');bool v3 = a[0]=="v3";if(a.Length<7||(!v3 && a[0]!="v2"))throw new InvalidDataException("Unknown Gift Street save version");
                int N(int i)=>GiftProgress.Number(a[i]);
                int count=N(2),r=3+count*6;if(count<2||count>WishList.StreetCount||a.Length!=r+(v3?5:4))throw new InvalidDataException("Street catalog/save mismatch");
                string Decode(string value){try{var decoded=Encoding.UTF8.GetString(Convert.FromBase64String(value));if(Convert.ToBase64String(Encoding.UTF8.GetBytes(decoded))!=value)throw new FormatException();return decoded;}catch(FormatException e){throw new InvalidDataException("Invalid gift identity",e);}}
                var s=new Save{Intro=N(1)==1,Run=Decode(a[r]),Credited=N(r+1),Reserved=N(r+2),Settled=N(r+3)==1,HeldQuarters=v3?N(r+4):0};bool locked=false;
                for(int i=0;i<count;i++){int o=3+i*6;string id=Decode(a[o]);if(WishList.Street(i).Id!=id||N(o+5)>1)throw new InvalidDataException("Street identity/state mismatch");s.Streets[i]=new GiftProgress{StreetIndex=i,Purchased=N(o+1),Delivered=N(o+2),Saved=N(o+3),Quarter=N(o+4),FinaleSeen=N(o+5)==1};var p=s.Streets[i];p.Validate();if(locked&&(p.Purchased!=0||p.Saved!=0||p.Quarter!=0))throw new InvalidDataException("Locked street has funds");locked|=!p.FinaleSeen;}
                if (s.HeldQuarters != 0 && (s.Streets[s.Active].Purchased != WishList.Count ||
                    s.HeldQuarters > 4L * s.FutureCost()))
                    throw new InvalidDataException("Invalid waiting gift savings");
                if(s.Run.Length>128||s.Reserved>s.Credited||(!s.Settled&&(s.Credited!=0||s.Reserved!=0))||(s.Run.Length==0&&s.Settled)||s.Intro!=(s.Streets[0].Purchased>0)||N(1)>1||N(r+3)>1)
                    throw new InvalidDataException("Inconsistent two-street save");return s;
            }
        }
        readonly IGiftStore store;
        internal GiftVisit ActiveVisit;
        public GiftBook(IGiftStore store){this.store=store??throw new ArgumentNullException(nameof(store));}
        Save Load(){Recover();string raw=store.State??"";var s=Save.Parse(raw);if(!raw.StartsWith("v3:",StringComparison.Ordinal)){Commit(store.Bank,s);s=Save.Parse(store.State);}return s;}
        public GiftProgress Read(){var s=Load();return s.Streets[s.Active];}
        public GiftProgress ReadStreet(string id)=>Load().Streets[WishList.StreetIndex(id)];
        public int CompletedStreets=>Load().Completed;
        public bool IntroGranted=>Load().Intro;
        public bool Unlocked(string id){int i=WishList.StreetIndex(id);return i==0||Load().Streets[i-1].FinaleSeen;}
        public string ActiveStreetId{get{var s=Load();return WishList.Street(s.Active).Id;}}
        public int WaitingCoins => Load().HeldQuarters / 4;
        public GiftQuote QuoteNext()
        {
            var s = Load();
            var p = s.Streets[s.Active];
            return p.Purchased == WishList.Count ? null : new GiftQuote(p, store.Bank, s.Encode());
        }
        public bool TryBuy(GiftQuote offer)
        {
            if (offer == null || !offer.Affordable || ActiveVisit != null) return false;
            var current = Load();
            var p = current.Streets[current.Active];
            if (offer.Snapshot != current.Encode() || store.Bank != offer.Balance ||
                p.StreetId != offer.StreetId || p.Purchased != offer.House ||
                p.NextCost != offer.Price || p.Saved != offer.Savings) return false;
            int due = current.BuyNext();
            if (due != offer.Due || due < 0 || due > store.Bank) return false;
            Commit(checked(offer.Balance - due), current, true);
            return true;
        }
        public string CurrentRunId=>Load().Run;
        public string Encode()=>Load().Encode();
        public void Recover()
        {
            string pending = store.Journal;
            if (string.IsNullOrEmpty(pending)) return;
            var f = pending.Split('|');
            bool purchase = f[0] == "buy3";
            if ((f.Length != 5 || f[0] != "j1") && (f.Length != 6 || (f[0] != "j2" && !purchase)))
                throw new InvalidDataException("Unknown Gift Street journal");
            if (f[0] != "j1" && Checksum(string.Join("|", f, 0, 5)) != f[5])
                throw new InvalidDataException("Gift recovery checksum mismatch");
            int before = GiftProgress.Number(f[1]), after = GiftProgress.Number(f[2]);
            var old = Save.Parse(f[3]);
            var next = Save.Parse(f[4]);
            var live = Save.Parse(store.State);
            if (purchase)
            {
                var derived = old.Copy();
                int due = derived.BuyNext();
                if (due < 0 || due > before || before - due != after || derived.Encode() != next.Encode())
                    throw new InvalidDataException("Purchase does not match one exact wish");
            }
            else if (before > after)
                throw new InvalidDataException("Unexpected gift credit debit");
            bool monotone = true;
            for (int i = 0; i < WishList.StreetCount; i++)
            {
                var a = old.Streets[i]; var b = next.Streets[i];
                monotone &= b.Purchased >= a.Purchased && b.Delivered >= a.Delivered && (!a.FinaleSeen || b.FinaleSeen);
            }
            if (!monotone || (store.Bank != before && store.Bank != after) ||
                (live.Encode() != old.Encode() && live.Encode() != next.Encode()))
                throw new InvalidDataException("Gift recovery conflict. Existing balances preserved.");
            // A legacy journal is resolved into its original v1 key before native migration.
            if(f[0]=="j1"){
                var a=GiftProgress.Parse(f[3]);var b=GiftProgress.Parse(f[4]);if(b.Delivered!=a.Delivered||b.Purchased<a.Purchased)throw new InvalidDataException("Invalid legacy gift journal");
                store.Bank=after;store.State=b.Encode();store.Flush();store.Journal="";store.Flush();
            } else Apply(after, f[4]); // Preserve the exact previous schema when replaying an older journal.
        }
        void Apply(int bank, string next)
        {
            store.Bank = bank;
            store.State = next;
            store.Flush();
            store.Journal = "";
            store.Flush();
        }
        static string Checksum(string payload)
        { using(var h=SHA256.Create()){var data=h.ComputeHash(Encoding.UTF8.GetBytes(payload));return BitConverter.ToString(data).Replace("-","").ToLowerInvariant();} }
        void Commit(int bank, Save next, bool purchase = false)
        {
            int before = store.Bank;
            if (before < 0 || bank < 0 || (!purchase && bank < before))
                throw new InvalidDataException("Unexpected gift transaction balance");
            string old = store.State ?? "";
            string encoded = next.Encode();
            if (old == encoded && before == bank) return;
            string type = purchase ? "buy3" : "j2";
            string journal = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}", type, before, bank, old, encoded);
            store.Journal = journal + "|" + Checksum(journal);
            store.Flush();
            Apply(bank, encoded);
        }
        internal void BeginRun(string id)
        { if(string.IsNullOrEmpty(id)||id.Length>128)throw new ArgumentException("Run identity required");var s=Load();if(s.Run==id)return;s.Run=id;s.Credited=s.Reserved=0;s.Settled=false;Commit(store.Bank,s); }
        internal bool CreditResult(string id,int total,bool ready,out int credited,out int reserved,bool reserveAhead=true)
        {
            var s=Load();credited=s.Credited;reserved=s.Reserved;if(s.Run!=id)return false;if(total<0)throw new InvalidDataException("Negative result");if(s.Settled&&total<=s.Credited)return false;
            int delta=checked(total-s.Credited);var p=s.Streets[s.Active];int used=0;
            if(ready){if(s.Active==0&&!s.Intro){s.Intro=true;p.Purchased=1;}s.Streets[s.Active]=p;used=s.Reserve(delta,reserveAhead);}
            s.Credited=total;s.Reserved=checked(s.Reserved+used);s.Settled=true;int bank=checked(store.Bank+(delta-used));Commit(bank,s);credited=total;reserved=s.Reserved;return true;
        }
        public bool Confirm(int house)=>Confirm(ActiveStreetId,house);
        public bool Confirm(string streetId,int house)
        {
            var s=Load();int street=WishList.StreetIndex(streetId);if(street!=s.Active)return false;var p=s.Streets[street];if(!p.Confirm(house))return false;s.Streets[street]=p;Commit(store.Bank,s);return true;
        }
        public void FinishPaid()=>FinishPaid(ActiveStreetId);
        public void FinishPaid(string streetId)
        {
            var s=Load();int street=WishList.StreetIndex(streetId);if(street!=s.Active)return;var p=s.Streets[street];if(!p.Pending)return;p.SkipPaidRoute();s.Streets[street]=p;
            if (s.Active != street && s.HeldQuarters > 0) s.Allocate(s.HeldQuarters, true);
            Commit(store.Bank,s);
        }
    }

    public sealed class GiftRun
    {
        public string Id { get; }
        public int Credited { get; private set; }
        public int ForGifts { get; private set; }
        bool begun;
        public GiftRun():this(Guid.NewGuid().ToString("N")){}
        public GiftRun(string id){Id=id;}
        public static bool Eligible(string route)=>route=="Infinity" || route=="NoEnemy" ||
            route=="Levels1" || route=="Levels2" || route=="Levels3";
        public void Begin(GiftBook book){if(begun)return;book.BeginRun(Id);begun=true;}
        public bool Result(GiftBook book,string route,int total,bool ready,bool reserveAhead=true)
        {
            if(!Eligible(route)||total<0)return false;if(begun&&book.CurrentRunId!=Id)return false;Begin(book);
            bool changed=book.CreditResult(Id,total,ready,out int credited,out int reserved,reserveAhead);Credited=credited;ForGifts=reserved;return changed;
        }
    }

    // A cancelled generation cannot finish a queue or confirm a later visit.
    // No financial operation occurs when a visit is created or cancelled.
    public sealed class GiftVisit
    {
        readonly GiftBook book;
        public string StreetId { get; }
        public long Generation { get; }
        public bool Active { get; private set; }=true;
        public GiftVisit(GiftBook book,string streetId,long generation)
        { if(!book.Unlocked(streetId))throw new InvalidOperationException("Street locked");this.book=book;StreetId=streetId;Generation=generation;book.ActiveVisit=this; }
        public GiftProgress Progress=>book.ReadStreet(StreetId);
        bool Current=>Active&&ReferenceEquals(book.ActiveVisit,this)&&book.ActiveVisit.Generation==Generation&&book.ActiveStreetId==StreetId;
        public bool Confirm(int house)=>Current&&book.Confirm(StreetId,house);
        public bool FinishPaid(){if(!Current)return false;book.FinishPaid(StreetId);Cancel();return true;}
        public void Cancel(){Active=false;if(ReferenceEquals(book.ActiveVisit,this))book.ActiveVisit=null;}
    }
}
