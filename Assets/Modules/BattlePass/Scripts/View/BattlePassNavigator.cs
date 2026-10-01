using System;
using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassNavigator
    {
        [Inject] private readonly IGamePopup _popup;
        [Inject] private readonly BattlePassService _service;

        public void OpenFromHome()
        {
            BattlePassState state = _service?.State ?? BattlePassState.Locked;
            if (state == BattlePassState.Eligible)
                ShowPopup(BattlePassPopupMode.Join);
            else if (state == BattlePassState.Active)
                ShowEvent();
        }

        public void ShowPopup(BattlePassPopupMode mode)
        {
            BattlePassPopup popup = _popup?.Get<BattlePassPopup>();
            if (popup == null)
                return;

            popup.SetMode(mode);
            _popup.Show<BattlePassPopup>();
        }

        public void ShowEvent() => _popup?.Show<BattlePassEventPopup>();

        public void ShowPremium(Action onPurchased)
        {
            BattlePassPremiumPopup premium = _popup?.Show<BattlePassPremiumPopup>();
            premium?.SetOnPurchased(onPurchased);
        }

        public void ShowInfo(Action onHidden)
        {
            BattlePassInfoPopup info = _popup?.Show<BattlePassInfoPopup>();
            if (info != null && onHidden != null)
                info.SetOnHideComplete(onHidden);
        }
    }
}
