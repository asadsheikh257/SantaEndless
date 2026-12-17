using UnityEngine;

namespace SantaEndless.Gifts
{
    // No object references here. The runner never loads the street or its textures.
    public sealed class GiftPermit : ScriptableObject
    {
        public bool approved;
        public const string Key = "GiftStreet/Permit";
        public const string Street = "GiftStreet/Street";
    }
}
