using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class MoverClickabilityCalculator
    {
        public void UpdateClickableMovers(Holder holder)
        {
            var movers = holder.Movers;
            int width = holder.Width;

            // First, disable interaction on all movers in the holder.
            foreach (var mover in movers)
            {
                if (mover != null)
                {
                    mover.SetClickable(false);
                }
            }

            if (holder.IsCompleted)
            {
                return;
            }
            
            var colorId = -1;
            for (int i = 0; i < movers.Count; i++)
            {
                var t = movers[i];
                if (t == null) continue;

                int cId = t.ColorMatchId;
                if (cId == -1)
                {
                    break;
                }

                if (colorId == -1)
                {
                    colorId = cId;
                }
                else if (colorId != cId)
                {
                    break;
                }

                // Check if blocked by the mover in front of it in the same column
                if (i >= width)
                {
                    var frontMover = movers[i - width];
                    if (frontMover is { CanClick: false })
                    {
                        // The mover in front is blocking us, so we cannot be clickable
                        continue;
                    }
                }

                t.SetClickable(true);
            }
        }
    }
}
