using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class CamouflagePeelService
    {
        private readonly List<CamouflageMoverModifier> _pending = new();
        private readonly List<Mover> _peeledMovers = new();

        public bool TryPeel(IReadOnlyList<Mover> movers, out bool countsAsCompletion)
        {
            countsAsCompletion = false;
            _pending.Clear();
            _peeledMovers.Clear();

            for (int i = 0; i < movers.Count; i++)
            {
                var mover = movers[i];
                if (mover == null) continue;

                foreach (var mod in mover.Modifiers)
                {
                    if (mod is not CamouflageMoverModifier { IsCamouflaged: true } camo) continue;

                    if (camo.CountsAsCompletion) countsAsCompletion = true;
                    _pending.Add(camo);
                    if (!_peeledMovers.Contains(mover)) _peeledMovers.Add(mover);
                }
            }

            if (_pending.Count == 0) return false;

            // Lột sau khi gom đủ danh sách: Peel() bắn NotifyStateChanged nên view sẽ đọc lại ColorId,
            // gom trước tránh việc sửa trạng thái ngay giữa lúc đang duyệt.
            for (int i = 0; i < _pending.Count; i++)
            {
                _pending[i].Peel();
            }
            _pending.Clear();

            // Lột hết cả park xong mới đánh thức lớp trong (vd Hidden), để nó đánh giá điều kiện reveal
            // trên trạng thái park đã ổn định thay vì giữa lúc đang lột dở.
            for (int i = 0; i < _peeledMovers.Count; i++)
            {
                _peeledMovers[i].NotifyOuterMaskRemoved();
            }
            _peeledMovers.Clear();

            return true;
        }
    }
}
