using System;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassLifecycleTests : LifecycleFixture
    {
        [Test]
        public void NullCalendar_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new BattlePassLifecycle(null));
        }

        [TestCase(1, BattlePassState.Locked)]
        [TestCase(29, BattlePassState.Locked)]
        [TestCase(30, BattlePassState.Eligible)]
        [TestCase(250, BattlePassState.Eligible)]
        public void FreshSave_StateFollowsUnlockLevel(int level, BattlePassState expected)
        {
            Assert.AreEqual(expected, Lifecycle.GetState(Save, Config, level));
        }

        [Test]
        public void UnlockLevel_ComesFromConfig()
        {
            BattlePassConfig lowUnlock = BattlePassConfigParser.Parse(5, "1,3,5", "1,2", "10,50", "");

            Assert.AreEqual(BattlePassState.Eligible, Lifecycle.GetState(Save, lowUnlock, 5));
            Assert.AreEqual(BattlePassState.Locked, Lifecycle.GetState(Save, lowUnlock, 4));
        }

        [Test]
        public void Join_MidMonth_StartsCurrentSeason()
        {
            Assert.IsTrue(Lifecycle.TryJoin(Save, Config, 30));

            Assert.AreEqual(202609, Save.seasonId);
            Assert.IsTrue(Save.joined);
            Assert.AreEqual(BattlePassState.Active, Lifecycle.GetState(Save, Config, 30));
            Assert.AreEqual(new DateTime(2026, 10, 1) - Clock.Now, Lifecycle.Calendar.Remaining);
        }

        [Test]
        public void Join_WhenLocked_Fails()
        {
            Assert.IsFalse(Lifecycle.TryJoin(Save, Config, 29));

            Assert.IsFalse(Save.joined);
            Assert.AreEqual(BattlePassSeason.None, Save.seasonId);
        }

        [Test]
        public void Join_WhenActive_FailsAndKeepsProgress()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            Save.anchorStage = 2;
            Save.premium = true;

            Assert.IsFalse(Lifecycle.TryJoin(Save, Config, 30));

            Assert.AreEqual(2, Save.anchorStage);
            Assert.IsTrue(Save.premium);
        }

        [Test]
        public void Win_BeforeJoin_GivesNoKeys()
        {
            Assert.IsFalse(Lifecycle.TryAwardWin(Save, Config, 2, out KeyProgressResult result));

            Assert.IsFalse(result.HasChanges);
            Assert.AreEqual(0, Save.keysSinceAnchor);
        }

        [TestCase(0, 1)]
        [TestCase(1, 3)]
        [TestCase(2, 5)]
        public void Win_WhileActive_AddsKeysByDifficulty(int difficulty, int expectedKeys)
        {
            Lifecycle.TryJoin(Save, Config, 30);

            Assert.IsTrue(Lifecycle.TryAwardWin(Save, Config, difficulty, out _));

            Assert.AreEqual(expectedKeys, Save.keysSinceAnchor);
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void Win_UnknownDifficulty_GivesNoKeys(int difficulty)
        {
            Lifecycle.TryJoin(Save, Config, 30);

            Assert.IsFalse(Lifecycle.TryAwardWin(Save, Config, difficulty, out _));
            Assert.AreEqual(0, Save.keysSinceAnchor);
        }

        [Test]
        public void Win_ReportsStagesReached()
        {
            BattlePassConfig cheap = TestConfigs.Create("1,2,3");
            Lifecycle.TryJoin(Save, cheap, 30);

            Lifecycle.TryAwardWin(Save, cheap, 2, out KeyProgressResult result);

            Assert.AreEqual(2, result.StagesReached);
            Assert.AreEqual(2, Save.anchorStage);
        }

        [Test]
        public void Active_SurvivesRaisedUnlockLevel()
        {
            Lifecycle.TryJoin(Save, Config, 30);
            BattlePassConfig raised = BattlePassConfigParser.Parse(99, "1,3,5", "100,100,100", "10,50", "");

            Assert.AreEqual(BattlePassState.Active, Lifecycle.GetState(Save, raised, 30));
        }

        [Test]
        public void CorruptJoinedWithoutSeason_IsTreatedAsNotJoined()
        {
            Save.joined = true;
            Save.seasonId = 123;

            Assert.AreEqual(BattlePassState.Eligible, Lifecycle.GetState(Save, Config, 30));
            Assert.IsTrue(Lifecycle.TryJoin(Save, Config, 30));
            Assert.AreEqual(202609, Save.seasonId);
        }
    }
}
