using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassConfigParserTests
    {
        private static readonly int[] DefaultLevelKeys = { 1, 3, 5 };

        [TestCase(30, 30)]
        [TestCase(1, 1)]
        [TestCase(45, 45)]
        [TestCase(0, 30)]
        [TestCase(-5, 30)]
        public void UnlockLevel_NonPositiveFallsBack(int raw, int expected)
        {
            Assert.AreEqual(expected, BattlePassConfigParser.ParseUnlockLevel(raw));
        }

        [Test]
        public void LevelKeys_Valid()
        {
            CollectionAssert.AreEqual(new[] { 2, 4, 6 }, BattlePassConfigParser.ParseLevelKeys("2,4,6"));
        }

        [Test]
        public void LevelKeys_ExtraElementsIgnored()
        {
            CollectionAssert.AreEqual(new[] { 2, 4, 6 }, BattlePassConfigParser.ParseLevelKeys("2,4,6,8,10"));
        }

        [Test]
        public void LevelKeys_ZeroAllowed()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 0 }, BattlePassConfigParser.ParseLevelKeys("0,1,0"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("1,3")]
        [TestCase("1,,5")]
        [TestCase("1,-3,5")]
        [TestCase("1,three,5")]
        public void LevelKeys_BrokenFallsBackToDefault(string raw)
        {
            Assert.IsFalse(BattlePassConfigParser.TryParseLevelKeys(raw, out _));
            CollectionAssert.AreEqual(DefaultLevelKeys, BattlePassConfigParser.ParseLevelKeys(raw));
        }

        [Test]
        public void StageCosts_StageCountEqualsElementCount()
        {
            int[] costs = BattlePassConfigParser.ParseStageCosts("5,5,10");

            CollectionAssert.AreEqual(new[] { 5, 5, 10 }, costs);
        }

        [Test]
        public void StageCosts_DefaultIsZeroToThirty()
        {
            int[] costs = BattlePassConfigParser.ParseStageCosts(BattlePassConfigDefaults.StageCosts);

            Assert.AreEqual(31, costs.Length);
            for (int i = 0; i < costs.Length; i++)
                Assert.AreEqual(i, costs[i]);
        }

        [Test]
        public void StageCosts_ZeroAllowedOnlyAtStageZero()
        {
            Assert.IsTrue(BattlePassConfigParser.TryParseStageCosts("0,2,3", out int[] costs));
            CollectionAssert.AreEqual(new[] { 0, 2, 3 }, costs);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("1,0,3")]
        [TestCase("1,-2,3")]
        [TestCase("1,,3")]
        [TestCase("1,2,")]
        [TestCase("a")]
        public void StageCosts_BrokenFallsBackToDefault(string raw)
        {
            Assert.IsFalse(BattlePassConfigParser.TryParseStageCosts(raw, out _));
            Assert.AreEqual(31, BattlePassConfigParser.ParseStageCosts(raw).Length);
        }

        [Test]
        public void CoinBank_Valid()
        {
            BattlePassCoinBank bank = BattlePassConfigParser.ParseCoinBank("20,75");

            Assert.AreEqual(20, bank.KeysPerPayout);
            Assert.AreEqual(75, bank.CoinsPerPayout);
        }

        [Test]
        public void CoinBank_ExtraElementsIgnored()
        {
            BattlePassCoinBank bank = BattlePassConfigParser.ParseCoinBank("20,75,999");

            Assert.AreEqual(20, bank.KeysPerPayout);
            Assert.AreEqual(75, bank.CoinsPerPayout);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("10")]
        [TestCase("0,50")]
        [TestCase("10,0")]
        [TestCase("-10,50")]
        [TestCase("10,,")]
        [TestCase("ten,50")]
        public void CoinBank_BrokenFallsBackToDefault(string raw)
        {
            Assert.IsFalse(BattlePassConfigParser.TryParseCoinBank(raw, out _));

            BattlePassCoinBank bank = BattlePassConfigParser.ParseCoinBank(raw);
            Assert.AreEqual(10, bank.KeysPerPayout);
            Assert.AreEqual(50, bank.CoinsPerPayout);
        }

        [Test]
        public void Rewards_BrokenFallsBackToDefault()
        {
            BattlePassStageRewards[] stages = BattlePassConfigParser.ParseRewards("abc");

            Assert.AreEqual(31, stages.Length);
            RewardAssert.Track("L:15", stages[0].Free);
        }

        [Test]
        public void Defaults_AllParse()
        {
            Assert.IsTrue(BattlePassConfigParser.TryParseLevelKeys(BattlePassConfigDefaults.LevelKeys, out _));
            Assert.IsTrue(BattlePassConfigParser.TryParseStageCosts(BattlePassConfigDefaults.StageCosts, out _));
            Assert.IsTrue(BattlePassConfigParser.TryParseCoinBank(BattlePassConfigDefaults.CoinBank, out _));
            Assert.IsTrue(BattlePassRewardCodec.TryDecode(BattlePassConfigDefaults.Rewards, out _));
        }

        [Test]
        public void Parse_EachKeyFallsBackIndependently()
        {
            BattlePassConfig config = BattlePassConfigParser.Parse(0, "2,4,6", "broken", "5,20", "");

            Assert.AreEqual(30, config.UnlockLevel);
            Assert.AreEqual(4, config.KeysFor(1));
            Assert.AreEqual(31, config.StageCount);
            Assert.AreEqual(5, config.CoinBank.KeysPerPayout);
            Assert.AreEqual(20, config.CoinBank.CoinsPerPayout);
            RewardAssert.Track("L:15", config.GetRewards(0, BattlePassTrack.Free));
        }

        [Test]
        public void CreateDefault_MatchesDefaults()
        {
            BattlePassConfig config = BattlePassConfigParser.CreateDefault();

            Assert.AreEqual(30, config.UnlockLevel);
            Assert.AreEqual(31, config.StageCount);
            Assert.AreEqual(1, config.KeysFor(0));
            Assert.AreEqual(3, config.KeysFor(1));
            Assert.AreEqual(5, config.KeysFor(2));
            Assert.AreEqual(10, config.CoinBank.KeysPerPayout);
            Assert.AreEqual(50, config.CoinBank.CoinsPerPayout);
        }
    }
}
