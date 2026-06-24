using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV.Advertising
{
    public class RewardedAd : BaseFullscreenAd
    {
        private Action pendingReward;
        private Action failReward;

        private bool rewardGranted;
        public IReadOnlyList<AdUnit> GetUnits()
        {
            return units;
        }

        public RewardedAd(MonoBehaviour runner, string highId, string mediumId, string lowId) : base(runner, highId, mediumId, lowId)
        {
        }

        public override void Init()
        {
            base.Init();

            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;

            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;

            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;

            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdDisplayFailedEvent;

            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;

            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;
        }

        public override void Dispose()
        {
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= OnRewardedAdLoadedEvent;

            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= OnRewardedAdLoadFailedEvent;

            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnRewardedAdHiddenEvent;

            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnRewardedAdDisplayFailedEvent;

            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnRewardedAdRevenuePaidEvent;

            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnRewardedAdReceivedRewardEvent;
        }

        public bool Show(Action rewardCallback, Action failCallback = null)
        {
            if (isShowing)
                return false;

            var unit = GetBestReadyAd();

            if (unit == null)
                return false;

            rewardGranted = false;

            pendingReward = rewardCallback;

            failReward = failCallback;

            isShowing = true;

            unit.MarkNotReady();

            MaxSdk.ShowRewardedAd(unit.AdUnitId);

            return true;
        }

        protected override void Load(AdUnit unit)
        {
            unit.MarkLoading();

            MaxSdk.LoadRewardedAd(
                unit.AdUnitId);
        }

        private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            OnLoadedInternal(adUnitId, adInfo);
        }

        private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            OnLoadFailedInternal(adUnitId, errorInfo);
        }

        private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (rewardGranted)
            {
                pendingReward?.Invoke();
            }
            else
            {
                failReward?.Invoke();
            }

            failReward = null;
            pendingReward = null;
            rewardGranted = false;

            OnHiddenInternal(adUnitId);
        }

        private void OnRewardedAdDisplayFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            failReward = null;
            pendingReward = null;
            rewardGranted = false;

            OnDisplayFailedInternal(adUnitId);
        }

        private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            OnRevenuePaidInternal(adUnitId, adInfo);
        }

        private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            rewardGranted = true;
        }
    }
}