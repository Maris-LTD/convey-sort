using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class ChainedShuffle
    {
        private static readonly List<Mover> Buffer = new();
        
        public static List<List<Mover>> MergeChainedRows(List<List<Mover>> rows)
        {
            var blocks = new List<List<Mover>>();

            int i = 0;
            while (i < rows.Count)
            {
                var block = new List<Mover>(rows[i]);
                int j = i;
                while (j + 1 < rows.Count && RowsTied(rows[j], rows[j + 1]))
                {
                    block.AddRange(rows[j + 1]);
                    j++;
                }

                blocks.Add(block);
                i = j + 1;
            }

            return blocks;
        }

        private static bool RowsTied(List<Mover> upper, List<Mover> lower)
        {
            for (int u = 0; u < upper.Count; u++)
            {
                var above = upper[u];
                if (above == null) continue;
                if (!ChainedRelease.TryGetLiveBlock(above, Buffer)) continue;

                for (int l = 0; l < lower.Count; l++)
                {
                    var below = lower[l];
                    if (below != null && Buffer.Contains(below)) return true;
                }
            }

            return false;
        }
    }
}
