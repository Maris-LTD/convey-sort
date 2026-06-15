using System.Collections.Generic;

namespace VcGame.Gameplay
{
    public class MoverReceptionValidator
    {
        public bool CanReceive(Mover mover,
            IReadOnlyList<Mover> holderMovers,
            IReadOnlyList<IHolderModifier> modifiers,
            Holder currentHolder,
            out int targetSlotIndex)
        {
            targetSlotIndex = -1;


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

            if (ColorReservationService.Instance.IsColorReservedByOtherHolder(mover.ColorId, currentHolder))
            {
                return false;
            }

            targetSlotIndex = FindLastEmptySlot(holderMovers);
            return targetSlotIndex != -1;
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