using System.Collections.Generic;
using Games.Core.Economy;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public static class RewardAssert
    {
        public static void Track(string expected, IReadOnlyList<RewardData> actual, string context = "")
        {
            List<RewardData> expectedRewards = ParseShorthand(expected);
            Assert.AreEqual(expectedRewards.Count, actual.Count, $"{context} reward count ({expected})");
            for (int i = 0; i < expectedRewards.Count; i++)
            {
                Assert.AreEqual(expectedRewards[i].itemType, actual[i].itemType, $"{context} item #{i}");
                Assert.AreEqual(expectedRewards[i].amount, actual[i].amount, $"{context} amount #{i}");
            }
        }

        private static List<RewardData> ParseShorthand(string shorthand)
        {
            var result = new List<RewardData>();
            if (string.IsNullOrWhiteSpace(shorthand))
                return result;

            foreach (string token in shorthand.Split(' '))
            {
                int split = token.IndexOf(':');
                result.Add(new RewardData(ItemFor(token.Substring(0, split)), int.Parse(token.Substring(split + 1))));
            }

            return result;
        }

        private static ItemType ItemFor(string code) => code switch
        {
            "C" => ItemType.Coin,
            "L" => ItemType.Live,
            "B1" => ItemType.Booster1,
            "B2" => ItemType.Booster2,
            "B3" => ItemType.Booster3,
            "B4" => ItemType.Booster4,
            _ => throw new AssertionException($"Unknown reward code {code}")
        };
    }
}
