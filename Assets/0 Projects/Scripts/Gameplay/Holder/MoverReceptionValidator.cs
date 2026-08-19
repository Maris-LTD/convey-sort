using System.Collections.Generic;
using BallSort.Gameplay.Modifiers;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class MoverReceptionValidator
    {
        [Inject] private readonly IColorReservationService _colorReservation;
        [Inject] private readonly ILongMoverManager _longMoverManager;

        public bool CanReceive(Mover mover,
            IReadOnlyList<Mover> holderMovers,
            IReadOnlyList<IHolderModifier> modifiers,
            Holder currentHolder,
            out int targetSlotIndex)
        {
            targetSlotIndex = -1;

            var longMod = LongMoverReception.GetModifier(mover);
            if (longMod != null && !longMod.IsLeader)
            {
                // Follower never self-receives; LongMoverManager places it when the leader lands.
                return false;
            }

            if (ExclusiveKeys.Of(mover) != ExclusiveKeys.Of(modifiers))
            {
                return false;
            }

            Mover firstMover = null;
            int firstMoverIndex = -1;
            for (int i = 0; i < holderMovers.Count; i++)
            {
                if (holderMovers[i] != null)
                {
                    firstMover = holderMovers[i];
                    firstMoverIndex = i;
                    break;
                }
            }

            if (IsReceptionBlocked(holderMovers, firstMoverIndex, currentHolder.Width))
            {
                return false;
            }
            
            bool canReceive = !(firstMover != null &&
                                firstMover.ColorMatchId != mover.ColorMatchId);

            // Step 3: Apply modifier overrides
            foreach (var mod in modifiers)
            {
                canReceive = mod.ModifyCanReceiveMover(mover, canReceive);
            }

            if (!canReceive)
            {
                return false;
            }

            
            if (_colorReservation.IsColorReservedByOtherHolder(mover.ColorMatchId, currentHolder))
            {
                return false;
            }

            if (longMod != null)
            {
                // Leader: place the pair at the deepest COLUMN bottom that has two vertically-aligned empty
                // slots, so followers land on the true column floor (no gap) instead of the linear front-run.
                if (!LongMoverReception.TryGetLeaderFrontSlot(holderMovers, currentHolder.Width, out int frontSlot))
                {
                    return false;
                }

                targetSlotIndex = frontSlot;
                return true;
            }

            int deepestEmpty = FindDeepestEmptySlot(holderMovers, currentHolder.Width);
            if (deepestEmpty == -1) return false;
            
            int pendingPairs = _longMoverManager?.CountPendingPairs(mover.ColorMatchId, currentHolder) ?? 0;
            if (pendingPairs > 0 &&
                LongMoverReception.TryGetPairSafeSlot(holderMovers, currentHolder.Width, pendingPairs, out int safeSlot))
            {
                targetSlotIndex = safeSlot;
                return true;
            }

            targetSlotIndex = deepestEmpty;
            return true;
        }


        // Only the front-most occupied layer (row of Width slots) can block reception: an incoming mover
        // stacks onto that layer, so blockers sitting deeper in the holder are irrelevant.
        private bool IsReceptionBlocked(IReadOnlyList<Mover> holderMovers, int firstMoverIndex, int width)
        {
            if (firstMoverIndex < 0) return false;

            if (width <= 0) width = 1;
            int layerStart = firstMoverIndex / width * width;
            int layerEnd = System.Math.Min(layerStart + width, holderMovers.Count);

            for (int i = layerStart; i < layerEnd; i++)
            {
                var m = holderMovers[i];
                if (m == null) continue;

                foreach (var mod in m.Modifiers)
                {
                    if (mod is IReceptionBlockingMoverModifier blocker && blocker.BlocksReception)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private int FindDeepestEmptySlot(IReadOnlyList<Mover> movers, int width)
        {
            if (width <= 0) width = 1;

            for (int i = movers.Count - 1; i >= 0; i--)
            {
                if (movers[i] != null) continue;

                int below = i + width;
                if (below < movers.Count && movers[below] == null) continue;

                return i;
            }

            return -1;
        }
    }
}