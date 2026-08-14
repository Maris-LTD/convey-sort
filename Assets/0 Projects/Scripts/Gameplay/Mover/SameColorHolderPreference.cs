using System.Collections.Generic;

namespace BallSort.Gameplay
{
    // An empty holder yields to one that already stacks this mover's color: the mover rides past and
    // lands on the matching stack instead of opening a new holder. Only holders that can take the
    // mover right now count, so a full or releasing stack never strands it on the belt.
    public class SameColorHolderPreference
    {
        public bool ShouldDefer(Holder candidate, Mover mover, IReadOnlyList<Holder> holders)
        {
            if (candidate == null || mover == null || holders == null) return false;
            if (!candidate.IsEmpty) return false;

            for (int i = 0; i < holders.Count; i++)
            {
                var other = holders[i];
                if (other == null || other == candidate) continue;
                if (other.IsEmpty) continue;
                if (!HoldsOnlyColor(other, mover.ColorId)) continue;

                if (other.CanReceiveMover(mover, out _))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HoldsOnlyColor(Holder holder, int colorId)
        {
            var movers = holder.Movers;
            if (movers == null) return false;

            for (int i = 0; i < movers.Count; i++)
            {
                var m = movers[i];
                if (m != null && m.ColorId != colorId) return false;
            }

            return true;
        }
    }
}
