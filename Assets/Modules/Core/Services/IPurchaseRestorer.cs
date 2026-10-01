using System;

namespace Games.Core.Services
{
    public interface IPurchaseRestorer
    {
        bool RestorePurchases(Action<bool> onFinished);
    }
}
