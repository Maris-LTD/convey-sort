using System.Collections.Generic;

namespace MNV
{
    public interface IBotConfig
    {
        public BotTimeConfig GetBotTimeConfig();
        public List<DifficultyConfigData> GetDifficultyConfig();
    }
}