using System.Collections.Generic;
using System.Globalization;
using Games.Core.Utils;

namespace Games.Modules.Iap
{
    public static class IapBundleCodec
    {
        private const char BundleSeparator = '|';
        private const char FieldSeparator = '-';
        private const int CoinUnit = 1000;
        private const int MinutesPerHour = 60;

        public static List<IapBundle> Decode(string encoded)
        {
            string decoded = GzipStringHelper.Decompress(encoded);
            var result = new List<IapBundle>();

            foreach (string entry in decoded.Split(BundleSeparator))
            {
                string[] fields = entry.Split(FieldSeparator);
                var bundle = new IapBundle
                {
                    productId = fields[0],
                    price = float.Parse(fields[1], CultureInfo.InvariantCulture),
                    oneTime = int.Parse(fields[2]) == 1,
                    coinAmount = int.Parse(fields[3]) * CoinUnit,
                    levelUnlock = 0,
                };

                if (fields.Length > 4 && int.TryParse(fields[4], out int boosters))
                    bundle.boostersAmount = boosters;

                if (fields.Length > 5 && int.TryParse(fields[5], out int lifeHours))
                    bundle.timeLimitMin = lifeHours * MinutesPerHour;

                result.Add(bundle);
            }

            return result;
        }
    }
}
