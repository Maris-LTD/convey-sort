using System.Collections.Generic;
using System.Globalization;
using MNV;

namespace BallSort.OutGame
{
    public class IAPDataConfig : IShopData
    {
        private const string Config =
            "H4sIAAAAAAAA/23QQQrDIBAF0BNNccaY1GVv0BuIJBJCYwPGZuXhq05CEyiCm8fXP9Mv0/tp+5dBozXgLV8CECD1B3QFOgZ1BmxqpNkz4myki5Fmo0tO1Zzac+qS0zWn9fFmweD8srnHsJ6qIFwFuT6yEUhIa7QhumCoiGCoJ63ezjN/V2wvQtW8G6aP5/m4C2uTndJsw+gqyoq46z1vps3Z0fLK+N3f9KiAmvSZ4+RtdH8mbQVIAR3lkbZpc6auiNhkKfYFe6vyKagBAAA=";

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