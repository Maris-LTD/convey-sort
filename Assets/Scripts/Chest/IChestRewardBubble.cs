using System.Collections.Generic;

namespace MNV
{
    public interface IChestRewardBubble
    {
        void Show(List<RewardData> rewards, UnityEngine.RectTransform sourceRect);
    }
}
