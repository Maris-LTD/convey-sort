using System;
using System.Collections.Generic;

namespace Games.Modules.Iap
{
    internal sealed class IapPriceBook
    {
        // Store tra ve gia dung no-break space o nhieu locale (fr, ru, pl...), font UI thuong thieu glyph nay.
        private static readonly char[] NoBreakSpaces = { ' ', ' ', ' ', ' ' };

        private readonly Dictionary<string, string> _prices = new();

        public event Action Updated;

        public void Rebuild(IIapBackend backend, IReadOnlyList<string> productIds)
        {
            _prices.Clear();
            if (productIds != null)
            {
                foreach (string productId in productIds)
                {
                    if (!string.IsNullOrEmpty(productId)
                        && backend.TryGetLocalizedPrice(productId, out string price)
                        && !string.IsNullOrEmpty(price))
                        _prices[productId] = NormalizeWhitespace(price);
                }
            }

            Updated?.Invoke();
        }

        public bool TryGet(string productId, out string localizedPrice)
        {
            localizedPrice = null;
            return !string.IsNullOrEmpty(productId) && _prices.TryGetValue(productId, out localizedPrice);
        }

        private static string NormalizeWhitespace(string value)
        {
            foreach (char space in NoBreakSpaces)
                value = value.Replace(space, ' ');

            return value;
        }
    }
}
