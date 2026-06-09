using System.Collections.Generic;

namespace VcGame.Gameplay
{
    public class MoverReceptionValidator
    {
        public bool CanReceive(Mover mover,
            IReadOnlyList<Mover> holderMovers,
            IReadOnlyList<IHolderModifier> modifiers,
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

            targetSlotIndex = FindLastEmptySlot(holderMovers);
            return targetSlotIndex != -1;
        }


        private int FindLastEmptySlot(IReadOnlyList<Mover> movers)
        {
            for (int i = movers.Count - 1; i >= 0; i--)
            {
                if (movers[i] == null)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}