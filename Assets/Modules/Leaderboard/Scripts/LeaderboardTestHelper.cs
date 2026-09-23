using System;
using System.Collections.Generic;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif
using Electron.Eject;
using Cysharp.Threading.Tasks;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardTestHelper : MonoBehaviour
    {
        [Inject] private readonly IModuleSaveStore saveStore;
        [Inject] private readonly IModulePrefs modulePrefs;
        private readonly LeaderboardSave save = new();

#if ODIN_INSPECTOR
        [Title("System Information")]
        [ShowInInspector]
#endif
        public string UtcTime => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        public bool IsWeekend => DateTime.UtcNow.DayOfWeek == DayOfWeek.Saturday || DateTime.UtcNow.DayOfWeek == DayOfWeek.Sunday;

#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        public int PlayerScore => saveStore != null ? save.Score : 0;

#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        public string SeasonId => saveStore != null ? save.SeasonId.ToString() : "0";

#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        public string SeasonStartUtc
        {
            get
            {
                var seasonProvider = Eject.GetService<ISeasonProvider>() ?? new WeeklySeasonProvider();
                return seasonProvider.GetCurrentSeason().StartUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
            }
        }

#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        public string SeasonEndUtc
        {
            get
            {
                var seasonProvider = Eject.GetService<ISeasonProvider>() ?? new WeeklySeasonProvider();
                return seasonProvider.GetCurrentSeason().EndUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
            }
        }

#if ODIN_INSPECTOR
        [Title("Bots Database")]
        [ShowInInspector, ReadOnly]
#endif
        private List<BotData> activeBots;

#if ODIN_INSPECTOR
        [Button(ButtonSizes.Medium), GUIColor(0.3f, 0.7f, 0.9f)]
#endif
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

#if ODIN_INSPECTOR
        [Title("Player Score Cheats")]
        [Button(ButtonSizes.Medium), GUIColor(0.3f, 0.8f, 0.3f)]
#endif
        private void AddNormalWin()
        {
            LeaderboardScore.AddWin(false);
            int points = LeaderboardScoring.GetPoints(false, DateTime.UtcNow);
            Debug.Log($"[TEST] Player Win! FirstTry: False | Earned: {points} pts | Total Score: {PlayerScore}");
        }

#if ODIN_INSPECTOR
        [Button(ButtonSizes.Medium), GUIColor(0.3f, 0.8f, 0.3f)]
#endif
        private void AddFirstTryWin()
        {
            LeaderboardScore.AddWin(true);
            int points = LeaderboardScoring.GetPoints(true, DateTime.UtcNow);
            Debug.Log($"[TEST] Player Win! FirstTry: True | Earned: {points} pts | Total Score: {PlayerScore}");
        }

#if ODIN_INSPECTOR
        [Button(ButtonSizes.Medium), GUIColor(0.8f, 0.3f, 0.3f)]
#endif
        private void Subtract10Points()
        {
            SubtractPoints(10);
        }

#if ODIN_INSPECTOR
        [Button(ButtonSizes.Medium), GUIColor(0.8f, 0.3f, 0.3f)]
#endif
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

#if ODIN_INSPECTOR
        [Title("System Management")]
        [Button(ButtonSizes.Large), GUIColor(1f, 0.5f, 0f)]
#endif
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
