using System.Collections.Generic;
using Games.Core.Economy;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class StageClaimsTests
    {
        private static readonly BattlePassConfig Config =
            TestConfigs.Create("1,1,1,1", "100/200|,15/|,,1/,,,,2|/5");

        [Test]
        public void UnreachedStage_IsLocked()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1, premium: true);

            Assert.AreEqual(StageState.Locked, StageClaims.GetState(save, Config, 1, BattlePassTrack.Free));
            Assert.AreEqual(StageState.Locked, StageClaims.GetState(save, Config, 2, BattlePassTrack.Premium));
        }

        [Test]
        public void ReachedStage_FreeIsClaimable()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1);

            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 0, BattlePassTrack.Free));
        }

        [Test]
        public void ReachedStage_PremiumRequiresPass()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1);

            Assert.AreEqual(StageState.RequiresPremium, StageClaims.GetState(save, Config, 0, BattlePassTrack.Premium));
            Assert.IsFalse(StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Premium, out _));
        }

        [Test]
        public void TrackWithoutRewards_IsEmpty()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4, premium: true);

            Assert.AreEqual(StageState.Empty, StageClaims.GetState(save, Config, 1, BattlePassTrack.Premium));
            Assert.AreEqual(StageState.Empty, StageClaims.GetState(save, Config, 3, BattlePassTrack.Free));
            Assert.IsFalse(StageClaims.TryClaim(save, Config, 1, BattlePassTrack.Premium, out _));
        }

        [TestCase(-1)]
        [TestCase(4)]
        public void OutOfRangeStage_IsEmpty(int stage)
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4, premium: true);

            Assert.AreEqual(StageState.Empty, StageClaims.GetState(save, Config, stage, BattlePassTrack.Free));
            Assert.IsFalse(StageClaims.TryClaim(save, Config, stage, BattlePassTrack.Free, out _));
        }

        [Test]
        public void Claim_ReturnsRewardsAndMarksClaimed()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 2);

            Assert.IsTrue(StageClaims.TryClaim(save, Config, 1, BattlePassTrack.Free, out IReadOnlyList<RewardData> rewards));

            RewardAssert.Track("L:15", rewards);
            Assert.AreEqual(StageState.Claimed, StageClaims.GetState(save, Config, 1, BattlePassTrack.Free));
            CollectionAssert.AreEqual(new[] { 1 }, save.claimedFree);
            Assert.IsEmpty(save.claimedPremium);
        }

        [Test]
        public void ClaimTwice_SecondFails()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1);
            StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Free, out _);

            Assert.IsFalse(StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Free, out IReadOnlyList<RewardData> rewards));
            Assert.AreEqual(0, rewards.Count);
            Assert.AreEqual(1, save.claimedFree.Count);
        }

        [Test]
        public void ClaimOutOfOrder_IsAllowed()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 3, premium: true);

            Assert.IsTrue(StageClaims.TryClaim(save, Config, 2, BattlePassTrack.Premium, out _));
            Assert.IsTrue(StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Free, out _));
            Assert.IsTrue(StageClaims.TryClaim(save, Config, 2, BattlePassTrack.Free, out _));

            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 1, BattlePassTrack.Free));
            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 0, BattlePassTrack.Premium));
        }

        [Test]
        public void FreeAndPremiumClaims_AreIndependent()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1, premium: true);
            StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Premium, out IReadOnlyList<RewardData> premium);

            RewardAssert.Track("C:200", premium);
            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 0, BattlePassTrack.Free));
        }

        [Test]
        public void BuyingPremiumMidSeason_UnlocksEveryReachedPremiumStage()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4);
            StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Free, out _);
            Assert.AreEqual(2, StageClaims.ClaimableCount(save, Config));

            save.premium = true;

            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 0, BattlePassTrack.Premium));
            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 2, BattlePassTrack.Premium));
            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 3, BattlePassTrack.Premium));
            Assert.AreEqual(5, StageClaims.ClaimableCount(save, Config));
        }

        [Test]
        public void ClaimableCount_OnlyCountsReachedNonEmptyUnclaimed()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 2, premium: true);

            Assert.AreEqual(3, StageClaims.ClaimableCount(save, Config));

            StageClaims.TryClaim(save, Config, 1, BattlePassTrack.Free, out _);

            Assert.AreEqual(2, StageClaims.ClaimableCount(save, Config));
        }

        [Test]
        public void ClaimableCount_FreshSaveIsZero()
        {
            Assert.AreEqual(0, StageClaims.ClaimableCount(TestConfigs.ActiveSave(), Config));
        }

        [Test]
        public void ReachingStageByKeys_MakesItClaimable()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();
            Assert.AreEqual(StageState.Locked, StageClaims.GetState(save, Config, 0, BattlePassTrack.Free));

            KeyProgression.AddKeys(save, Config, 1);

            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(save, Config, 0, BattlePassTrack.Free));
        }

        [Test]
        public void CollectClaimable_MatchesClaimAllWithoutMarking()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 3, premium: true);
            StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Premium, out _);

            List<RewardData> peeked = StageClaims.CollectClaimable(save, Config);

            RewardAssert.Track("C:100 L:15 B1:1 B3:2", peeked);
            Assert.AreEqual(4, StageClaims.ClaimableCount(save, Config));
            RewardAssert.Track("C:100 L:15 B1:1 B3:2", StageClaims.ClaimAll(save, Config));
        }

        [Test]
        public void ClaimAll_WithoutPremium_TakesFreeOnly()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4);
            StageClaims.TryClaim(save, Config, 1, BattlePassTrack.Free, out _);

            List<RewardData> rewards = StageClaims.ClaimAll(save, Config);

            RewardAssert.Track("C:100 B1:1", rewards);
            Assert.AreEqual(0, StageClaims.ClaimableCount(save, Config));
            Assert.AreEqual(StageState.RequiresPremium, StageClaims.GetState(save, Config, 0, BattlePassTrack.Premium));
        }

        [Test]
        public void ClaimAll_WithPremium_TakesEverythingReachedAndUnclaimed()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 3, premium: true);
            StageClaims.TryClaim(save, Config, 0, BattlePassTrack.Premium, out _);

            List<RewardData> rewards = StageClaims.ClaimAll(save, Config);

            RewardAssert.Track("C:100 L:15 B1:1 B3:2", rewards);
            Assert.AreEqual(StageState.Locked, StageClaims.GetState(save, Config, 3, BattlePassTrack.Premium));
            Assert.IsEmpty(StageClaims.ClaimAll(save, Config));
        }

        [Test]
        public void ClaimedStage_StaysClaimedAfterConfigChange()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 2);
            StageClaims.TryClaim(save, Config, 1, BattlePassTrack.Free, out _);
            BattlePassConfig changed = TestConfigs.Create("1,1,1,1", "|/|999");

            Assert.AreEqual(StageState.Claimed, StageClaims.GetState(save, changed, 1, BattlePassTrack.Free));
            Assert.AreEqual(StageState.Empty, StageClaims.GetState(save, changed, 0, BattlePassTrack.Free));
        }

        [Test]
        public void ClaimsBeyondShrunkConfig_AreIgnored()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4);
            StageClaims.TryClaim(save, Config, 2, BattlePassTrack.Free, out _);
            BattlePassConfig shrunk = TestConfigs.Create("1,1", "5|6");
            KeyProgression.Reconcile(save, shrunk);

            Assert.AreEqual(StageState.Empty, StageClaims.GetState(save, shrunk, 2, BattlePassTrack.Free));
            Assert.AreEqual(2, StageClaims.ClaimableCount(save, shrunk));
        }
    }
}
