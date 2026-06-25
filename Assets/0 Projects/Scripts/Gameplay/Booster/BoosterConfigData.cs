using System;
using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    [Serializable]
    public class BoosterConfig
    {
        public BoosterType boosterType;
        public Sprite lockedIconSprite;
        public Sprite unlockedIconSprite;
        public Sprite bgLockSprite;
        public Sprite bgUnlockedSprite;
    }
    
    [CreateAssetMenu(fileName =  nameof(BoosterConfigData), menuName = "VcGame/Shared/" + nameof(BoosterConfigData), order = 0)]
    public class BoosterConfigData : ScriptableObject
    {
        public List<BoosterConfig> configs;

        public BoosterConfig GetConfig(BoosterType boosterType)
        {
            return configs.Find(x => x.boosterType == boosterType);
        }
    }
}