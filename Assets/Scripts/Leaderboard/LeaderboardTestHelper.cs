using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Electron.Eject;
using Cysharp.Threading.Tasks;
using Games.Core.Services;

namespace MNV
{
    public class LeaderboardTestHelper : MonoBehaviour
    {
        [Inject] private readonly IModuleSaveStore saveStore;
        [Inject] private readonly IModulePrefs modulePrefs;
        private readonly LeaderboardSave save = new();

        [Title("System Information")]
        [ShowInInspector]
        public string UtcTime => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        [ShowInInspector]
        public bool IsWeekend => DateTime.UtcNow.DayOfWeek == DayOfWeek.Saturday || DateTime.UtcNow.DayOfWeek == DayOfWeek.Sunday;

        [ShowInInspector]
        public int PlayerScore => saveStore != null ? save.Score : 0;

        [ShowInInspector]
        public string SeasonId => saveStore != null ? save.SeasonId.ToString() : "0";

        [ShowInInspector]
        public string SeasonStartUtc
        {
            get
            {
                var seasonProvider = Eject.GetService<ISeasonProvider>() ?? new WeeklySeasonProvider();
                return seasonProvider.GetCurrentSeason().StartUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
            }
        }

        [ShowInInspector]
        public string SeasonEndUtc
        {
            get
            {
                var seasonProvider = Eject.GetService<ISeasonProvider>() ?? new WeeklySeasonProvider();
                return seasonProvider.GetCurrentSeason().EndUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
            }
        }

        [Title("Bots Database")]
        [ShowInInspector, ReadOnly]
        private List<BotData> activeBots;

        [Button(ButtonSizes.Medium), GUIColor(0.3f, 0.7f, 0.9f)]
        private void RefreshBotList()
        {
            if (saveStore == null)
            {
                activeBots = null;
                return;
            }

            long seasonId = save.SeasonId;
            if (seasonId == 0)
            {
                activeBots = null;
                return;
            }

            var botStorage = Eject.GetService<IBotStorage>() ?? new LocalBotStorage();
            LoadBotsAsync(botStorage, seasonId).Forget();
        }

        private async UniTaskVoid LoadBotsAsync(IBotStorage botStorage, long seasonId)
        {
            var list = await botStorage.LoadBotDataAsync(seasonId);
            if (list != null)
            {
                list.Sort((a, b) => b.score.CompareTo(a.score));
            }
            activeBots = list;
            Debug.Log($"[TEST] Bot list refreshed. Loaded {activeBots?.Count ?? 0} bots.");
        }

        [Title("Player Score Cheats")]
        [Button(ButtonSizes.Medium), GUIColor(0.3f, 0.8f, 0.3f)]
        private void AddNormalWin()
        {
            LeaderboardScore.AddWin(false);
            int points = LeaderboardScoring.GetPoints(false, DateTime.UtcNow);
            Debug.Log($"[TEST] Player Win! FirstTry: False | Earned: {points} pts | Total Score: {PlayerScore}");
        }

        [Button(ButtonSizes.Medium), GUIColor(0.3f, 0.8f, 0.3f)]
        private void AddFirstTryWin()
        {
            LeaderboardScore.AddWin(true);
            int points = LeaderboardScoring.GetPoints(true, DateTime.UtcNow);
            Debug.Log($"[TEST] Player Win! FirstTry: True | Earned: {points} pts | Total Score: {PlayerScore}");
        }

        [Button(ButtonSizes.Medium), GUIColor(0.8f, 0.3f, 0.3f)]
        private void Subtract10Points()
        {
            SubtractPoints(10);
        }

        [Button(ButtonSizes.Medium), GUIColor(0.8f, 0.3f, 0.3f)]
        private void Subtract20Points()
        {
            SubtractPoints(20);
        }

        private void SubtractPoints(int points)
        {
            if (saveStore != null)
            {
                save.Score = Mathf.Max(0, save.Score - points);
                save.Save();
                Debug.Log($"[TEST] Subtracted {points} pts | Total Score: {PlayerScore}");
            }
        }

        [Title("System Management")]
        [Button(ButtonSizes.Large), GUIColor(1f, 0.5f, 0f)]
        private void ResetAllLeaderboardData()
        {
            long seasonId = save.SeasonId;
            modulePrefs.Delete(LeaderboardSave.ModuleId, LocalBotStorage.BotsKeyPrefix + seasonId);
            modulePrefs.Delete(LeaderboardSave.ModuleId, RandomBotProvider.PlayerScoreKeyPrefix + seasonId);
            modulePrefs.Flush();
            save.Clear();
            RandomBotProvider.SessionOpened = false;
            activeBots = null;
            Debug.Log("[TEST] --- LEADERBOARD DATA CLEARED. LEADERBOARD RESET TO SEASON 1 ---");
        }
    }
}
