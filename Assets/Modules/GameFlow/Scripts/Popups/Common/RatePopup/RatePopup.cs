using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_ANDROID && !UNITY_EDITOR
using Google.Play.Review;
using Google.Play.Common;
#endif

#if UNITY_IOS && !UNITY_EDITOR
using UnityEngine.iOS;
#endif

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/RatePopup")]
    public class RatePopup : PopupBase
    {
        [SerializeField] private Button btnLowRate;
        [SerializeField] private Button btnFiveStars;

        [Header("Thank You Popup")]
        [SerializeField, TextArea(2, 4)]
        private string lowRateMessage =
            "We'll make better in future updates.";

        [SerializeField, TextArea(2, 4)]
        private string fiveStarsMessage =
            "Thank you for your support!";
#if UNITY_IOS

        [Header("iOS")]
        [SerializeField] private string appStoreId = "6798567668";
#endif

        public override void Init()
        {
            if (btnLowRate != null)
                btnLowRate.onClick.AddListener(BtnLowRateOnClick);

            if (btnFiveStars != null)
                btnFiveStars.onClick.AddListener(BtnFiveStarsOnClick);
        }

        private void OnDestroy()
        {
            if (btnLowRate != null)
                btnLowRate.onClick.RemoveListener(BtnLowRateOnClick);

            if (btnFiveStars != null)
                btnFiveStars.onClick.RemoveListener(BtnFiveStarsOnClick);
        }

        private void BtnLowRateOnClick()
        {
            TrackClick();
            ShowThankYou(lowRateMessage);
            Hide();
        }

        private void BtnFiveStarsOnClick()
        {
            TrackClick();
            RequestReview();
            ShowThankYou(fiveStarsMessage);
            Hide();
        }

        private static void TrackClick()
        {
            GameFlowAnalytics.Click(
                GameFlowAnalytics.BtnRateUs);
        }

        private void ShowThankYou(string message)
        {
            PopupManager.Instance.Get<RateThanksPopup>().Setup(message);
            PopupManager.Instance.Show<RateThanksPopup>();
        }

        private void RequestReview()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            RequestReviewAndroid();
#elif UNITY_IOS && !UNITY_EDITOR
            if (!Device.RequestStoreReview())
                OpenStorePage();
#else
            OpenStorePage();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void RequestReviewAndroid()
        {
            ReviewManager reviewManager = new ReviewManager();

            PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> requestOperation =
                reviewManager.RequestReviewFlow();

            requestOperation.Completed += operation =>
            {
                if (operation.Error != ReviewErrorCode.NoError)
                {
                    OpenStorePage();
                    return;
                }

                PlayReviewInfo reviewInfo = operation.GetResult();

                PlayAsyncOperation<VoidResult, ReviewErrorCode> launchOperation =
                    reviewManager.LaunchReviewFlow(reviewInfo);

                launchOperation.Completed += launchResult =>
                {
                    if (launchResult.Error != ReviewErrorCode.NoError)
                    {
                        OpenStorePage();
                    }
                };
            };
        }
#endif

        private void OpenStorePage()
        {
#if UNITY_ANDROID
            Application.OpenURL("https://play.google.com/store/apps/details?id=" + Application.identifier);
#elif UNITY_IOS
            if (!string.IsNullOrEmpty(appStoreId))
                Application.OpenURL("itms-apps://apps.apple.com/app/id" + appStoreId + "?action=write-review");
#else
            Debug.Log("Unsupported platform for opening the app store.");
#endif
        }
    }
}
