using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Core.Services
{
    public interface IRewardGranter
    {
        void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false);
    }
}
