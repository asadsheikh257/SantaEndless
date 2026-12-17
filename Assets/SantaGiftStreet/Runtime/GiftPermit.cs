using UnityEngine;

namespace SantaEndless.Gifts
{
    // No object references here. The runner never loads the street or its textures.
    public sealed class GiftPermit : ScriptableObject
    {
        public bool approved;
        public string[] streets = { WishList.FirstStreet, WishList.SecondStreet };
        public bool Approves(string id) => approved && streets != null && System.Array.IndexOf(streets,id)>=0;
        public const string Key = "GiftStreet/Permit";
        public const string Street = "GiftStreet/Street";
    }
}
