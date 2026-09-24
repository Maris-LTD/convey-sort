using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassConfigTests
    {
        private static BattlePassConfig Create(string costs, string rewards) =>
            BattlePassConfigParser.Parse(30, "1,3,5", costs, "10,50", rewards);

        [Test]
        public void FewerRewardStagesThanCosts_PadsWithEmpty()
        {
            BattlePassConfig config = Create("1,2,3,4", "100/200|,15");

            Assert.AreEqual(4, config.StageCount);
            RewardAssert.Track("C:100", config.GetRewards(0, BattlePassTrack.Free));
            RewardAssert.Track("C:200", config.GetRewards(0, BattlePassTrack.Premium));
            RewardAssert.Track("L:15", config.GetRewards(1, BattlePassTrack.Free));
            Assert.IsTrue(config.GetStageRewards(2).IsEmpty);
            Assert.IsTrue(config.GetStageRewards(3).IsEmpty);
        }

        [Test]
        public void MoreRewardStagesThanCosts_DropsExtra()
        {
            BattlePassConfig config = Create("1,2", "1|2|3|4");

            Assert.AreEqual(2, config.StageCount);
            RewardAssert.Track("C:2", config.GetRewards(1, BattlePassTrack.Free));
            Assert.IsTrue(config.GetStageRewards(2).IsEmpty);
        }

        [TestCase(-1)]
        [TestCase(3)]
        [TestCase(100)]
        public void OutOfRangeStage_IsSafe(int stage)
        {
            BattlePassConfig config = Create("1,2,3", "1|2|3");

            Assert.IsFalse(config.IsValidStage(stage));
            Assert.AreEqual(0, config.GetStageCost(stage));
            Assert.IsTrue(config.GetStageRewards(stage).IsEmpty);
            Assert.AreEqual(0, config.GetRewards(stage, BattlePassTrack.Premium).Count);
        }

        [Test]
        public void StageCost_IsPerStageNotCumulative()
        {
            BattlePassConfig config = Create("4,1,7", "");

            Assert.AreEqual(4, config.GetStageCost(0));
            Assert.AreEqual(1, config.GetStageCost(1));
            Assert.AreEqual(7, config.GetStageCost(2));
        }

        [TestCase(-1, 0)]
        [TestCase(0, 1)]
        [TestCase(1, 3)]
        [TestCase(2, 5)]
        [TestCase(3, 0)]
        public void KeysFor_Difficulty(int difficulty, int expected)
        {
            Assert.AreEqual(expected, Create("1", "").KeysFor(difficulty));
        }

        [Test]
        public void Constructor_CopiesInputArrays()
        {
            int[] levelKeys = { 1, 3, 5 };
            int[] costs = { 2, 2 };
            var config = new BattlePassConfig(30, levelKeys, costs, new BattlePassCoinBank(10, 50), null);

            levelKeys[0] = 99;
            costs[0] = 99;

            Assert.AreEqual(1, config.KeysFor(0));
            Assert.AreEqual(2, config.GetStageCost(0));
            Assert.IsTrue(config.GetStageRewards(0).IsEmpty);
        }

        [Test]
        public void Constructor_NullArraysAreEmpty()
        {
            var config = new BattlePassConfig(30, null, null, default, null);

            Assert.AreEqual(0, config.StageCount);
            Assert.AreEqual(0, config.KeysFor(0));
        }
    }
}
