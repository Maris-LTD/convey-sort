using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassLifecycleSeasonTests : LifecycleFixture
    {
        [Test]
        public void LastTickOfMonth_IsStillActive()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 10, 1).AddTicks(-1);

            Assert.AreEqual(BattlePassState.Active, Lifecycle.GetState(Save, Config, 30));
            Assert.IsTrue(Lifecycle.TryAwardWin(Save, Config, 0, out _));
        }

        [Test]
        public void NextMonth_IsEndedAndGivesNoKeys()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 10, 1);

            Assert.AreEqual(BattlePassState.Ended, Lifecycle.GetState(Save, Config, 30));
            Assert.IsTrue(Lifecycle.IsEnded(Save));
            Assert.IsFalse(Lifecycle.IsActive(Save));
            Assert.IsFalse(Lifecycle.TryAwardWin(Save, Config, 2, out _));
            Assert.IsFalse(Lifecycle.TryJoin(Save, Config, 30));
        }

        [Test]
        public void DecemberSeason_EndsInJanuary()
        {
            Clock.Now = new DateTime(2026, 12, 31, 23, 59, 59);
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Advance(TimeSpan.FromSeconds(1));

            Assert.AreEqual(202612, Save.seasonId);
            Assert.AreEqual(BattlePassState.Ended, Lifecycle.GetState(Save, Config, 30));
        }

        [Test]
        public void SkippedMonths_StillEnded()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2027, 3, 2);

            Assert.AreEqual(BattlePassState.Ended, Lifecycle.GetState(Save, Config, 30));
        }

        [Test]
        public void Ended_TakesPriorityOverLockedLevel()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 10, 3);

            Assert.AreEqual(BattlePassState.Ended, Lifecycle.GetState(Save, Config, 1));
        }

        [Test]
        public void AfterSettlement_EligibleForNewSeason()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 10, 3);
            Save.settledSeasonId = Save.seasonId;

            Assert.AreEqual(BattlePassState.Eligible, Lifecycle.GetState(Save, Config, 30));
            Assert.IsTrue(Lifecycle.TryJoin(Save, Config, 30));
            Assert.AreEqual(202610, Save.seasonId);
            Assert.AreEqual(202609, Save.settledSeasonId);
            Assert.AreEqual(BattlePassState.Active, Lifecycle.GetState(Save, Config, 30));
        }

        [Test]
        public void AfterSettlement_LockedWhenUnlockLevelRaised()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 10, 3);
            Save.settledSeasonId = Save.seasonId;
            BattlePassConfig raised = BattlePassConfigParser.Parse(99, "1,3,5", "100", "10,50", "");

            Assert.AreEqual(BattlePassState.Locked, Lifecycle.GetState(Save, raised, 30));
        }

        [Test]
        public void ClockRewoundBeforeJoinedSeason_IsSuspended()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Lifecycle.TryAwardWin(Save, Config, 2, out _);
            Clock.Now = new DateTime(2026, 8, 20);

            Assert.AreEqual(BattlePassState.Suspended, Lifecycle.GetState(Save, Config, 30));
            Assert.IsFalse(Lifecycle.IsActive(Save));
            Assert.IsFalse(Lifecycle.IsEnded(Save));
            Assert.IsFalse(Lifecycle.TryJoin(Save, Config, 30));
            Assert.IsFalse(Lifecycle.TryAwardWin(Save, Config, 2, out _));
            Assert.AreEqual(202609, Save.seasonId);
            Assert.AreEqual(5, Save.keysSinceAnchor);
        }

        [Test]
        public void ClockRestored_ResumesActive()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 8, 20);
            Clock.Now = new DateTime(2026, 9, 16);

            Assert.AreEqual(BattlePassState.Active, Lifecycle.GetState(Save, Config, 30));
        }

        [Test]
        public void ClockRewoundIntoSettledSeason_IsSuspended()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Clock.Now = new DateTime(2026, 10, 2);
            Save.settledSeasonId = Save.seasonId;
            Clock.Now = new DateTime(2026, 9, 28);

            Assert.AreEqual(BattlePassState.Suspended, Lifecycle.GetState(Save, Config, 30));
            Assert.IsFalse(Lifecycle.TryJoin(Save, Config, 30));
            Assert.IsFalse(Lifecycle.TryAwardWin(Save, Config, 0, out _));
        }
    }
}
