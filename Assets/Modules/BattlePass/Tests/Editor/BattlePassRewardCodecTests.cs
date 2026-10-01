using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassRewardCodecTests
    {
        private static readonly string[,] UserTable =
        {
            { "L:15", "" },
            { "L:15", "B1:1 B2:1" },
            { "B1:1", "B3:1" },
            { "B2:1", "L:30" },
            { "L:15", "B1:1" },
            { "C:200 B3:1 B4:1", "C:500 B3:1 B4:1" },
            { "B2:2", "L:120" },
            { "B3:2", "C:2000" },
            { "L:180", "C:500" },
            { "B4:1", "C:600" },
            { "L:360", "C:10000" },
            { "L:30", "C:100" },
            { "L:30", "C:200" },
            { "L:60", "B1:1" },
            { "C:300", "L:60" },
            { "C:400 B1:1 B2:1", "L:120 B1:1 B2:1" },
            { "B2:2", "L:120" },
            { "B3:2", "C:2000" },
            { "L:180", "C:500" },
            { "B4:1", "C:600" },
            { "L:360 B2:1 B3:1", "C:10000 B2:1 B3:1" },
            { "L:30", "C:100" },
            { "L:30", "C:200" },
            { "L:60", "B1:1" },
            { "C:300", "L:60" },
            { "C:400 B3:1 B4:1", "L:120 B3:1 B4:1" },
            { "B2:2", "L:120" },
            { "B3:2", "C:2000" },
            { "L:180", "C:500" },
            { "B4:1", "C:600" },
            { "L:360 B1:1 B2:1", "C:10000 B1:1 B2:1" }
        };

        [Test]
        public void DefaultString_DecodesToUserTable()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode(BattlePassConfigDefaults.Rewards, out var stages));
            Assert.AreEqual(UserTable.GetLength(0), stages.Length);

            for (int i = 0; i < stages.Length; i++)
            {
                RewardAssert.Track(UserTable[i, 0], stages[i].Free, $"stage {i} free");
                RewardAssert.Track(UserTable[i, 1], stages[i].Premium, $"stage {i} premium");
            }
        }

        [Test]
        public void AllColumns_MapInItemTypeOrder()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("1,2,3,4,5,6/60,50,40,30,20,10", out var stages));

            RewardAssert.Track("C:1 L:2 B1:3 B2:4 B3:5 B4:6", stages[0].Free);
            RewardAssert.Track("C:60 L:50 B1:40 B2:30 B3:20 B4:10", stages[0].Premium);
        }

        [Test]
        public void EmptyStagesAndTracks_AreValid()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("||,,,,,/,,,,,|/", out var stages));

            Assert.AreEqual(4, stages.Length);
            foreach (BattlePassStageRewards stage in stages)
                Assert.IsTrue(stage.IsEmpty);
        }

        [Test]
        public void MissingTrackSeparator_LeavesPremiumEmpty()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("100", out var stages));

            RewardAssert.Track("C:100", stages[0].Free);
            RewardAssert.Track("", stages[0].Premium);
        }

        [Test]
        public void MissingTrailingColumns_AreEmpty()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode(",30/,,2", out var stages));

            RewardAssert.Track("L:30", stages[0].Free);
            RewardAssert.Track("B1:2", stages[0].Premium);
        }

        [Test]
        public void ExtraColumns_AreIgnored()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("1,,,,,,99,abc/,,,,,,-5", out var stages));

            RewardAssert.Track("C:1", stages[0].Free);
            RewardAssert.Track("", stages[0].Premium);
        }

        [Test]
        public void ZeroAmount_IsNoReward()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("0,0,1/0", out var stages));

            RewardAssert.Track("B1:1", stages[0].Free);
            RewardAssert.Track("", stages[0].Premium);
        }

        [Test]
        public void Whitespace_IsTrimmed()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode(" 200 , 15 / 500 | , , 3 ", out var stages));

            RewardAssert.Track("C:200 L:15", stages[0].Free);
            RewardAssert.Track("C:500", stages[0].Premium);
            RewardAssert.Track("B1:3", stages[1].Free);
        }

        [Test]
        public void HugeValues_AreNotRejected()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("2000000000,1/", out var stages));

            RewardAssert.Track("C:2000000000 L:1", stages[0].Free);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("100,abc/")]
        [TestCase("100/,x")]
        [TestCase("-1")]
        [TestCase(",15/,,,,,|,,1.5")]
        [TestCase("1/2/3")]
        public void BrokenString_Fails(string raw)
        {
            Assert.IsFalse(BattlePassRewardCodec.TryDecode(raw, out var stages));
            Assert.IsNull(stages);
        }

        [Test]
        public void EmptyStage_IsSharedEmptyInstance()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("|1", out var stages));

            Assert.AreSame(BattlePassStageRewards.Empty, stages[0]);
            Assert.IsFalse(stages[1].IsEmpty);
        }

        [Test]
        public void StageRewards_GetByTrack()
        {
            Assert.IsTrue(BattlePassRewardCodec.TryDecode("5/7", out var stages));

            RewardAssert.Track("C:5", stages[0].Get(BattlePassTrack.Free));
            RewardAssert.Track("C:7", stages[0].Get(BattlePassTrack.Premium));
        }
    }
}
