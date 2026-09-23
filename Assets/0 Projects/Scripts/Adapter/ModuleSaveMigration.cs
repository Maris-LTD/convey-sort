using System.Collections.Generic;
using System.Globalization;
using _0_Projects.Scripts.OutGame.DailyBonus;
using BallSort.Journey;
using BallSort.MagicStreak;
using Games.Core.Services;
using MNV;
using MNV.Monetization;
using UnityEngine;

namespace BallSort
{
    public static class ModuleSaveMigration
    {
        private const string LegacyShownStreakKey = "MagicStreak_ShownStreak";
        private const string LegacyLastCheckedSeasonKey = "LastCheckedSeasonId";
        private const string LegacySeasonIndexKey = "LeaderboardSeasonIndex";
        private const string LegacyMatchmakingSeasonKey = "LeaderboardMatchmakingSeason";

        public static IReadOnlyList<LegacyPrefsKeyRule> LegacyPrefsRules { get; } = new[]
        {
            new LegacyPrefsKeyRule(LeaderboardSave.ModuleId, LocalBotStorage.BotsKeyPrefix, "LeaderboardBots_"),
            new LegacyPrefsKeyRule(LeaderboardSave.ModuleId, RandomBotProvider.PlayerScoreKeyPrefix, "LeaderboardPlayerScore_"),
        };

        public static void Run(IModuleSaveStore store)
        {
            MigrateMagicStreak(store);
            MigrateJourney(store);
            MigrateLeaderboard(store);

            CopyRawBlob(store, DailyBonusService.ModuleId, "DailyBonus");
            CopyRawBlob(store, WelcomeBackService.ModuleId, "welcome_back_save");
            CopyRawBlob(store, PrefsOfferHistory.ModuleId, "iap_offer_history");
        }

        private static void MigrateMagicStreak(IModuleSaveStore store)
        {
            if (store.Has(MagicStreakSave.ModuleId))
                return;

            var old = UserData.Data;
            store.Save(MagicStreakSave.ModuleId, new MagicStreakSaveData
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
            if (store.Has(JourneySave.ModuleId))
                return;

            var old = UserData.Data;
            store.Save(JourneySave.ModuleId, new JourneySaveData
            {
                rewardClaimed = old.journeyRewardClaimed,
                imageIndex = old.journeyImageIndex,
            });
        }

        private static void MigrateLeaderboard(IModuleSaveStore store)
        {
            if (store.Has(LeaderboardSave.ModuleId))
                return;

            var old = UserData.Data;
            store.Save(LeaderboardSave.ModuleId, new LeaderboardSaveData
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
