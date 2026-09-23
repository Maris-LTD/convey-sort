using System;
using BallSort;
using BallSort.AnimationSequencer;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.NewFeaturePopup
{
    [PopupPath("UI/Popups/NewFeaturePopup")]
    public class NewFeaturePopup : PopupBase
    {
        [SerializeField] private Image featureIcon;
        [SerializeField] private TMP_Text featureName;
        [SerializeField] private TMP_Text featureDescription;
        [SerializeField] private Button continueButton;

        [SerializeField] private AnimationHelper helper;
        [SerializeField] private CanvasGroup canvas;
        
        private Action _onContinue;

        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;

        public override void Init()
        {
            if (continueButton != null)
                continueButton.onClick.AddListener(OnClickContinue);
        }

        public void Setup(Sprite icon, string featureTitle, string description, Action onContinue)
        {
            if (featureIcon != null)
                featureIcon.sprite = icon;

            if (featureName != null)
                featureName.text = featureTitle;

            if (featureDescription != null)
                featureDescription.text = description;

            _onContinue = onContinue;
        }

        private void OnClickContinue()
        {
            Action callback = _onContinue;
            _onContinue = null;

            Hide();
            callback?.Invoke();
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            Refresh();

            helper.StartAnimation();
            
            _gameAudio.Play(SfxId.FeatureScreen);
            _haptic.Play(HapticType.MediumImpact);
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            content.DOKill();
            canvas.DOKill();

            Sequence seq = DOTween.Sequence();

            seq.Join(canvas.DOFade(0f, 0.15f));
            seq.Join(bgCanvasGroup.DOFade(0f, 0.15f));

            
            seq.OnComplete(() =>
            {
                bgCanvasGroup.alpha = 1;
                canvas.alpha = 1;
                gameObject.SetActive(false);
            });
        }
    }
}