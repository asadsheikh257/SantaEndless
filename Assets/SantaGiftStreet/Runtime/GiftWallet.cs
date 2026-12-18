using System;
using System.IO;
using UnityEngine;

namespace SantaEndless.Gifts
{
    public static class GiftWallet
    {
        public const string LegacyState="Santa.GiftStreet.v1", LegacyPending="Santa.GiftStreet.Pending.v1";
        public const string PriorState="Santa.GiftStreet.v2", PriorPending="Santa.GiftStreet.Pending.v2";
        public const string PriorMigration="Santa.GiftStreet.Migrated.v2";
        public const string StateKey="Santa.GiftStreet.v3", PendingKey="Santa.GiftStreet.Pending.v3";
        public const string MigrationKey="Santa.GiftStreet.Migrated.v3", RollbackKey="Santa.GiftStreet.Rollback.v1";
        public const string PresentationKey="Santa.GiftStreet.PresentationFault.v2";
        sealed class Preferences : IGiftStore
        {
            readonly int version;
            readonly string key, pending;
            public Preferences(int version=3)
            {
                this.version=version;
                key=version==1?LegacyState:version==2?PriorState:StateKey;
                pending=version==1?LegacyPending:version==2?PriorPending:PendingKey;
            }
            public int Bank { get=>D3GameData.LoadCoin(); set=>D3GameData.SaveCoin(value); }
            public string State {
                get {
                    if (version==1) return PlayerPrefs.GetString(key,"");
                    if (PlayerPrefs.HasKey(key))
                    {
                        var state=PlayerPrefs.GetString(key,"");
                        if (string.IsNullOrEmpty(state) || !state.StartsWith("v"+version+":",StringComparison.Ordinal))
                            throw new InvalidDataException("Missing or invalid migrated Gift Street state");
                        return state;
                    }
                    if (PlayerPrefs.HasKey(version==3?MigrationKey:PriorMigration))
                        throw new InvalidDataException("Migrated Gift Street state is missing. Restore the protected save.");
                    return new Preferences(version-1).State;
                }
                set=>PlayerPrefs.SetString(key,value);
            }
            public string Journal {
                get=>PlayerPrefs.GetString(pending,"");
                set {if(string.IsNullOrEmpty(value))PlayerPrefs.DeleteKey(pending);else PlayerPrefs.SetString(pending,value);}
            }
            public void Flush()=>PlayerPrefs.Save();
        }
        [Serializable] sealed class Catalog {public Street[] streets;}
        [Serializable] sealed class Street {public string id,name,resource;public bool firstGiftFree;public Present[] wishes;public int[] costs;}
        public static readonly GiftBook Book=new GiftBook(new Preferences());
        public static bool Blocked {get;private set;}
        static bool presentationFault,frontEndValidated,catalogValid;
        public static bool PresentationFailed=>presentationFault;
        public static bool Ready=>CanPresent&&!presentationFault;
        public static bool CanPresent => !Blocked && frontEndValidated && catalogValid && Available(Book.ActiveStreetId);
        static bool Available(string id)
        {
            var permit=Resources.Load<GiftPermit>(GiftPermit.Key);
            if (!permit || !permit.Approves(id)) return false;
#if UNITY_EDITOR
            if (!File.Exists("Assets/SantaGiftStreet/Resources/"+WishList.Street(WishList.StreetIndex(id)).Resource+".prefab")) return false;
#endif
            return true;
        }
        static bool CanHoldForLater()
        {
            for (int i=WishList.StreetIndex(Book.ActiveStreetId)+1; i<WishList.StreetCount; i++)
                if (!Available(WishList.Street(i).Id)) return false;
            return true;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RecoverAtBoot()
        {
            Blocked=frontEndValidated=catalogValid=false;presentationFault=PlayerPrefs.GetInt(PresentationKey,0)!=0;
            try {
                var source=Resources.Load<TextAsset>("GiftStreet/Catalog");
                if(source){var c=JsonUtility.FromJson<Catalog>(source.text);if(c?.streets==null)throw new InvalidDataException("Missing street definitions");var definitions=new GiftStreetDefinition[c.streets.Length];for(int i=0;i<definitions.Length;i++){var s=c.streets[i];definitions[i]=new GiftStreetDefinition(s.id,s.name,s.resource,s.firstGiftFree,s.wishes,s.costs);}WishList.Configure(definitions);catalogValid=true;}
                RecoverAndMigrate();
            }catch(Exception e){Fault(e);}
        }
        public static void RecoverAndMigrate()
        {
            // Finish old journals against their original keys once. v1/v2 remain private rollback inputs.
            if(!PlayerPrefs.HasKey(StateKey) && !PlayerPrefs.HasKey(MigrationKey))
            {
                if (!PlayerPrefs.HasKey(PriorState) && !PlayerPrefs.HasKey(PriorMigration))
                {
                    if (!PlayerPrefs.HasKey(RollbackKey))
                    {
                        PlayerPrefs.SetString(RollbackKey,"bank="+D3GameData.LoadCoin()+"\nstate="+PlayerPrefs.GetString(LegacyState,"")+"\njournal="+PlayerPrefs.GetString(LegacyPending,""));
                        PlayerPrefs.Save();
                    }
                    new GiftBook(new Preferences(1)).Recover();
                }
                new GiftBook(new Preferences(2)).Recover();
            }
            Book.Read();
            if(!PlayerPrefs.HasKey(MigrationKey)){PlayerPrefs.SetInt(MigrationKey,3);PlayerPrefs.Save();}
        }
        public static void ValidatePresentation(bool valid){frontEndValidated=valid;}
        public static void RestorePresentation(){presentationFault=false;PlayerPrefs.DeleteKey(PresentationKey);PlayerPrefs.Save();}
        public static void Fault(Exception error){Blocked=true;Debug.LogError("Gift Street save paused to preserve balances. "+error);}
        public static void PresentationFault(string error){presentationFault=true;PlayerPrefs.SetInt(PresentationKey,1);PlayerPrefs.Save();Debug.LogError("Gift Street retained paid deliveries. "+error);}
        public static void BeginRun(GiftRun run){if(Blocked)return;try{run.Begin(Book);}catch(Exception e){Fault(e);}}
        public static void Result(GiftRun run,string route,D3GameAttribute a)
        {
            if(Blocked||!a||!GiftRun.Eligible(route))return;
            try
            {
                bool ready=Ready;
                if (run.Result(Book,route,checked((int)a.coin),ready,ready && CanHoldForLater()))
                    a.Totalcoin=D3GameData.LoadCoin();
            }
            catch(Exception e){Fault(e);}
        }
    }
}
