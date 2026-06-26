using System.Collections.Generic;
using MNV;

namespace BallSort.OutGame
{
    public class IAPDataConfig : IShopData
    {
        private const string Config =
            "H4sIAAAAAAAA/22QTQrDIBCFTzQlM4kRl71BbxAkkSCNDZiflYevjkoT6MbNx+e898bVfl56fA84KAX4iE8DCBDGCmQCMgNxBdix0hWnuTJSiZHKjG6eYE8UT9w8xZ5S9c8EvXHraZ7TdotyJ5jjl/wELYRt1343fiBOkgBGgIBhc3pZ8jm+Vrsl5sxkD5f7McWahaJNYdF+Noxbxu2vooA+6rPOqzGVhfa8D3XhWHbr9G7+lJUxgABJsdVpTzPwSmWkNmX7AvrUHcOrAQAA";

        private const string IapKey = "SHOP";
        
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
                var productPrice = float.Parse(bundleData[1]);
                var oneTime = int.Parse(bundleData[2]);
                var coin =  int.Parse(bundleData[3]) * 1000;

                var bundle = new BundleDetail()
                {
                    productId = productId,
                    price = productPrice,
                    coinAmount = coin,
                    levelUnlock = 0,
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