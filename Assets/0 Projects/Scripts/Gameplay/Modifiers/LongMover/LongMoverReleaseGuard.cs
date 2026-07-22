using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class LongMoverReleaseGuard
    {
        // A Long pair must release atomically. If the spline-capacity truncation left only one half
        // of a pair in the release set, drop it so the pair never splits.
        public static void EnsureAtomicPairs(IReadOnlyList<Mover> movers, List<int> indicesToRelease)
        {
            for (int i = indicesToRelease.Count - 1; i >= 0; i--)
            {
                var mover = movers[indicesToRelease[i]];
                var mod = LongMoverReception.GetModifier(mover);
                var partner = mod?.Group?.Other(mover);
                if (partner == null) continue;

                bool partnerInSet = false;
                foreach (var idx in indicesToRelease)
                {
                    if (movers[idx] == partner)
                    {
                        partnerInSet = true;
                        break;
                    }
                }

                if (!partnerInSet)
                {
                    indicesToRelease.RemoveAt(i);
                }
            }
        }
    }
}
