using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public struct RewardClaimStep
    {
        public string RewardId;
        public RewardTargetId TargetId;
        public int Amount;
        public Sprite Icon;
        public bool Present;
        public RewardFlySource From;
        public string AmountText;
        public bool StartAtSourceSize;
        public float Delay;
    }

    public class RewardClaimPlan
    {
        // Nhiều booster bay cùng lúc vào nút Play sẽ chồng lên nhau → rải lệch nhau.
        private const float BoosterStagger = 0.15f;

        public readonly List<RewardClaimStep> Coin = new();

        /// <summary>Booster và life bay cùng lúc.</summary>
        public readonly List<RewardClaimStep> Items = new();

        public bool IsEmpty => Coin.Count == 0 && Items.Count == 0;

        /// <param name="sources">Vị trí icon tương ứng trong RewardPopup (index khớp rewards) để item bay
        /// ra đúng từ chỗ nó vừa hiện. Thiếu thì service tự lùi về centerFallback.</param>
        public static RewardClaimPlan Build(IReadOnlyList<RewardData> rewards, IReadOnlyList<RewardFlySource> sources,
            RewardSpriteConfig icons, int cachedCoin)
        {
            var plan = new RewardClaimPlan();

            int coinAmount = 0;
            int lifeMinutes = 0;
            RewardFlySource coinSource = default;
            RewardFlySource lifeSource = default;
            bool hasLife = false;
            int boosterIndex = 0;

            for (int i = 0; i < rewards.Count; i++)
            {
                RewardData reward = rewards[i];
                if (reward.amount <= 0)
                    continue;

                RewardFlySource source = GetSource(sources, i);

                switch (reward.itemType)
                {
                    case ItemType.Coin:
                        coinAmount += reward.amount;
                        if (!coinSource.HasValue)
                            coinSource = source;
                        break;
                    case ItemType.Live:
                        hasLife = true;
                        lifeMinutes += reward.amount;
                        if (!lifeSource.HasValue)
                            lifeSource = source;
                        break;
                    case ItemType.Booster1:
                    case ItemType.Booster2:
                    case ItemType.Booster3:
                    case ItemType.Booster4:
                        plan.Items.Add(new RewardClaimStep
                        {
                            RewardId = RewardIds.Booster,
                            TargetId = RewardTargetId.PlayButton,
                            Amount = reward.amount,
                            Icon = GetIcon(icons, reward.itemType),
                            Present = true,
                            From = source,
                            StartAtSourceSize = true,
                            Delay = boosterIndex * BoosterStagger
                        });
                        boosterIndex++;
                        break;
                }
            }

            // Coin thưởng có thể đã nằm trong display cache (AddCoin addToCache) — bay hết cache để
            // HomePage.PlayCoinFly không diễn lại lần hai cho cùng số coin đó.
            if (coinAmount > 0)
            {
                plan.Coin.Add(new RewardClaimStep
                {
                    RewardId = RewardIds.Coin,
                    TargetId = RewardTargetId.CoinBar,
                    Amount = Mathf.Max(coinAmount, cachedCoin),
                    // Coin bung ra từ giữa màn (chỉ giữ size icon trong popup), không theo vị trí icon.
                    From = RewardFlySource.AtLocal(Vector2.zero, coinSource.Size)
                });
            }

            // amount của ItemType.Live là SỐ PHÚT unlimited life, không phải số tim → 1 icon,
            // text hiện dạng thời gian y như thanh life.
            if (hasLife)
            {
                plan.Items.Add(new RewardClaimStep
                {
                    RewardId = RewardIds.Live,
                    TargetId = RewardTargetId.LifeBar,
                    Amount = 1,
                    Icon = GetIcon(icons, ItemType.Live),
                    Present = true,
                    // Life bay ra từ x = 0, giữ nguyên y của icon trong popup.
                    From = lifeSource.WithZeroLocalX(),
                    AmountText = LifeTimeText.FromMinutes(lifeMinutes),
                    StartAtSourceSize = true
                });
            }

            return plan;
        }

        private static Sprite GetIcon(RewardSpriteConfig icons, ItemType itemType)
        {
            return icons != null ? icons.GetSprite(itemType) : null;
        }

        private static RewardFlySource GetSource(IReadOnlyList<RewardFlySource> sources, int index)
        {
            return sources != null && index < sources.Count ? sources[index] : default;
        }
    }
}
