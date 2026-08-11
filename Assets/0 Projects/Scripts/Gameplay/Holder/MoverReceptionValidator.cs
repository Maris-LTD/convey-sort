using System.Collections.Generic;
using BallSort.Gameplay.Modifiers;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class MoverReceptionValidator
    {
        [Inject] private readonly IColorReservationService _colorReservation;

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

            if (GetMoverExclusiveKey(mover) != GetHolderExclusiveKey(modifiers))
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
                                firstMover.ColorId != mover.ColorId);

            // Step 3: Apply modifier overrides
            foreach (var mod in modifiers)
            {
                canReceive = mod.ModifyCanReceiveMover(mover, canReceive);
            }

            if (!canReceive)
            {
                return false;
            }

            if (_colorReservation.IsColorReservedByOtherHolder(mover.ColorId, currentHolder))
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

            int deepestEmpty = FindLastEmptySlot(holderMovers);
            if (deepestEmpty == -1) return false;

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

        private string GetMoverExclusiveKey(Mover mover)
        {
            foreach (var mod in mover.Modifiers)
            {
                if (mod is not IExclusiveMoverModifier exclusive) continue;
                
                if (mover.IsMaskedBehindOuterLayer(mod)) continue;

                return exclusive.ExclusiveKey;
            }
            return null;
        }

        private string GetHolderExclusiveKey(IReadOnlyList<IHolderModifier> modifiers)
        {
            foreach (var mod in modifiers)
            {
                if (mod is IExclusiveHolderModifier exclusive)
                {
                    return exclusive.ExclusiveKey;
                }
            }
            return null;
        }

        private int FindLastEmptySlot(IReadOnlyList<Mover> movers)
        {
            int index = -1;
            while (index + 1 <= movers.Count - 1 && movers[index + 1] == null)
            {
                index++;
            }

            return index;
        }
    }
}