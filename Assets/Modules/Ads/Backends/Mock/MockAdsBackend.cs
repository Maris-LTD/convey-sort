using System;

namespace Games.Modules.Ads.Mock
{
    public class MockAdsBackend : IAdsBackend, IAdsEvents, IAdsPrivacy
    {
        public bool IsInitialized => true;
        public IAdsEvents Events => this;
        public IAdsPrivacy Privacy => this;
        public bool IsInterstitialReady => true;
        public bool IsRewardedReady => true;

        public bool IsGeographyKnown => false;
        public bool CanShowConsent => false;

        public event Action<AdEventInfo> Displayed;
        public event Action<AdEventInfo> Clicked;
        public event Action<AdEventInfo> Hidden;
        public event Action<AdFormatKind, AdDisplayError> DisplayFailed;
        public event Action<AdFormatKind> RewardEarned;
        public event Action<AdEventInfo> RevenuePaid;

        public void Initialize(Action<AdsInitResult> onDone)
        {
            onDone?.Invoke(new AdsInitResult(true, true, "Web", "Authorized"));
        }

        public bool ShowInterstitial(string placement, Action<bool> onClosed)
        {
            onClosed?.Invoke(true);
            return true;
        }

        public bool ShowRewarded(string placement, Action<bool> onClosed)
        {
            RewardEarned?.Invoke(AdFormatKind.Rewarded);
            onClosed?.Invoke(true);
            return true;
        }

        public void ShowBanner()
        {
        }

        public void HideBanner()
        {
        }

        public void ShowConsent(Action onCompleted)
        {
            onCompleted?.Invoke();
        }
    }
}
