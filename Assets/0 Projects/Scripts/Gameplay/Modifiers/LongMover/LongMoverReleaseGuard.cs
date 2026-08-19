using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class LongMoverReleaseGuard
    {
        private static readonly List<int> Buffer = new();
        
        public static void TrimToCapacity(IReadOnlyList<Mover> movers, List<int> indicesToRelease, int capacity)
        {
            if (indicesToRelease == null || indicesToRelease.Count == 0) return;

            Buffer.Clear();

            for (int i = 0; i < indicesToRelease.Count && capacity > 0; i++)
            {
                int slot = indicesToRelease[i];
                if (Buffer.Contains(slot)) continue; // đã được lấy kèm ở đơn vị trước

                var mover = movers[slot];
                var partner = LongMoverReception.GetModifier(mover)?.Group?.Other(mover);

                int partnerSlot = partner != null ? FindSlot(movers, indicesToRelease, partner) : -1;
                
                if (partner != null && partnerSlot < 0) break;

                int unitSize = partnerSlot >= 0 ? 2 : 1;
                if (Buffer.Count + unitSize > capacity) break;

                Buffer.Add(slot);
                if (partnerSlot >= 0) Buffer.Add(partnerSlot);
            }

            indicesToRelease.Clear();
            indicesToRelease.AddRange(Buffer);
            indicesToRelease.Sort();
        }

        private static int FindSlot(IReadOnlyList<Mover> movers, List<int> indices, Mover target)
        {
            for (int i = 0; i < indices.Count; i++)
            {
                if (movers[indices[i]] == target) return indices[i];
            }

            return -1;
        }
    }
}
