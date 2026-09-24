using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class SeasonCalendarTests
    {
        private FakeClock _clock;
        private SeasonCalendar _calendar;

        [SetUp]
        public void SetUp()
        {
            _clock = new FakeClock(new DateTime(2026, 9, 24, 12, 0, 0));
            _calendar = new SeasonCalendar(_clock);
        }

        [Test]
        public void NullClock_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new SeasonCalendar(null));
        }

        [Test]
        public void Current_FollowsClock()
        {
            Assert.AreEqual(202609, _calendar.CurrentId);
            Assert.AreEqual(_clock.Now, _calendar.Now);
        }

        [Test]
        public void JoinMidMonth_ShowsRemainingTime()
        {
            Assert.AreEqual(new TimeSpan(6, 12, 0, 0), _calendar.Remaining);
        }

        [Test]
        public void Remaining_DecreasesAsClockAdvances()
        {
            TimeSpan before = _calendar.Remaining;

            _clock.Advance(TimeSpan.FromHours(5));

            Assert.AreEqual(before - TimeSpan.FromHours(5), _calendar.Remaining);
        }

        [Test]
        public void CrossingMonthEnd_SwitchesSeasonAndResetsRemaining()
        {
            _clock.Now = new DateTime(2026, 9, 30, 23, 59, 59);
            Assert.AreEqual(202609, _calendar.CurrentId);
            Assert.AreEqual(TimeSpan.FromSeconds(1), _calendar.Remaining);

            _clock.Advance(TimeSpan.FromSeconds(1));

            Assert.AreEqual(202610, _calendar.CurrentId);
            Assert.AreEqual(TimeSpan.FromDays(31), _calendar.Remaining);
        }

        [Test]
        public void CrossingYearEnd()
        {
            _clock.Now = new DateTime(2026, 12, 31, 23, 59, 59);
            _clock.Advance(TimeSpan.FromSeconds(2));

            Assert.AreEqual(202701, _calendar.CurrentId);
        }

        [Test]
        public void PastCurrentFuture_Classification()
        {
            Assert.IsTrue(_calendar.IsCurrent(202609));
            Assert.IsFalse(_calendar.IsPast(202609));
            Assert.IsFalse(_calendar.IsFuture(202609));

            Assert.IsTrue(_calendar.IsPast(202608));
            Assert.IsTrue(_calendar.IsPast(202512));
            Assert.IsTrue(_calendar.IsFuture(202610));
            Assert.IsTrue(_calendar.IsFuture(202701));
        }

        [TestCase(0)]
        [TestCase(202600)]
        [TestCase(-5)]
        public void InvalidOrNoneId_IsNeitherPastNorFuture(int seasonId)
        {
            Assert.IsFalse(_calendar.IsCurrent(seasonId));
            Assert.IsFalse(_calendar.IsPast(seasonId));
            Assert.IsFalse(_calendar.IsFuture(seasonId));
        }

        [Test]
        public void ClockMovedBack_JoinedSeasonBecomesFuture()
        {
            _clock.Now = new DateTime(2026, 8, 31, 23, 0, 0);

            Assert.IsTrue(_calendar.IsFuture(202609));
            Assert.AreEqual(202608, _calendar.CurrentId);
        }

        [Test]
        public void TryGetSeason_UsesClockKind()
        {
            _clock.Now = new DateTime(2026, 9, 24, 0, 0, 0, DateTimeKind.Local);

            Assert.IsTrue(_calendar.TryGetSeason(202608, out BattlePassSeason season));
            Assert.AreEqual(DateTimeKind.Local, season.Start.Kind);
            Assert.AreEqual(new DateTime(2026, 9, 1), season.EndExclusive);
            Assert.IsTrue(season.HasEndedAt(_calendar.Now));
        }

        [Test]
        public void TryGetSeason_InvalidIdFails()
        {
            Assert.IsFalse(_calendar.TryGetSeason(0, out _));
        }

        [Test]
        public void DeviceClock_ReturnsLocalNow()
        {
            DateTime before = DateTime.Now;
            DateTime now = new DeviceBattlePassClock().Now;
            DateTime after = DateTime.Now;

            Assert.AreEqual(DateTimeKind.Local, now.Kind);
            Assert.That(now, Is.InRange(before, after));
        }
    }
}
