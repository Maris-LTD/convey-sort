using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV.Advertising
{
    public class AdsManager : MonoBehaviour
    {
        private static AdsManager instance;
        public static AdsManager Instance => instance;

        private InterstitialAd interstitialAd;
        private RewardedAd rewardedAd;
        private BannerAd bannerAd;
        public event Action<string, MaxSdkBase.AdInfo> OnAdRevenuePaid;
        AdConfig adConfig;

        public bool IsInitialized { get; private set; }

        public bool IsInterstitialReady => interstitialAd != null && interstitialAd.IsReady;

        public bool IsRewardedReady => rewardedAd != null && rewardedAd.IsReady;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;

            adConfig = Resources.Load<AdConfig>("AdConfig");

            DontDestroyOnLoad(gameObject);
        }


        public void Init()
        {
            if (IsInitialized)
                return;

            if(adConfig == null)
            {
                Debug.LogError("[MNV Ads] AdConfig is null. Please assign an AdConfig asset before calling AdsManager.Init().");
                return;
            }

            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitializedEvent;
            MaxSdk.InitializeSdk();
        }

        protected void OnDestroy()
        {
            if (Instance == this)
            {
                interstitialAd.OnRevenuePaid -= OnAdRevenuePaid;
                rewardedAd.OnRevenuePaid -= OnAdRevenuePaid;

                interstitialAd?.Dispose();
                rewardedAd?.Dispose();

                MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitializedEvent;
            }
        }

        public List<(string adUnitId, bool isReady)> GetInterstitialDebug()
        {
            return interstitialAd.GetDebugUnits();
        }

        public List<(string adUnitId, bool isReady)> GetRewardedDebug()
        {
            return rewardedAd.GetDebugUnits();
        }

        private void OnSdkInitializedEvent(MaxSdkBase.SdkConfiguration sdkConfiguration)
        {
            IsInitialized = true;

            interstitialAd = new InterstitialAd(this, adConfig.interHigh, adConfig.interMedium, adConfig.interLow);
            interstitialAd.OnRevenuePaid += OnAdRevenuePaid;

            rewardedAd = new RewardedAd(this, adConfig.rewardHigh, adConfig.rewardMedium, adConfig.rewardLow);
            rewardedAd.OnRevenuePaid += OnAdRevenuePaid;

            bannerAd = new BannerAd(adConfig.banner);

            interstitialAd.Init();
            rewardedAd.Init();
            bannerAd.Init();
        }

        /// <summary>
        /// Displays a rewarded advertisement.
        /// </summary>
        /// <param name="rewardCallback">
        /// Callback invoked immediately when no rewarded ad is available,
        /// allowing the game to grant the reward or continue the flow without watching an ad.
        /// </param>
        /// <returns>
        /// True if a rewarded ad was successfully shown; otherwise, false.
        /// </returns>
        public bool ShowInterstitial(Action rewardCallback = null)
        {
            if (!IsInitialized)
                return false;

            return interstitialAd.Show(rewardCallback);
        }

        /// <summary>
        /// Attempts to display a rewarded advertisement.
        /// </summary>
        /// <remarks>
        /// Rewarded ads have the highest priority. If no rewarded ad is ready,
        /// the system will attempt to show an interstitial ad instead.
        /// </remarks>
        /// <param name="rewardCallback">
        /// Callback invoked when the reward condition is met.
        /// </param>
        /// <returns>
        /// True if an advertisement was successfully shown; otherwise, false.
        /// </returns>
        public bool ShowRewarded(Action rewardCallback)
        {
            if (!IsInitialized)
                return false;

            if (rewardedAd.IsReady)
            {
                return rewardedAd.Show(rewardCallback);
            }

            if (interstitialAd.IsReady)
            {
                return interstitialAd.Show(rewardCallback);
            }

            return false;
        }

        public void ShowBanner()
        {
            if (!IsInitialized)
                return;

            bannerAd.Show();
        }

        public void HideBanner()
        {
            if (!IsInitialized)
                return;

            bannerAd.Hide();
        }

        public IReadOnlyList<AdUnit> GetInterstitialUnits()
        {
            if (interstitialAd == null)
                return Array.Empty<AdUnit>();

            return interstitialAd.GetUnits();
        }

        public IReadOnlyList<AdUnit> GetRewardedUnits()
        {
            if (rewardedAd == null)
                return Array.Empty<AdUnit>();

            return rewardedAd.GetUnits();
        }
    }
}