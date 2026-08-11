using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class HolderMonoColor
    {
        public bool IsSingleColor(IReadOnlyList<Mover> movers)
        {
            bool found = false;
            int color = 0;
            foreach (var mover in movers)
            {
                if (mover == null) continue;

                if (!found)
                {
                    color = mover.ColorMatchId;
                    found = true;
                }
                else if (mover.ColorMatchId != color)
                {
                    return false;
                }
            }

            return found;
        }
    }
}
