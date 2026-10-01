using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class SeasonSettlementCommitTests : SettlementFixture
    {
        [Test]
        public void Commit_GrantsUnclaimedPlusBankCoinsOnce()
        {
            BattlePassSaveData save = EndedSave(4, premium: true, bankKeys: 25);

            SeasonSettlementResult result = Settlement.Commit(save, Config);

            Assert.AreEqual(100, result.BankCoins);
            Assert.AreEqual(1, Granter.Grants.Count);
            RewardAssert.Track("C:405 L:15 B1:1 B3:2", Granter.Grants[0]);
            Assert.AreEqual(BattlePassIds.Source, Granter.Sources[0]);
        }

        [Test]
        public void Commit_MarksSettledClaimsAndEmptiesBank()
        {
            BattlePassSaveData save = EndedSave(4, premium: true, bankKeys: 27);

            Settlement.Commit(save, Config);

            Assert.AreEqual(202609, save.settledSeasonId);
            Assert.AreEqual(0, save.bankKeys);
            Assert.AreEqual(0, StageClaims.ClaimableCount(save, Config));
            Assert.IsFalse(Lifecycle.IsEnded(save));
        }

        [Test]
        public void Commit_SavesBeforeGranting()
        {
            BattlePassSaveData save = EndedSave(4, premium: true);
            int savesAtGrant = -1;
            int settledAtGrant = -1;
            Granter.OnGrant = () =>
            {
                savesAtGrant = Store.SaveCount;
                settledAtGrant = Repository.Load().settledSeasonId;
            };

            Settlement.Commit(save, Config);

            Assert.AreEqual(1, savesAtGrant);
            Assert.AreEqual(202609, settledAtGrant);
        }

        [Test]
        public void Commit_Twice_SecondIsNoOp()
        {
            BattlePassSaveData save = EndedSave(4, premium: true, bankKeys: 30);
            Settlement.Commit(save, Config);

            SeasonSettlementResult second = Settlement.Commit(save, Config);

            Assert.IsFalse(second.HasSeason);
            Assert.AreEqual(1, Granter.Grants.Count);
            Assert.AreEqual(1, Store.SaveCount);
        }

        [Test]
        public void Commit_AfterReloadFromSave_IsStillNoOp()
        {
            Settlement.Commit(EndedSave(4, premium: true), Config);

            SeasonSettlementResult second = Settlement.Commit(Repository.Load(), Config);

            Assert.IsFalse(second.HasSeason);
            Assert.AreEqual(1, Granter.Grants.Count);
        }

        [Test]
        public void Commit_WhileActive_DoesNothing()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4, premium: true);

            Assert.IsFalse(Settlement.Commit(save, Config).HasSeason);

            Assert.AreEqual(0, Store.SaveCount);
            Assert.IsEmpty(Granter.Grants);
            Assert.AreEqual(BattlePassSeason.None, save.settledSeasonId);
        }

        [Test]
        public void Commit_NothingToGive_SettlesWithoutGrant()
        {
            SeasonSettlementResult result = Settlement.Commit(EndedSave(0), Config);

            Assert.IsTrue(result.HasSeason);
            Assert.IsTrue(result.IsEmpty);
            Assert.IsEmpty(Granter.Grants);
            Assert.AreEqual(1, Store.SaveCount);
            Assert.AreEqual(202609, Repository.Load().settledSeasonId);
        }

        [Test]
        public void Commit_AfterSkippedMonths_SettlesJoinedSeason()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1);
            Clock.Now = new DateTime(2027, 2, 14);

            SeasonSettlementResult result = Settlement.Commit(save, Config);

            Assert.AreEqual(202609, result.SeasonId);
            RewardAssert.Track("C:100", Granter.Grants[0]);
        }

        [Test]
        public void Commit_ThenJoinNewSeason_StartsFresh()
        {
            BattlePassSaveData save = EndedSave(4, premium: true, bankKeys: 30);
            Settlement.Commit(save, Config);

            Assert.AreEqual(BattlePassState.Eligible, Lifecycle.GetState(save, Config, 30));
            Assert.IsTrue(Lifecycle.TryJoin(save, Config, 30));

            Assert.AreEqual(202610, save.seasonId);
            Assert.AreEqual(202609, save.settledSeasonId);
            Assert.IsFalse(save.premium);
            Assert.AreEqual(0, save.anchorStage);
            Assert.IsEmpty(save.claimedFree);
            Assert.IsFalse(Settlement.Compute(save, Config).HasSeason);
        }

        [Test]
        public void Commit_ClockRewoundAfterSettle_CannotResettle()
        {
            BattlePassSaveData save = EndedSave(4, premium: true);
            Settlement.Commit(save, Config);
            Clock.Now = new DateTime(2026, 9, 25);

            Assert.AreEqual(BattlePassState.Suspended, Lifecycle.GetState(save, Config, 30));
            Clock.Now = new DateTime(2026, 11, 1);
            Assert.IsFalse(Settlement.Commit(save, Config).HasSeason);
            Assert.AreEqual(1, Granter.Grants.Count);
        }
    }
}
