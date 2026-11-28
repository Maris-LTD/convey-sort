using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public class RandomBotProvider : IBotProvider
    {
        public const string PlayerScoreKeyPrefix = "score_";
        public static bool SessionOpened;

        private static readonly string[] GlobalCountries =
        {
            "US", "VN", "JP", "KR", "CN", "GB", "DE", "FR", "BR", "RU",
            "ES", "IT", "TH", "ID", "TR", "PL", "UA", "CZ"
        };

        public UniTask<List<LeaderboardEntry>> GenerateOpponentsAsync(
            LeaderboardScope scope,
            int count,
            int playerLevel,
            string playerCountry)
        {
            int botCount = Mathf.Max(1, count);
            string country = string.IsNullOrEmpty(playerCountry) ? CountryHelper.DefaultCountry : playerCountry;

            int seed = (playerLevel * 31) + ((int)scope * 1000) + 42;
            var rng = new System.Random(seed);

            int topOffset = Mathf.Max(8, playerLevel / 3 + 6);
            int bottomOffset = -Mathf.Max(6, playerLevel / 3 + 4);

            var list = new List<LeaderboardEntry>(botCount);
            for (int i = 0; i < botCount; i++)
            {
                float t = botCount > 1 ? (float)i / (botCount - 1) : 0.5f;
                int targetOffset = Mathf.RoundToInt(Mathf.Lerp(topOffset, bottomOffset, t));
                int jitter = rng.Next(-1, 2);
                int score = Mathf.Max(1, playerLevel + targetOffset + jitter);

                string botCountry = scope == LeaderboardScope.Nation
                    ? country
                    : GlobalCountries[rng.Next(GlobalCountries.Length)];

                list.Add(new LeaderboardEntry
                {
                    UserName = BotHelper.GenerateName(rng),
                    Score = score,
                    AvatarId = rng.Next(1, 7),
                    CountryCode = botCountry,
                    IsMe = false
                });
            }

            return UniTask.FromResult(list);
        }

        public UniTask<List<LeaderboardEntry>> GenerateOpponentsAsync(SeasonInfo season, int count)
        {
            return GenerateOpponentsAsync(
                LeaderboardScope.Global,
                count,
                LeaderboardScore.Current,
                CountryHelper.DefaultCountry);
        }
    }
}
