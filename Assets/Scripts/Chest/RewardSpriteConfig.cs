using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace MNV
{
    [CreateAssetMenu(fileName = "RewardSpriteConfig", menuName = "Config/RewardSpriteConfig")]
    public class RewardSpriteConfig : ScriptableObject
    {
        [SerializeField] private List<Sprite> sprites;

        public Sprite GetSprite(ItemType itemType)
        {
            int index = (int)itemType;
            if (sprites != null && index >= 0 && index < sprites.Count)
                return sprites[index];
            return null;
        }

        public Sprite GetSpriteByIndex(int index)
        {
            if (sprites != null && index >= 0 && index < sprites.Count)
                return sprites[index];
            return null;
        }
    }
}
