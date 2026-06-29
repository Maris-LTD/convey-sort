using System.Collections.Generic;
using MNV;

namespace BallSort.OutGame
{
    public interface IIapService
    {
        IReadOnlyList<BundleDetail> GetBundles();
        BundleDetail GetBundle(string productId);
    }
}
