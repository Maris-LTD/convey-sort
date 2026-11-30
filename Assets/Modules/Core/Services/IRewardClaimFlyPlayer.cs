using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Core.Services
{
    public interface IRewardClaimFlyPlayer
    {
        void Reserve();
        void Play(IReadOnlyList<RewardData> rewards, IReadOnlyList<RectTransform> sources, IRewardIconProvider icons);
    }
}
