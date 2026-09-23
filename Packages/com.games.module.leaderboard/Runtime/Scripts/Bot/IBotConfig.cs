using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public interface IBotConfig
    {
        public BotTimeConfig GetBotTimeConfig();
        public List<DifficultyConfigData> GetDifficultyConfig();
    }
}