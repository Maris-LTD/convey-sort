using System.Collections.Generic;
using System.Linq;

namespace BallSort.Gameplay
{
    public static class LongMoverReception
    {
        public static LongMoverModifier GetModifier(Mover mover)
            => mover?.Modifiers.OfType<LongMoverModifier>().FirstOrDefault();

        // A Long pair needs two vertically-aligned empty slots in one column. Scan each column for its
        // bottom-most empty slot (the one whose slot below is filled/out-of-range) and pick the column whose
        // bottom is deepest, so the pair lands on the true column floor with no gap. The leader takes the
        // front slot (one above the column bottom); LongMoverManager places the follower on the column bottom.
        public static bool TryGetLeaderFrontSlot(IReadOnlyList<Mover> holderMovers, int width, out int frontSlot)
        {
            frontSlot = -1;
            int bestBottom = -1;

            for (int c = 0; c < width; c++)
            {
                int columnBottom = -1;
                for (int idx = c; idx < holderMovers.Count; idx += width)
                {
                    if (holderMovers[idx] != null) continue;

                    int below = idx + width;
                    bool belowFilled = below >= holderMovers.Count || holderMovers[below] != null;
                    if (belowFilled)
                    {
                        columnBottom = idx;
                        break;
                    }
                }

                if (columnBottom < 0) continue;

                int above = columnBottom - width;
                if (above < 0 || holderMovers[above] != null) continue; // column has room for only one

                if (columnBottom > bestBottom)
                {
                    bestBottom = columnBottom;
                    frontSlot = above;
                }
            }

            return frontSlot != -1;
        }
    }
}
