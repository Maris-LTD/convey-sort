using System;
using Games.Core.Services;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassProductRouterTests : PremiumFixture
    {
        [Test]
        public void NullSession_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new BattlePassProductRouter(null, Premium));
        }

        [Test]
        public void DuplicateProductId_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new BattlePassProductRouter(Session, new FakeProductEffect("a"), new FakeProductEffect("a")));
        }

        [Test]
        public void NullEffects_AreIgnored()
        {
            var router = new BattlePassProductRouter(Session, null, Premium);

            Assert.IsTrue(router.Handles(BattlePassIds.PremiumProductId));
            Assert.IsFalse(new BattlePassProductRouter(Session, null).Handles(BattlePassIds.PremiumProductId));
        }

        [TestCase("battle_pass_premium", true)]
        [TestCase("starter_pack", false)]
        [TestCase("", false)]
        [TestCase(null, false)]
        public void Handles_OnlyRegisteredProducts(string productId, bool expected)
        {
            IIapProductHandler handler = Router;

            Assert.AreEqual(expected, handler.Handles(productId));
        }

        [Test]
        public void UnknownProduct_IsIgnored()
        {
            JoinCurrentSeason();

            Router.OnPurchased("starter_pack");
            Router.OnPurchased(null);

            Assert.IsFalse(Session.Save.premium);
            Assert.AreEqual(0, Store.SaveCount);
            Assert.IsFalse(Router.CanPurchase("starter_pack"));
            Assert.IsFalse(Router.CanPurchase(null));
        }

        [Test]
        public void CanPurchase_FollowsEffect()
        {
            Assert.IsFalse(Router.CanPurchase(BattlePassIds.PremiumProductId));

            JoinCurrentSeason();
            Assert.IsTrue(Router.CanPurchase(BattlePassIds.PremiumProductId));

            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Assert.IsFalse(Router.CanPurchase(BattlePassIds.PremiumProductId));
        }

        [Test]
        public void ExtraEffect_IsRoutedIndependently()
        {
            var skipTier = new FakeProductEffect("battle_pass_skip_tier");
            var router = new BattlePassProductRouter(Session, Premium, skipTier);
            JoinCurrentSeason();

            router.OnPurchased("battle_pass_skip_tier");

            Assert.AreEqual(1, skipTier.Applied);
            Assert.IsFalse(Session.Save.premium);
            Assert.AreEqual(1, Store.SaveCount);
            Assert.AreEqual(1, ChangedCount);
        }

        [Test]
        public void EffectRefusing_DoesNotSave()
        {
            var effect = new FakeProductEffect("x") { Allowed = false };
            var router = new BattlePassProductRouter(Session, effect);

            router.OnPurchased("x");

            Assert.AreEqual(0, effect.Applied);
            Assert.AreEqual(0, Store.SaveCount);
            Assert.AreEqual(0, ChangedCount);
        }

        [Test]
        public void Session_LoadsLazilyAndCaches()
        {
            Store.SetRawJson(BattlePassIds.ModuleId, "{\"seasonId\":202609,\"joined\":true,\"premium\":true}");
            var session = new BattlePassSession(new BattlePassSaveRepository(Store), new FixedConfigSource(Config));

            Assert.IsTrue(session.Save.premium);
            Assert.AreSame(session.Save, session.Save);
            Assert.AreSame(Config, session.Config);
        }

        [Test]
        public void Session_NullDependencies_Throw()
        {
            var repository = new BattlePassSaveRepository(Store);

            Assert.Throws<ArgumentNullException>(() => new BattlePassSession(null, new FixedConfigSource(Config)));
            Assert.Throws<ArgumentNullException>(() => new BattlePassSession(repository, null));
        }

        [Test]
        public void Session_ConfigFollowsSource()
        {
            var source = new FixedConfigSource(Config);
            var session = new BattlePassSession(new BattlePassSaveRepository(Store), source);
            BattlePassConfig changed = TestConfigs.Create("5,5");

            source.Current = changed;

            Assert.AreSame(changed, session.Config);
        }

        [Test]
        public void Session_NotifyChanged_RaisesWithoutSaving()
        {
            Session.NotifyChanged();

            Assert.AreEqual(1, ChangedCount);
            Assert.AreEqual(0, Store.SaveCount);
        }
    }
}
