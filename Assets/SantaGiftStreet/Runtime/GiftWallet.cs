using System;
using UnityEngine;

namespace SantaEndless.Gifts
{
    public static class GiftWallet
    {
        sealed class Preferences : IGiftStore
        {
            const string StateKey = "Santa.GiftStreet.v1";
            const string PendingKey = "Santa.GiftStreet.Pending.v1";
            public int Bank { get => D3GameData.LoadCoin(); set => D3GameData.SaveCoin(value); }
            public string State { get => PlayerPrefs.GetString(StateKey, ""); set => PlayerPrefs.SetString(StateKey, value); }
            public string Journal
            {
                get => PlayerPrefs.GetString(PendingKey, "");
                set { if (string.IsNullOrEmpty(value)) PlayerPrefs.DeleteKey(PendingKey);
                      else PlayerPrefs.SetString(PendingKey, value); }
            }
            public void Flush() => PlayerPrefs.Save();
        }

        public static readonly GiftBook Book = new GiftBook(new Preferences());
        public static bool Blocked { get; private set; }
        static bool presentationFault;
        public static bool Ready
        {
            get
            {
                if (Blocked || presentationFault) return false;
                var permit = Resources.Load<GiftPermit>(GiftPermit.Key);
                return permit && permit.approved;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RecoverAtBoot()
        {
            Blocked = false;
            presentationFault = false;
            try { Book.Read(); }
            catch (Exception e) { Fault(e); }
        }

        public static void Fault(Exception error)
        {
            Blocked = true;
            Debug.LogError("Gift Street save paused to preserve balances. " + error);
        }
        public static void PresentationFault(string error)
        {
            presentationFault = true;
            Debug.LogError("Gift Street retained paid deliveries. " + error);
        }

        public static void Result(GiftRun run, string route, D3GameAttribute a)
        {
            if (Blocked || !a || !GiftRun.Eligible(route)) return;
            try
            {
                if (run.Result(Book, route, checked((int)a.coin), Ready))
                    a.Totalcoin = D3GameData.LoadCoin();
            }
            catch (Exception e) { Fault(e); }
        }
    }
}
