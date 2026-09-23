using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public abstract class ABaseBotActivity
    {
        public abstract void Initialize(
            BotData bot, 
            DifficultyConfigData difficulty, 
            BotTimeConfig botTimeConfig, 
            Random rng);

        public abstract void Simulate(
            BotData bot, 
            DateTime start, 
            DateTime now, 
            int botIndex, 
            long seasonId);

        public abstract void SimulateSpecial(
            BotData bot, 
            int playerScore, 
            int playerRank, 
            List<int> otherScores, 
            Random rng);
    }
}