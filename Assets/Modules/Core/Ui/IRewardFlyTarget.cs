using UnityEngine;

namespace Games.Core.Ui
{
    public interface IRewardFlyTarget
    {
        RectTransform Rect { get; }
        void NotifyArrived();
    }
}
