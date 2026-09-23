using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace MNV
{
    [Serializable]
    public class BundleDetail
    {
        public string productId;
        public int levelUnlock;
        public int coinAmount;
        public int boostersAmount;
        public int timeLimitMin;
        public float price;

        // Gói chỉ mua được MỘT LẦN (remove_ads, starter pack) -> phải register là NonConsumable,
        // không thì store consume token và người chơi mất quyền khi cài lại máy.
        public bool oneTime;

        private List<RewardData> _rewards;

        public IReadOnlyList<RewardData> Rewards => _rewards ??= BuildRewards();

        public float GetEV()
        {
            float realValue = coinAmount + (GameConstant.Booster1_price +  GameConstant.Booster2_price + GameConstant.Booster3_price + GameConstant.Booster4_price) * boostersAmount;
            float saleValue = price * GameConstant.UsdToCoinRate;
            return (float)Math.Round(realValue/saleValue * 100, 2) ;
        }

        private List<RewardData> BuildRewards()
        {
            var rewards = new List<RewardData>();

            if (productId.Contains("remove_ads"))
            {
                rewards.Add(RewardData.RemoveAds());
            }
            
            if (coinAmount > 0)
                rewards.Add(RewardData.Coin(coinAmount));

            if (boostersAmount > 0)
            {
                rewards.Add(new RewardData(ItemType.Booster1, boostersAmount));
                rewards.Add(new RewardData(ItemType.Booster2, boostersAmount));
                rewards.Add(new RewardData(ItemType.Booster3, boostersAmount));
                rewards.Add(new RewardData(ItemType.Booster4, boostersAmount));
            }

            if (timeLimitMin > 0)
                rewards.Add(RewardData.Live(timeLimitMin));

            return rewards;
        }
    }
}
