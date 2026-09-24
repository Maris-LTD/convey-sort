using System;

namespace Games.Modules.Ads
{
    public interface IAdsInitializer
    {
        bool IsInitialized { get; }
        void Initialize(Action<AdsInitResult> onDone);
    }
}
