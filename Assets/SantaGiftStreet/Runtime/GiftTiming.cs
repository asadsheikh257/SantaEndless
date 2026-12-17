using System;

namespace SantaEndless.Gifts
{
    // All times relative to Santa reaching the mark. Negative seconds are the walk.
    public static class GiftTiming
    {
#if UNITY_5_3_OR_NEWER
        public static float Delta => Recording ? UnityEngine.Time.captureDeltaTime : UnityEngine.Time.unscaledDeltaTime;
        public static bool Recording
        {
            get
            {
#if UNITY_EDITOR
                return UnityEngine.Time.captureDeltaTime > 0;
#else
                return false;
#endif
            }
        }
#endif
        public const float Knock = .62f, Open = 2.8f, Step = 3.78f, Offer = 4.85f;
        public const float Touch = 6.12f, Handoff = 6.62f, Release = 7.10f, Light = 7.98f;
        public const float Thanks = 8.24f, Wave = 9.6f, Inside = 10.94f, Shut = 12.1f;
        public const float Next = 13.48f, FinaleSeconds = 5.5f;

        public static float Ease(float time, float from, float to)
        {
            float t = Math.Min(1f, Math.Max(0f, (time - from) / (to - from)));
            return t * t * (3f - 2f * t);
        }

        // Move along the underside before easing back to the free animation.
        // Support, release path and animator weight are deliberately separate.
        public static float GripWeight(float reach) => Ease(reach, 0f, .46f);
        public static float GripExit(float reach) => 1f - Ease(reach, .46f, 1f);
        public static float KnockSupport(float t) =>
            Ease(t, -.66f, -.24f) - Ease(t, Offer, Offer + .38f);
        public static float Donor(float t) => 1f - Ease(t, Handoff, Release);
        public static float Receiver(float t) => Ease(t, Offer + .24f, Touch);

        public static int Shot(float t)
        {
            return t < -.2f ? 0 : t < Open ? 1 : t < Thanks ? 2 : t < Inside ? 3 : 4;
        }
        public static bool Cross(float oldTime, float time, float marker) => oldTime < marker && time >= marker;
    }
}
