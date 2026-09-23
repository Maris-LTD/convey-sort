using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public class NemesisActivity : ABaseBotActivity
    {
        public override void Initialize(
            BotData bot, 
            DifficultyConfigData difficulty, 
            BotTimeConfig botTimeConfig, 
            System.Random rng)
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
            System.Random rng)
        {
            if (rng.Next(100) < 70)
            {
                if (playerRank > 5)
                {
                    bot.score = playerScore + rng.Next(1, 3);
                }
            }
        }
    }
}