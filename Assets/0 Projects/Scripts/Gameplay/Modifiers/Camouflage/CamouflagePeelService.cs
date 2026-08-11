using System.Collections.Generic;
using BallSort.GameData;
using Electron.Eject;

namespace BallSort.Gameplay
{
    /// <summary>
    /// Lột ngụy trang cho một holder vừa "hoàn thành". Chỉ chạy khi TOÀN BỘ ball trong holder đều là camo
    /// ball chưa lột. Holder trộn camo với ball thường không dựng được nữa (<see cref="Mover.ColorMatchId"/>
    /// tách hai nhóm ngay từ lúc nhận ball), nhưng vẫn kiểm lại ở đây cho map cũ author sai.
    /// </summary>
    public class CamouflagePeelService
    {
        [Inject] private readonly ICamouflageRevealService _revealService;

        private readonly List<CamouflageMoverModifier> _pending = new();
        private readonly List<Mover> _peeledMovers = new();

        public bool TryPeel(IReadOnlyList<Mover> movers, out bool countsAsCompletion)
        {
            countsAsCompletion = false;
            _pending.Clear();
            _peeledMovers.Clear();

            if (movers == null || movers.Count == 0) return false;

            // Duyệt theo index tăng dần và đó là HỢP ĐỒNG với dữ liệu: entry thứ k của hàng đợi thuộc về
            // ball ở slot thứ k của holder. Đổi chiều duyệt là đổi kết quả của mọi level đã author.
            for (int i = 0; i < movers.Count; i++)
            {
                var mover = movers[i];
                if (mover == null) return false;

                var camo = FindCamouflage(mover);
                if (camo == null) return false;

                _pending.Add(camo);
                _peeledMovers.Add(mover);
            }

            int camoColorId = movers[0].Data.colorId;
            countsAsCompletion = _revealService != null && _revealService.CountsAsCompletion(camoColorId);

            for (int i = 0; i < _pending.Count; i++)
            {
                BallRevealData reveal = null;
                _revealService?.TryDequeue(camoColorId, out reveal);
                // reveal null (hàng đợi cạn / thiếu data) vẫn phải lột: để nguyên trạng thái camo thì
                // holder kẹt ở "hoàn thành giả" vĩnh viễn và màn không thể qua được.
                _pending[i].Reveal(reveal);
            }
            _pending.Clear();

            // Lột hết cả holder xong mới đánh thức lớp che vừa xuất hiện (Hidden), để nó đánh giá điều
            // kiện reveal trên trạng thái holder đã ổn định thay vì giữa lúc đang lột dở.
            for (int i = 0; i < _peeledMovers.Count; i++)
            {
                _peeledMovers[i].NotifyOuterMaskRemoved();
            }
            _peeledMovers.Clear();

            return true;
        }

        private static CamouflageMoverModifier FindCamouflage(Mover mover)
        {
            foreach (var mod in mover.Modifiers)
            {
                if (mod is CamouflageMoverModifier { IsCamouflaged: true } camo) return camo;
            }
            return null;
        }
    }
}
