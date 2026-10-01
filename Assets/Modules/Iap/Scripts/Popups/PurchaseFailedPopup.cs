using Games.Core.Ui;
using TMPro;
using UnityEngine;

namespace Games.Modules.Iap
{
    [PopupPath("Iap/Popups/PurchaseFailedPopup")]
    public class PurchaseFailedPopup : PopupBase
    {
        [SerializeField] private TextMeshProUGUI txtMessage;

        private const string DefaultMessage = "Your purchase could not be completed. Please try again.";

        public void Setup(string message = null)
        {
            if (txtMessage != null)
                txtMessage.text = string.IsNullOrEmpty(message) ? DefaultMessage : message;
        }
    }
}
