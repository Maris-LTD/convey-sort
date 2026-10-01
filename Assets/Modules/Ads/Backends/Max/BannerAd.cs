using UnityEngine;
namespace Games.Modules.Ads.Max
{
    public class BannerAd
    {
        private readonly string adUnitId;

        private bool isInitialized;

        public BannerAd(
            string adUnitId)
        {
            this.adUnitId = adUnitId;
        }

        public void Init()
        {
            if (isInitialized)
                return;

            if (adUnitId.Equals(""))
                return;

            MaxSdk.CreateBanner(adUnitId, MaxSdkBase.BannerPosition.BottomCenter);

            MaxSdk.HideBanner(adUnitId);

            isInitialized = true;
        }

        public void Show()
        {
            if (!isInitialized)
                return;

            MaxSdk.ShowBanner(adUnitId);
        }

        public void Hide()
        {
            if (!isInitialized)
                return;

            MaxSdk.HideBanner(adUnitId);
        }

        public void Destroy()
        {
            if (!isInitialized)
                return;

            MaxSdk.DestroyBanner(adUnitId);

            isInitialized = false;
        }
    }
}