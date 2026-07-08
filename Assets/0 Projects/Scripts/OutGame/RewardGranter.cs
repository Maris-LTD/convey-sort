using System.Collections.Generic;
using BallSort.Gameplay;

namespace MNV
{
    public static class RewardGranter
    {
        public static void GrantAll(IEnumerable<RewardData> rewards)
        {
            foreach (var reward in rewards)
                Grant(reward);
        }

        private static void Grant(RewardData reward)
        {
            switch (reward.itemType)
            {
                case ItemType.Coin:
                    UserData.AddCoin(reward.amount, true);
                    break;
                case ItemType.Live:
                    UserData.SetUnlimitedLife(reward.amount * 60);
                    break;
                case ItemType.Booster1:
                    UserData.AddQuantity(BoosterType.Undo, reward.amount);
                    break;
                case ItemType.Booster2:
                    UserData.AddQuantity(BoosterType.Shuffle, reward.amount);
                    break;
                case ItemType.Booster3:
                    UserData.AddQuantity(BoosterType.AddSlot, reward.amount);
                    break;
                case ItemType.Booster4:
                    UserData.AddQuantity(BoosterType.RemoveColor, reward.amount);
                    break;
            }
        }
    }
}
