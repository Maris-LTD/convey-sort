using System;
using Games.Core.Economy;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassServicePremiumTests : ServiceFixture
    {
        [Test]
        public void CanPurchasePremium_OnlyWhenActiveWithoutPremium()
        {
            Assert.IsFalse(Service.CanPurchasePremium);

            Service.Join();
            Assert.IsTrue(Service.CanPurchasePremium);

            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Assert.IsFalse(Service.CanPurchasePremium);
            Assert.IsTrue(Service.IsPremium);
        }

        [Test]
        public void PurchasePremium_ForwardsToStore()
        {
            Service.Join();
            bool done = false;

            Assert.IsTrue(Service.PurchasePremium(PurchaseWhere.Shop, () => done = true));

            CollectionAssert.AreEqual(new[] { BattlePassIds.PremiumProductId }, IapStore.Purchases);
            Assert.IsTrue(done);
        }

        [Test]
        public void PurchasePremium_WhenNotAllowed_DoesNotOpenStore()
        {
            Assert.IsFalse(Service.PurchasePremium(PurchaseWhere.Shop, null));
            Assert.IsEmpty(IapStore.Purchases);
        }

        [Test]
        public void NoStore_CannotPurchaseOrPrice()
        {
            BattlePassService service = CreateService(null);
            service.Join();

            Assert.IsFalse(service.CanPurchasePremium);
            Assert.IsFalse(service.PurchasePremium(PurchaseWhere.Shop, null));
            Assert.IsFalse(service.TryGetPremiumPrice(out _));
        }

        [Test]
        public void TryGetPremiumPrice_ReadsStore()
        {
            Assert.IsTrue(Service.TryGetPremiumPrice(out string price));
            Assert.AreEqual("$4.99", price);
        }

        [Test]
        public void JoinWithoutPremium_GrantsNoPerks()
        {
            Service.Join();

            Assert.AreEqual(0, PerkTarget.Calls);
        }

        [Test]
        public void ComputeSettlement_WhileActive_IsNone()
        {
            Service.Join();

            Assert.IsFalse(Service.ComputeSettlement().HasSeason);
            Assert.IsFalse(Service.CommitSettlement().HasSeason);
        }

        [Test]
        public void CommitSettlement_GrantsRevokesPerksAndReturnsToEligible()
        {
            Service.Join();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Service.HandleWin(2);
            Session.Save.bankKeys = 10;
            Clock.Now = new DateTime(2026, 10, 1, 9, 0, 0);
            int changesBefore = ChangedCount;

            SeasonSettlementResult preview = Service.ComputeSettlement();
            SeasonSettlementResult result = Service.CommitSettlement();

            Assert.AreEqual(preview.BankCoins, result.BankCoins);
            RewardAssert.Track("C:355 L:15 B1:1 B3:2", Granter.Grants[0]);
            Assert.AreEqual(0, PerkTarget.LifeBonus);
            Assert.AreEqual(BattlePassSeason.None, new BattlePassSaveRepository(Store).Load().perksSeasonId);
            Assert.AreEqual(BattlePassState.Eligible, Service.State);
            Assert.Greater(ChangedCount, changesBefore);
            Assert.IsFalse(Service.CommitSettlement().HasSeason);
        }

        [Test]
        public void Refresh_Unchanged_OnlyNotifies()
        {
            Service.Join();
            int saves = Store.SaveCount;

            Service.Refresh();

            Assert.AreEqual(saves, Store.SaveCount);
            Assert.AreEqual(2, ChangedCount);
        }

        [Test]
        public void Refresh_CheaperConfig_AdvancesAndSaves()
        {
            ConfigSource.Current = TestConfigs.Create("5,5,5,5", "100/200|,15/|,,1/,,,,2|/5");
            Service.Join();
            Service.HandleWin(1);
            Assert.AreEqual(0, Session.Save.anchorStage);
            int saves = Store.SaveCount;

            ConfigSource.Current = Config;
            Service.Refresh();

            Assert.AreEqual(saves + 1, Store.SaveCount);
            Assert.AreEqual(3, Session.Save.anchorStage);
        }

        [Test]
        public void Refresh_WithPerks_ReappliesToUserData()
        {
            Service.Join();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            int calls = PerkTarget.Calls;

            Service.Refresh(refreshPerks: true);

            Assert.AreEqual(calls + 2, PerkTarget.Calls);
        }

        [Test]
        public void Suspended_HidesEventAndRevokesPerksOnRefresh()
        {
            Service.Join();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Clock.Now = new DateTime(2026, 8, 30);

            Service.Refresh();

            Assert.AreEqual(BattlePassState.Suspended, Service.State);
            Assert.IsFalse(Service.IsActive);
            Assert.IsFalse(Service.IsPremium);
            Assert.AreEqual(0, Service.KeysForWin(2));
            Assert.IsFalse(Service.HandleWin(2));
            Assert.AreEqual(0, PerkTarget.LifeBonus);
        }

        [Test]
        public void SessionReload_PicksUpExternalSave()
        {
            Service.Join();
            Store.SetRawJson(BattlePassIds.ModuleId, "{\"seasonId\":202609,\"joined\":true,\"anchorStage\":2}");

            Session.Reload();

            Assert.AreEqual(2, Service.Snapshot.CurrentStage);
        }

        [Test]
        public void KeysAtRisk_FollowsStartedLevelWhileActive()
        {
            Assert.AreEqual(0, Service.KeysAtRisk);

            Service.OnLevelStarted(2);
            Assert.AreEqual(0, Service.KeysAtRisk);

            Service.Join();
            Assert.AreEqual(5, Service.KeysAtRisk);

            Service.OnLevelStarted(0);
            Assert.AreEqual(1, Service.KeysAtRisk);
        }

        [Test]
        public void KeysAtRisk_ZeroOutsideActiveSeason()
        {
            Service.Join();
            Service.OnLevelStarted(1);
            Clock.Now = new DateTime(2026, 10, 1);

            Assert.AreEqual(0, Service.KeysAtRisk);
        }
    }
}
