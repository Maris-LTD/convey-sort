using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;

namespace BallSort.LevelBalance
{
    public class LayerCellGrid
    {
        public const int EmptyColorId = -1;

        // Chỉ dồn màu frozen vào tối đa 2 layer ngay sau nó. Nếu dồn hết phần còn lại của khay thì lúc frozen
        // tan sẽ lộ ra 4 dòng cùng màu — vô lý về mặt thiết kế.
        private const int MaxFrozenAffinityLayers = 2;

        // Khay bị cổng chặn theo tiến trình ván chơi (mở sau khi hoàn thành khay khác / sau khi có chìa).
        private static readonly MechanicType[] ExcludedHolderMechanics =
        {
            MechanicType.Container, MechanicType.Tunnel, MechanicType.GlassRoom, MechanicType.Locked, MechanicType.Garage
        };

        // Chìa mở khay khác — độ sâu của nó quyết định thời điểm mở, tráo là hỏng lời giải.
        private static readonly MechanicType[] GatingMoverMechanics = { MechanicType.Locked };

        private static readonly MechanicType[] FrozenMechanic = { MechanicType.Frozen };

        private readonly SwapUnitBuilder _unitBuilder = new();
        private readonly List<HolderData> _holders = new();
        private readonly List<SwapUnit> _units = new();
        private readonly List<bool> _isStarHolder = new();
        private readonly List<int> _frozenBoundary = new();
        private readonly List<int> _frozenColor = new();

        public IReadOnlyList<HolderData> Holders => _holders;
        public IReadOnlyList<SwapUnit> Units => _units;
        public int LayerCount { get; private set; }

        public bool Build(LevelData levelData)
        {
            _holders.Clear();
            _units.Clear();
            _isStarHolder.Clear();
            _frozenBoundary.Clear();
            _frozenColor.Clear();
            LayerCount = 0;

            var holders = levelData?.holders;
            if (holders == null) return false;

            for (int i = 0; i < holders.Count; i++)
            {
                var holder = holders[i];
                if (holder?.movers == null || holder.width <= 0) continue;
                if (HolderMechanicInspector.HasAnyHolderMechanic(holder, ExcludedHolderMechanics)) continue;
                if (HasGatingMover(holder)) continue;

                _holders.Add(holder);
                _isStarHolder.Add(HolderMechanicInspector.IsStarHolder(holder));
                RegisterFrozenBoundary(holder);

                int layers = (holder.movers.Count + holder.width - 1) / holder.width;
                if (layers > LayerCount) LayerCount = layers;
            }

            for (int i = 0; i < _holders.Count; i++)
            {
                _unitBuilder.Append(_holders[i], i, _units);
            }

            return _units.Count > 1;
        }

        public bool CanSwap(SwapUnit a, SwapUnit b)
        {
            if (a.Span != b.Span) return false;
            if (a.StartLayer == b.StartLayer) return false;
            if (a.HolderIndex == b.HolderIndex && Overlaps(a, b)) return false;
            if (_holders[a.HolderIndex].width != _holders[b.HolderIndex].width) return false;

            if (a.HasStar && !CanHostStar(a, b)) return false;
            if (b.HasStar && !CanHostStar(b, a)) return false;

            return true;
        }

        // Star ball chỉ đúng nghĩa khi nằm trong star holder (mover và holder ghép nhau qua ExclusiveKey
        // "Star"), nên nó chỉ được sang một star holder khác, hoặc lùi sâu hơn trong chính khay của nó.
        private bool CanHostStar(SwapUnit star, SwapUnit destination)
        {
            if (star.HolderIndex != destination.HolderIndex) return _isStarHolder[destination.HolderIndex];

            return destination.StartLayer > star.StartLayer;
        }

        public MoverData MoverAt(SwapUnit unit, int rowOffset, int column)
        {
            var holder = _holders[unit.HolderIndex];
            int index = (unit.StartLayer + rowOffset) * holder.width + column;
            return index < holder.movers.Count ? holder.movers[index] : null;
        }

        public int WidthOf(SwapUnit unit) => _holders[unit.HolderIndex].width;

        public int LayerOf(SwapUnit unit, int rowOffset) => unit.StartLayer + rowOffset;

        public void Swap(SwapUnit a, SwapUnit b)
        {
            var holderA = _holders[a.HolderIndex];
            var holderB = _holders[b.HolderIndex];
            int width = holderA.width;

            for (int row = 0; row < a.Span; row++)
            {
                int baseA = (a.StartLayer + row) * width;
                int baseB = (b.StartLayer + row) * width;

                for (int col = 0; col < width; col++)
                {
                    (holderA.movers[baseA + col], holderB.movers[baseB + col]) =
                        (holderB.movers[baseB + col], holderA.movers[baseA + col]);
                }
            }
        }

        // Bóng nằm sau viên frozen sâu nhất chỉ mở ra sau khi frozen tan, nên đó là chỗ chứa an toàn cho màu
        // chưa cần dùng. Trả về màu của viên frozen đó để bên chấm điểm ưu tiên dồn đúng màu ấy vào đây.
        public int FrozenColorBehind(int holderIndex, int layer)
        {
            int boundary = _frozenBoundary[holderIndex];
            if (boundary < 0) return EmptyColorId;

            return layer > boundary && layer <= boundary + MaxFrozenAffinityLayers
                ? _frozenColor[holderIndex]
                : EmptyColorId;
        }

        public static bool IsEmptySlot(MoverData mover)
        {
            return mover == null || mover.colorId == EmptyColorId;
        }

        private static bool Overlaps(SwapUnit a, SwapUnit b)
        {
            return a.StartLayer < b.StartLayer + b.Span && b.StartLayer < a.StartLayer + a.Span;
        }

        private static bool HasGatingMover(HolderData holder)
        {
            for (int i = 0; i < holder.movers.Count; i++)
            {
                if (HolderMechanicInspector.HasAnyMoverMechanic(holder.movers[i], GatingMoverMechanics)) return true;
            }
            return false;
        }

        private void RegisterFrozenBoundary(HolderData holder)
        {
            int boundary = -1;
            int color = EmptyColorId;

            for (int index = 0; index < holder.movers.Count; index++)
            {
                var mover = holder.movers[index];
                if (!HolderMechanicInspector.HasAnyMoverMechanic(mover, FrozenMechanic)) continue;

                boundary = index / holder.width;
                color = mover.colorId;
            }

            _frozenBoundary.Add(boundary);
            _frozenColor.Add(color);
        }
    }
}
