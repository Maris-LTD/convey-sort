using System;
using System.Collections.Generic;

namespace MNV
{
    public class NemesisActivity : ABaseBotActivity
    {
        public override void Initialize(
            BotData bot, 
            DifficultyConfigData difficulty, 
            BotTimeConfig botTimeConfig, 
            Random rng)
        {
        }

        public override void Simulate(
            BotData bot, 
            DateTime start, 
            DateTime now, 
            int botIndex, 
            long seasonId)
        {
        }

        public override void SimulateSpecial(
            BotData bot, 
            int playerScore, 
            int playerRank, 
            List<int> otherScores, 
            Random rng)
        {
            if (playerRank > 5)
            {
                bot.score = playerScore + rng.Next(1, 3);
            }
        }
    }
}