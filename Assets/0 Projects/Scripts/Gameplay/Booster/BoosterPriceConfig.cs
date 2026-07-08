using System.Collections.Generic;
using BallSort.Adapter;

namespace BallSort.Gameplay
{
    public static class BoosterPriceConfig
    {
        private static readonly Dictionary<string, BoosterType> NameMap = new()
        {
            { "Undo", BoosterType.Undo },
            { "Shuffle", BoosterType.Shuffle },
            { "Extra Capacity", BoosterType.AddSlot },
            { "Remove Color", BoosterType.RemoveColor },
        };

        public static int GetCoinPrice(BoosterType boosterType)
        {
            var entries = GameConfigAdapter.BoosterCoinPrices.Split('|');
            foreach (var entry in entries)
            {
                var pair = entry.Split(':');
                if (pair.Length != 2)
                    continue;

                if (NameMap.TryGetValue(pair[0].Trim(), out var type)
                    && type == boosterType
                    && int.TryParse(pair[1].Trim(), out var price))
                {
                    return price;
                }
            }

            return 0;
        }
    }
}
