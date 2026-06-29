using System.Collections.Generic;
using MNV;

namespace BallSort.OutGame
{
    public class IapService : IIapService
    {
        private readonly List<BundleDetail> _bundles;
        private readonly Dictionary<string, BundleDetail> _byId;

        public IapService(IShopData shopData)
        {
            _bundles = shopData.GetBundleDetails();
            _byId = new Dictionary<string, BundleDetail>(_bundles.Count);
            foreach (var bundle in _bundles)
                _byId[bundle.productId] = bundle;
        }

        public IReadOnlyList<BundleDetail> GetBundles() => _bundles;

        public BundleDetail GetBundle(string productId) =>
            _byId.TryGetValue(productId, out var bundle) ? bundle : null;
    }
}
