using System;
using Games.Core.Services;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassOfferGateTests : PremiumFixture
    {
        private IBattlePassOfferGate _gate;
        private int _gateChanges;

        [SetUp]
        public void SetUpGate()
        {
            _gate = new BattlePassOfferGate(Session, Router);
            _gateChanges = 0;
            _gate.Changed += OnGateChanged;
        }

        private void OnGateChanged() => _gateChanges++;

        [Test]
        public void NullDependencies_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new BattlePassOfferGate(null, Router));
            Assert.Throws<ArgumentNullException>(() => new BattlePassOfferGate(Session, null));
        }

        [Test]
        public void NotJoined_IsHidden()
        {
            Assert.IsFalse(_gate.CanOfferPremium);
        }

        [Test]
        public void ActiveWithoutPremium_IsOffered()
        {
            JoinCurrentSeason();

            Assert.IsTrue(_gate.CanOfferPremium);
        }

        [Test]
        public void AfterPurchase_IsHiddenAndNotifies()
        {
            JoinCurrentSeason();

            Router.OnPurchased(BattlePassIds.PremiumProductId);

            Assert.IsFalse(_gate.CanOfferPremium);
            Assert.AreEqual(1, _gateChanges);
        }

        [Test]
        public void EndedSeason_IsHidden()
        {
            JoinCurrentSeason();
            Clock.Now = new DateTime(2026, 10, 1);

            Assert.IsFalse(_gate.CanOfferPremium);
        }

        [Test]
        public void SuspendedSeason_IsHidden()
        {
            JoinCurrentSeason();
            Clock.Now = new DateTime(2026, 8, 1);

            Assert.IsFalse(_gate.CanOfferPremium);
        }

        [Test]
        public void NextSeasonJoined_IsOfferedAgain()
        {
            JoinCurrentSeason();
            Router.OnPurchased(BattlePassIds.PremiumProductId);
            Clock.Now = new DateTime(2026, 10, 5);
            Session.Save.settledSeasonId = Session.Save.seasonId;
            JoinCurrentSeason();

            Assert.IsTrue(_gate.CanOfferPremium);
        }

        [Test]
        public void SessionChange_IsForwarded()
        {
            Session.NotifyChanged();

            Assert.AreEqual(1, _gateChanges);
        }

        [Test]
        public void Unsubscribed_StopsNotifications()
        {
            _gate.Changed -= OnGateChanged;

            Session.NotifyChanged();

            Assert.AreEqual(0, _gateChanges);
        }
    }
}
