using System.Collections.Generic;

namespace Games.Modules.WelcomeBack
{
    public class WelcomeBackConfigFactory
    {
        public List<WelcomeBackConfig> Create()
        {
            return new List<WelcomeBackConfig>
            {
                new()
                {
                    id = "6h_24h",
                    minOfflineHours = 6,
                    maxOfflineHours = 24,
                    limitType = WelcomeBackLimitType.Lifetime,
                    maxClaimCount = 1,
                    coin = 100,
                    liveMinutes = 60
                },
                new()
                {
                    id = "1d_3d",
                    minOfflineHours = 24,
                    maxOfflineHours = 72,
                    limitType = WelcomeBackLimitType.Monthly,
                    maxClaimCount = 3,
                    coin = 150,
                    liveMinutes = 60,
                    booster1 = 1
                },
                new()
                {
                    id = "3d_7d",
                    minOfflineHours = 72,
                    maxOfflineHours = 168,
                    limitType = WelcomeBackLimitType.Monthly,
                    maxClaimCount = 2,
                    coin = 300,
                    liveMinutes = 60,
                    booster1 = 1,
                    booster2 = 1
                },
                new()
                {
                    id = "7d_14d",
                    minOfflineHours = 168,
                    maxOfflineHours = 336,
                    limitType = WelcomeBackLimitType.Monthly,
                    maxClaimCount = 1,
                    coin = 500,
                    liveMinutes = 60,
                    booster1 = 1,
                    booster2 = 1
                },
                new()
                {
                    id = "over_14d",
                    minOfflineHours = 336,
                    maxOfflineHours = -1,
                    limitType = WelcomeBackLimitType.Lifetime,
                    maxClaimCount = 1,
                    coin = 1000,
                    liveMinutes = 60,
                    booster1 = 1,
                    booster2 = 1,
                    booster3 = 1,
                    booster4 = 1
                }
            };
        }
    }
}