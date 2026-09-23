using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class LocalBotStorage : IBotStorage
    {
        public const string BotsKeyPrefix = "bots_";

        [Inject] private readonly IModulePrefs modulePrefs;

        public async UniTask SaveBotDataAsync(long seasonId, List<BotData> bots, Dictionary<BotType, BotActivity> previousSeasonActivities)
        {
            await UniTask.CompletedTask;

            var wrapper = new BotStorageDataWrapper();
            if (bots != null)
            {
                wrapper.bots.AddRange(bots);
            }

            if (previousSeasonActivities != null)
            {
                foreach (var kvp in previousSeasonActivities)
                {
                    wrapper.previousSeasonActivities.Add(new BotTypeActivityMapping(kvp.Key, kvp.Value));
                }
            }

            string json = JsonUtility.ToJson(wrapper);
            modulePrefs.SetString(LeaderboardSave.ModuleId, BotsKeyPrefix + seasonId, json);
            modulePrefs.Flush();
        }

        public async UniTask<List<BotData>> LoadBotDataAsync(long seasonId)
        {
            await UniTask.CompletedTask;

            string key = BotsKeyPrefix + seasonId;
            if (modulePrefs.Has(LeaderboardSave.ModuleId, key))
            {
                string json = modulePrefs.GetString(LeaderboardSave.ModuleId, key);
                try
                {
                    var wrapper = JsonUtility.FromJson<BotStorageDataWrapper>(json);
                    if (wrapper != null && wrapper.bots != null)
                    {
                        return wrapper.bots;
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[LocalBotStorage] Failed to parse bot data: {ex.Message}");
                }
            }

            return null;
        }

        public async UniTask<Dictionary<BotType, BotActivity>> LoadPreviousSeasonActivitiesAsync(long seasonId)
        {
            await UniTask.CompletedTask;

            var dict = new Dictionary<BotType, BotActivity>();
            string key = BotsKeyPrefix + seasonId;
            if (modulePrefs.Has(LeaderboardSave.ModuleId, key))
            {
                string json = modulePrefs.GetString(LeaderboardSave.ModuleId, key);
                try
                {
                    var wrapper = JsonUtility.FromJson<BotStorageDataWrapper>(json);
                    if (wrapper != null && wrapper.previousSeasonActivities != null)
                    {
                        foreach (var mapping in wrapper.previousSeasonActivities)
                        {
                            dict[mapping.botType] = mapping.botActivity;
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[LocalBotStorage] Failed to parse previous season activities: {ex.Message}");
                }
            }

            return dict;
        }
    }
}
