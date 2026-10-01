using System;
using System.Collections.Generic;
using System.Globalization;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort
{
    public static class ModuleSaveMigration
    {
        private const string MagicStreakId = "magicstreak";
        private const string JourneyId = "journey";
        private const string LeaderboardId = "leaderboard";
        private const string DailyBonusId = "dailybonus";
        private const string WelcomeBackId = "welcomeback";
        private const string OfferHistoryId = "offerhistory";

        private const string LegacyShownStreakKey = "MagicStreak_ShownStreak";
        private const string LegacyLastCheckedSeasonKey = "LastCheckedSeasonId";
        private const string LegacySeasonIndexKey = "LeaderboardSeasonIndex";
        private const string LegacyMatchmakingSeasonKey = "LeaderboardMatchmakingSeason";

        public static IReadOnlyList<LegacyPrefsKeyRule> LegacyPrefsRules { get; } = new[]
        {
            new LegacyPrefsKeyRule(LeaderboardId, "bots_", "LeaderboardBots_"),
            new LegacyPrefsKeyRule(LeaderboardId, "score_", "LeaderboardPlayerScore_"),
        };

        [Serializable]
        private class MagicStreakBlob
        {
            public int count;
            public int progress;
            public int claimedMilestones;
            public long eventStartTimeTicks;
            public bool eventCompleted;
            public int activationWeek;
            public bool introScrolled;
            public int shownStreak;
        }

        [Serializable]
        private class JourneyBlob
        {
            public int rewardClaimed;
            public int imageIndex;
        }

        [Serializable]
        private class LeaderboardBlob
        {
            public int score;
            public long seasonId;
            public long lastEndedSeasonId;
            public int lastEndedScore;
            public long lastCheckedSeasonId;
            public int seasonIndex;
            public long matchmakingSeasonId;
        }

        public static void Run(IModuleSaveStore store)
        {
            MigrateMagicStreak(store);
            MigrateJourney(store);
            MigrateLeaderboard(store);

            CopyRawBlob(store, DailyBonusId, "DailyBonus");
            CopyRawBlob(store, WelcomeBackId, "welcome_back_save");
            CopyRawBlob(store, OfferHistoryId, "iap_offer_history");
        }

        private static void MigrateMagicStreak(IModuleSaveStore store)
        {
            if (store.Has(MagicStreakId))
                return;

            var old = UserData.Data;
            WriteBlob(MagicStreakId, new MagicStreakBlob
            {
                count = old.magicStreakCount,
                progress = old.magicStreakProgress,
                claimedMilestones = old.magicStreakClaimedMilestones,
                eventStartTimeTicks = old.magicStreakEventStartTimeTicks,
                eventCompleted = old.magicStreakEventCompleted,
                activationWeek = old.magicStreakActivationWeek,
                introScrolled = old.magicStreakIntroScrolled,
                shownStreak = PlayerPrefs.GetInt(LegacyShownStreakKey, 0),
            });
        }

        private static void MigrateJourney(IModuleSaveStore store)
        {
            if (store.Has(JourneyId))
                return;

            var old = UserData.Data;
            WriteBlob(JourneyId, new JourneyBlob
            {
                rewardClaimed = old.journeyRewardClaimed,
                imageIndex = old.journeyImageIndex,
            });
        }

        private static void MigrateLeaderboard(IModuleSaveStore store)
        {
            if (store.Has(LeaderboardId))
                return;

            var old = UserData.Data;
            WriteBlob(LeaderboardId, new LeaderboardBlob
            {
                score = old.leaderboardScore,
                seasonId = old.leaderboardSeasonId,
                lastEndedSeasonId = old.lastEndedSeasonId,
                lastEndedScore = old.lastEndedScore,
                lastCheckedSeasonId = ReadLong(LegacyLastCheckedSeasonKey),
                seasonIndex = PlayerPrefs.GetInt(LegacySeasonIndexKey, 1),
                matchmakingSeasonId = ReadLong(LegacyMatchmakingSeasonKey),
            });
        }

        private static void WriteBlob(string moduleId, object blob)
        {
            PlayerPrefs.SetString(PrefsModuleSaveStore.KeyOf(moduleId), JsonUtility.ToJson(blob));
            PlayerPrefs.Save();
        }

        private static void CopyRawBlob(IModuleSaveStore store, string moduleId, string legacyKey)
        {
            if (store.Has(moduleId) || !PlayerPrefs.HasKey(legacyKey))
                return;

            PlayerPrefs.SetString(PrefsModuleSaveStore.KeyOf(moduleId), PlayerPrefs.GetString(legacyKey));
            PlayerPrefs.Save();
        }

        private static long ReadLong(string legacyKey)
        {
            string raw = PlayerPrefs.GetString(legacyKey, string.Empty);
            return long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value) ? value : 0;
        }
    }
}
