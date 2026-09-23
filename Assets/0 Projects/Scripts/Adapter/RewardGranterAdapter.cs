using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class RewardGranterAdapter : IRewardGranter
    {
        public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
        {
            RewardGranter.GrantAll(rewards, source, addToCache);

            if (!addToCache)
                UserData.CallALlEvent();
        }
    }
}
