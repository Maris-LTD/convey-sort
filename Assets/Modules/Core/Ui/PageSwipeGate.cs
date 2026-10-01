using System.Collections.Generic;

namespace Games.Core.Ui
{
    public static class PageSwipeGate
    {
        private static readonly HashSet<object> blockers = new();

        public static bool IsBlocked => blockers.Count > 0;

        public static void Block(object owner)
        {
            if (owner != null)
                blockers.Add(owner);
        }

        public static void Unblock(object owner)
        {
            if (owner != null)
                blockers.Remove(owner);
        }
    }
}
