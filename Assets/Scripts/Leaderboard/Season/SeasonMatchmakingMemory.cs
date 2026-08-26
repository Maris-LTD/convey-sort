using System.Globalization;
using UnityEngine;

namespace MNV
{
    public static class SeasonMatchmakingMemory
    {
        private const string PrefsKey = "LeaderboardMatchmakingSeason";

        public static bool IsDone(long seasonId)
        {
            return seasonId != 0 && LoadSeasonId() == seasonId;
        }

        public static void MarkDone(long seasonId)
        {
            if (seasonId == 0)
                return;

            PlayerPrefs.SetString(PrefsKey, seasonId.ToString(CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
        }

        private static long LoadSeasonId()
        {
            string raw = PlayerPrefs.GetString(PrefsKey, string.Empty);

            return long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long seasonId)
                ? seasonId
                : 0;
        }
    }
}
