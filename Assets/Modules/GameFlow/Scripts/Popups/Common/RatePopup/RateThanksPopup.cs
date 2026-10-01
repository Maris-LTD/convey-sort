using Games.Core.Ui;
using TMPro;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/RateThanksPopup")]
    public class RateThanksPopup : PopupBase
    {
        [SerializeField] private TextMeshProUGUI txtMessage;

        public void Setup(string message)
        {
            if (txtMessage != null)
                txtMessage.text = message;
        }
    }
}
