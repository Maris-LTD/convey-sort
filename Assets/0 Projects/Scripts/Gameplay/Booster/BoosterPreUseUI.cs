using System;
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

            cancelButton.gameObject.SetActive(!isFreeUse);
            
            if (useButton != null)
            {
                useButton.gameObject.SetActive(onUse != null);
            }
        }

        public virtual void Hide(Action onHideComplete = null)
        {
            gameObject.SetActive(false);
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