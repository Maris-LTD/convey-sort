using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public class DifficultyConfigData
    {
        public BotCompositionsData botCompositionsData;
        public BotConfigsData botConfigsData;
    }

    [Serializable]
    public class BotCompositionsData
    {
        public Dictionary<BotType, CompositionData> botCompositionData;
    }

    [Serializable]
    public class CompositionData
    {
        public int minBot;
        public int maxBot;
        public int matchAddition;
        public int winRateAddition;
        public int firstTryWinAddition;
    }

    [Serializable]
    public class BotConfigsData
    {
        public Dictionary<BotActivity, BotConfigData> botConfigData;
    }

    [Serializable]
    public class BotConfigData
    {
        public int minNumDay;
        public int maxNumDay;
        public int minTimeSlot;
        public int maxTimeSlot;
        public int minMatchPerSlot;
        public int maxMatchPerSlot;
        public int defaultWinRate;
        public int defaultFirstTryWinRate;
    }
}