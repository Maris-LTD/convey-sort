using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class PremiumPassTests : PremiumFixture
    {
        [Test]
        public void NullDependencies_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new PremiumPassEffect(null, Perks));
            Assert.Throws<ArgumentNullException>(() => new PremiumPassEffect(Lifecycle, null));
        }

        [Test]
        public void Purchase_GrantsPerksImmediately()
        {
            JoinCurrentSeason();

            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Assert.AreEqual(BattlePassPerks.MaxLifeBonus, PerkTarget.LifeBonus);
            Assert.AreEqual(new DateTime(2026, 10, 1), PerkTarget.GoldenEnd);
            Assert.AreEqual(202609, new BattlePassSaveRepository(Store).Load().perksSeasonId);
        }

        [Test]
        public void ProductId_IsFixedPremiumId()
        {
            Assert.AreEqual("battle_pass_premium", Premium.ProductId);
        }

        [Test]
        public void NotJoined_CannotApply()
        {
            Assert.IsFalse(Premium.CanApply(Session.Save, Config));
            Assert.IsFalse(Premium.Apply(Session.Save, Config));
            Assert.IsFalse(Session.Save.premium);
        }

        [Test]
        public void ActiveSeason_AppliesOnce()
        {
            JoinCurrentSeason();

            Assert.IsTrue(Premium.CanApply(Session.Save, Config));
            Assert.IsTrue(Premium.Apply(Session.Save, Config));
            Assert.IsTrue(Session.Save.premium);
            Assert.IsFalse(Premium.CanApply(Session.Save, Config));
            Assert.IsFalse(Premium.Apply(Session.Save, Config));
        }

        [Test]
        public void EndedSeason_CannotApply()
        {
            JoinCurrentSeason();
            Clock.Now = new DateTime(2026, 10, 1);

            Assert.IsFalse(Premium.CanApply(Session.Save, Config));
            Assert.IsFalse(Premium.Apply(Session.Save, Config));
        }

        [Test]
        public void SuspendedSeason_CannotApply()
        {
            JoinCurrentSeason();
            Clock.Now = new DateTime(2026, 8, 20);

            Assert.IsFalse(Premium.Apply(Session.Save, Config));
        }

        [Test]
        public void Purchase_WhileActive_EnablesPremiumAndPersists()
        {
            JoinCurrentSeason();

            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Assert.IsTrue(Session.Save.premium);
            Assert.AreEqual(1, Store.SaveCount);
            Assert.AreEqual(1, ChangedCount);
            Assert.IsTrue(new BattlePassSaveRepository(Store).Load().premium);
        }

        [Test]
        public void Replay_WhenAlreadyPremium_IsNoOp()
        {
            JoinCurrentSeason();
            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Assert.AreEqual(1, Store.SaveCount);
            Assert.AreEqual(1, ChangedCount);
        }

        [Test]
        public void Purchase_OutsideActiveSeason_ChangesNothing()
        {
            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Assert.IsFalse(Session.Save.premium);
            Assert.AreEqual(0, Store.SaveCount);
            Assert.AreEqual(0, ChangedCount);
        }

        [Test]
        public void Purchase_MidSeason_UnlocksReachedPremiumStages()
        {
            JoinCurrentSeason();
            KeyProgression.AddKeys(Session.Save, Config, 3);
            Assert.AreEqual(StageState.RequiresPremium,
                StageClaims.GetState(Session.Save, Config, 0, BattlePassTrack.Premium));

            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(Session.Save, Config, 0, BattlePassTrack.Premium));
            Assert.AreEqual(StageState.Claimable, StageClaims.GetState(Session.Save, Config, 2, BattlePassTrack.Premium));
            Assert.AreEqual(StageState.Locked, StageClaims.GetState(Session.Save, Config, 3, BattlePassTrack.Premium));
        }

        [Test]
        public void Purchase_AfterCompletion_BanksFutureKeysOnly()
        {
            JoinCurrentSeason();
            KeyProgression.AddKeys(Session.Save, Config, 9);

            Router.OnPurchased(BattlePassIds.PremiumProductId);
            KeyProgression.AddKeys(Session.Save, Config, 4);

            Assert.AreEqual(4, Session.Save.bankKeys);
        }

        [Test]
        public void NewSeason_ResetsPremiumAndAllowsBuyingAgain()
        {
            JoinCurrentSeason();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Clock.Now = new DateTime(2026, 10, 2);
            Session.Save.settledSeasonId = Session.Save.seasonId;

            Assert.IsFalse(Router.CanPurchase(BattlePassIds.PremiumProductId));
            JoinCurrentSeason();

            Assert.IsFalse(Session.Save.premium);
            Assert.IsTrue(Router.CanPurchase(BattlePassIds.PremiumProductId));
        }

        [Test]
        public void PremiumSurvivesReloadWithinSeason()
        {
            JoinCurrentSeason();
            Router.OnPurchased(BattlePassIds.PremiumProductId);

            var reloaded = new BattlePassSession(new BattlePassSaveRepository(Store), new FixedConfigSource(Config));

            Assert.IsTrue(reloaded.Save.premium);
            Assert.IsFalse(new BattlePassProductRouter(reloaded, Premium).CanPurchase(BattlePassIds.PremiumProductId));
        }
    }
}
