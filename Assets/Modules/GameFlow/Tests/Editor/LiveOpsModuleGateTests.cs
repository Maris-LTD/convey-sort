using NUnit.Framework;

namespace Games.Modules.GameFlow.Tests
{
    public class LiveOpsModuleGateTests
    {
        private static readonly string[] KnownModuleKeys =
        {
            "WelcomeBackModule",
            "MagicStreakModule",
            "JourneyModule",
            "DailyBonusModule",
            "LeaderboardModule",
            "ChestModule",
            "BattlePassModule",
        };

        [Test]
        public void DisabledModules_AreNotEnabled()
        {
            string[] disabledKeys =
            {
                "WelcomeBackModule",
                "MagicStreakModule",
                "JourneyModule",
                "DailyBonusModule",
                "ChestModule",
                "BattlePassModule",
            };
            foreach (string key in disabledKeys)
                Assert.IsFalse(LiveOpsModuleGate.IsEnabled(key), key);
        }

        [Test]
        public void Leaderboard_IsEnabled()
        {
            Assert.IsTrue(LiveOpsModuleGate.IsEnabled("LeaderboardModule"));
        }

        [Test]
        public void Gate_OnlyOneOfSevenKeysEnabled()
        {
            int enabledCount = 0;
            string enabledKey = null;
            foreach (string key in KnownModuleKeys)
            {
                if (LiveOpsModuleGate.IsEnabled(key))
                {
                    enabledCount++;
                    enabledKey = key;
                }
            }
            Assert.AreEqual(1, enabledCount);
            Assert.AreEqual("LeaderboardModule", enabledKey);
        }

        [Test]
        public void DailyTasks_IsEnabled()
        {
            Assert.IsTrue(LiveOpsModuleGate.IsEnabled("DailyTasksModule"));
        }

        [Test]
        public void UnknownKey_IsEnabled()
        {
            Assert.IsTrue(LiveOpsModuleGate.IsEnabled("SomeFutureModule"));
        }
    }
}
