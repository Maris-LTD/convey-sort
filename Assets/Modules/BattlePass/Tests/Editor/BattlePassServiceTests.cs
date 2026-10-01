using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassServiceTests : ServiceFixture
    {
        [Test]
        public void NullDependencies_Throw()
        {
            var settlement = new SeasonSettlement(Lifecycle, new BattlePassSaveRepository(Store), Granter);

            Assert.Throws<ArgumentNullException>(() =>
                new BattlePassService(null, Lifecycle, settlement, Perks, Router, Granter, IapStore, () => 30));
            Assert.Throws<ArgumentNullException>(() =>
                new BattlePassService(Session, Lifecycle, settlement, Perks, Router, null, IapStore, () => 30));
            Assert.Throws<ArgumentNullException>(() =>
                new BattlePassService(Session, Lifecycle, settlement, Perks, Router, Granter, IapStore, null));
        }

        [TestCase(10, BattlePassState.Locked)]
        [TestCase(30, BattlePassState.Eligible)]
        public void State_FollowsPlayerLevel(int level, BattlePassState expected)
        {
            PlayerLevel = level;

            Assert.AreEqual(expected, Service.State);
        }

        [Test]
        public void Join_ActivatesAndPersistsOnce()
        {
            Assert.IsTrue(Service.Join());

            Assert.AreEqual(BattlePassState.Active, Service.State);
            Assert.IsTrue(Service.IsActive);
            Assert.AreEqual(1, Store.SaveCount);
            Assert.AreEqual(1, ChangedCount);
            Assert.IsFalse(Service.Join());
            Assert.AreEqual(1, Store.SaveCount);
        }

        [Test]
        public void Join_WhenLocked_Fails()
        {
            PlayerLevel = 5;

            Assert.IsFalse(Service.Join());
            Assert.AreEqual(0, Store.SaveCount);
        }

        [Test]
        public void Win_BeforeJoin_GivesNothing()
        {
            Assert.IsFalse(Service.HandleWin(2));
            Assert.AreEqual(0, Store.SaveCount);
            Assert.AreEqual(0, Service.KeysForWin(2));
        }

        [Test]
        public void Win_AfterJoin_AddsKeysAndSaves()
        {
            Service.Join();

            Assert.IsTrue(Service.HandleWin(1));

            Assert.AreEqual(3, Session.Save.anchorStage);
            Assert.AreEqual(3, Service.ClaimableCount);
            Assert.AreEqual(2, Store.SaveCount);
            Assert.AreEqual(3, new BattlePassSaveRepository(Store).Load().anchorStage);
        }

        [TestCase(0, 1)]
        [TestCase(1, 3)]
        [TestCase(2, 5)]
        public void KeysForWin_OnlyWhileActive(int difficulty, int keys)
        {
            Assert.AreEqual(keys, Service.KeysFor(difficulty));
            Assert.AreEqual(0, Service.KeysForWin(difficulty));

            Service.Join();

            Assert.AreEqual(keys, Service.KeysForWin(difficulty));
        }

        [Test]
        public void Claim_SavesThenGrantsWithEconomySource()
        {
            Service.Join();
            Service.HandleWin(0);
            bool savedBeforeGrant = false;
            Granter.OnGrant = () =>
                savedBeforeGrant = new BattlePassSaveRepository(Store).Load().claimedFree.Contains(0);

            Assert.IsTrue(Service.Claim(0, BattlePassTrack.Free));

            Assert.IsTrue(savedBeforeGrant);
            RewardAssert.Track("C:100", Granter.Grants[0]);
            Assert.AreEqual("liveops_event", Granter.Sources[0]);
            Assert.AreEqual(StageState.Claimed, Service.GetStageState(0, BattlePassTrack.Free));
        }

        [Test]
        public void Claim_TwiceOrLocked_Fails()
        {
            Service.Join();
            Service.HandleWin(0);
            Service.Claim(0, BattlePassTrack.Free);

            Assert.IsFalse(Service.Claim(0, BattlePassTrack.Free));
            Assert.IsFalse(Service.Claim(1, BattlePassTrack.Free));
            Assert.IsFalse(Service.Claim(0, BattlePassTrack.Premium));
            Assert.AreEqual(1, Granter.Grants.Count);
        }

        [Test]
        public void Claim_AfterSeasonEnded_GoesThroughSettlementOnly()
        {
            Service.Join();
            Service.HandleWin(0);
            Clock.Now = new DateTime(2026, 10, 1);

            Assert.IsFalse(Service.Claim(0, BattlePassTrack.Free));
            Assert.AreEqual(0, Service.ClaimableCount);
            Assert.IsEmpty(Granter.Grants);
        }

        [Test]
        public void Snapshot_FreshActiveSeason()
        {
            Service.Join();

            BattlePassSnapshot snapshot = Service.Snapshot;

            Assert.AreEqual(BattlePassState.Active, snapshot.State);
            Assert.AreEqual(202609, snapshot.SeasonId);
            Assert.AreEqual(4, snapshot.StageCount);
            Assert.AreEqual(0, snapshot.CurrentStage);
            Assert.AreEqual(0, snapshot.KeysInStage);
            Assert.AreEqual(1, snapshot.KeysNeeded);
            Assert.IsFalse(snapshot.IsCompleted);
            RewardAssert.Track("C:100", snapshot.CurrentFreeRewards);
            RewardAssert.Track("C:200", snapshot.CurrentPremiumRewards);
            Assert.AreEqual(new DateTime(2026, 10, 1) - Clock.Now, snapshot.Remaining);
            Assert.IsFalse(snapshot.IsPremium);
            Assert.AreEqual(0, snapshot.BankCoins);
        }

        [Test]
        public void Snapshot_CompletedPremiumWithBank()
        {
            Service.Join();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Session.Save.anchorStage = 4;
            Session.Save.bankKeys = 25;

            BattlePassSnapshot snapshot = Service.Snapshot;

            Assert.IsTrue(snapshot.IsCompleted);
            Assert.AreEqual(4, snapshot.CurrentStage);
            Assert.IsEmpty(snapshot.CurrentFreeRewards);
            Assert.IsTrue(snapshot.IsPremium);
            Assert.AreEqual(25, snapshot.BankKeys);
            Assert.AreEqual(100, snapshot.BankCoins);
            Assert.AreEqual(6, snapshot.ClaimableCount);
        }

        [Test]
        public void Snapshot_NotActive_HidesBadgeAndPremium()
        {
            Service.Join();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Service.HandleWin(2);
            Clock.Now = new DateTime(2026, 10, 1);

            BattlePassSnapshot snapshot = Service.Snapshot;

            Assert.AreEqual(BattlePassState.Ended, snapshot.State);
            Assert.AreEqual(0, snapshot.ClaimableCount);
            Assert.IsFalse(snapshot.IsPremium);
            Assert.AreEqual(0, snapshot.BankKeys);
        }
    }
}
