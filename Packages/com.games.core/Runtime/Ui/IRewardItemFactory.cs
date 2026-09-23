using UnityEngine;

namespace Games.Core.Ui
{
    public interface IRewardItemFactory
    {
        IRewardItemView Create(Transform parent, string style = RewardItemStyle.Default);
    }
}
