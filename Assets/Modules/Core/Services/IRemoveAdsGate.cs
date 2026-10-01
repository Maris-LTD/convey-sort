using System;

namespace Games.Core.Services
{
    public interface IRemoveAdsGate
    {
        bool TryPresent(string offerId, Action onClosed);
    }
}
