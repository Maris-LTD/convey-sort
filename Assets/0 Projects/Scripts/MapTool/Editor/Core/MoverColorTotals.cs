using System.Collections.Generic;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public readonly struct ColorTotal
    {
        public readonly int colorId;
        public readonly Color color;
        public readonly int moverCount;  // total movers of this color across all holders
        public readonly int secondSum;   // sum of the per-run cumulative ('b') values of the a/b group labels

        public ColorTotal(int colorId, Color color, int moverCount, int secondSum)
        {
            this.colorId = colorId;
            this.color = color;
            this.moverCount = moverCount;
            this.secondSum = secondSum;
        }
    }

    /// <summary>
    /// Aggregates, per color across every holder, the mover count and the sum of the per-run cumulative ('b')
    /// values shown by <see cref="MapHolderGroupGizmoDrawer"/> (the second number of each a/b label). Mirrors
    /// that drawer's run/cumulative logic so the totals match the labels exactly.
    /// </summary>
    public static class MoverColorTotals
    {
        public static List<ColorTotal> Compute(MapAuthoringContext context)
        {
            var result = new List<ColorTotal>();
            if (context == null || context.Holders == null) return result;

            var counts = new Dictionary<int, int>();
            var seconds = new Dictionary<int, int>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.movers == null) continue;
                Accumulate(entry, counts, seconds);
            }

            foreach (var pair in counts)
            {
                result.Add(new ColorTotal(pair.Key, ResolveColor(context, pair.Key), pair.Value,
                    seconds.TryGetValue(pair.Key, out int s) ? s : 0));
            }

            result.Sort((a, b) => a.colorId.CompareTo(b.colorId));
            return result;
        }

        private static void Accumulate(HolderEntry entry, Dictionary<int, int> counts, Dictionary<int, int> seconds)
        {
            var view = entry.view;
            var layout = entry.modifier?.MoverPreviewLayout(view, entry.movers.Count);
            int count = layout != null
                ? Mathf.Min(entry.movers.Count, layout.Count)
                : Mathf.Min(entry.movers.Count, view.SlotCount);
            if (count == 0) return;

            int cumulative = 0;
            int start = 0;
            for (int i = 1; i <= count; i++)
            {
                bool boundary = i == count || entry.movers[i].colorId != entry.movers[start].colorId;
                if (!boundary) continue;

                int groupCount = i - start;
                cumulative += groupCount;

                int colorId = entry.movers[start].colorId;
                if (colorId >= 0)
                {
                    counts[colorId] = (counts.TryGetValue(colorId, out int c) ? c : 0) + groupCount;
                    seconds[colorId] = (seconds.TryGetValue(colorId, out int s) ? s : 0) + cumulative;
                }

                start = i;
            }
        }

        private static Color ResolveColor(MapAuthoringContext context, int colorId)
        {
            var db = context.ColorConfigDb;
            if (db?.Configs == null) return Color.gray;
            foreach (var config in db.Configs)
            {
                if (config.colorId == colorId) return config.mainColor;
            }
            return Color.gray;
        }
    }
}
