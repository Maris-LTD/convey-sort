using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    // Effective mover capacity for a holder, resolving its modifier's MoverCapacity against the prefab slot
    // count. Independent of the transient slot override used for previews, so it is safe at export/import time.
    internal static class HolderCapacity
    {
        // Max movers the holder accepts; int.MaxValue when the modifier declares an unlimited queue (Tunnel).
        public static int Max(HolderEntry entry, HolderView view)
        {
            int defaultSlots = view != null ? view.SlotCount : 0;
            int cap = entry?.modifier != null ? entry.modifier.MoverCapacity(defaultSlots) : defaultSlots;
            return cap < 0 ? int.MaxValue : cap;
        }
    }
}
