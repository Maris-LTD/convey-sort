using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public abstract class LifecycleFixture
    {
        protected static readonly BattlePassConfig Config = TestConfigs.Create("100,100,100");

        protected FakeClock Clock { get; private set; }
        protected BattlePassLifecycle Lifecycle { get; private set; }
        protected BattlePassSaveData Save { get; private set; }

        [SetUp]
        public void SetUpLifecycle()
        {
            Clock = new FakeClock(new DateTime(2026, 9, 15, 10, 0, 0));
            Lifecycle = new BattlePassLifecycle(new SeasonCalendar(Clock));
            Save = new BattlePassSaveData();
        }
    }
}
