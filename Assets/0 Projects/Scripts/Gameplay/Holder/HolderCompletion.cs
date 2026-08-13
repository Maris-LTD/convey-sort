using System.Collections.Generic;
using System.Linq;

namespace BallSort.Gameplay
{
    public class HolderCompletion
    {
        public bool IsCompleted(IReadOnlyList<Mover> movers, IReadOnlyList<IHolderModifier> modifiers, bool isContinue)
        {
            if (isContinue) return false;

            if (movers.Count == 0) return false;

            if (movers.Any(m => m == null)) return false;

            if (ExclusiveKeys.HasMismatch(movers, modifiers)) return false;

            int firstColor = movers[0].ColorMatchId;
            foreach (var mover in movers)
            {
                if (mover.ColorMatchId != firstColor)
                    return false;
            }

            bool defaultResult = true;
            foreach (var modifier in modifiers)
            {
                defaultResult = modifier.ModifyIsCompleted(defaultResult);
            }
            
            return defaultResult;
        }
    }
}