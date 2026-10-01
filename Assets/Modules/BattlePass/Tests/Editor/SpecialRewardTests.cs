using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class SpecialRewardTests : LifecycleFixture
    {
        [Test]
        public void Join_ZeroCostFirstStage_FreeRewardClaimableRightAway()
        {
            BattlePassConfig config = TestConfigs.Create("0,2,3", ",15,,,,/|,15,,,,/|,15,,,,/");

            Assert.IsTrue(Lifecycle.TryJoin(Save, config, 30));

            Assert.AreEqual(1, Save.anchorStage);
            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(Save, config, 0, BattlePassTrack.Free));
            Assert.AreEqual(StageState.Locked, StageClaims.GetState(Save, config, 1, BattlePassTrack.Free));
        }

        [Test]
        public void EmptyPremiumAtStageZero_ShowsSpecialReward()
        {
            BattlePassConfig config = TestConfigs.Create("0,2", ",15,,,,/|,15,,,,/100,,,,,");

            Assert.IsTrue(SpecialReward.IsShownAt(config, 0));
            Assert.IsFalse(SpecialReward.IsShownAt(config, 1));
        }

        [Test]
        public void ConfiguredPremiumAtStageZero_HidesSpecialReward()
        {
            BattlePassConfig config = TestConfigs.Create("0,2", ",15,,,,/100,,,,,|,15,,,,/");

            Assert.IsFalse(SpecialReward.IsShownAt(config, 0));
        }

        [Test]
        public void State_FollowsPremium()
        {
            Assert.AreEqual(StageState.RequiresPremium, SpecialReward.GetState(Save));

            Save.premium = true;

            Assert.AreEqual(StageState.Claimed, SpecialReward.GetState(Save));
        }
    }
}
