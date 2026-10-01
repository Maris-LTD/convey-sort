using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public class ShadowActivity : ABaseBotActivity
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
                    int targetRankOffset = rng.Next(1, 3);
                    int targetIndex = playerRank - 1 + targetRankOffset;
                    if (targetIndex < otherScores.Count)
                    {
                        bot.score = otherScores[targetIndex];
                    }
                    else
                    {
                        bot.score = UnityEngine.Mathf.Max(0, playerScore - rng.Next(10, 20));
                    }
                }
            }
        }
    }
}