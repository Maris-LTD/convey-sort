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

            if (GetMoverExclusiveKey(mover) != GetHolderExclusiveKey(modifiers))
            {
                return false;
            }

            Mover firstMover = null;
            foreach (var m in holderMovers)
            {
                if (m != null)
                {
                    firstMover = m;
                    break;
                }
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

            targetSlotIndex = FindLastEmptySlot(holderMovers);
            return targetSlotIndex != -1;
        }


        private string GetMoverExclusiveKey(Mover mover)
        {
            foreach (var mod in mover.Modifiers)
            {
                if (mod is IExclusiveMoverModifier exclusive)
                {
                    return exclusive.ExclusiveKey;
                }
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