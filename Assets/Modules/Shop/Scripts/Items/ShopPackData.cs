using System;
using Games.Core.Economy;

namespace Games.Modules.Shop
{
    [Serializable]
    public class ShopPackData
    {
        public string productId;
        public int levelUnlock;
        public int coinAmount;
        public int boostersAmount;
        public int timeLimitMin;
        public float price;
        public bool oneTime;

        public static ShopPackData FromStore(string productId, IapPackInfo pack)
        {
            return new ShopPackData
            {
                productId = productId,
                coinAmount = pack.Coin,
                boostersAmount = pack.Boosters,
                timeLimitMin = pack.LifeMinutes,
                price = pack.Price,
                oneTime = pack.OneTime,
            };
        }
    }
}
