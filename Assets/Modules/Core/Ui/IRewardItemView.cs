using Games.Core.Economy;
using UnityEngine;

namespace Games.Core.Ui
{
    public interface IRewardItemView
    {
        RectTransform Rect { get; }
        void Bind(RewardData reward, RewardItemSize size);
    }
}
