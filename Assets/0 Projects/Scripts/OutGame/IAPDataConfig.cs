using System.Collections.Generic;
using System.Globalization;
using MNV;

namespace BallSort.OutGame
{
    public class IAPDataConfig : IShopData
    {
        private const string Config =
            "H4sIAAAAAAAA/23QWw6DIBAF0BVNwwyiZTWEKDGmUBtfXyy+wNCHTUPiz/HC3Onn6W4etr8ZNFoDXtJHAALE/i1dlo5FnQSbEmpqSpyQdEbSjHROqpJUNanOSV2SWr+uzbq4MB/O2GH9mgfhh5BbICOBhLhudtncYiiLYCgnrsF6X1/MWIehgsEN0x5qTZ6HuUk/UPR2GR2rLIqVr2lFbUqPti6Pr/5sARVQE3e/TcFu7l/hVoAU0FEqdkypWFkVsck83BMR0GvztQEAAA==";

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
                var productPrice = float.Parse(bundleData[1], CultureInfo.InvariantCulture);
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