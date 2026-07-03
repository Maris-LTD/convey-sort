using System;
using System.Collections.Generic;
using System.Text;

namespace MNV
{
    // Deterministic per season (seed = season id) so the board is stable within a season.
    // TODO: replace with bot-selection + behavior scenarios when that system lands.
    public class RandomBotProvider : IBotProvider
    {
        private const int MIN_SCORE = 0;
        private const int MAX_SCORE = 300;
        private const int AVATAR_COUNT = 10;
        private const string NameChars = "abcdefghijklmnopqrstuvwxyz0123456789";

        public List<LeaderboardEntry> GenerateOpponents(SeasonInfo season, int count)
        {
            var rng = new Random(unchecked((int)(season.Id ^ (season.Id >> 32))));
            var list = new List<LeaderboardEntry>(count);

            for (int i = 0; i < count; i++)
            {
                list.Add(new LeaderboardEntry
                {
                    UserName = GenerateName(rng),
                    Score = rng.Next(MIN_SCORE, MAX_SCORE + 1),
                    AvatarId = rng.Next(1, AVATAR_COUNT + 1),
                    IsMe = false
                });
            }

            return list;
        }

        private static string GenerateName(Random rng)
        {
            var sb = new StringBuilder("Player_");
            for (int i = 0; i < 5; i++)
                sb.Append(NameChars[rng.Next(NameChars.Length)]);
            return sb.ToString();
        }
    }
}
