using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.Chest
{
    public interface IChestRewardBubble
    {
        void Show(List<RewardData> rewards, UnityEngine.RectTransform sourceRect);
    }
}
