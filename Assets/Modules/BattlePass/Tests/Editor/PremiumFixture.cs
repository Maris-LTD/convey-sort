using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public abstract class PremiumFixture
    {
        protected static readonly BattlePassConfig Config =
            TestConfigs.Create("1,1,1,1", "100/200|,15/|,,1/,,,,2|/5");

        protected FakeClock Clock { get; private set; }
        protected BattlePassLifecycle Lifecycle { get; private set; }
        protected InMemorySaveStore Store { get; private set; }
        protected FixedConfigSource ConfigSource { get; private set; }
        protected BattlePassSession Session { get; private set; }
        protected FakePerkTarget PerkTarget { get; private set; }
        protected BattlePassPerks Perks { get; private set; }
        protected PremiumPassEffect Premium { get; private set; }
        protected BattlePassProductRouter Router { get; private set; }
        protected int ChangedCount { get; private set; }

        [SetUp]
        public void SetUpPremium()
        {
            Clock = new FakeClock(new DateTime(2026, 9, 20));
            Lifecycle = new BattlePassLifecycle(new SeasonCalendar(Clock));
            Store = new InMemorySaveStore();
            ConfigSource = new FixedConfigSource(Config);
            Session = new BattlePassSession(new BattlePassSaveRepository(Store), ConfigSource);
            Session.Changed += () => ChangedCount++;
            ChangedCount = 0;
            PerkTarget = new FakePerkTarget();
            Perks = new BattlePassPerks(Lifecycle, PerkTarget);
            Premium = new PremiumPassEffect(Lifecycle, Perks);
            Router = new BattlePassProductRouter(Session, Premium);
        }

        protected void JoinCurrentSeason()
        {
            Assert.IsTrue(Lifecycle.TryJoin(Session.Save, Config, 30));
        }
    }
}
