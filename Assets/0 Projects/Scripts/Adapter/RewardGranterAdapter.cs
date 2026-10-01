using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class RewardGranterAdapter : IRewardGranter
    {
        [Inject] private readonly IGameCoinData _coinData;

        public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
        {
            RewardGranter.GrantAll(rewards, source, addToCache);

            if (!addToCache)
                _coinData?.NotifyResourcesChanged();
        }
    }
}
