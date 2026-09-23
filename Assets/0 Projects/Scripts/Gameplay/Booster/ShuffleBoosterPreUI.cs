using Games.Core.Ui;
using MNV;

namespace BallSort.Gameplay
{
    [PopupPath("UI/Popups/ShuffleBoosterPreUse")]
    public class ShuffleBoosterPreUI : BoosterPreUseAnimatedUI
    {
        protected override string FocusObjectType => "InHolder";
    }
}
