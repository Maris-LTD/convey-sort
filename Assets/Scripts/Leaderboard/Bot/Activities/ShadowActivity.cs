using System;
using System.Collections.Generic;

namespace MNV
{
    public class ShadowActivity : ABaseBotActivity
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
                int targetRankOffset = rng.Next(1, 3);
                int targetIndex = playerRank - 1 + targetRankOffset;
                bot.score = targetIndex < otherScores.Count ? otherScores[targetIndex] : UnityEngine.Mathf.Max(0, playerScore - rng.Next(10, 20));
            }
        }
    }
}