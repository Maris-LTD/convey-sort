using System;
using Games.Core.Economy;
using Games.Core.Ui;
using MNV;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BallSort
{
    [Serializable]
    public class RewardItemFactory : IRewardItemFactory, IRewardIconProvider
    {
        [SerializeField] private RewardItemUI defaultPrefab;
        [SerializeField] private RewardItemUI compactPrefab;
        [SerializeField] private RewardSpriteConfig sprites;

        public IRewardItemView Create(Transform parent, string style = RewardItemStyle.Default)
        {
            RewardItemUI prefab = style == RewardItemStyle.Compact && compactPrefab != null ? compactPrefab : defaultPrefab;
            RewardItemUI item = Object.Instantiate(prefab, parent);
            item.UseSprites(sprites);
            return item;
        }

        public Sprite GetIcon(ItemType itemType) => sprites != null ? sprites.GetSprite(itemType) : null;
    }
}
