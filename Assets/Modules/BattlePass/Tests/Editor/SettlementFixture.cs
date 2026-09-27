using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public abstract class SettlementFixture
    {
        protected const string Rewards = "100/200|,15/|,,1/,,,,2|/5";
        protected static readonly BattlePassConfig Config = TestConfigs.Create("1,1,1,1", Rewards);

        protected FakeClock Clock { get; private set; }
        protected BattlePassLifecycle Lifecycle { get; private set; }
        protected InMemorySaveStore Store { get; private set; }
        protected BattlePassSaveRepository Repository { get; private set; }
        protected FakeRewardGranter Granter { get; private set; }
        protected SeasonSettlement Settlement { get; private set; }

        [SetUp]
        public void SetUpSettlement()
        {
            Clock = new FakeClock(new DateTime(2026, 9, 20));
            Lifecycle = new BattlePassLifecycle(new SeasonCalendar(Clock));
            Store = new InMemorySaveStore();
            Repository = new BattlePassSaveRepository(Store);
            Granter = new FakeRewardGranter();
            Settlement = new SeasonSettlement(Lifecycle, Repository, Granter);
        }

        protected BattlePassSaveData EndedSave(int anchorStage, bool premium = false, int bankKeys = 0)
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage, premium: premium);
            save.bankKeys = bankKeys;
            Clock.Now = new DateTime(2026, 10, 1);
            return save;
        }
    }
}
