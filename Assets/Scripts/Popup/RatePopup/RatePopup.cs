using MNV;
using UnityEngine;
using UnityEngine.Purchasing;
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
    [SerializeField] private StarObj[] stars;
    [SerializeField] private Button btnRate;
#if UNITY_IOS
    [SerializeField] private string appStoreId = "YOUR_APP_ID";
#endif
    int numStar;

    private void Start()
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].popup = this;
            stars[i].Init();
        }

        btnRate.onClick.AddListener(BtnRateOnClick);
        OnStarClick(4);
    }

    public void OnStarClick(int starId)
    {
        numStar = starId;
        for (int i = 0; i < stars.Length; i++)
        {
            if (i < starId)
            {
                stars[i].StarAnim = StarObj.StarState.None;
            }
            else if (i == starId)
            {
                stars[i].StarAnim = StarObj.StarState.Blinking;
            }
            else
            {
                stars[i].StarAnim = StarObj.StarState.Hide;
            }
        }
    }

    private void BtnRateOnClick()
    {
        BallSort.Analytics.GameScreenAnalytics.Click(
            VCGames.LiveOps.Analytics.Game.ElementId.BtnRateUs);
        if (numStar >= 4)
        {
            RequestReview();
        }
        else
        {
            PopupManager.Instance.Show<NotifyPopup>().Setup("Thank You!", "Thank you for your feedback!\r\n\nWe'll use it to make the game even better in future updates.");
        }
        Hide();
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
