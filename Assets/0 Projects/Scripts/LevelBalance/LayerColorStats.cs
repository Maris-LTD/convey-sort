using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;

namespace BallSort.LevelBalance
{
    public class LayerColorStats
    {
        private static readonly MechanicType[] UncountedMoverMechanics = { MechanicType.Hidden };

        private readonly int _fullColorSetSize;
        private readonly List<Dictionary<int, int>> _counts = new();

        private int[] _distinct;
        private int[] _complete;
        private int[] _total;
        private int[] _cappedSumSq;

        public LayerColorStats(int fullColorSetSize = 8)
        {
            _fullColorSetSize = fullColorSetSize;
        }

        public int LayerCount { get; private set; }

        public int Distinct(int layer) => _distinct[layer];

        public int Complete(int layer) => _complete[layer];

        public int Total(int layer) => _total[layer];

        // Tổng bình phương số bóng mỗi màu, chặn trên ở kích thước 1 bộ đủ. Càng cao = màu càng gom cụm.
        // Đây là gradient giúp thoát cao nguyên: distinct/complete là hàm bậc thang nên mọi bước đi dở dang
        // đều có delta 0 và leo đồi sẽ đứng yên.
        public int CappedSumSq(int layer) => _cappedSumSq[layer];

        public void Build(LayerCellGrid grid)
        {
            LayerCount = grid.LayerCount;
            _counts.Clear();
            _distinct = new int[LayerCount];
            _complete = new int[LayerCount];
            _total = new int[LayerCount];
            _cappedSumSq = new int[LayerCount];

            for (int layer = 0; layer < LayerCount; layer++)
            {
                _counts.Add(new Dictionary<int, int>());
            }

            var holders = grid.Holders;
            for (int i = 0; i < holders.Count; i++)
            {
                var holder = holders[i];
                for (int index = 0; index < holder.movers.Count; index++)
                {
                    var mover = holder.movers[index];
                    if (LayerCellGrid.IsEmptySlot(mover)) continue;
                    if (HolderMechanicInspector.HasAnyMoverMechanic(mover, UncountedMoverMechanics)) continue;

                    Shift(index / holder.width, mover.colorId, 1);
                }
            }
        }

        // sign = 1 áp dụng thay đổi của phép tráo, sign = -1 hoàn tác. Grid chưa đổi chỗ mover ở thời điểm
        // gọi nên cả hai chiều đều đọc được đúng màu gốc.
        public void ApplySwapDelta(LayerCellGrid grid, SwapUnit a, SwapUnit b, int sign)
        {
            int width = grid.WidthOf(a);

            for (int row = 0; row < a.Span; row++)
            {
                int layerA = grid.LayerOf(a, row);
                int layerB = grid.LayerOf(b, row);

                for (int col = 0; col < width; col++)
                {
                    var moverA = grid.MoverAt(a, row, col);
                    var moverB = grid.MoverAt(b, row, col);
                    if (moverA == null || moverB == null) continue;

                    Shift(layerA, moverA.colorId, -sign);
                    Shift(layerA, moverB.colorId, sign);
                    Shift(layerB, moverB.colorId, -sign);
                    Shift(layerB, moverA.colorId, sign);
                }
            }
        }

        private void Shift(int layer, int colorId, int amount)
        {
            if (amount == 0 || layer < 0 || layer >= LayerCount) return;

            var map = _counts[layer];
            map.TryGetValue(colorId, out int before);
            int after = before + amount;

            if (before == 0 && after > 0) _distinct[layer]++;
            else if (before > 0 && after == 0) _distinct[layer]--;

            if (before == _fullColorSetSize && after != _fullColorSetSize) _complete[layer]--;
            else if (before != _fullColorSetSize && after == _fullColorSetSize) _complete[layer]++;

            _total[layer] += amount;

            int beforeCapped = before < _fullColorSetSize ? before : _fullColorSetSize;
            int afterCapped = after < _fullColorSetSize ? after : _fullColorSetSize;
            _cappedSumSq[layer] += afterCapped * afterCapped - beforeCapped * beforeCapped;

            if (after == 0) map.Remove(colorId);
            else map[colorId] = after;
        }
    }
}
