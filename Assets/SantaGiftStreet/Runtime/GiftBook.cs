// Engine-independent. Included in the Editor checks and the standalone test harness.
using System;
using System.Globalization;
using System.IO;

namespace SantaEndless.Gifts
{
    public enum Present { Chocolates, Teddy, ToyCar, Football, ToyTrain, Bicycle }

    public static class WishList
    {
        // Version 1 save indices refer to this order. Append or migrate, never reorder in place.
        static readonly Present[] Order = {
            Present.Chocolates, Present.Teddy, Present.ToyCar, Present.Football,
            Present.ToyTrain, Present.Chocolates, Present.Teddy, Present.ToyCar,
            Present.Football, Present.Bicycle
        };
        static readonly int[] Prices = {50, 100, 150, 200, 300, 500};
        public static int Count => Order.Length;
        public static Present At(int house) => Order[house];
        public static int Cost(int house) => house == 0 ? 0 : Prices[(int)Order[house]];
        public static string Name(int house)
        {
            switch (At(house))
            {
                case Present.ToyCar: return "TOY CAR";
                case Present.ToyTrain: return "TOY TRAIN";
                case Present.Teddy: return "TEDDY BEAR";
                default: return At(house).ToString().ToUpperInvariant();
            }
        }
    }

    // Purchased and delivered are exclusive high-water marks, never per-visit callbacks.
    public struct GiftProgress
    {
        public int Purchased { get; private set; }
        public int Delivered { get; private set; }
        public int Saved { get; private set; }   // Whole coins towards the next wish.
        public int Quarter { get; private set; } // Remainder in quarters, not spendable currency.
        public bool FinaleSeen { get; private set; }
        public bool Pending => Purchased > Delivered || (Delivered == WishList.Count && !FinaleSeen);

        internal int Fund(int earned)
        {
            if (earned < 0) throw new ArgumentOutOfRangeException(nameof(earned));
            if (Purchased == WishList.Count) return 0;
            long quarters = (long)earned + Quarter;
            int available = (int)(quarters / 4);
            Quarter = (int)(quarters % 4);
            int used = 0;
            while (Purchased < WishList.Count)
            {
                int missing = WishList.Cost(Purchased) - Saved;
                int take = Math.Min(available, missing);
                available -= take;
                Saved += take;
                used += take;
                if (Saved < WishList.Cost(Purchased)) break;
                Purchased++;
                Saved = 0;
            }
            if (Purchased == WishList.Count) Quarter = 0;
            return used;
        }

        internal bool Confirm(int index)
        {
            if (index != Delivered || Delivered >= Purchased) return false;
            Delivered++;
            return true;
        }

        internal void SkipPaidRoute()
        {
            Delivered = Purchased;
            FinaleSeen = Delivered == WishList.Count;
        }

        public string Encode()
        {
            return string.Format(CultureInfo.InvariantCulture, "v1:{0}:{1}:{2}:{3}:{4}",
                Purchased, Delivered, Saved, Quarter, FinaleSeen ? 1 : 0);
        }

        internal static int Number(string s)
        {
            if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int n))
                throw new InvalidDataException("Invalid Gift Street save number");
            return n;
        }

        public static GiftProgress Parse(string text)
        {
            if (string.IsNullOrEmpty(text)) return default;
            var a = text.Split(':');
            if (a.Length != 6 || a[0] != "v1") throw new InvalidDataException("Unknown Gift Street save");
            var p = new GiftProgress {Purchased = Number(a[1]), Delivered = Number(a[2]),
                Saved = Number(a[3]), Quarter = Number(a[4]), FinaleSeen = Number(a[5]) == 1};
            if (text != p.Encode() || p.Purchased > WishList.Count || p.Delivered > p.Purchased ||
                p.Quarter > 3 || (p.FinaleSeen && p.Delivered != WishList.Count) ||
                (p.Purchased == 0 && (p.Saved != 0 || p.Quarter != 0)) ||
                (p.Purchased == WishList.Count && (p.Saved != 0 || p.Quarter != 0)) ||
                (p.Purchased > 0 && p.Purchased < WishList.Count && p.Saved >= WishList.Cost(p.Purchased)))
                throw new InvalidDataException("Inconsistent Gift Street save");
            return p;
        }
    }

    public interface IGiftStore
    {
        int Bank { get; set; }
        string State { get; set; }
        string Journal { get; set; }
        void Flush();
    }

    public sealed class GiftBook
    {
        readonly IGiftStore store;
        public GiftBook(IGiftStore store) { this.store = store; }
        public GiftProgress Read() { Recover(); return GiftProgress.Parse(store.State); }

        // Recover a torn write without replaying an additive credit. Never overwrite an unrelated bank.
        public void Recover()
        {
            string pending = store.Journal;
            if (string.IsNullOrEmpty(pending)) return;
            var fields = pending.Split('|');
            if (fields.Length != 5 || fields[0] != "j1")
                throw new InvalidDataException("Unknown Gift Street recovery record");
            int before = GiftProgress.Number(fields[1]);
            int after = GiftProgress.Number(fields[2]);
            var oldState = GiftProgress.Parse(fields[3]);
            var next = GiftProgress.Parse(fields[4]);
            string live = GiftProgress.Parse(store.State).Encode();
            if (before > after || next.Delivered != oldState.Delivered || next.Purchased < oldState.Purchased ||
                (store.Bank != before && store.Bank != after) ||
                (live != oldState.Encode() && live != next.Encode()))
                throw new InvalidDataException("Gift recovery conflict. Existing balances preserved.");
            Apply(after, next);
        }

        void Apply(int after, GiftProgress p)
        {
            store.Bank = after;
            store.State = p.Encode();
            store.Flush();
            store.Journal = "";
            store.Flush();
        }

        internal int Credit(int earned, bool cityReady)
        {
            var p = Read();
            int before = store.Bank;
            if (before < 0 || earned < 0) throw new InvalidDataException("Unexpected negative balance");
            string prior = p.Encode();
            int giftCoins = cityReady ? p.Fund(earned) : 0;
            int after = checked(before + (earned - giftCoins));
            if (before == after && p.Encode() == prior) return 0;
            store.Journal = string.Format(CultureInfo.InvariantCulture, "j1|{0}|{1}|{2}|{3}",
                before, after, prior, p.Encode());
            store.Flush();
            Apply(after, p);
            return giftCoins;
        }

        public bool Confirm(int house)
        {
            var p = Read();
            if (!p.Confirm(house)) return false;
            store.State = p.Encode();
            store.Flush();
            return true;
        }

        // Used for explicit skip, or once the finished street's finale has actually played.
        public void FinishPaid()
        {
            var p = Read();
            if (!p.Pending) return;
            p.SkipPaidRoute();
            store.State = p.Encode();
            store.Flush();
        }
    }

    // One instance per SantaGameUI. The same run survives the record dialog and every revive.
    public sealed class GiftRun
    {
        public int Credited { get; private set; }
        public int ForGifts { get; private set; }
        bool started;
        public static bool Eligible(string route) => route == "Infinity" || route == "NoEnemy";

        public bool Result(GiftBook book, string route, int total, bool cityReady)
        {
            if (!Eligible(route) || total < 0 || (started && total <= Credited)) return false;
            int added = book.Credit(total - Credited, cityReady);
            ForGifts += added;
            Credited = total;
            started = true;
            return true;
        }
    }
}
