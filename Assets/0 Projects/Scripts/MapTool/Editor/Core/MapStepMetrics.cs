using System.Collections.Generic;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public readonly struct StepMetrics
    {
        public readonly int stepMax;       // total balls / 2
        public readonly int stepAverage;   // stepMax - Σ(per bottom-color: max bottom run across holders)
        public readonly int stepMin;       // stepAverage - Σ A
        public readonly float roadPressure; // stepAverage / (lightNumber + empty slots)

        public StepMetrics(int stepMax, int stepAverage, int stepMin, float roadPressure)
        {
            this.stepMax = stepMax;
            this.stepAverage = stepAverage;
            this.stepMin = stepMin;
            this.roadPressure = roadPressure;
        }
    }

    /// <summary>
    /// Difficulty estimate for the current map (continue holders excluded). Works in "rows" of 2 movers
    /// (RowSize the generator uses); a row's color is its first ball. Movers are bottom-aligned, so the
    /// LAST row of a holder is its bottom.
    /// </summary>
    public static class MapStepMetrics
    {
        public static StepMetrics Compute(MapAuthoringContext context)
        {
            if (context?.Holders == null) return default;

            int totalBalls = 0;
            int aSum = 0;
            int emptySlots = 0;
            var maxBottomRunByColor = new Dictionary<int, int>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.isContinue || entry.movers == null) continue;

                int moverCount = entry.movers.Count;
                totalBalls += moverCount;
                emptySlots += Mathf.Max(0, entry.view.SlotCount - moverCount);

                var rows = BuildRows(entry.movers);
                if (rows.Count == 0) continue;

                int bottomRun = BottomRun(rows);
                int bottomColor = rows[rows.Count - 1];
                if (bottomColor >= 0 &&
                    (!maxBottomRunByColor.TryGetValue(bottomColor, out int prev) || bottomRun > prev))
                {
                    maxBottomRunByColor[bottomColor] = bottomRun;
                }

                aSum += ComputeA(rows, bottomRun);
            }

            int bottomRunReduction = 0;
            foreach (var run in maxBottomRunByColor.Values) bottomRunReduction += run;

            int stepMax = totalBalls / 2;
            int stepAverage = stepMax - bottomRunReduction;
            int stepMin = stepAverage - aSum;

            int denom = context.LightNumber + emptySlots;
            float roadPressure = denom > 0 ? (float)stepAverage / denom : 0f;

            return new StepMetrics(stepMax, stepAverage, stepMin, roadPressure);
        }

        private static List<int> BuildRows(List<MoverEntry> movers)
        {
            var rows = new List<int>();
            for (int i = 0; i < movers.Count; i += 2)
            {
                rows.Add(movers[i] != null ? movers[i].colorId : -1);
            }
            return rows;
        }

        private static int BottomRun(List<int> rows)
        {
            int last = rows[rows.Count - 1];
            int run = 0;
            for (int i = rows.Count - 1; i >= 0 && rows[i] == last; i--) run++;
            return run;
        }

        // Over the non-bottom rows, each consecutive same-color run contributes (run length - 1) =
        // total non-bottom rows minus the number of runs.
        private static int ComputeA(List<int> rows, int bottomRun)
        {
            int nonBottom = rows.Count - bottomRun;
            if (nonBottom <= 0) return 0;

            int runs = 0;
            int prev = int.MinValue;
            for (int i = 0; i < nonBottom; i++)
            {
                if (rows[i] != prev) runs++;
                prev = rows[i];
            }
            return nonBottom - runs;
        }
    }
}
