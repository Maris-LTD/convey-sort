using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;

namespace BallSort.LevelBalance
{
    public readonly struct SwapUnit
    {
        public readonly int HolderIndex;
        public readonly int StartLayer;
        public readonly int Span;
        public readonly bool HasStar;

        public SwapUnit(int holderIndex, int startLayer, int span, bool hasStar)
        {
            HolderIndex = holderIndex;
            StartLayer = startLayer;
            Span = span;
            HasStar = hasStar;
        }
    }

    public class SwapUnitBuilder
    {
        // Camouflage nằm trong danh sách này vì số camo ball mỗi màu phải chia hết cho sức chứa holder
        // (đủ để xếp kín ít nhất một holder mới lột được), balancer tráo layer sẽ phá bất biến đó.
        // Chained nằm trong danh sách này vì một cụm chiếm nhiều hàng liên tiếp và phải giữ đúng thứ tự
        // mắt xích; balancer tráo layer sẽ xé cụm ra.
        private static readonly MechanicType[] LockedMoverMechanics =
        {
            MechanicType.Hidden, MechanicType.Screw, MechanicType.Frozen, MechanicType.Camouflage,
            MechanicType.Chained
        };

        private readonly List<bool> _lockedLayers = new();

        public void Append(HolderData holder, int holderIndex, List<SwapUnit> output)
        {
            int width = holder.width;
            int fullLayers = holder.movers.Count / width;

            _lockedLayers.Clear();
            for (int layer = 0; layer < fullLayers; layer++)
            {
                _lockedLayers.Add(IsLayerLocked(holder, layer, width));
            }

            int cursor = 0;
            while (cursor < fullLayers)
            {
                if (_lockedLayers[cursor])
                {
                    cursor++;
                    continue;
                }

                // Cặp LongMover đứng dọc (leader ở layer n, follower ở layer n+1) nên phải di chuyển
                // nguyên khối 2 layer, nếu không sẽ tách rời cặp.
                if (HasLongMoverLeader(holder, cursor, width))
                {
                    if (cursor + 1 < fullLayers && !_lockedLayers[cursor + 1] &&
                        !HasLongMoverLeader(holder, cursor + 1, width))
                    {
                        output.Add(Create(holder, holderIndex, cursor, 2, width));
                        cursor += 2;
                        continue;
                    }

                    cursor++;
                    continue;
                }

                if (cursor > 0 && HasLongMoverLeader(holder, cursor - 1, width))
                {
                    cursor++;
                    continue;
                }

                output.Add(Create(holder, holderIndex, cursor, 1, width));
                cursor++;
            }
        }

        // Đọc mechanic của mover phải giải JSON nên chỉ làm một lần lúc dựng unit, tuyệt đối không gọi lại
        // trong vòng chấm điểm — CanSwap chạy hàng trăm nghìn lần mỗi lượt tối ưu.
        private static SwapUnit Create(HolderData holder, int holderIndex, int startLayer, int span, int width)
        {
            return new SwapUnit(holderIndex, startLayer, span,
                HasStarBall(holder, startLayer, span, width));
        }

        private static bool HasStarBall(HolderData holder, int startLayer, int span, int width)
        {
            int start = startLayer * width;
            int end = start + span * width;

            for (int i = start; i < end && i < holder.movers.Count; i++)
            {
                if (HolderMechanicInspector.IsStarMover(holder.movers[i])) return true;
            }
            return false;
        }

        // Slot trống nằm ở phía trước khay (LevelImportService bỏ qua "empty leading slots"), nên tráo bóng
        // thật vào một layer đang trống sẽ tạo bóng lơ lửng. Khay rỗng/vơi phải giữ nguyên chỗ trống.
        private static bool IsLayerLocked(HolderData holder, int layer, int width)
        {
            int start = layer * width;
            for (int col = 0; col < width; col++)
            {
                var mover = holder.movers[start + col];
                if (LayerCellGrid.IsEmptySlot(mover)) return true;
                if (HolderMechanicInspector.HasAnyMoverMechanic(mover, LockedMoverMechanics)) return true;
            }
            return false;
        }

        private static bool HasLongMoverLeader(HolderData holder, int layer, int width)
        {
            int start = layer * width;
            for (int col = 0; col < width; col++)
            {
                if (HolderMechanicInspector.IsLongMoverLeader(holder.movers[start + col])) return true;
            }
            return false;
        }
    }
}
