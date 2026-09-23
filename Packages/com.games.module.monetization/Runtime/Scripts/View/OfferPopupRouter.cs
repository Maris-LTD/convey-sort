using System;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.Monetization
{
    public class OfferPopupRouter : IOfferPopupRouter
    {
        [Inject] private readonly IGamePopup _gamePopup;

        public IOfferPopup Present(OfferPopupKind kind, Action<IOfferPopup> configure)
        {
            switch (kind)
            {
                case OfferPopupKind.StarterPack:
                    return PresentTyped<StarterPackOfferPopup>(configure);
                case OfferPopupKind.RemoveAds:
                    return PresentTyped<RemoveAdsOfferPopup>(configure);
                default:
                    return null;
            }
        }

        private IOfferPopup PresentTyped<T>(Action<IOfferPopup> configure)
            where T : PopupBase, IOfferPopup
        {
            T popup = _gamePopup?.Get<T>();
            if (popup == null)
                return null;

            configure?.Invoke(popup);
            _gamePopup.Show<T>();
            return popup;
        }
    }
}
