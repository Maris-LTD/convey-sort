using Amobear.Core;

namespace Games.Modules.Ads.Amobear
{
    internal static class AmobearSdkAdapterFactory
    {
        public static MaxSdkAdapter Create(AmobearShowProbe probe)
        {
            return new MaxSdkAdapter
            {
                InitializeSdk = () => MaxSdk.InitializeSdk(),
                LoadInterstitial = MaxSdk.LoadInterstitial,
                LoadRewardedAd = MaxSdk.LoadRewardedAd,
                IsInterstitialReady = MaxSdk.IsInterstitialReady,
                IsRewardedAdReady = MaxSdk.IsRewardedAdReady,
                ShowInterstitial = adUnitId =>
                {
                    probe.MarkRequested();
                    MaxSdk.ShowInterstitial(adUnitId);
                },
                ShowRewardedAd = adUnitId =>
                {
                    probe.MarkRequested();
                    MaxSdk.ShowRewardedAd(adUnitId);
                },
                ShowBanner = MaxSdk.ShowBanner,
                HideBanner = MaxSdk.HideBanner,
                SetExtraParameter = MaxSdk.SetExtraParameter,
                SetInterstitialExtraParameter = MaxSdk.SetInterstitialExtraParameter,
                SetRewardedAdExtraParameter = MaxSdk.SetRewardedAdExtraParameter
            };
        }
    }
}
