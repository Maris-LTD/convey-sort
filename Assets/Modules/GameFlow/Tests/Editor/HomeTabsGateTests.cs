using System.Collections.Generic;
using NUnit.Framework;

namespace Games.Modules.GameFlow.Tests
{
    public class HomeTabsGateTests
    {
        private static readonly string[] KnownPageIds =
        {
            PageIds.Home,
            PageIds.Shop,
            PageIds.Leaderboard,
            PageIds.Journey,
            PageIds.Settings,
            PageIds.Other,
        };

        [Test]
        public void ActiveTabOrder_IsLeaderboardHomeSettings()
        {
            IReadOnlyList<string> order = HomeTabsGate.ActiveTabOrder;

            Assert.AreEqual(3, order.Count);
            Assert.AreEqual(PageIds.Leaderboard, order[0]);
            Assert.AreEqual(PageIds.Home, order[1]);
            Assert.AreEqual(PageIds.Settings, order[2]);
        }

        [Test]
        public void HomeLeaderboardSettings_AreEnabled()
        {
            Assert.IsTrue(HomeTabsGate.IsTabEnabled(PageIds.Home));
            Assert.IsTrue(HomeTabsGate.IsTabEnabled(PageIds.Leaderboard));
            Assert.IsTrue(HomeTabsGate.IsTabEnabled(PageIds.Settings));
        }

        [Test]
        public void ShopJourneyOther_AreDisabled()
        {
            Assert.IsFalse(HomeTabsGate.IsTabEnabled(PageIds.Shop));
            Assert.IsFalse(HomeTabsGate.IsTabEnabled(PageIds.Journey));
            Assert.IsFalse(HomeTabsGate.IsTabEnabled(PageIds.Other));
        }

        [Test]
        public void EnabledSetFromKnownPageIds_IsExactlyHomeLeaderboardSettings()
        {
            List<string> enabled = HomeTabsGate.FilterEnabled(KnownPageIds);

            Assert.AreEqual(3, enabled.Count);
            Assert.Contains(PageIds.Home, enabled);
            Assert.Contains(PageIds.Leaderboard, enabled);
            Assert.Contains(PageIds.Settings, enabled);
        }

        [Test]
        public void UnknownPageId_IsEnabled()
        {
            Assert.IsTrue(HomeTabsGate.IsTabEnabled("SomeFutureTab"));
        }

        [Test]
        public void DisabledCheck_IsCaseInsensitive()
        {
            Assert.IsFalse(HomeTabsGate.IsTabEnabled("shop"));
            Assert.IsFalse(HomeTabsGate.IsTabEnabled("JOURNEY"));
        }
    }
}
