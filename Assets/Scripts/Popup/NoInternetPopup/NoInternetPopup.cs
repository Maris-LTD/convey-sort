using BallSort.OutGame;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/NoInternetPopup")]
    public class NoInternetPopup : PopupBase
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private string blockedMessage = "Connect your internet first!";

        public override void Init()
        {
            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinueClicked);
        }

        private void OnContinueClicked()
        {
            if (InternetStatus.ShouldBlock)
            {
                if (!ToastManager.IsNullUnchecked)
                    ToastManager.Instance.Show(blockedMessage);

                return;
            }

            Hide();
        }
    }
}
