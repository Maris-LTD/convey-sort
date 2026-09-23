using System;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class PurchaseRestorerAdapter : IPurchaseRestorer
    {
        public bool RestorePurchases(Action<bool> onFinished)
        {
            return IapEntitlementRestorer.RestoreNow(onFinished);
        }
    }
}
