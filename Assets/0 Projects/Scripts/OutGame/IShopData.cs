using System.Collections.Generic;
using MNV;

namespace BallSort.OutGame
{
    public interface IShopData
    {
        List<BundleDetail> GetBundleDetails();

        int Version => 0;
    }
}