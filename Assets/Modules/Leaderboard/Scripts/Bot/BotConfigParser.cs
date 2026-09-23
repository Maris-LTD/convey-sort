using System;
using System.Collections.Generic;
using System.Linq;
using Games.Core.Utils;

namespace Games.Modules.Leaderboard
{
    public static class BotConfigParser
    {
        public static BotTimeConfig ParseBotTimeConfig(string compressedConfig)
        {
            var botTimeConfig = new BotTimeConfig { botTimeConfig = new() };
            var decode = GzipStringHelper.Decompress(compressedConfig);
            var configs = decode.Split('|');

            for (int i = 0; i < configs.Length; i++)
            {
                configs[i] = configs[i].Replace(" ", "");
                var datas = configs[i].Split('-');
                if (!Enum.TryParse<BotActivity>(datas[0], out var botActivity))
                {
                    continue;
                }

                var config = new BotTimeConfigData
                {
                    timeSlotPercent = new(),
                    dayActive = new(),
                };
                botTimeConfig.botTimeConfig.Add(botActivity, config);
                for (int j = 1; j < 25; j++)
                {
                    var t = datas[j];
                    if (int.TryParse(t, out var percent))
                    {
                        config.timeSlotPercent.Add(percent);
                    }
                }

                if (datas.Length < 26)
                {
                    config.dayActive.AddRange(Enumerable.Range(2, 7));
                }
                else
                {
                    var day = datas[^1];
                    if (day.Equals("ALL", StringComparison.OrdinalIgnoreCase))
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
                            else if (d.Equals("CN", StringComparison.OrdinalIgnoreCase))
                            {
                                config.dayActive.Add(8);
                            }
                        }
                    }
                }
            }

            return botTimeConfig;
        }

        public static List<DifficultyConfigData> ParseDifficultyConfigs(string botConfigStr, string compositionConfigStr)
        {
            var listBotConfigs = GetBotConfigs(botConfigStr);
            var listBotCompositions = GetBotCompositionConfig(compositionConfigStr);

            if (listBotConfigs.Count != listBotCompositions.Count)
            {
                throw new Exception("Config Composition and bot not match - check again");
            }

            var difficultyConfigs = new List<DifficultyConfigData>();
            for (int i = 0; i < listBotConfigs.Count; i++)
            {
                difficultyConfigs.Add(new DifficultyConfigData
                {
                    botCompositionsData = listBotCompositions[i],
                    botConfigsData = listBotConfigs[i]
                });
            }

            return difficultyConfigs;
        }

        private static List<BotConfigsData> GetBotConfigs(string botConfigString)
        {
            var listBotConfig = new List<BotConfigsData>();
            var configs = botConfigString.Split('|');

            for (int i = 0; i < configs.Length; i++)
            {
                configs[i] = configs[i].Replace(" ", "");
                var config = new BotConfigsData { botConfigData = new() };
                listBotConfig.Add(config);

                var datas = configs[i].Split('_');
                foreach (var d in datas)
                {
                    var botConfig = new BotConfigData();
                    var t = d.Split(',');
                    var activityString = t[0];
                    if (!Enum.TryParse<BotActivity>(activityString, out var botActivity))
                    {
                        continue;
                    }

                    config.botConfigData.Add(botActivity, botConfig);
                    if (int.TryParse(t[1], out var minNumDay)) botConfig.minNumDay = minNumDay;
                    if (int.TryParse(t[2], out var maxNumDay)) botConfig.maxNumDay = maxNumDay;
                    if (int.TryParse(t[3], out var minNumTimeSlot)) botConfig.minTimeSlot = minNumTimeSlot;
                    if (int.TryParse(t[4], out var maxNumTimeSlot)) botConfig.maxTimeSlot = maxNumTimeSlot;
                    if (int.TryParse(t[5], out var minMatchPerSlot)) botConfig.minMatchPerSlot = minMatchPerSlot;
                    if (int.TryParse(t[6], out var maxMatchPerSlot)) botConfig.maxMatchPerSlot = maxMatchPerSlot;
                    if (int.TryParse(t[7], out var winRate)) botConfig.defaultWinRate = winRate;
                    if (int.TryParse(t[8], out var firstTryWinRate)) botConfig.defaultFirstTryWinRate = firstTryWinRate;
                }
            }

            return listBotConfig;
        }

        private static List<BotCompositionsData> GetBotCompositionConfig(string botCompositionString)
        {
            var listBotComposition = new List<BotCompositionsData>();
            var configs = botCompositionString.Split('|');

            for (int i = 0; i < configs.Length; i++)
            {
                configs[i] = configs[i].Replace(" ", "");
                var config = new BotCompositionsData { botCompositionData = new() };
                listBotComposition.Add(config);

                var datas = configs[i].Split('_');
                foreach (var d in datas)
                {
                    var botConfig = new CompositionData();
                    var t = d.Split(',');
                    var activityString = t[0];
                    if (!Enum.TryParse<BotType>(activityString, out var botActivity))
                    {
                        continue;
                    }

                    config.botCompositionData.Add(botActivity, botConfig);
                    if (int.TryParse(t[1], out var minBot)) botConfig.minBot = minBot;
                    if (int.TryParse(t[2], out var maxBot)) botConfig.maxBot = maxBot;
                    if (int.TryParse(t[3], out var matchAddition)) botConfig.matchAddition = matchAddition;
                    if (int.TryParse(t[4], out var winRateAddition)) botConfig.winRateAddition = winRateAddition;
                    if (int.TryParse(t[5], out var firstTryWinAddition)) botConfig.firstTryWinAddition = firstTryWinAddition;
                }
            }

            return listBotComposition;
        }
    }
}
