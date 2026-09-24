using System.Collections.Generic;
using UnityEngine;
using System;

namespace Games.Modules.Ads.Max
{
    public class InterstitialAd : BaseFullscreenAd
    {
        private Action pendingReward;
        private Action pendingFailure;
        private string showingAdUnitId;

        public IReadOnlyList<AdUnit> GetUnits()
        {
            return units;
        }
        public InterstitialAd(MonoBehaviour runner, string highId, string mediumId, string lowId) : base(runner, highId, mediumId, lowId)
        {
        }

        public override void Init()
        {
            base.Init();

            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;

            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;

            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;

            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialDisplayFailedEvent;

            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialRevenuePaidEvent;
        }

        public override void Dispose()
        {
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent -= OnInterstitialLoadedEvent;

            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent -= OnInterstitialLoadFailedEvent;

            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= OnInterstitialHiddenEvent;

            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= OnInterstitialDisplayFailedEvent;

            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnInterstitialRevenuePaidEvent;
        }

        public bool Show(Action rewardCallback = null, Action failCallback = null)
        {
            if (isShowing)
                return false;

            var unit = GetBestReadyAd();

            if (unit == null)
                return false;

            isShowing = true;

            unit.MarkNotReady();

            pendingReward = rewardCallback;
            pendingFailure = failCallback;
            showingAdUnitId = unit.AdUnitId;

            unit.MarkShowing();

            MaxSdk.ShowInterstitial(unit.AdUnitId);

            return true;
        }

        protected override void Load(AdUnit unit)
        {
            unit.MarkLoading();

            MaxSdk.LoadInterstitial(unit.AdUnitId);
        }

        private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            OnLoadedInternal(adUnitId, adInfo);
        }

        private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            OnLoadFailedInternal(adUnitId, errorInfo);
        }

        private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!isShowing || showingAdUnitId != adUnitId) return;
            Action callback = pendingReward;
            pendingReward = null;
            pendingFailure = null;
            showingAdUnitId = null;

            OnHiddenInternal(adUnitId);
            callback?.Invoke();
        }

        private void OnInterstitialDisplayFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (!isShowing || showingAdUnitId != adUnitId) return;
            Action callback = pendingFailure;
            pendingReward = null;
            pendingFailure = null;
            showingAdUnitId = null;
            OnDisplayFailedInternal(adUnitId);
            callback?.Invoke();
        }

        private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            OnRevenuePaidInternal(adUnitId, adInfo);
        }
    }
}
