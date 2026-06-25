using System.Collections.Generic;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>One contiguous row of movers taken from a holder, tagged with the holder it came from.</summary>
    public sealed class HolderRow
    {
        public readonly List<MoverEntry> Movers;
        public readonly int Source;

        public HolderRow(List<MoverEntry> movers, int source)
        {
            Movers = movers;
            Source = source;
        }

        public int Size => Movers.Count;
    }

    /// <summary>
    /// Pure row redistribution: scatters rows across holders so each row lands in a holder other than the
    /// one it came from, while never exceeding a holder's slot capacity (counted in movers, so odd slot
    /// counts and partial rows are handled). Conserves every mover — only their holder changes.
    /// </summary>
    public static class RowRedistributor
    {
        /// <summary>Returns the new mover list for every holder (index-aligned with <paramref name="slotCounts"/>).</summary>
        public static List<MoverEntry>[] Redistribute(List<HolderRow> rows, int[] slotCounts)
        {
            int n = slotCounts.Length;
            var result = new List<MoverEntry>[n];
            for (int i = 0; i < n; i++) result[i] = new List<MoverEntry>();
            if (rows == null || rows.Count == 0) return result;

            var assignment = new int[rows.Count];
            var free = (int[])slotCounts.Clone();

            foreach (int r in ShuffledOrder(rows.Count))
            {
                var row = rows[r];
                int h = PickHolder(free, row.Size, row.Source, avoidSource: true);
                if (h < 0) h = PickHolder(free, row.Size, row.Source, avoidSource: false);
                if (h < 0) h = row.Source; // safety: keep the movers rather than drop them
                assignment[r] = h;
                free[h] -= row.Size;
            }

            RepairStuckRows(rows, assignment);

            for (int r = 0; r < rows.Count; r++)
            {
                result[assignment[r]].AddRange(rows[r].Movers);
            }
            return result;
        }

        // Picks a random holder with room for 'size', optionally excluding the row's source holder.
        private static int PickHolder(int[] free, int size, int source, bool avoidSource)
        {
            int count = 0;
            for (int h = 0; h < free.Length; h++)
            {
                if (free[h] < size) continue;
                if (avoidSource && h == source) continue;
                count++;
            }
            if (count == 0) return -1;

            int pick = Random.Range(0, count);
            for (int h = 0; h < free.Length; h++)
            {
                if (free[h] < size) continue;
                if (avoidSource && h == source) continue;
                if (pick-- == 0) return h;
            }
            return -1;
        }

        // Swaps holders of equal-size rows to pull any row that landed back in its source out again.
        // Equal size keeps every holder's load unchanged, so capacity stays valid.
        private static void RepairStuckRows(List<HolderRow> rows, int[] assignment)
        {
            for (int r = 0; r < rows.Count; r++)
            {
                if (assignment[r] != rows[r].Source) continue;

                for (int s = 0; s < rows.Count; s++)
                {
                    if (s == r || rows[s].Size != rows[r].Size) continue;

                    int hr = assignment[r], hs = assignment[s];
                    if (hs == rows[r].Source || hr == rows[s].Source) continue;

                    assignment[r] = hs;
                    assignment[s] = hr;
                    break;
                }
            }
        }

        private static int[] ShuffledOrder(int count)
        {
            var order = new int[count];
            for (int i = 0; i < count; i++) order[i] = i;
            for (int i = 0; i < count; i++)
            {
                int j = Random.Range(i, count);
                (order[i], order[j]) = (order[j], order[i]);
            }
            return order;
        }
    }
}
