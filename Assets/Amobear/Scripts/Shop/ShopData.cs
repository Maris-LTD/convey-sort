using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

namespace ColorAMBPuzzle
{
    [CreateAssetMenu(fileName = "ShopData", menuName = "ScriptableObjects/ShopData", order = 1)]
    public class ShopData : ScriptableObject
    {
        public List<ShopPack> listShopPack = new();
    }

    [Serializable]
    public class ShopPack
    {
        public string id;
        public string googleID;
        public string appleID;
        public string title;
        public ProductType type;
        public string description;
        public Sprite icon;
        public List<RewardDataGame> listReward;
    }

    [Serializable]
    public abstract class RewardData
    {
        public ItemType type;
        public int quantity;

        public abstract void Claim(ClaimRewardSource source);
    }

    public enum ItemType
    {
        GOLD = 0,
        INFINITY_LIVES = 1,
        BOOSTER_1 = 2,
        BOOSTER_2 = 3,
        BOOSTER_3 = 4,
        BOOSTER_4 = 5,
        REMOVE_INTER_ADS = 8,
        REMOVE_BANNER_ADS = 9,
        REMOVE_ADS = 10
    }

}
