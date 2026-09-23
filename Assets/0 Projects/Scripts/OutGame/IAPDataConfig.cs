using System.Collections.Generic;
using System.Globalization;
using Games.Core.Utils;
using MNV;

namespace BallSort.OutGame
{
    public class IAPDataConfig : IShopData
    {
        private const string Config =
            "H4sIAAAAAAAA/23QWwrDIBAF0BVNcSaa1NWIJBJCY1Py+nLx1dE+LEXw53D1zvTLdDcP298MGq0BL/ESgAChf0uXpMuiKkHJIVlSokLSCUlnpDqpOKlKUtVJzUmtX88mXZ1fTmfssH31QfghzFNgRoIGwrbbdXerEUlEBj5h83ae84/cppQhRu+G6fClD9fJKqNTmO06urIDVix8jRtqY3i05WFW+VkCKiAZjnmfvN3dv3lbAY2AjuJc5xTn4m6UrUndnm2Sa9S0AQAA";

        private const string IapKey = "SHOP";
        
        public int Version => RemoteConfigManager.Generation;

        public List<BundleDetail> GetBundleDetails()
        {
            var config = RemoteConfigManager.GetString(IapKey, Config);
            if (config.Length == 0)
            {
                config = Config;
            }
            return DecodeBundleDetails(config);
        }
        
        private List<BundleDetail> DecodeBundleDetails(string config)
        {
            var mainString = GzipStringHelper.Decompress(config);
            var bundleDatas = mainString.Split("|");
            List<BundleDetail> result = new();
            foreach (var data in bundleDatas)
            {
                var bundleData = data.Split("-");
                var productId = bundleData[0];
                var productPrice = float.Parse(bundleData[1], CultureInfo.InvariantCulture);
                var oneTime = int.Parse(bundleData[2]);
                var coin =  int.Parse(bundleData[3]) * 1000;

                var bundle = new BundleDetail()
                {
                    productId = productId,
                    price = productPrice,
                    coinAmount = coin,
                    levelUnlock = 0,
                    oneTime = oneTime == 1,
                };

                result.Add(bundle);

                if (bundleData.Length > 4)
                {
                    if (int.TryParse(bundleData[4], out var boosterAmount))
                    {
                        bundle.boostersAmount = boosterAmount;
                    }
                }

                if (bundleData.Length > 5)
                {
                    if (int.TryParse(bundleData[5], out var live))
                    {
                        bundle.timeLimitMin = live * 60;
                    }
                }
            }

            return result;
        }

    }
}