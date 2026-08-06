using System.Collections.Generic;
using UnityEngine;

namespace BallSort.LevelBalance
{
    public class LayerColorObjective
    {
        private const int DistinctWeight = 1000;
        private const int CompleteWeight = 2000;
        private const int GradientWeight = 1;
        private const int FrozenAffinityWeight = 100;
        private const int Unconstrained = int.MaxValue;

        private readonly List<int> _affectedLayers = new();

        private int[] _maxDistinct;
        private int[] _minComplete;

        public void SetBaseline(LayerColorStats stats, int fullColorSetSize,
            List<int> colorReductionPerLayer, List<int> completedColorsPerLayer)
        {
            int layerCount = stats.LayerCount;
            _maxDistinct = new int[layerCount];
            _minComplete = new int[layerCount];

            for (int layer = 0; layer < layerCount; layer++)
            {
                int reduction = ValueAt(colorReductionPerLayer, layer);
                _maxDistinct[layer] = reduction <= 0
                    ? Unconstrained
                    : Mathf.Max(1, stats.Distinct(layer) - reduction);

                int reachable = stats.Total(layer) / fullColorSetSize;
                _minComplete[layer] = Mathf.Clamp(ValueAt(completedColorsPerLayer, layer), 0, reachable);
            }
        }

        // Điều kiện dừng: chỉ đếm phần mục tiêu cứng, không tính gradient.
        public int HardCost(LayerColorStats stats)
        {
            int cost = 0;
            for (int layer = 0; layer < stats.LayerCount; layer++)
            {
                cost += LayerHardCost(stats, layer);
            }
            return cost;
        }

        private int LayerHardCost(LayerColorStats stats, int layer)
        {
            int cost = 0;

            if (_maxDistinct[layer] != Unconstrained)
            {
                cost += DistinctWeight * Mathf.Max(0, stats.Distinct(layer) - _maxDistinct[layer]);
            }

            cost += CompleteWeight * Mathf.Max(0, _minComplete[layer] - stats.Complete(layer));
            return cost;
        }

        // Điểm chọn nước đi: mục tiêu cứng trừ đi gradient gom cụm. GradientWeight nhỏ hơn hẳn hai trọng số
        // kia nên nó chỉ phá thế cao nguyên chứ không bao giờ lấn át mục tiêu thật.
        public int LayerCost(LayerColorStats stats, int layer)
        {
            if (!IsConstrained(layer)) return 0;

            return LayerHardCost(stats, layer) - GradientWeight * stats.CappedSumSq(layer);
        }

        private bool IsConstrained(int layer)
        {
            return _maxDistinct[layer] != Unconstrained || _minComplete[layer] > 0;
        }

        // Hai unit ở khay khác nhau có thể phủ chồng dải layer (VD 0..1 và 1..2). Phải khử trùng lặp,
        // nếu không layer chung bị tính hai lần và delta chi phí sẽ sai dấu.
        public int AffectedCost(LayerColorStats stats, LayerCellGrid grid, SwapUnit a, SwapUnit b)
        {
            _affectedLayers.Clear();
            for (int row = 0; row < a.Span; row++)
            {
                AddUnique(grid.LayerOf(a, row));
                AddUnique(grid.LayerOf(b, row));
            }

            int cost = 0;
            for (int i = 0; i < _affectedLayers.Count; i++)
            {
                cost += LayerCost(stats, _affectedLayers[i]);
            }
            return cost;
        }

        // Chấm điểm cho việc đặt nội dung của colorSource vào đúng chỗ của position. Tách riêng khỏi LayerCost
        // vì đây là thuộc tính của từng ô cụ thể trong khay, không phải của cả layer.
        public int FrozenAffinityCost(LayerCellGrid grid, SwapUnit position, SwapUnit colorSource)
        {
            int cost = 0;
            int width = grid.WidthOf(position);

            for (int row = 0; row < position.Span; row++)
            {
                int required = grid.FrozenColorBehind(position.HolderIndex, grid.LayerOf(position, row));
                if (required == LayerCellGrid.EmptyColorId) continue;

                for (int col = 0; col < width; col++)
                {
                    var mover = grid.MoverAt(colorSource, row, col);
                    if (mover != null && mover.colorId != required) cost += FrozenAffinityWeight;
                }
            }
            return cost;
        }

        private void AddUnique(int layer)
        {
            for (int i = 0; i < _affectedLayers.Count; i++)
            {
                if (_affectedLayers[i] == layer) return;
            }
            _affectedLayers.Add(layer);
        }

        private static int ValueAt(List<int> values, int index)
        {
            return values != null && index < values.Count ? values[index] : 0;
        }
    }
}
