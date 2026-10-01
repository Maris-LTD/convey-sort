using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public class BotTimeConfig
    {
        public Dictionary<BotActivity, BotTimeConfigData> botTimeConfig;
    }

    public class BotTimeConfigData
    {
        public List<int> timeSlotPercent;
        public List<int> dayActive;
    }
}