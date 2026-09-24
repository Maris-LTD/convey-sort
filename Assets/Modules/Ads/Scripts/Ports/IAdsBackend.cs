using System;

namespace Games.Modules.Ads
{
    public interface IAdsBackend : IAdsInitializer
    {
        IAdsEvents Events { get; }
        IAdsPrivacy Privacy { get; }
        bool IsInterstitialReady { get; }
        bool IsRewardedReady { get; }

        bool ShowInterstitial(string placement, Action<bool> onClosed);
        bool ShowRewarded(string placement, Action<bool> onClosed);
        void ShowBanner();
        void HideBanner();
    }
}
