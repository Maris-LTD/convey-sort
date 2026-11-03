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
            PageIds.Other,
        };

        [Test]
        public void HomeAndLeaderboard_AreEnabled()
        {
            Assert.IsTrue(HomeTabsGate.IsTabEnabled(PageIds.Home));
            Assert.IsTrue(HomeTabsGate.IsTabEnabled(PageIds.Leaderboard));
        }

        [Test]
        public void ShopJourneyOther_AreDisabled()
        {
            Assert.IsFalse(HomeTabsGate.IsTabEnabled(PageIds.Shop));
            Assert.IsFalse(HomeTabsGate.IsTabEnabled(PageIds.Journey));
            Assert.IsFalse(HomeTabsGate.IsTabEnabled(PageIds.Other));
        }

        [Test]
        public void EnabledSetFromKnownPageIds_IsExactlyHomeAndLeaderboard()
        {
            List<string> enabled = HomeTabsGate.FilterEnabled(KnownPageIds);

            Assert.AreEqual(2, enabled.Count);
            Assert.Contains(PageIds.Home, enabled);
            Assert.Contains(PageIds.Leaderboard, enabled);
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
        }
    }
}
