using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class SeasonSettlementComputeTests : SettlementFixture
    {
        [Test]
        public void NullDependencies_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new SeasonSettlement(null, Repository, Granter));
            Assert.Throws<ArgumentNullException>(() => new SeasonSettlement(Lifecycle, null, Granter));
            Assert.Throws<ArgumentNullException>(() => new SeasonSettlement(Lifecycle, Repository, null));
        }

        [Test]
        public void Compute_WhileActive_ReturnsNone()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4, premium: true);

            SeasonSettlementResult result = Settlement.Compute(save, Config);

            Assert.IsFalse(result.HasSeason);
            Assert.IsTrue(result.IsEmpty);
        }

        [Test]
        public void Compute_NotJoined_ReturnsNone()
        {
            Clock.Now = new DateTime(2026, 10, 1);

            Assert.IsFalse(Settlement.Compute(new BattlePassSaveData(), Config).HasSeason);
        }

        [Test]
        public void Compute_DoesNotChangeState()
        {
            BattlePassSaveData save = EndedSave(4, premium: true, bankKeys: 20);

            Settlement.Compute(save, Config);

            Assert.IsEmpty(save.claimedFree);
            Assert.IsEmpty(save.claimedPremium);
            Assert.AreEqual(20, save.bankKeys);
            Assert.AreEqual(BattlePassSeason.None, save.settledSeasonId);
            Assert.AreEqual(0, Store.SaveCount);
            Assert.IsEmpty(Granter.Grants);
            Assert.IsTrue(Lifecycle.IsEnded(save));
        }

        [Test]
        public void Compute_WithoutPremium_OnlyFreeRewards()
        {
            SeasonSettlementResult result = Settlement.Compute(EndedSave(4), Config);

            Assert.AreEqual(202609, result.SeasonId);
            RewardAssert.Track("C:100 L:15 B1:1", result.UnclaimedRewards);
            Assert.AreEqual(0, result.BankCoins);
        }

        [Test]
        public void Compute_WithPremium_MergesBothTracks()
        {
            SeasonSettlementResult result = Settlement.Compute(EndedSave(4, premium: true), Config);

            RewardAssert.Track("C:305 L:15 B1:1 B3:2", result.UnclaimedRewards);
        }

        [Test]
        public void Compute_SkipsClaimedAndUnreachedStages()
        {
            BattlePassSaveData save = EndedSave(2, premium: true);
            save.claimedPremium.Add(0);

            RewardAssert.Track("C:100 L:15", Settlement.Compute(save, Config).UnclaimedRewards);
        }

        [Test]
        public void Compute_EverythingClaimed_IsEmptyButStillPending()
        {
            BattlePassSaveData save = EndedSave(1);
            save.claimedFree.Add(0);

            SeasonSettlementResult result = Settlement.Compute(save, Config);

            Assert.IsTrue(result.HasSeason);
            Assert.IsTrue(result.IsEmpty);
        }

        [TestCase(0, 0)]
        [TestCase(9, 0)]
        [TestCase(10, 50)]
        [TestCase(57, 250)]
        public void Compute_BankPaysWholePayouts(int bankKeys, int expectedCoins)
        {
            SeasonSettlementResult result = Settlement.Compute(EndedSave(4, premium: true, bankKeys: bankKeys), Config);

            Assert.AreEqual(bankKeys, result.BankKeys);
            Assert.AreEqual(expectedCoins, result.BankCoins);
            Assert.AreEqual(expectedCoins > 0, result.HasBankCoins);
        }

        [Test]
        public void Compute_BankIgnoredWithoutPremium()
        {
            SeasonSettlementResult result = Settlement.Compute(EndedSave(4, bankKeys: 40), Config);

            Assert.AreEqual(0, result.BankKeys);
            Assert.AreEqual(0, result.BankCoins);
        }

        [Test]
        public void Compute_BankUsesLatestConfig()
        {
            BattlePassConfig changed = BattlePassConfigParser.Parse(30, "1,3,5", "1,1,1,1", "20,100", Rewards);

            SeasonSettlementResult result = Settlement.Compute(EndedSave(4, premium: true, bankKeys: 45), changed);

            Assert.AreEqual(200, result.BankCoins);
        }
    }
}
