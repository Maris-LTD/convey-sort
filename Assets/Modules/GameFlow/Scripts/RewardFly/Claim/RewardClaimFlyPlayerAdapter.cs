using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class RewardClaimFlyPlayerAdapter : IRewardClaimFlyPlayer
    {
        public void Reserve()
        {
            RewardClaimFlyRunner.Reserve();
        }

        public void Play(IReadOnlyList<RewardData> rewards, IReadOnlyList<RectTransform> sources, IRewardIconProvider icons)
        {
            List<RewardFlySource> flySources = null;
            if (sources != null && sources.Count > 0)
            {
                flySources = new List<RewardFlySource>(sources.Count);
                for (int i = 0; i < sources.Count; i++)
                {
                    RectTransform rect = sources[i];
                    flySources.Add(rect != null ? RewardFlySource.Capture(rect) : default);
                }
            }

            RewardClaimFlyRunner.Play(rewards, flySources, icons);
        }
    }
}
