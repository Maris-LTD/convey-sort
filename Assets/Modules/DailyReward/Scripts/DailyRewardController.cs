using System.Collections.Generic;

namespace Games.Modules.DailyReward
{
    public class DailyRewardController : IDailyRewardController
    {
        private DailyRewardConfig _config;
        
        public int GetCycleDays()
        {
            return _config.CycleDays;
        }

        public int GetStartAtLevel()
        {
            return _config.StartAtLevel;
        }
    }
}