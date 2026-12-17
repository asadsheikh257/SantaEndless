using UnityEngine;

namespace SantaEndless.Gifts
{
    public sealed class GiftParcel : MonoBehaviour
    {
        [Tooltip("Wrist targets relative to the single visible wrapped gift. Set rotations in the actual rig.")]
        public Transform santaLeft, santaRight, residentLeft, residentRight;
        public bool Complete => santaLeft && santaRight && residentLeft && residentRight;
    }
}
