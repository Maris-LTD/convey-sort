using System;
using Amobear.Core;
using Games.Modules.Ads.Max;
using UnityEngine;

namespace Games.Modules.Ads.Amobear
{
    public class AmobearAdsBackend : IAdsBackend, IDisposable
    {
        private readonly AmobearAdIdResolver _adIds;
        private readonly MaxAdsEvents _events = new();
        private readonly MaxAdsPrivacy _privacy = new();
        private readonly AmobearShowProbe _probe = new();

        private AmobearAdsHost _host;
        private Action<AdsInitResult> _pendingInit;
        private AdsInitResult _initResult;
        private bool _initializing;

        private Action<bool> _pendingClose;
        private int _showId;
        private bool _requesting;
        private bool _completedDuringRequest;
        private bool _simulated;

        public AmobearAdsBackend(IAmobearAdPlacements placements)
        {
            _adIds = new AmobearAdIdResolver(placements);
        }

        public IAdsEvents Events => _events;
        public IAdsPrivacy Privacy => _privacy;
        public bool IsInitialized { get; private set; }

        public bool IsInterstitialReady => IsInitialized && _host.Manager.IsInterReady();

        public bool IsRewardedReady =>
            IsInitialized && (Application.isEditor || IsAnyRewardedLoaded() || _host.Manager.IsInterReady());

        public void Initialize(Action<AdsInitResult> onDone)
        {
            if (IsInitialized)
            {
                onDone?.Invoke(_initResult);
                return;
            }

            if (!AmobearLicense.IsLicensed)
            {
                onDone?.Invoke(AdsInitResult.Failed);
                return;
            }

            _pendingInit += onDone;
            if (_initializing)
                return;

            _initializing = true;
            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitialized;
            Server.Get<OnShowAdSimulationPopup>().AddListener(OnSimulation);
            _events.Hidden += OnHidden;
            _events.DisplayFailed += OnDisplayFailed;
            _host = AmobearAdsHost.Create(this, AmobearSdkAdapterFactory.Create(_probe));
        }

        public bool ShowInterstitial(string placement, Action<bool> onClosed)
        {
            if (!CanStartShow() || !_adIds.TryResolveInter(placement, out var adId))
                return false;

            BeginShow(onClosed);
            try
            {
                _host.Manager.ShowInterstitialAd(adId, OnDllCompleted);
            }
            catch (Exception)
            {
                AbortShow();
                return false;
            }

            return EndShowRequest();
        }

        public bool ShowRewarded(string placement, Action<bool> onClosed)
        {
            if (!CanStartShow() || !_adIds.TryResolveReward(placement, out var context))
                return false;

            BeginShow(onClosed);
            try
            {
                _host.Manager.ShowRewardedAd(context, OnDllCompleted);
            }
            catch (Exception)
            {
                AbortShow();
                return false;
            }

            return EndShowRequest();
        }

        public void ShowBanner()
        {
            if (IsInitialized)
                _host.Manager.ShowBanner(Constant.MaxKeys.bannerID);
        }

        public void HideBanner()
        {
            if (IsInitialized)
                _host.Manager.HideBanner(Constant.MaxKeys.bannerID);
        }

        public void Dispose()
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;
            Server.Get<OnShowAdSimulationPopup>().RemoveListener(OnSimulation);
            _events.Hidden -= OnHidden;
            _events.DisplayFailed -= OnDisplayFailed;
            _events.Dispose();
        }

        private void OnSdkInitialized(MaxSdkBase.SdkConfiguration sdkConfiguration)
        {
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;

            IsInitialized = true;
            _initializing = false;
            _initResult = MaxAdInfoMapper.ToInitResult(sdkConfiguration);

            var callbacks = _pendingInit;
            _pendingInit = null;
            callbacks?.Invoke(_initResult);
        }

        private bool CanStartShow() => IsInitialized && _pendingClose == null;

        private void BeginShow(Action<bool> onClosed)
        {
            _showId++;
            _pendingClose = onClosed;
            _requesting = true;
            _completedDuringRequest = false;
            _simulated = false;
            _probe.Reset();
        }

        private bool EndShowRequest()
        {
            _requesting = false;

            if (_completedDuringRequest)
            {
                ScheduleFinish(true);
                return true;
            }

            if (_probe.Requested || _simulated)
                return true;

            _pendingClose = null;
            return false;
        }

        private void AbortShow()
        {
            _requesting = false;
            _pendingClose = null;
        }

        private void OnDllCompleted()
        {
            if (_requesting)
            {
                _completedDuringRequest = true;
                return;
            }

            Finish(_showId, true);
        }

        private void OnSimulation(Action proceed)
        {
            if (_pendingClose == null)
            {
                proceed?.Invoke();
                return;
            }

            _simulated = true;
            _host.RunLater(proceed);
        }

        private void OnHidden(AdEventInfo info)
        {
            if (_pendingClose != null)
                ScheduleFinish(false);
        }

        private void OnDisplayFailed(AdFormatKind format, AdDisplayError error)
        {
            if (_pendingClose != null)
                ScheduleFinish(false);
        }

        private void ScheduleFinish(bool completed)
        {
            int showId = _showId;
            _host.RunLater(() => Finish(showId, completed));
        }

        private void Finish(int showId, bool completed)
        {
            if (showId != _showId || _pendingClose == null)
                return;

            var onClosed = _pendingClose;
            _pendingClose = null;
            onClosed.Invoke(completed);
        }

        private static bool IsAnyRewardedLoaded()
        {
            return MaxSdk.IsRewardedAdReady(Constant.MaxKeys.rewardedID)
                   || MaxSdk.IsRewardedAdReady(Constant.MaxKeys.rewardedID_Medium)
                   || MaxSdk.IsRewardedAdReady(Constant.MaxKeys.rewardedID_High);
        }
    }
}
