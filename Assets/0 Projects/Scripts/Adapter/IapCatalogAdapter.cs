using System;
using System.Collections.Generic;
using BallSort.OutGame;
using Games.Core.Economy;
using Games.Modules.Iap;
using MNV;

namespace BallSort
{
    public class IapCatalogAdapter : IIapCatalog
    {
        private readonly IShopData _shopData;
        private readonly IIapService _iapService;
        private readonly List<string> _productIds = new();
        private int _idsVersion = -1;

        public IapCatalogAdapter(IShopData shopData, IIapService iapService)
        {
            _shopData = shopData;
            _iapService = iapService;
        }

        public event Action Changed
        {
            add => RemoteConfigManager.OnFetchSuccess += value;
            remove => RemoteConfigManager.OnFetchSuccess -= value;
        }

        public int Version => _shopData.Version;

        public IReadOnlyList<string> ProductIds
        {
            get
            {
                IReadOnlyList<BundleDetail> bundles = _iapService.GetBundles();
                if (bundles == null || bundles.Count == 0)
                    return null;

                if (_idsVersion != Version || _productIds.Count != bundles.Count)
                {
                    _idsVersion = Version;
                    _productIds.Clear();
                    foreach (BundleDetail bundle in bundles)
                        _productIds.Add(bundle.productId);
                }

                return _productIds;
            }
        }

        public bool TryGetPack(string productId, out IapPackInfo pack)
        {
            BundleDetail bundle = _iapService.GetBundle(productId);
            pack = bundle != null
                ? new IapPackInfo(bundle.coinAmount, bundle.boostersAmount, bundle.timeLimitMin, bundle.price,
                    bundle.oneTime)
                : default;
            return bundle != null;
        }

        public IReadOnlyList<RewardData> GetRewards(string productId)
        {
            return _iapService.GetBundle(productId)?.Rewards ?? Array.Empty<RewardData>();
        }
    }
}
