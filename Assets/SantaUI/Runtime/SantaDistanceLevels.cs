using UnityEngine;

namespace SantaEndless.UI
{
    // A campaign target is a milestone, never a different gameplay route.
    public static class SantaDistanceLevels
    {
        public const int Count = 500;
        public const string CompletedKey = "Santa.DistanceLevels.v1.Completed";
        public static bool Valid(int level) => level >= 1 && level <= Count;
        public static int Target(int level)
        {
            if (!Valid(level)) throw new System.ArgumentOutOfRangeException(nameof(level));
            return level == 1 ? 300 : level == 2 ? 450 : 500 + (level - 3) * 50;
        }
        public static int Completed => Mathf.Clamp(PlayerPrefs.GetInt(CompletedKey, 0), 0, Count);
        public static int Current => Mathf.Min(Count, Completed + 1);
        public static bool Unlocked(int level) => Valid(level) && level <= Current;
        public static bool Passed(int level) => Valid(level) && level <= Completed;
        public static bool AtTarget(int level, float meters) =>
            Valid(level) && !float.IsNaN(meters) && !float.IsInfinity(meters) && meters >= Target(level);
        // Idempotent, sequential, and independent of coin / gift settlement.
        // The run's presentation advances to the next absolute target once this succeeds.
        public static bool TryComplete(int level, float meters)
        {
            if (!Unlocked(level) || Passed(level) || !AtTarget(level, meters)) return false;
            PlayerPrefs.SetInt(CompletedKey, level);
            PlayerPrefs.Save();
            return true;
        }
        public static void PreserveLegacyProgress(D3LevelSystemManager legacy)
        {
            if (PlayerPrefs.HasKey(CompletedKey) || !legacy || legacy.LevelSystenData == null) return;
            int completed = 0;
            while (completed < Mathf.Min(3, legacy.LevelSystenData.Count) &&
                   legacy.LevelSystenData[completed].LevelRating > 0) completed++;
            PlayerPrefs.SetInt(CompletedKey, completed);
            PlayerPrefs.Save();
        }
    }
}
