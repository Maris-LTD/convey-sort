using System;
using System.Collections.Generic;

namespace MNV
{
    public static class IapPriceCatalog
    {
        // Store tra ve gia dung no-break space o nhieu locale (fr, ru, pl...), font UI thuong thieu glyph nay.
        private static readonly char[] NoBreakSpaces = { '\u00A0', '\u202F', '\u2007', '\u2009' };

        private static readonly Dictionary<string, string> Prices = new();

        public static event Action OnPricesUpdated;

        public static void SetPrices(IReadOnlyDictionary<string, string> prices)
        {
            Prices.Clear();
            if (prices != null)
            {
                foreach (var pair in prices)
                {
                    if (!string.IsNullOrEmpty(pair.Key) && !string.IsNullOrEmpty(pair.Value))
                        Prices[pair.Key] = NormalizeWhitespace(pair.Value);
                }
            }

            OnPricesUpdated?.Invoke();
        }

        private static string NormalizeWhitespace(string value)
        {
            foreach (var space in NoBreakSpaces)
                value = value.Replace(space, ' ');

            return value;
        }

        public static bool TryGet(string productId, out string localizedPrice)
        {
            localizedPrice = null;
            return !string.IsNullOrEmpty(productId) && Prices.TryGetValue(productId, out localizedPrice);
        }
    }
}
