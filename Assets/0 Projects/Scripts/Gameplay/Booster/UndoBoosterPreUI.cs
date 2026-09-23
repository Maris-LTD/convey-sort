using Games.Core.Ui;
using MNV;

namespace BallSort.Gameplay
{
    [PopupPath("UI/Popups/UndoBoosterPreUse")]
    public class UndoBoosterPreUI : BoosterPreUseAnimatedUI
    {
        protected override string FocusObjectType => "InSplines";
    }
}
