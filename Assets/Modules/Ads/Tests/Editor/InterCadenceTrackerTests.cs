using System.Collections.Generic;
using NUnit.Framework;

namespace Games.Modules.Ads.Tests
{
    public class InterCadenceTrackerTests
    {
        private const float Never = 1_000_000f;

        private InterCadenceTracker _tracker;
        private FakeAdsUserContext _user;

        [SetUp]
        public void SetUp()
        {
            _tracker = new InterCadenceTracker();
            _user = new FakeAdsUserContext { Level = 10, SessionId = 1, SessionOfDay = 1 };
        }

        private static InterAdsConfig Config(float intervalSeconds, int intervalLevel = 0,
            Dictionary<int, float> special = null)
        {
            return new InterAdsConfig
            {
                intervalInSeconds = intervalSeconds,
                intervalInLevel = intervalLevel,
                specialFirstWaitBySessions = special
            };
        }

        [TestCase(1, 9.9, false)]
        [TestCase(1, 10.0, true)]
        [TestCase(1, 11.0, true)]
        [TestCase(2, 19.0, false)]
        [TestCase(2, 20.0, true)]
        public void FirstShowInSession_WaitsForSpecialSeconds(int sessionOfDay, double sessionSeconds, bool expected)
        {
            var config = Config(Never, special: new Dictionary<int, float> { { 1, 10f }, { 2, 20f } });
            _user.SessionOfDay = sessionOfDay;
            _user.SessionSeconds = sessionSeconds;

            Assert.AreEqual(expected, _tracker.IsReady(config, _user));
        }

        [TestCase(29.0, false)]
        [TestCase(30.0, true)]
        public void FirstShowInSession_WithoutSpecialKey_WaitsForIntervalSeconds(double sessionSeconds, bool expected)
        {
            var config = Config(30f, special: new Dictionary<int, float> { { 1, 10f } });
            _user.SessionOfDay = 3;
            _user.SessionSeconds = sessionSeconds;

            Assert.AreEqual(expected, _tracker.IsReady(config, _user));
        }

        [Test]
        public void FirstShowInSession_NullSpecial_WaitsForIntervalSeconds()
        {
            var config = Config(30f);

            _user.SessionSeconds = 29d;
            Assert.IsFalse(_tracker.IsReady(config, _user));

            _user.SessionSeconds = 30d;
            Assert.IsTrue(_tracker.IsReady(config, _user));
        }

        [Test]
        public void FirstShowInSession_SpecialZero_IsReadyImmediately()
        {
            var config = Config(Never, special: new Dictionary<int, float> { { 1, 0f } });
            _user.SessionSeconds = 0d;

            Assert.IsTrue(_tracker.IsReady(config, _user));
        }

        [Test]
        public void FirstShowOfApp_DoesNotShowWithoutWaiting()
        {
            var config = Config(30f);
            _user.SessionSeconds = 0d;

            Assert.IsFalse(_tracker.IsReady(config, _user));
        }

        [Test]
        public void SpecialWait_CanBeShorterThanInterval()
        {
            var config = Config(60f, special: new Dictionary<int, float> { { 1, 5f } });
            _user.SessionSeconds = 5d;

            Assert.IsTrue(_tracker.IsReady(config, _user));
        }

        [Test]
        public void AfterShownInSameSession_UsesIntervalSinceLastShow()
        {
            var config = Config(Never, special: new Dictionary<int, float> { { 1, 0f } });
            _tracker.NotifyShown(_user);

            _user.SessionSeconds = 10_000d;

            Assert.IsFalse(_tracker.IsReady(config, _user));
        }

        [Test]
        public void AfterShownInSameSession_ZeroInterval_IsReady()
        {
            var config = Config(0f, special: new Dictionary<int, float> { { 1, Never } });
            _tracker.NotifyShown(_user);

            _user.SessionSeconds = 0d;

            Assert.IsTrue(_tracker.IsReady(config, _user));
        }

        [Test]
        public void NewSessionAfterShown_AppliesFirstWaitAgain()
        {
            var config = Config(0f, special: new Dictionary<int, float> { { 2, 20f } });
            _tracker.NotifyShown(_user);

            _user.StartNewSession(2);
            _user.SessionSeconds = 19d;
            Assert.IsFalse(_tracker.IsReady(config, _user));

            _user.SessionSeconds = 20d;
            Assert.IsTrue(_tracker.IsReady(config, _user));
        }

        [Test]
        public void NewSession_WithSameSessionOfDay_IsStillTreatedAsNewSession()
        {
            var config = Config(0f, special: new Dictionary<int, float> { { 1, 20f } });
            _tracker.NotifyShown(_user);

            _user.StartNewSession(1);
            _user.SessionSeconds = 5d;

            Assert.IsFalse(_tracker.IsReady(config, _user));
        }

        [TestCase(11, false)]
        [TestCase(12, true)]
        public void AfterShown_StillRequiresIntervalLevels(int level, bool expected)
        {
            var config = Config(0f, intervalLevel: 2);
            _tracker.NotifyShown(_user);

            _user.Level = level;

            Assert.AreEqual(expected, _tracker.IsReady(config, _user));
        }

        [Test]
        public void FirstShowInSession_LevelBelowInterval_IsNotReady()
        {
            var config = Config(0f, intervalLevel: 5, special: new Dictionary<int, float> { { 1, 0f } });
            _user.Level = 4;

            Assert.IsFalse(_tracker.IsReady(config, _user));
        }

        [Test]
        public void NewSession_LevelGateStillCountsFromLastShow()
        {
            var config = Config(0f, intervalLevel: 3, special: new Dictionary<int, float> { { 2, 0f } });
            _tracker.NotifyShown(_user);

            _user.StartNewSession(2);
            _user.Level = 12;

            Assert.IsFalse(_tracker.IsReady(config, _user));
        }
    }
}
