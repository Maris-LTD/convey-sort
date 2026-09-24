using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassSeasonTests
    {
        [Test]
        public void FirstMomentOfYear_BelongsToJanuary()
        {
            var time = new DateTime(2026, 1, 1, 0, 0, 0);

            BattlePassSeason season = BattlePassSeason.At(time);

            Assert.AreEqual(202601, season.Id);
            Assert.AreEqual(time, season.Start);
            Assert.AreEqual(new DateTime(2026, 2, 1), season.EndExclusive);
            Assert.IsTrue(season.Contains(time));
        }

        [Test]
        public void LastSecondOfYear_BelongsToDecember()
        {
            var time = new DateTime(2026, 12, 31, 23, 59, 59);

            BattlePassSeason season = BattlePassSeason.At(time);

            Assert.AreEqual(202612, season.Id);
            Assert.AreEqual(new DateTime(2027, 1, 1), season.EndExclusive);
            Assert.AreEqual(TimeSpan.FromSeconds(1), season.RemainingAt(time));
            Assert.IsTrue(season.Contains(time));
        }

        [Test]
        public void LastTickOfMonth_StillInSeason()
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(2026, 9, 15));
            DateTime lastTick = new DateTime(2026, 10, 1).AddTicks(-1);

            Assert.AreEqual(lastTick, season.LastMoment);
            Assert.IsTrue(season.Contains(lastTick));
            Assert.IsFalse(season.HasEndedAt(lastTick));
            Assert.AreEqual(TimeSpan.FromTicks(1), season.RemainingAt(lastTick));
        }

        [Test]
        public void EndExclusive_BelongsToNextSeason()
        {
            BattlePassSeason september = BattlePassSeason.At(new DateTime(2026, 9, 15));
            DateTime octoberFirst = new DateTime(2026, 10, 1);

            Assert.IsFalse(september.Contains(octoberFirst));
            Assert.IsTrue(september.HasEndedAt(octoberFirst));
            Assert.AreEqual(TimeSpan.Zero, september.RemainingAt(octoberFirst));
            Assert.AreEqual(202610, BattlePassSeason.At(octoberFirst).Id);
        }

        [Test]
        public void BeforeStart_IsNotContained()
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(2026, 9, 15));

            Assert.IsFalse(season.Contains(new DateTime(2026, 8, 31, 23, 59, 59)));
            Assert.IsFalse(season.HasEndedAt(new DateTime(2026, 8, 31)));
        }

        [TestCase(2024, 29)]
        [TestCase(2028, 29)]
        [TestCase(2000, 29)]
        [TestCase(2026, 28)]
        [TestCase(2027, 28)]
        [TestCase(2100, 28)]
        public void February_LengthFollowsLeapYear(int year, int days)
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(year, 2, 10));

            Assert.AreEqual(TimeSpan.FromDays(days), season.Duration);
            Assert.AreEqual(new DateTime(year, 3, 1), season.EndExclusive);
            Assert.AreEqual(new DateTime(year, 2, days, 23, 59, 59), season.LastMoment.AddTicks(1).AddSeconds(-1));
        }

        [TestCase(1, 31)]
        [TestCase(3, 31)]
        [TestCase(4, 30)]
        [TestCase(5, 31)]
        [TestCase(6, 30)]
        [TestCase(7, 31)]
        [TestCase(8, 31)]
        [TestCase(9, 30)]
        [TestCase(10, 31)]
        [TestCase(11, 30)]
        [TestCase(12, 31)]
        public void Duration_IsCalendarMonth(int month, int days)
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(2026, month, 1));

            Assert.AreEqual(TimeSpan.FromDays(days), season.Duration);
        }

        [Test]
        public void RemainingMidMonth()
        {
            var now = new DateTime(2026, 9, 24, 12, 30, 0);

            TimeSpan remaining = BattlePassSeason.At(now).RemainingAt(now);

            Assert.AreEqual(new TimeSpan(6, 11, 30, 0), remaining);
        }

        [Test]
        public void RemainingAfterEnd_IsZero()
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(2026, 9, 1));

            Assert.AreEqual(TimeSpan.Zero, season.RemainingAt(new DateTime(2027, 5, 5)));
        }

        [Test]
        public void DecemberToJanuary_CrossesYear()
        {
            BattlePassSeason december = BattlePassSeason.At(new DateTime(2026, 12, 20));

            Assert.IsTrue(december.TryGetNext(out BattlePassSeason january));
            Assert.AreEqual(202701, january.Id);
            Assert.AreEqual(new DateTime(2027, 1, 1), january.Start);
            Assert.Less(december.Id, january.Id);

            Assert.IsTrue(january.TryGetPrevious(out BattlePassSeason back));
            Assert.AreEqual(december, back);
        }

        [Test]
        public void IdsAreChronologicallyOrdered()
        {
            int previous = 0;
            var time = new DateTime(2025, 1, 15);
            for (int i = 0; i < 36; i++)
            {
                int id = BattlePassSeason.At(time.AddMonths(i)).Id;
                Assert.Greater(id, previous);
                previous = id;
            }
        }

        [TestCase(202601, true)]
        [TestCase(202612, true)]
        [TestCase(100001, true)]
        [TestCase(999912, true)]
        [TestCase(0, false)]
        [TestCase(-202601, false)]
        [TestCase(202600, false)]
        [TestCase(202613, false)]
        [TestCase(2026, false)]
        [TestCase(1000012, false)]
        public void IsValidId(int id, bool expected)
        {
            Assert.AreEqual(expected, BattlePassSeason.IsValidId(id));
            Assert.AreEqual(expected, BattlePassSeason.TryFromId(id, out _));
        }

        [Test]
        public void TryFromId_RoundTrips()
        {
            Assert.IsTrue(BattlePassSeason.TryFromId(202802, out BattlePassSeason season, DateTimeKind.Unspecified));

            Assert.AreEqual(2028, season.Year);
            Assert.AreEqual(2, season.Month);
            Assert.AreEqual(new DateTime(2028, 2, 1), season.Start);
            Assert.AreEqual(new DateTime(2028, 3, 1), season.EndExclusive);
            Assert.AreEqual(BattlePassSeason.At(new DateTime(2028, 2, 29, 23, 0, 0)), season);
        }

        [TestCase(DateTimeKind.Local)]
        [TestCase(DateTimeKind.Utc)]
        [TestCase(DateTimeKind.Unspecified)]
        public void Kind_IsPreserved(DateTimeKind kind)
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(2026, 9, 24, 10, 0, 0, kind));

            Assert.AreEqual(kind, season.Start.Kind);
            Assert.AreEqual(kind, season.EndExclusive.Kind);
        }

        [Test]
        public void LastRepresentableMonth_DoesNotOverflow()
        {
            BattlePassSeason season = BattlePassSeason.At(new DateTime(9999, 12, 31));

            Assert.AreEqual(999912, season.Id);
            Assert.AreEqual(DateTime.MaxValue, season.EndExclusive);
            Assert.IsFalse(season.TryGetNext(out _));
        }

        [Test]
        public void FirstRepresentableMonth_HasNoPrevious()
        {
            BattlePassSeason season = BattlePassSeason.At(DateTime.MinValue);

            Assert.AreEqual(101, season.Id);
            Assert.IsFalse(season.TryGetPrevious(out _));
        }

        [Test]
        public void Equality_ById()
        {
            BattlePassSeason a = BattlePassSeason.At(new DateTime(2026, 9, 1));
            BattlePassSeason b = BattlePassSeason.At(new DateTime(2026, 9, 30, 23, 0, 0));
            BattlePassSeason c = BattlePassSeason.At(new DateTime(2026, 10, 1));

            Assert.AreEqual(a, b);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.AreNotEqual(a, c);
            Assert.AreEqual("202609", a.ToString());
        }
    }
}
