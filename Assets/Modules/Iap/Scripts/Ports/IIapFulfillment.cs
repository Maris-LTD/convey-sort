using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.Iap
{
    public interface IIapFulfillment
    {
        void Grant(string productId, IReadOnlyList<RewardData> rewards, string receipt, IapGrantReason reason);
    }
}
