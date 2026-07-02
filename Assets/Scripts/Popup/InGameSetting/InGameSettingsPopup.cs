using System;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.InGameSetting
{
    [PopupPath("UI/Popups/InGameSettings")]
    public class InGameSettingsPopup : PopupSettings
    {
        [SerializeField] private Button retryButton;
        [SerializeField] private Button homeButton;

        public Action OnClickRetry;
        public Action OnClickHome;
        
        protected override void Awake()
        {
            base.Awake();
            retryButton.onClick.AddListener(OnRetryButtonClick);
            homeButton.onClick.AddListener(OnHomeButtonClick);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryButtonClick);
            homeButton.onClick.RemoveListener(OnHomeButtonClick);
        }

        private void OnRetryButtonClick()
        {
            OnClickRetry?.Invoke();
            PopupManager.Instance.Hide( this);
        }

        private void OnHomeButtonClick()
        {
            OnClickHome?.Invoke();
            PopupManager.Instance.Hide( this);
        }
    }
}