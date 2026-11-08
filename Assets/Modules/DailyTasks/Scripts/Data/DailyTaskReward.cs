using System;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.DailyTasks
{
    [Serializable]
    public class DailyTaskReward
    {
        public ItemType itemType;
        [Min(1)] public int amount = 1;
        public Sprite icon;
        public string rewardName;
    }
}
