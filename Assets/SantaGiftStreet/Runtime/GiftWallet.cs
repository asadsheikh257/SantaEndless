using System;
using System.IO;
using UnityEngine;

namespace SantaEndless.Gifts
{
    public static class GiftWallet
    {
        public const string LegacyState="Santa.GiftStreet.v1", LegacyPending="Santa.GiftStreet.Pending.v1";
        public const string StateKey="Santa.GiftStreet.v2", PendingKey="Santa.GiftStreet.Pending.v2";
        public const string MigrationKey="Santa.GiftStreet.Migrated.v2", RollbackKey="Santa.GiftStreet.Rollback.v1";
        public const string PresentationKey="Santa.GiftStreet.PresentationFault.v2";
        sealed class Preferences : IGiftStore
        {
            readonly bool legacy;
            public Preferences(bool old=false){legacy=old;}
            public int Bank { get=>D3GameData.LoadCoin(); set=>D3GameData.SaveCoin(value); }
            public string State {
                get {
                    if(legacy)return PlayerPrefs.GetString(LegacyState,"");
                    if(PlayerPrefs.HasKey(StateKey)){var state=PlayerPrefs.GetString(StateKey,"");if(string.IsNullOrEmpty(state))throw new InvalidDataException("Empty migrated Gift Street state. Existing balances preserved.");return state;}
                    if(PlayerPrefs.HasKey(MigrationKey))throw new InvalidDataException("Migrated Gift Street state is missing. Restore the protected v2 save; legacy progress was not reapplied.");
                    return PlayerPrefs.GetString(LegacyState,"");
                }
                set=>PlayerPrefs.SetString(legacy?LegacyState:StateKey,value);
            }
            public string Journal {
                get=>PlayerPrefs.GetString(legacy?LegacyPending:PendingKey,"");
                set {string key=legacy?LegacyPending:PendingKey;if(string.IsNullOrEmpty(value))PlayerPrefs.DeleteKey(key);else PlayerPrefs.SetString(key,value);}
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
        public static bool CanPresent {
            get {
                if(Blocked||!frontEndValidated||!catalogValid)return false;
                var permit=Resources.Load<GiftPermit>(GiftPermit.Key);
                if(!permit||!permit.Approves(Book.ActiveStreetId))return false;
#if UNITY_EDITOR
                // The public checkout intentionally excludes licensed stages. Never reserve money for a missing local stage.
                if(!File.Exists("Assets/SantaGiftStreet/Resources/"+WishList.Street(WishList.StreetIndex(Book.ActiveStreetId)).Resource+".prefab"))return false;
#endif
                return true;
            }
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
            bool migrated=PlayerPrefs.HasKey(StateKey)||PlayerPrefs.HasKey(MigrationKey);
            if(!migrated){
                // Resolve j1 against its own keys before creating the independent v2 ledger.
                if(!PlayerPrefs.HasKey(RollbackKey)){PlayerPrefs.SetString(RollbackKey,"bank="+D3GameData.LoadCoin()+"\nstate="+PlayerPrefs.GetString(LegacyState,"")+"\njournal="+PlayerPrefs.GetString(LegacyPending,""));PlayerPrefs.Save();}
                new GiftBook(new Preferences(true)).Recover();
            }
            Book.Read(); // j2 replay and migration are absolute, journaled operations.
            if(!PlayerPrefs.HasKey(MigrationKey)){PlayerPrefs.SetInt(MigrationKey,2);PlayerPrefs.Save();}
        }
        public static void ValidatePresentation(bool valid){frontEndValidated=valid;}
        public static void RestorePresentation(){presentationFault=false;PlayerPrefs.DeleteKey(PresentationKey);PlayerPrefs.Save();}
        public static void Fault(Exception error){Blocked=true;Debug.LogError("Gift Street save paused to preserve balances. "+error);}
        public static void PresentationFault(string error){presentationFault=true;PlayerPrefs.SetInt(PresentationKey,1);PlayerPrefs.Save();Debug.LogError("Gift Street retained paid deliveries. "+error);}
        public static void BeginRun(GiftRun run){if(Blocked)return;try{run.Begin(Book);}catch(Exception e){Fault(e);}}
        public static void Result(GiftRun run,string route,D3GameAttribute a)
        {
            if(Blocked||!a||!GiftRun.Eligible(route))return;
            try{if(run.Result(Book,route,checked((int)a.coin),Ready))a.Totalcoin=D3GameData.LoadCoin();}catch(Exception e){Fault(e);}
        }
    }
}
