using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{
    [Serializable]
    public class CamouflageData
    {
        public int colorId;
        public bool countsAsCompletion;

        public List<BallRevealData> ballRevealData;
    }

    [Serializable]
    public class BallRevealData
    {
        public int colorId;
        public MechanicType mechanicType;
    }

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