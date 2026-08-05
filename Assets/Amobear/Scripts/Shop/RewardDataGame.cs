using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Amobear.Core;

namespace ColorAMBPuzzle
{
    [Serializable]
    public class RewardDataGame : RewardData
    {
        public RewardDataGame()
        {
        }

        public RewardDataGame(ItemType type, int quantity)
        {
            this.type = type;
            this.quantity = quantity;
        }

        public override void Claim(ClaimRewardSource claimSource = ClaimRewardSource.None)
        {
            switch (type)
            {
                case ItemType.GOLD:
                    GoldSourceType goldSourceType = GoldSourceType.none;
                    if (claimSource == ClaimRewardSource.Shop)
                    {
                        goldSourceType = GoldSourceType.iap;
                    }
                    else if (claimSource == ClaimRewardSource.VideoBar)
                    {
                        goldSourceType = GoldSourceType.ads_bar;
                    }
                    else if (claimSource == ClaimRewardSource.BattlePass)
                    {
                        goldSourceType = GoldSourceType.battle_pass;
                    }
                    break;

                case ItemType.INFINITY_LIVES:
                    HeartSourceType heartSourceType = HeartSourceType.none;
                    if (claimSource == ClaimRewardSource.Shop)
                    {
                        heartSourceType = HeartSourceType.iap;
                    }
                    else if (claimSource == ClaimRewardSource.VideoBar)
                    {
                        heartSourceType = HeartSourceType.ads_bar;
                    }
                    else if (claimSource == ClaimRewardSource.BattlePass)
                    {
                        heartSourceType = HeartSourceType.battle_pass;
                    }
                    break;
                case ItemType.BOOSTER_4:
                    break;
                case ItemType.BOOSTER_2:
                    break;
                case ItemType.BOOSTER_1:
                    break;
                case ItemType.BOOSTER_3:
                    break;
            }
        }
    }
}
public enum ClaimRewardSource
{
    None = -1,
    Shop = 0,
    BattlePass = 1,
    VideoBar = 2
}