using UnityEngine;

namespace SantaEndlessRunner
{
    // ID 0 retains the neutral Player(1) upgrade keys and existing economy.
    public static class SantaSaveCompatibility
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Initialize() => MigrateLegacyPreferences();

        public static bool MigrateLegacyPreferences()
        {
            bool changed = false;
            // The previous ID-0 shop entry was named Karl, even when it displayed Sheru.
            if (!PlayerPrefs.HasKey("Santa0") && PlayerPrefs.HasKey("Karl0"))
            {
                PlayerPrefs.SetInt("Santa0", PlayerPrefs.GetInt("Karl0"));
                changed = true;
            }

            // All existing roster IDs 0..7 are still supported. Only invalid selections migrate.
            if (PlayerPrefs.HasKey("SelectPlayer"))
            {
                int selected = PlayerPrefs.GetInt("SelectPlayer");
                if (selected < 0 || selected > 7)
                {
                    PlayerPrefs.SetInt("SelectPlayer", 0);
                    changed = true;
                }
            }

            if (changed) PlayerPrefs.Save();
            return changed;
        }
    }
}
