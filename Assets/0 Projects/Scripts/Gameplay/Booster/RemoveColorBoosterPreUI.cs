using Games.Core.Ui;
using MNV;

namespace BallSort.Gameplay
{
    [PopupPath("UI/Popups/RemoveColorPreUse")]
    public class RemoveColorBoosterPreUI : BoosterPreUseAnimatedUI
    {
        protected override string FocusObjectType => "InHolder,InSplines";
    }
}
