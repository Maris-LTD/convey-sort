using System;

namespace Games.Modules.Ads.Max
{
    public class MaxAdsEvents : IAdsEvents, IDisposable
    {
        public event Action<AdEventInfo> Displayed;
        public event Action<AdEventInfo> Clicked;
        public event Action<AdEventInfo> Hidden;
        public event Action<AdFormatKind, AdDisplayError> DisplayFailed;
        public event Action<AdFormatKind> RewardEarned;
        public event Action<AdEventInfo> RevenuePaid;

        public MaxAdsEvents()
        {
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterClicked;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterHidden;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterDisplayFailed;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterRevenue;

            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardClicked;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardHidden;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardReceived;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardRevenue;

            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerRevenue;
        }

        public void Dispose()
        {
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= OnInterDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= OnInterClicked;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= OnInterHidden;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= OnInterDisplayFailed;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnInterRevenue;

            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnRewardDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= OnRewardClicked;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnRewardHidden;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnRewardDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnRewardReceived;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnRewardRevenue;

            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= OnBannerRevenue;
        }

        private void OnInterDisplayed(string adUnitId, MaxSdkBase.AdInfo info) =>
            Displayed?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Interstitial, info));

        private void OnInterClicked(string adUnitId, MaxSdkBase.AdInfo info) =>
            Clicked?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Interstitial, info));

        private void OnInterHidden(string adUnitId, MaxSdkBase.AdInfo info) =>
            Hidden?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Interstitial, info));

        private void OnInterDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo info) =>
            DisplayFailed?.Invoke(AdFormatKind.Interstitial, MaxAdInfoMapper.ToDisplayError(error));

        private void OnInterRevenue(string adUnitId, MaxSdkBase.AdInfo info) =>
            RevenuePaid?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Interstitial, info));

        private void OnRewardDisplayed(string adUnitId, MaxSdkBase.AdInfo info) =>
            Displayed?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Rewarded, info));

        private void OnRewardClicked(string adUnitId, MaxSdkBase.AdInfo info) =>
            Clicked?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Rewarded, info));

        private void OnRewardHidden(string adUnitId, MaxSdkBase.AdInfo info) =>
            Hidden?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Rewarded, info));

        private void OnRewardDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo info) =>
            DisplayFailed?.Invoke(AdFormatKind.Rewarded, MaxAdInfoMapper.ToDisplayError(error));

        private void OnRewardReceived(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo info) =>
            RewardEarned?.Invoke(AdFormatKind.Rewarded);

        private void OnRewardRevenue(string adUnitId, MaxSdkBase.AdInfo info) =>
            RevenuePaid?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Rewarded, info));

        private void OnBannerRevenue(string adUnitId, MaxSdkBase.AdInfo info) =>
            RevenuePaid?.Invoke(MaxAdInfoMapper.ToEventInfo(AdFormatKind.Banner, info));
    }
}
