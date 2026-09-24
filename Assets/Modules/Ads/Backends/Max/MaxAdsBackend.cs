using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.Ads.Max
{
    public class MaxAdsBackend : IAdsBackend, IDisposable
    {
        private readonly AdConfig _config;
        private readonly MaxAdsEvents _events = new();
        private readonly MaxAdsPrivacy _privacy = new();

        private MaxAdsHost _host;
        private InterstitialAd _interstitial;
        private RewardedAd _rewarded;
        private BannerAd _banner;
        private Action<AdsInitResult> _pendingInit;
        private AdsInitResult _initResult;
        private bool _initializing;

        public MaxAdsBackend(AdConfig config)
        {
            _config = config;
        }

        public IAdsEvents Events => _events;
        public IAdsPrivacy Privacy => _privacy;
        public bool IsInitialized { get; private set; }
        public bool IsInterstitialReady => _interstitial != null && _interstitial.IsReady;
        public bool IsRewardedReady => _rewarded != null && _rewarded.IsReady;

        public IReadOnlyList<AdUnit> InterstitialUnits =>
            _interstitial != null ? _interstitial.GetUnits() : Array.Empty<AdUnit>();

        public IReadOnlyList<AdUnit> RewardedUnits =>
            _rewarded != null ? _rewarded.GetUnits() : Array.Empty<AdUnit>();

        public void Initialize(Action<AdsInitResult> onDone)
        {
            if (IsInitialized)
            {
                onDone?.Invoke(_initResult);
                return;
            }

            if (_config == null)
            {
                Debug.LogError("[MNV Ads] AdConfig is null. Please assign an AdConfig asset before calling MaxAdsBackend.Initialize().");
                onDone?.Invoke(AdsInitResult.Failed);
                return;
            }

            _pendingInit += onDone;

            if (_initializing)
                return;

            _initializing = true;
            _host = MaxAdsHost.Create(this);
            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitialized;
            MaxSdk.InitializeSdk();
        }

        public bool ShowInterstitial(string placement, Action<bool> onClosed)
        {
            if (!IsInitialized)
                return false;

            return _interstitial.Show(() => onClosed?.Invoke(true), () => onClosed?.Invoke(false));
        }

        public bool ShowRewarded(string placement, Action<bool> onClosed)
        {
            if (!IsInitialized)
                return false;

            if (_rewarded.IsReady)
                return _rewarded.Show(() => onClosed?.Invoke(true), () => onClosed?.Invoke(false));

            if (_interstitial.IsReady)
                return _interstitial.Show(() => onClosed?.Invoke(true), () => onClosed?.Invoke(false));

            return false;
        }

        public void ShowBanner()
        {
            if (IsInitialized)
                _banner.Show();
        }

        public void HideBanner()
        {
            if (IsInitialized)
                _banner.Hide();
        }

        public void Dispose()
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;
            _interstitial?.Dispose();
            _rewarded?.Dispose();
            _events.Dispose();
        }

        private void OnSdkInitialized(MaxSdkBase.SdkConfiguration sdkConfiguration)
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;

            IsInitialized = true;
            _initializing = false;
            CreateAds();

            _initResult = MaxAdInfoMapper.ToInitResult(sdkConfiguration);
            var callbacks = _pendingInit;
            _pendingInit = null;
            callbacks?.Invoke(_initResult);
        }

        private void CreateAds()
        {
#if UNITY_IOS
            string bannerId = _config.bannerIos;
            string interHighId = _config.interHighIos;
            string interMediumId = _config.interMediumIos;
            string interLowId = _config.interLowIos;
            string rewardHighId = _config.rewardHighIos;
            string rewardMediumId = _config.rewardMediumIos;
            string rewardLowId = _config.rewardLowIos;
#else
            string bannerId = _config.banner;
            string interHighId = _config.interHigh;
            string interMediumId = _config.interMedium;
            string interLowId = _config.interLow;
            string rewardHighId = _config.rewardHigh;
            string rewardMediumId = _config.rewardMedium;
            string rewardLowId = _config.rewardLow;
#endif

            _interstitial = new InterstitialAd(_host, interHighId, interMediumId, interLowId);
            _rewarded = new RewardedAd(_host, rewardHighId, rewardMediumId, rewardLowId);
            _banner = new BannerAd(bannerId);

            _interstitial.Init();
            _rewarded.Init();
            _banner.Init();
        }
    }
}
