using Games.Core.Ui;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/Notify")]
    public class NotifyPopup : PopupBase
    {
        [SerializeField] private TextMeshProUGUI txtTitle;
        [SerializeField] private TextMeshProUGUI txtMessage;
        [SerializeField] private Button[] buttons;
        [SerializeField] private TextMeshProUGUI[] txtButtons;

        public void Setup(string title, string message, Action action = null, string txtButton = "")
        {
            txtTitle.text = title;
            txtMessage.text = message;
            buttons[0].gameObject.SetActive(true);
            buttons[1].gameObject.SetActive(false);

            buttons[0].onClick.RemoveAllListeners();
            if (action != null)
            {
                buttons[0].onClick.AddListener(() =>
                {
                    action.Invoke();
                    Hide();
                });
                txtButtons[0].text = string.IsNullOrEmpty(txtButton) ? "OK" : txtButton;
            }
            else
            {
                buttons[0].onClick.AddListener(Hide);
                txtButtons[0].text = "OK";
            }
        }

        public void Setup(string title, string message, Action actionYes, Action actionNo, string txtButtonYes = "", string txtButtonNo = "")
        {
            txtTitle.text = title;
            txtMessage.text = message;
            buttons[0].gameObject.SetActive(true);
            buttons[1].gameObject.SetActive(true);
            buttons[0].onClick.RemoveAllListeners();
            buttons[1].onClick.RemoveAllListeners();
            buttons[0].onClick.AddListener(() =>
            {
                actionYes.Invoke();
                Hide();
            });
            txtButtons[0].text = string.IsNullOrEmpty(txtButtonYes) ? "Yes" : txtButtonYes;
            buttons[1].onClick.AddListener(() =>
            {
                actionNo.Invoke();
                Hide();
            });
            txtButtons[1].text = string.IsNullOrEmpty(txtButtonNo) ? "No" : txtButtonNo;
        }
    }
}
