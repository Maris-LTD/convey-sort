using System;
using System.Collections.Generic;
using System.Linq;
using BallSort;

namespace MNV
{
    public class BotConfig : IBotConfig
    {
        private const string DefaultTimeSlotConfig =
            "H4sIAAAAAAAA/4VRwQrCMAz9lXxAC+20etaJHpzT286FlVksHVRFBvt417XVdkwkoaQh7+Ul2XGpOjgYqWthMMUksgwzTG1AR2c+zWzauf1keFMUfc7vT64SOLElzMNoCAJ2fFyZxZeyuT7g/FK+2T+jJGgISizLqTVa6gYuinfDODFgLMuGocY3GmdqlqcS4iZ0DRU3RrbGlc8BvIykDfmsZoVgjSAv++0gSgRVU56EY7LcL62VtedKCQ3HgQ0zzGY1URJtMKF210KwQLDsd4LXv7HRsSYM1K/oDbCMV+Y4AgAA";

        private const string DefaultBotCompositionConfig =
            "Hard Core,0,2,0,0,0_Dead,5,10,0,0,0_Special,1,3,0,0,0_Average,1,3,0,0,0_Casual,3,8,0,0,0_Skilled,1,3,0,0,0|Hard Core,1,3,0,5,5_Dead,3,6,0,0,0_Special,2,5,0,2,2_Average,5,8,0,0,0_Casual,5,10,0,0,0_Skilled,1,3,0,5,5|Hard Core,1,3,0,5,10_Dead,3,6,0,0,0_Special,2,5,0,5,5_Average,5,8,0,5,5_Casual,5,10,0,0,0_Skilled,1,3,0,5,5";

        private const string DefaultBotConfig =
            "Daily Grinder,5,7,3,4,4,6,30,30_Casual,3,6,1,3,2,4,35,25_Night Owl,5,7,4,6,6,7,30,40_Morning Player,5,7,3,5,6,7,25,30_Weekend Warrior,2,3,4,6,6,8,25,45_Binge Player,2,3,6,8,5,7,35,45_Fallen King,2,3,4,6,6,8,25,35_Dead,0,1,0,1,0,1,10,10|Daily Grinder,6,7,3,5,4,7,30,40_Casual,3,6,1,3,2,4,35,25_Night Owl,6,7,4,6,6,8,30,45_Morning Player,5,7,3,5,6,8,32,30_Weekend Warrior,3,3,5,7,6,9,30,50_Binge Player,2,4,6,8,7,8,40,55_Fallen King,2,3,5,7,7,10,25,35_Dead,0,1,0,1,0,1,10,10|Daily Grinder,6,7,3,5,4,7,30,40_Casual,34,6,1,3,2,4,35,25_Night Owl,6,7,4,6,6,8,25,50_Morning Player,5,7,4,6,6,8,35,40_Weekend Warrior,3,3,6,8,8,10,30,55_Binge Player,3,4,6,8,7,8,35,55_Fallen King,3,4,5,7,7,10,25,60_Dead,0,1,0,1,0,1,10,10";

        private BotTimeConfig _botTimeConfig;
        private List<DifficultyConfigData> _difficultyConfig;

        public BotTimeConfig GetBotTimeConfig()
        {
            if (_botTimeConfig == null)
            {
                DecodeBotTimeConfig();
            }

            return _botTimeConfig;
        }

        public List<DifficultyConfigData> GetDifficultyConfig()
        {
            if (_difficultyConfig == null)
            {
                DecodeDifficultyConfig();
            }

            return _difficultyConfig;
        }

        private void DecodeBotTimeConfig()
        {
            _botTimeConfig ??= new BotTimeConfig()
            {
                botTimeConfig = new()
            };

            var configString = GetValueOrDefault("TimeSlotConfig", DefaultBotConfig);

            var decode = GzipStringHelper.Decompress(configString);
            var configs = decode.Split('|');
            for (int i = 0; i < configs.Length; i++)
            {
                configs[i] = configs[i].Replace(" ", "");
                var datas = configs[i].Split('-');
                if (!Enum.TryParse<BotActivity>(datas[0], out var botActivity))
                {
                    continue;
                }

                var config = new BotTimeConfigData()
                {
                    timeSlotPercent = new(),
                    dayActive = new(),
                };
                _botTimeConfig.botTimeConfig.Add(botActivity, config);
                for (int j = 1; j < 25; j++)
                {
                    var t = datas[j];
                    if (int.TryParse(t, out var percent))
                    {
                        config.timeSlotPercent.Add(percent);
                    }
                }


                var day = datas[^1];
                if (day.Equals("ALL"))
                {
                    config.dayActive.AddRange(Enumerable.Range(2, 7));
                }
                else
                {
                    var days = day.Split(',');
                    foreach (var d in days)
                    {
                        if (int.TryParse(d, out var result))
                        {
                            config.dayActive.Add(result);
                        }
                        else if (d.Equals("CN"))
                        {
                            config.dayActive.Add(8);
                        }
                    }
                }
            }
        }

        private void DecodeDifficultyConfig()
        {
            _difficultyConfig ??= new();
            var listBotConfigs = GetBotConfigs();
            var listBotCompositions = GetBotCompositionConfig();

            if (listBotConfigs.Count != listBotCompositions.Count)
            {
                throw new Exception("Config Composition and bot not match - check again");
            }

            for (int i = 0; i < listBotConfigs.Count; i++)
            {
                var botConfig = listBotConfigs[i];
                var botComposition = listBotCompositions[i];
                var difficulty = new DifficultyConfigData()
                {
                    botCompositionsData = botComposition,
                    botConfigsData = botConfig
                };
                _difficultyConfig.Add(difficulty);
            }
        }

        private List<BotConfigsData> GetBotConfigs()
        {
            var botConfigString = GetValueOrDefault("LeaderboardBotConfig", DefaultBotConfig);
            List<BotConfigsData> listBotConfig = new();

            var configs = botConfigString.Split('|');

            for (int i = 0; i < configs.Length; i++)
            {
                configs[i] = configs[i].Replace(" ", "");

                var config = new BotConfigsData()
                {
                    botConfigData = new()
                };
                listBotConfig.Add(config);

                var datas = configs[i].Split('_');

                foreach (var d in datas)
                {
                    BotConfigData botConfig = new();
                    var t = d.Split(',');
                    var activityString = t[0];
                    if (!Enum.TryParse<BotActivity>(activityString, out var botActivity))
                    {
                        continue;
                    }

                    config.botConfigData.Add(botActivity, botConfig);
                    if (int.TryParse(t[1], out var minNumDay))
                    {
                        botConfig.minNumDay = minNumDay;
                    }

                    if (int.TryParse(t[2], out var maxNumDay))
                    {
                        botConfig.maxNumDay = maxNumDay;
                    }

                    if (int.TryParse(t[3], out var minNumTimeSlot))
                    {
                        botConfig.minTimeSlot = minNumTimeSlot;
                    }

                    if (int.TryParse(t[4], out var maxNumTimeSlot))
                    {
                        botConfig.maxTimeSlot = maxNumTimeSlot;
                    }

                    if (int.TryParse(t[5], out var minMatchPerSlot))
                    {
                        botConfig.minMatchPerSlot = minMatchPerSlot;
                    }

                    if (int.TryParse(t[6], out var maxMatchPerSlot))
                    {
                        botConfig.maxMatchPerSlot = maxMatchPerSlot;
                    }

                    if (int.TryParse(t[7], out var winRate))
                    {
                        botConfig.defaultWinRate = winRate;
                    }

                    if (int.TryParse(t[8], out var firstTryWinRate))
                    {
                        botConfig.defaultFirstTryWinRate = firstTryWinRate;
                    }
                }
            }


            return listBotConfig;
        }

        private List<BotCompositionsData> GetBotCompositionConfig()
        {
            var botCompositionString = GetValueOrDefault("LeaderboardBotComposition", DefaultBotCompositionConfig);
            List<BotCompositionsData> listBotComposition = new();

            var configs = botCompositionString.Split('|');

            for (int i = 0; i < configs.Length; i++)
            {
                configs[i] = configs[i].Replace(" ", "");

                var config = new BotCompositionsData()
                {
                    botCompositionData = new()
                };
                listBotComposition.Add(config);

                var datas = configs[i].Split('_');

                foreach (var d in datas)
                {
                    CompositionData botConfig = new();
                    var t = d.Split(',');
                    var activityString = t[0];
                    if (!Enum.TryParse<BotType>(activityString, out var botActivity))
                    {
                        continue;
                    }

                    config.botCompositionData.Add(botActivity, botConfig);
                    if (int.TryParse(t[1], out var minBot))
                    {
                        botConfig.minBot = minBot;
                    }

                    if (int.TryParse(t[2], out var maxBot))
                    {
                        botConfig.maxBot = maxBot;
                    }

                    if (int.TryParse(t[3], out var matchAddition))
                    {
                        botConfig.matchAddition = matchAddition;
                    }

                    if (int.TryParse(t[4], out var winRateAddition))
                    {
                        botConfig.winRateAddition = winRateAddition;
                    }

                    if (int.TryParse(t[5], out var firstTryWinAddition))
                    {
                        botConfig.firstTryWinAddition = firstTryWinAddition;
                    }
                }
            }
            
            return listBotComposition;
        }

        private string GetValueOrDefault(string key, string defaultValue)
        {
            var remoteConfig = RemoteConfigManager.GetString(key, defaultValue);
            if (string.IsNullOrEmpty(remoteConfig))
            {
                remoteConfig = defaultValue;
            }

            return remoteConfig;
        }
    }
}