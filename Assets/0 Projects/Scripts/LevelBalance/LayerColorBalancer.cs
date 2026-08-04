using System.Collections.Generic;
using BallSort.GameData;
using Random = UnityEngine.Random;

namespace BallSort.LevelBalance
{
    public class LayerColorBalancer
    {
        private const int DefaultRestarts = 3;
        private const int DefaultMaxIterations = 128;

        private readonly int _fullColorSetSize;
        private readonly LayerCellGrid _grid = new();
        private readonly LayerColorObjective _objective = new();

        private LayerColorStats _stats;

        public LayerColorBalancer(int fullColorSetSize = 8)
        {
            _fullColorSetSize = fullColorSetSize;
        }

        public int LastCost { get; private set; }

        public LevelData Run(LevelData source, List<int> colorReductionPerLayer,
            List<int> completedColorsPerLayer, int restarts = DefaultRestarts,
            int maxIterations = DefaultMaxIterations)
        {
            LevelData best = null;
            int bestCost = int.MaxValue;

            for (int attempt = 0; attempt < restarts; attempt++)
            {
                var candidate = LevelDataCloner.Clone(source);
                if (candidate == null) break;

                int cost = Optimize(candidate, colorReductionPerLayer, completedColorsPerLayer, maxIterations);
                if (cost < bestCost)
                {
                    bestCost = cost;
                    best = candidate;
                }

                if (bestCost == 0) break;
            }

            LastCost = bestCost;
            return best ?? source;
        }

        private int Optimize(LevelData candidate, List<int> colorReductionPerLayer,
            List<int> completedColorsPerLayer, int maxIterations)
        {
            if (!_grid.Build(candidate)) return int.MaxValue;

            _stats = new LayerColorStats(_fullColorSetSize);
            _stats.Build(_grid);
            _objective.SetBaseline(_stats, _fullColorSetSize, colorReductionPerLayer, completedColorsPerLayer);

            int hardCost = _objective.HardCost(_stats);

            for (int iteration = 0; iteration < maxIterations && hardCost > 0; iteration++)
            {
                if (!TryApplyBestSwap()) break;
                hardCost = _objective.HardCost(_stats);
            }

            return hardCost;
        }

        private bool TryApplyBestSwap()
        {
            var units = _grid.Units;
            int bestDelta = 0;
            int bestFirst = -1;
            int bestSecond = -1;
            int tieCount = 0;

            for (int i = 0; i < units.Count; i++)
            {
                for (int j = i + 1; j < units.Count; j++)
                {
                    if (!_grid.CanSwap(units[i], units[j])) continue;

                    int delta = EvaluateDelta(units[i], units[j]);
                    if (delta > bestDelta) continue;

                    if (delta < bestDelta)
                    {
                        bestDelta = delta;
                        bestFirst = i;
                        bestSecond = j;
                        tieCount = 1;
                        continue;
                    }

                    // Reservoir sampling giữ cho các restart không đi lại đúng một lối khi nhiều cặp bằng điểm.
                    tieCount++;
                    if (bestFirst >= 0 && Random.Range(0, tieCount) == 0)
                    {
                        bestFirst = i;
                        bestSecond = j;
                    }
                }
            }

            if (bestFirst < 0) return false;

            _stats.ApplySwapDelta(_grid, units[bestFirst], units[bestSecond], 1);
            _grid.Swap(units[bestFirst], units[bestSecond]);
            return true;
        }

        private int EvaluateDelta(SwapUnit a, SwapUnit b)
        {
            // Sau khi tráo, chỗ của a giữ nội dung của b và ngược lại — tính thẳng được mà không cần đụng grid.
            int before = _objective.AffectedCost(_stats, _grid, a, b)
                         + _objective.FrozenAffinityCost(_grid, a, a)
                         + _objective.FrozenAffinityCost(_grid, b, b);

            _stats.ApplySwapDelta(_grid, a, b, 1);
            int after = _objective.AffectedCost(_stats, _grid, a, b)
                        + _objective.FrozenAffinityCost(_grid, a, b)
                        + _objective.FrozenAffinityCost(_grid, b, a);
            _stats.ApplySwapDelta(_grid, a, b, -1);

            return after - before;
        }
    }
}
