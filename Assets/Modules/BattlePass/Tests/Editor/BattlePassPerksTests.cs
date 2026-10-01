using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassPerksTests : LifecycleFixture
    {
        private static readonly DateTime SeasonEnd = new(2026, 10, 1);

        private FakePerkTarget _target;
        private BattlePassPerks _perks;

        [SetUp]
        public void SetUpPerks()
        {
            _target = new FakePerkTarget();
            _perks = new BattlePassPerks(Lifecycle, _target);
        }

        private void JoinWithPremium()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Save.premium = true;
        }

        [Test]
        public void NullDependencies_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new BattlePassPerks(null, _target));
            Assert.Throws<ArgumentNullException>(() => new BattlePassPerks(Lifecycle, null));
        }

        [Test]
        public void FreeActiveSeason_GrantsNothing()
        {
            Lifecycle.TryJoin(Save, Config, 30);

            Assert.IsFalse(_perks.Sync(Save));
            Assert.AreEqual(0, _target.Calls);
            Assert.AreEqual(BattlePassSeason.None, Save.perksSeasonId);
        }

        [Test]
        public void Premium_GrantsLifeCapAndGoldenUntilSeasonEnd()
        {
            JoinWithPremium();

            Assert.IsTrue(_perks.Sync(Save));

            Assert.AreEqual(BattlePassPerks.MaxLifeBonus, _target.LifeBonus);
            Assert.AreEqual(SeasonEnd, _target.LifeBonusEnd);
            Assert.AreEqual(SeasonEnd, _target.GoldenEnd);
            Assert.AreEqual(202609, Save.perksSeasonId);
        }

        [Test]
        public void SecondSync_IsNoOp()
        {
            JoinWithPremium();
            _perks.Sync(Save);

            Assert.IsFalse(_perks.Sync(Save));
            Assert.AreEqual(2, _target.Calls);
        }

        [Test]
        public void Refresh_ReappliesWithoutMarkingChange()
        {
            JoinWithPremium();
            _perks.Sync(Save);

            Assert.IsFalse(_perks.Sync(Save, refresh: true));
            Assert.AreEqual(4, _target.Calls);
            Assert.AreEqual(BattlePassPerks.MaxLifeBonus, _target.LifeBonus);
        }

        [Test]
        public void Refresh_GrantsWhenMissing()
        {
            JoinWithPremium();

            Assert.IsTrue(_perks.Sync(Save, refresh: true));
            Assert.AreEqual(202609, Save.perksSeasonId);
        }

        [Test]
        public void Perks_ExpireExactlyAtSeasonEnd()
        {
            JoinWithPremium();
            _perks.Sync(Save);

            Assert.IsTrue(_target.HasLifeBonusAt(SeasonEnd.AddTicks(-1)));
            Assert.IsFalse(_target.HasLifeBonusAt(SeasonEnd));
            Assert.IsFalse(_target.HasGoldenAt(SeasonEnd));
        }

        [Test]
        public void EndedSeason_RevokesAndClearsMarker()
        {
            JoinWithPremium();
            _perks.Sync(Save);
            Clock.Now = new DateTime(2026, 10, 1, 8, 0, 0);

            Assert.IsTrue(_perks.Sync(Save));

            Assert.AreEqual(0, _target.LifeBonus);
            Assert.IsFalse(_target.HasGoldenAt(Clock.Now.AddTicks(1)));
            Assert.AreEqual(BattlePassSeason.None, Save.perksSeasonId);
        }

        [Test]
        public void SuspendedSeason_RevokesThenRestoresWhenClockReturns()
        {
            JoinWithPremium();
            _perks.Sync(Save);
            Clock.Now = new DateTime(2026, 8, 10);

            Assert.IsTrue(_perks.Sync(Save));
            Assert.AreEqual(0, _target.LifeBonus);

            Clock.Now = new DateTime(2026, 9, 21);
            Assert.IsTrue(_perks.Sync(Save));
            Assert.AreEqual(BattlePassPerks.MaxLifeBonus, _target.LifeBonus);
            Assert.AreEqual(SeasonEnd, _target.LifeBonusEnd);
        }

        [Test]
        public void NothingGranted_RevokeIsSkipped()
        {
            Clock.Now = new DateTime(2026, 10, 3);

            Assert.IsFalse(_perks.Sync(Save));
            Assert.AreEqual(0, _target.Calls);
        }

        [Test]
        public void NextSeason_WithoutPremium_RevokesOldPerks()
        {
            JoinWithPremium();
            _perks.Sync(Save);
            Clock.Now = new DateTime(2026, 10, 2);
            Save.settledSeasonId = Save.seasonId;
            Lifecycle.TryJoin(Save, Config, 30);

            Assert.IsTrue(_perks.Sync(Save));

            Assert.AreEqual(0, _target.LifeBonus);
            Assert.AreEqual(BattlePassSeason.None, Save.perksSeasonId);
        }

        [Test]
        public void NextSeason_BuyingAgain_GrantsNewEnd()
        {
            JoinWithPremium();
            _perks.Sync(Save);
            Clock.Now = new DateTime(2026, 10, 2);
            Save.settledSeasonId = Save.seasonId;
            JoinWithPremium();

            Assert.IsTrue(_perks.Sync(Save));

            Assert.AreEqual(new DateTime(2026, 11, 1), _target.LifeBonusEnd);
            Assert.AreEqual(202610, Save.perksSeasonId);
        }

        [Test]
        public void ShouldHavePerks_RequiresPremiumAndActive()
        {
            Assert.IsFalse(_perks.ShouldHavePerks(Save));
            Lifecycle.TryJoin(Save, Config, 30);
            Assert.IsFalse(_perks.ShouldHavePerks(Save));
            Save.premium = true;
            Assert.IsTrue(_perks.ShouldHavePerks(Save));
        }
    }
}
