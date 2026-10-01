using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class BotConfig : IBotConfig
    {
        private const string DefaultTimeSlotConfig =
            "H4sIAAAAAAAA/4VRwQrCMAz9lXxAC+20etaJHpzT286FlVksHVRFBvt417XVdkwkoaQh7+Ul2XGpOjgYqWthMMUksgwzTG1AR2c+zWzauf1keFMUfc7vT64SOLElzMNoCAJ2fFyZxZeyuT7g/FK+2T+jJGgISizLqTVa6gYuinfDODFgLMuGocY3GmdqlqcS4iZ0DRU3RrbGlc8BvIykDfmsZoVgjSAv++0gSgRVU56EY7LcL62VtedKCQ3HgQ0zzGY1URJtMKF210KwQLDsd4LXv7HRsSYM1K/oDbCMV+Y4AgAA";

        private const string DefaultBotCompositionConfig =
            "Hard Core,0,2,0,0,0_Dead,5,10,0,0,0_Special,1,3,0,0,0_Average,1,3,0,0,0_Casual,3,8,0,0,0_Skilled,1,3,0,0,0|Hard Core,1,3,0,5,5_Dead,3,6,0,0,0_Special,2,5,0,2,2_Average,5,8,0,0,0_Casual,5,10,0,0,0_Skilled,1,3,0,5,5|Hard Core,1,3,0,5,10_Dead,3,6,0,0,0_Special,2,5,0,5,5_Average,5,8,0,5,5_Casual,5,10,0,0,0_Skilled,1,3,0,5,5";

        private const string DefaultBotConfig =
            "Daily Grinder,5,7,3,4,4,6,30,30_Casual,3,6,1,3,2,4,35,25_Night Owl,5,7,4,6,6,7,30,40_Morning Player,5,7,3,5,6,7,25,30_Weekend Warrior,2,3,4,6,6,8,25,45_Binge Player,2,3,6,8,5,7,35,45_Fallen King,2,3,4,6,6,8,25,35_Dead,0,1,0,1,0,1,10,10|Daily Grinder,6,7,3,5,4,7,30,40_Casual,3,6,1,3,2,4,35,25_Night Owl,6,7,4,6,6,8,30,45_Morning Player,5,7,3,5,6,8,32,30_Weekend Warrior,3,3,5,7,6,9,30,50_Binge Player,2,4,6,8,7,8,40,55_Fallen King,2,3,5,7,7,10,25,35_Dead,0,1,0,1,0,1,10,10|Daily Grinder,6,7,3,5,4,7,30,40_Casual,3,6,1,3,2,4,35,25_Night Owl,6,7,4,6,6,8,25,50_Morning Player,5,7,4,6,6,8,35,40_Weekend Warrior,3,3,6,8,8,10,30,55_Binge Player,3,4,6,8,7,8,35,55_Fallen King,3,4,5,7,7,10,25,60_Dead,0,1,0,1,0,1,10,10";

        private BotTimeConfig _botTimeConfig;
        private List<DifficultyConfigData> _difficultyConfig;
        private int _loadedVersion = -1;

        [Inject] private readonly IGameRemoteConfig _remoteConfig;

        public BotTimeConfig GetBotTimeConfig()
        {
            DropCacheOnNewConfig();

            if (_botTimeConfig == null)
            {
                var timeSlotStr = _remoteConfig?.GetString("TimeSlotConfig", DefaultTimeSlotConfig);
                if (string.IsNullOrEmpty(timeSlotStr))
                {
                    timeSlotStr = DefaultTimeSlotConfig;
                }
                _botTimeConfig = BotConfigParser.ParseBotTimeConfig(timeSlotStr);
            }
            return _botTimeConfig;
        }

        public List<DifficultyConfigData> GetDifficultyConfig()
        {
            DropCacheOnNewConfig();

            if (_difficultyConfig == null)
            {
                var botConfigStr = _remoteConfig?.GetString("LeaderboardBotConfig", DefaultBotConfig);
                if (string.IsNullOrEmpty(botConfigStr))
                {
                    botConfigStr = DefaultBotConfig;
                }

                var botCompositionStr = _remoteConfig?.GetString("LeaderboardBotComposition", DefaultBotCompositionConfig);
                if (string.IsNullOrEmpty(botCompositionStr))
                {
                    botCompositionStr = DefaultBotCompositionConfig;
                }

                _difficultyConfig = BotConfigParser.ParseDifficultyConfigs(botConfigStr, botCompositionStr);
            }
            return _difficultyConfig;
        }

        private void DropCacheOnNewConfig()
        {
            int version = _remoteConfig?.Generation ?? 0;

            if (_loadedVersion == version)
                return;

            _loadedVersion = version;
            _botTimeConfig = null;
            _difficultyConfig = null;
        }
    }
}