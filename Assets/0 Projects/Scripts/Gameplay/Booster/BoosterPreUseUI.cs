using System;
using Games.Core.Ui;
using MNV;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class BoosterPreUseUI : PopupBase
    {
        [SerializeField] protected Button cancelButton;
        [SerializeField] protected Button useButton;

        private Action _onCancel;
        private Action _onUse;

        protected override void Awake()
        {
            base.Awake();
            if (cancelButton != null)
            {
                cancelButton.onClick.AddListener(OnCancelClick);
            }
            if (useButton != null)
            {
                useButton.onClick.AddListener(OnUseClick);
            }
        }

        protected virtual void OnDestroy()
        {
            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveListener(OnCancelClick);
            }
            if (useButton != null)
            {
                useButton.onClick.RemoveListener(OnUseClick);
            }
        }

        public sealed override void Show()
        {
            base.Show();
        }

        public virtual void Show(bool isFreeUse, Action onCancel, Action onUse = null)
        {
            _onCancel = onCancel;
            _onUse = onUse;
            gameObject.SetActive(true);

            // Đường này KHÔNG đi qua PopupManager.Show<T>() (tự SetActive), nên phải tự log —
            // thiếu nó thì 4 màn *_pre_use_popup của registry không bao giờ có data.
            Analytics.GameScreenAnalytics.Screen(GetType().Name);

            cancelButton.gameObject.SetActive(!isFreeUse);
            
            if (useButton != null)
            {
                useButton.gameObject.SetActive(onUse != null);
            }
        }

        public virtual void Hide(Action onHideComplete = null)
        {
            gameObject.SetActive(false);

            // Popup này không nằm trong popupStack (tự SetActive, không qua PopupManager) nên vòng
            // poll của PopupManager không thấy nó đóng. Không log lại thì _lastScreen kẹt ở
            // *_pre_use_popup và mọi ui_click sau đó bị gán sai màn.
            Analytics.GameScreenAnalytics.ScreenBack(null);

            onHideComplete?.Invoke();
        }

        private void OnCancelClick()
        {
            _onCancel?.Invoke();
        }

        private void OnUseClick()
        {
            _onUse?.Invoke();
        }
    }
}