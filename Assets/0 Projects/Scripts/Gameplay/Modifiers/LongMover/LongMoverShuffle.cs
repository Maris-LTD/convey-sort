using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class LongMoverShuffle
    {
        // Merge consecutive rows that are tied by a Long pair (leader above, follower below in the same
        // column) into a single indivisible block, so the row shuffle can never split a pair. Chained
        // ties (row r ties r+1 which ties r+2) collapse into one block. With no Long pairs, every row
        // becomes its own block -> identical to the plain row shuffle.
        public static List<List<Mover>> MergeAdjacentPairRows(List<List<Mover>> rows, int width)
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
            int cols = Math.Min(upper.Count, lower.Count);
            for (int c = 0; c < cols; c++)
            {
                var above = upper[c];
                var below = lower[c];
                if (above == null || below == null) continue;

                var mod = LongMoverReception.GetModifier(above);
                if (mod?.Group == null) continue;

                if (mod.Group.Other(above) == below) return true;
            }

            return false;
        }
    }
}
