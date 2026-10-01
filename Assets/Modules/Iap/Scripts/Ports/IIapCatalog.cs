using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.Iap
{
    public interface IIapCatalog
    {
        int Version { get; }
        event Action Changed;
        IReadOnlyList<string> ProductIds { get; }
        bool TryGetPack(string productId, out IapPackInfo pack);
        IReadOnlyList<RewardData> GetRewards(string productId);
    }
}
