using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public abstract class ServiceFixture : PremiumFixture
    {
        protected FakeRewardGranter Granter { get; private set; }
        protected FakeIapStore IapStore { get; private set; }
        protected BattlePassService Service { get; private set; }
        protected int PlayerLevel { get; set; }

        [SetUp]
        public void SetUpService()
        {
            Granter = new FakeRewardGranter();
            IapStore = new FakeIapStore();
            PlayerLevel = 30;
            Service = CreateService(IapStore);
        }

        protected BattlePassService CreateService(FakeIapStore store) =>
            new(Session, Lifecycle, new SeasonSettlement(Lifecycle, new BattlePassSaveRepository(Store), Granter),
                Perks, Router, Granter, store, () => PlayerLevel);
    }
}
