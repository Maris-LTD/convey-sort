using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Services;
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

        [Inject] private readonly IGameToast _toast;

        public override void Init()
        {
            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinueClicked);
        }

        private void OnContinueClicked()
        {
            if (InternetStatus.ShouldBlock)
            {
                _toast?.Show(blockedMessage);

                return;
            }

            Hide();
        }
    }
}
