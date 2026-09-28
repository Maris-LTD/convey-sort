using NUnit.Framework;

namespace Games.Modules.Ads.Tests
{
    public class AdsConfigServiceSessionWaitTests
    {
        private const string Placement = SingleInterPlacementCatalog.Placement;

        private const string RawConfig =
            ":0|0_1,1|1,1_0,0,30,0,0|0,0,30,0,0_1-5,1-10/2-20";

        private FakeAdsUserContext _user;
        private AdsConfigService _service;

        [SetUp]
        public void SetUp()
        {
            _user = new FakeAdsUserContext { Level = 10 };
            _service = new AdsConfigService(
                new FixedAdsConfigSource(RawConfig),
                new SemicolonAdsConfigParser(),
                new SegmentMatcher(),
                new AdsConfigSelector(),
                new SingleInterPlacementCatalog(),
                _user,
                new InterCadenceTracker(),
                new RewardLimitTracker());
        }

        [Test]
        public void BeforeSpecialWait_IsBlockedByCadence()
        {
            _user.SessionSeconds = 9d;

            Assert.IsFalse(_service.CanShowInter(Placement, out var reason));
            Assert.AreEqual(AdsBlockReason.Cadence, reason);
        }

        [Test]
        public void AfterSpecialWait_IsAllowed()
        {
            _user.SessionSeconds = 10d;

            Assert.IsTrue(_service.CanShowInter(Placement, out var reason));
            Assert.AreEqual(AdsBlockReason.None, reason);
        }

        [Test]
        public void SecondSessionOfDay_UsesItsOwnSpecialWait()
        {
            _user.SessionOfDay = 2;
            _user.SessionSeconds = 19d;
            Assert.IsFalse(_service.CanShowInter(Placement));

            _user.SessionSeconds = 20d;
            Assert.IsTrue(_service.CanShowInter(Placement));
        }

        [Test]
        public void SessionWithoutSpecialKey_FallsBackToIntervalSeconds()
        {
            _user.SessionOfDay = 3;
            _user.SessionSeconds = 29d;
            Assert.IsFalse(_service.CanShowInter(Placement));

            _user.SessionSeconds = 30d;
            Assert.IsTrue(_service.CanShowInter(Placement));
        }

        [Test]
        public void IapUser_UsesIapConfigSpecialWait()
        {
            _user.IsIapUser = true;
            _user.SessionSeconds = 5d;

            Assert.IsTrue(_service.CanShowInter(Placement));
        }

        [Test]
        public void AfterInterShown_SameSessionWaitsForInterval()
        {
            _user.SessionSeconds = 10d;
            Assert.IsTrue(_service.CanShowInter(Placement));

            _service.NotifyInterShown();
            _user.SessionSeconds = 1_000d;

            Assert.IsFalse(_service.CanShowInter(Placement, out var reason));
            Assert.AreEqual(AdsBlockReason.Cadence, reason);
        }

        [Test]
        public void AfterInterShown_NewSessionAppliesSpecialWaitAgain()
        {
            _user.SessionSeconds = 10d;
            _service.NotifyInterShown();

            _user.StartNewSession(2);
            _user.SessionSeconds = 19d;
            Assert.IsFalse(_service.CanShowInter(Placement));

            _user.SessionSeconds = 20d;
            Assert.IsTrue(_service.CanShowInter(Placement));
        }
    }
}
