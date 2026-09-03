using MNV;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_ANDROID && !UNITY_EDITOR
using Google.Play.Review;
using Google.Play.Common;
#endif

#if UNITY_IOS && !UNITY_EDITOR
using UnityEngine.iOS;
#endif

[PopupPath("UI/Popups/RatePopup")]
public class RatePopup : PopupBase
{
    [SerializeField] private Button btnLowRate;
    [SerializeField] private Button btnFiveStars;

    [Header("Thank You Popup")]
    [SerializeField] private string thankYouTitle = "Thank You!";

    [SerializeField, TextArea(2, 4)]
    private string lowRateMessage =
        "Thank you for your feedback!\r\n\nWe'll use it to make the game even better in future updates.";

    [SerializeField, TextArea(2, 4)]
    private string fiveStarsMessage =
        "Thank you for your support!\r\n\nIt means a lot to us and helps the game keep growing.";
#if UNITY_IOS
    [SerializeField] private string appStoreId = "YOUR_APP_ID";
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
        BallSort.Analytics.GameScreenAnalytics.Click(
            VCGames.LiveOps.Analytics.Game.ElementId.BtnRateUs);
    }

    private void ShowThankYou(string message)
    {
        PopupManager.Instance.Show<NotifyPopup>().Setup(thankYouTitle, message);
    }

    private void RequestReview()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        RequestReviewAndroid();
#elif UNITY_IOS && !UNITY_EDITOR
        Device.RequestStoreReview();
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
        Application.OpenURL("itms-apps://itunes.apple.com/app/id" + appStoreId);
#else
        Debug.Log("Unsupported platform for opening the app store.");
#endif
    }
}
