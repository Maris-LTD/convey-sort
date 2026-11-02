using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/RatePopup")]
    public class RatePopup : PopupBase
    {
        [SerializeField] private Button btnLowRate;
        [SerializeField] private Button btnFiveStars;

        [Header("Thank You Popup")]
        [SerializeField, TextArea(2, 4)]
        private string lowRateMessage = "We'll make better in future updates.";

        [SerializeField, TextArea(2, 4)]
        private string fiveStarsMessage = "Thank you for your support!";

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
            ShowThankYou(fiveStarsMessage);
            Hide();
        }

        private static void TrackClick()
        {
            GameFlowAnalytics.Click(GameFlowAnalytics.BtnRateUs);
        }

        private void ShowThankYou(string message)
        {
            PopupManager.Instance.Get<RateThanksPopup>().Setup(message);
            PopupManager.Instance.Show<RateThanksPopup>();
        }
    }
}
