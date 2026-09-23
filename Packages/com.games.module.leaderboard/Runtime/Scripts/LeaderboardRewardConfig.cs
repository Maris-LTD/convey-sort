using System.Collections.Generic;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardRewardConfig
    {
        private static Dictionary<int, LeaderboardRewardData> rewardMap;
        private static bool initialized;
        private static int loadedVersion = -1;

        private static void EnsureInitialized(IGameRemoteConfig remoteConfig)
        {
            int version = remoteConfig?.Generation ?? 0;

            if (initialized && loadedVersion == version)
                return;

            ParseConfig(remoteConfig);
            initialized = true;
            loadedVersion = version;
        }

        private static void ParseConfig(IGameRemoteConfig remoteConfig)
        {
            rewardMap = new Dictionary<int, LeaderboardRewardData>();

            string configString = GetConfigString(remoteConfig);

            if (string.IsNullOrEmpty(configString))
                return;

            string[] rankRewards = configString.Split('|');

            foreach (var rankReward in rankRewards)
            {
                if (string.IsNullOrWhiteSpace(rankReward))
                    continue;

                string[] values = rankReward.Split(',');

                if (values.Length == 0 || !int.TryParse(values[0], out int rank))
                    continue;

                var data = new LeaderboardRewardData(rank, 0, 0, 0, 0, 0, 0);

                if (values.Length > 1 && int.TryParse(values[1], out int coin))
                    data.coin = coin;

                if (values.Length > 2 && int.TryParse(values[2], out int live))
                    data.liveHours = live;

                if (values.Length > 3 && int.TryParse(values[3], out int booster1))
                    data.booster1 = booster1;

                if (values.Length > 4 && int.TryParse(values[4], out int booster2))
                    data.booster2 = booster2;

                if (values.Length > 5 && int.TryParse(values[5], out int booster3))
                    data.booster3 = booster3;

                if (values.Length > 6 && int.TryParse(values[6], out int booster4))
                    data.booster4 = booster4;

                rewardMap[rank] = data;
            }
        }

        private static string GetConfigString(IGameRemoteConfig remoteConfig)
        {
            const string defaultValue = "1,500,0,1,1,1,1|2,300,0,1,1|3,200,0,1|4,100,1|5,100,1";
            string remoteValue = remoteConfig?.GetString("LeaderboardRewardConfig", defaultValue);
            return string.IsNullOrEmpty(remoteValue) ? defaultValue : remoteValue;
        }

        public static LeaderboardRewardData GetReward(IGameRemoteConfig remoteConfig, int rank)
        {
            EnsureInitialized(remoteConfig);

            if (rewardMap.TryGetValue(rank, out var data))
                return data;

            return null;
        }

        public static bool HasReward(IGameRemoteConfig remoteConfig, int rank)
        {
            EnsureInitialized(remoteConfig);
            return rewardMap.ContainsKey(rank);
        }

        public static int GetMaxRewardRank(IGameRemoteConfig remoteConfig)
        {
            EnsureInitialized(remoteConfig);

            if (rewardMap.Count == 0)
                return 0;

            int maxRank = 0;
            foreach (var rank in rewardMap.Keys)
            {
                if (rank > maxRank)
                    maxRank = rank;
            }

            return maxRank;
        }
    }
}
