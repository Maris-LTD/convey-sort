using System.Collections.Generic;
using UnityEngine;
using System;

namespace MNV.Advertising
{
    public class InterstitialAd : BaseFullscreenAd
    {
        private Action pendingReward;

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

        public bool Show(Action rewardCallback = null)
        {
            if (isShowing)
                return false;

            var unit = GetBestReadyAd();

            if (unit == null)
                return false;

            isShowing = true;

            unit.MarkNotReady();

            pendingReward = rewardCallback;

            MaxSdk.ShowInterstitial(unit.AdUnitId);

            unit.MarkShowing();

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
            pendingReward = null;

            OnLoadFailedInternal(adUnitId, errorInfo);
        }

        private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            pendingReward?.Invoke();

            pendingReward = null;

            OnHiddenInternal(adUnitId);
        }

        private void OnInterstitialDisplayFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            OnDisplayFailedInternal(adUnitId);
        }

        private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            OnRevenuePaidInternal(adUnitId, adInfo);
        }
    }
}