using UnityEngine;

namespace SantaEndless.Gifts
{
    public sealed class GiftParcel : MonoBehaviour
    {
        [Tooltip("V1 wrist targets. On a fitted stage these become underside palm contacts. +Y faces the box and +Z points along the fingers.")]
        public Transform santaLeft, santaRight, residentLeft, residentRight;
        [Tooltip("Measured local main parcel envelope, excluding the card and wish token.")]
        public Bounds body;
        public bool Complete => santaLeft && santaRight && residentLeft && residentRight;
    }
}
