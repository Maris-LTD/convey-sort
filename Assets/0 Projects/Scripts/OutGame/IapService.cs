using System.Collections.Generic;
using MNV;

namespace BallSort.OutGame
{
    public class IapService : IIapService
    {
        private readonly IShopData _shopData;

        private List<BundleDetail> _bundles;
        private Dictionary<string, BundleDetail> _byId;
        private int _loadedVersion = -1;

        public IapService(IShopData shopData)
        {
            _shopData = shopData;
        }

        public IReadOnlyList<BundleDetail> GetBundles()
        {
            EnsureLoaded();
            return _bundles;
        }

        public BundleDetail GetBundle(string productId)
        {
            EnsureLoaded();
            return _byId.TryGetValue(productId, out var bundle) ? bundle : null;
        }

        private void EnsureLoaded()
        {
            int version = _shopData.Version;

            if (_bundles != null && _loadedVersion == version)
                return;

            _loadedVersion = version;
            _bundles = _shopData.GetBundleDetails();
            _byId = new Dictionary<string, BundleDetail>(_bundles.Count);

            foreach (var bundle in _bundles)
                _byId[bundle.productId] = bundle;
        }
    }
}
