using System;
using BallSort.Gameplay.Events;
using BallSort.Utils;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public abstract class BoosterPreUseAnimatedUI : BoosterPreUseUI
    {
        private const string UnFocusObjectType = "UnFocus";

        [SerializeField] private PopupAnimatorPlayer animatorPlayer;

        [Inject] private readonly IEventBus _eventBus;

        protected abstract string FocusObjectType { get; }

        protected override void Awake()
        {
            base.Awake();
            if (animatorPlayer == null) animatorPlayer = GetComponent<PopupAnimatorPlayer>();
        }

        public override void Show(bool isFreeUse, Action onCancel, Action onUse = null)
        {
            if (animatorPlayer != null) animatorPlayer.Complete();

            base.Show(isFreeUse, onCancel, onUse);
            SetInteractable(false);
            OnBeforeShow();

            _eventBus.Publish<FocusObjectEvent>(new() { objType = FocusObjectType });

            if (animatorPlayer == null)
            {
                SetInteractable(true);
                return;
            }

            animatorPlayer.PlayShow(() => SetInteractable(true));
        }

        public override void Hide(Action onHideComplete = null)
        {
            if (animatorPlayer != null) animatorPlayer.Complete();

            SetInteractable(false);
            OnBeforeHide();

            _eventBus.Publish<FocusObjectEvent>(new() { objType = UnFocusObjectType });

            if (animatorPlayer == null)
            {
                base.Hide(onHideComplete);
                return;
            }

            animatorPlayer.PlayHide(() => base.Hide(onHideComplete));
        }

        protected virtual void OnBeforeShow()
        {
        }

        protected virtual void OnBeforeHide()
        {
        }

        private void SetInteractable(bool value)
        {
            if (useButton != null && useButton.gameObject.activeSelf) useButton.interactable = value;
            if (cancelButton != null && cancelButton.gameObject.activeSelf) cancelButton.interactable = value;
        }
    }
}
