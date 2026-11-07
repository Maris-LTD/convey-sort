using System;
using System.Collections.Generic;

namespace Games.Modules.GameFlow
{
    public static class HomeTabsGate
    {
        private static readonly string[] _activeTabOrder = new[]
        {
            PageIds.Leaderboard,
            PageIds.Home,
            PageIds.Settings,
        };

        private static readonly HashSet<string> _disabledTabKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            PageIds.Shop,
            PageIds.Journey,
            PageIds.Other,
        };

        public static IReadOnlyList<string> ActiveTabOrder => _activeTabOrder;

        public static IReadOnlyCollection<string> DisabledTabKeys => _disabledTabKeys;

        public static bool IsTabEnabled(string pageId) =>
            !string.IsNullOrEmpty(pageId) && !_disabledTabKeys.Contains(pageId);

        public static List<string> FilterEnabled(IEnumerable<string> pageIds)
        {
            var enabled = new List<string>();
            if (pageIds == null)
                return enabled;

            foreach (string pageId in pageIds)
            {
                if (IsTabEnabled(pageId))
                    enabled.Add(pageId);
            }

            return enabled;
        }
    }
}
