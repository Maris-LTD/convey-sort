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
                if (interstitialAd != null)
                    interstitialAd.OnRevenuePaid -= RaiseAdRevenuePaid;

                if (rewardedAd != null)
                    rewardedAd.OnRevenuePaid -= RaiseAdRevenuePaid;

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

            
#if UNITY_ANDROID
            string bannerId = adConfig.banner;
            string interHighId = adConfig.interHigh;
            string interMediumId = adConfig.interMedium;
            string interLowId = adConfig.interLow;
            string rewardHighId = adConfig.rewardHigh;
            string rewardMediumId = adConfig.rewardMedium;
            string rewardLowId = adConfig.rewardLow;
#elif UNITY_IOS
            string bannerId = adConfig.bannerIos;
            string interHighId = adConfig.interHighIos;
            string interMediumId = adConfig.interMediumIos;
            string interLowId = adConfig.interLowIos;
            string rewardHighId = adConfig.rewardHighIos;
            string rewardMediumId = adConfig.rewardMediumIos;
            string rewardLowId = adConfig.rewardLowIos;
#else
            string bannerId = adConfig.banner;
            string interHighId = adConfig.interHigh;
            string interMediumId = adConfig.interMedium;
            string interLowId = adConfig.interLow;
            string rewardHighId = adConfig.rewardHigh;
            string rewardMediumId = adConfig.rewardMedium;
            string rewardLowId = adConfig.rewardLow;
#endif
            
            
            interstitialAd = new InterstitialAd(this, interHighId, interMediumId, interLowId);
            interstitialAd.OnRevenuePaid += RaiseAdRevenuePaid;

            rewardedAd = new RewardedAd(this, rewardHighId, rewardMediumId, rewardLowId);
            rewardedAd.OnRevenuePaid += RaiseAdRevenuePaid;

            bannerAd = new BannerAd(bannerId);

            interstitialAd.Init();
            rewardedAd.Init();
            bannerAd.Init();
        }

        // Không gán thẳng `OnRevenuePaid += OnAdRevenuePaid`: trong class, tên event trả về delegate
        // đang giữ (null lúc này) chứ không phải chính event -> subscriber đăng ký sau không nhận gì.
        private void RaiseAdRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            OnAdRevenuePaid?.Invoke(adUnitId, adInfo);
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
        public bool ShowInterstitial(Action rewardCallback = null, Action failCallback = null)
        {
            if (!IsInitialized)
                return false;

            return interstitialAd.Show(rewardCallback, failCallback);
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
        public bool ShowRewarded(Action rewardCallback, Action failCallback = null)
        {
            if (!IsInitialized)
                return false;

            if (rewardedAd.IsReady)
            {
                return rewardedAd.Show(rewardCallback, failCallback);
            }

            if (interstitialAd.IsReady)
            {
                return interstitialAd.Show(rewardCallback, failCallback);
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