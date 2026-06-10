using System;
using UnityEngine;
using UnityEngine.UI;

namespace VcGame.Gameplay
{
    public class BoosterPreUseUI : MonoBehaviour
    {
        [SerializeField] protected Button cancelButton;
        [SerializeField] protected Button useButton;

        private Action _onCancel;
        private Action _onUse;

        protected virtual void Awake()
        {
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

        public virtual void Show(Action onCancel, Action onUse = null)
        {
            _onCancel = onCancel;
            _onUse = onUse;
            gameObject.SetActive(true);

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