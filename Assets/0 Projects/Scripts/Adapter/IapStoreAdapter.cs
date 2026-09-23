using System;
using BallSort.Analytics;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class IapStoreAdapter : IIapStore
    {
        [Inject] private readonly IIapService _iapService;

        public event Action PricesUpdated
        {
            add => IapPriceCatalog.OnPricesUpdated += value;
            remove => IapPriceCatalog.OnPricesUpdated -= value;
        }

        public bool TryGetPack(string productId, out IapPackInfo pack)
        {
            BundleDetail bundle = _iapService.GetBundle(productId);
            pack = bundle != null
                ? new IapPackInfo(bundle.coinAmount, bundle.boostersAmount, bundle.timeLimitMin, bundle.price)
                : default;
            return bundle != null;
        }

        public bool TryGetLocalizedPrice(string productId, out string price)
        {
            return IapPriceCatalog.TryGet(productId, out price);
        }

        public void Purchase(string productId, PurchaseWhere where, Action onPurchased)
        {
            BundleDetail bundle = _iapService.GetBundle(productId);
            if (bundle == null)
                return;

            GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnPurchase);
            IAPManager.Instance.BuyIAP(bundle, onPurchased, where.ToEventValue());
        }

        public void ReportOfferShown(string productId, PurchaseWhere where)
        {
            GameIapAnalytics.OfferShown(productId, where.ToEventValue());
        }
    }
}
