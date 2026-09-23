using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Core.Ui
{
    [Serializable]
    public class RewardItemSizeConfig
    {
        public ItemSize itemSize;
        public Vector2 size;
        public float fontSize;
    }

    [CreateAssetMenu(fileName = nameof(RewardItemSizeData), menuName = "VcGame/Shared/" + nameof(RewardItemSizeData), order = 0)]
    public class RewardItemSizeData : ScriptableObject
    {
        [SerializeField] private List<RewardItemSizeConfig> configs;

        public RewardItemSizeConfig GetConfig(ItemSize itemSize)
        {
            return configs.Find(x => x.itemSize == itemSize);
        }
    }
}
