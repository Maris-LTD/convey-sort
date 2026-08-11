using BallSort.GameData;

namespace BallSort.Gameplay
{
    /// <summary>
    /// Ball ngụy trang: chơi y hệt một ball thường mang màu <c>MoverData.colorId</c> (màu camo). Khi một
    /// holder được lấp đầy toàn camo ball cùng màu, holder "hoàn thành giả" và mỗi ball trong đó được lột,
    /// nhận màu + mechanic từ hàng đợi FIFO cấp level (<see cref="ICamouflageRevealService"/>).
    ///
    /// Modifier này KHÔNG phải lớp che (<see cref="IColorMaskMoverModifier"/>): trước khi lột không có gì
    /// bị che, sau khi lột màu mới thay hẳn màu gốc — nên nó là <see cref="IRevealColorMoverModifier"/>.
    /// Không có tham số nào trong metaData; toàn bộ dữ liệu lộ diện nằm ở <c>LevelData.camouflageData</c>.
    /// </summary>
    public class CamouflageMoverModifier : IMoverModifier, IRevealColorMoverModifier
    {
        private Mover _mover;
        private int _revealedColorId = -1;

        public bool IsCamouflaged { get; private set; } = true;

        public bool HasRevealedColor => !IsCamouflaged && _revealedColorId >= 0;
        public int RevealedColorId => _revealedColorId;

        public void Initialize(Mover mover)
        {
            _mover = mover;
        }

        public bool ModifyCanClick(bool currentCanClick) => currentCanClick;

        // Màu do TrueColorId cấp (qua IRevealColorMoverModifier), không fold ở đây.
        public int ModifyColorId(int currentColorId) => currentColorId;

        public bool ModifyCanShuffle(bool canShuffle) => canShuffle;

        /// <summary>
        /// Lột lớp ngụy trang và áp dụng entry lấy từ hàng đợi. Gọi đúng một lần cho mỗi ball.
        /// </summary>
        public void Reveal(BallRevealData reveal)
        {
            if (!IsCamouflaged) return;

            IsCamouflaged = false;

            // reveal null = hàng đợi cạn (data sai). Vẫn phải lột để ball không kẹt ở trạng thái camo,
            // chỉ là nó giữ nguyên màu đang mang và không nhận mechanic nào.
            if (reveal != null && reveal.colorId >= 0) _revealedColorId = reveal.colorId;

            if (reveal != null && reveal.mechanicType != MechanicType.None)
            {
                _mover?.AddModifier(ModifierFactory.CreateMoverModifier(new MechanicEntry
                {
                    mechanicType = (int)reveal.mechanicType,
                    mechanicData = string.Empty,
                }));
            }

            _mover?.NotifyStateChanged();
        }

        public void Dispose()
        {
            _mover = null;
        }

        public static bool IsCamouflagedMover(Mover mover)
        {
            if (mover == null) return false;

            foreach (var mod in mover.Modifiers)
            {
                if (mod is CamouflageMoverModifier { IsCamouflaged: true }) return true;
            }
            return false;
        }
    }
}
