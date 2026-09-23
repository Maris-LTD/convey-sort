using System.Collections.Generic;
using Games.Core.Economy;

namespace MNV
{
    public interface IChestRewardBubble
    {
        void Show(List<RewardData> rewards, UnityEngine.RectTransform sourceRect);
    }
}
