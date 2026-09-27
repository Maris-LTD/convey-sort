using System;
using Games.Core.Ui;

namespace Games.Modules.BattlePass
{
    [PopupPath("BattlePass/BattlePassInfoPopup")]
    public class BattlePassInfoPopup : PopupBase
    {
        public override void SetOnHideComplete(Action callback)
        {
            _invokeCallbackOnHide = true;
            base.SetOnHideComplete(callback);
        }
    }
}
