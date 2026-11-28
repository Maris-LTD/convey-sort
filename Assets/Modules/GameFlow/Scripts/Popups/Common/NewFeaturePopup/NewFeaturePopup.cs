using System;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/NewFeaturePopup")]
    public class NewFeaturePopup : PopupBase
    {
        [SerializeField] private Image featureIcon;
        [SerializeField] private TMP_Text featureName;
        [SerializeField] private TMP_Text featureDescription;
        [SerializeField] private Button continueButton;

        [SerializeField] private AnimationHelper helper;
        [SerializeField] private CanvasGroup canvas;
        
        private Action _onContinue;
        private Sequence _showSequence;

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

            if (helper != null)
                helper.StartAnimation();

            PlayShowScaleSequence();

            _gameAudio.PlaySfx(GameFlowSfx.FeatureScreen);
            _haptic.Play(HapticType.MediumImpact);
        }

        private void PlayShowScaleSequence()
        {
            Transform root = content != null && content.childCount > 0 ? content.GetChild(0) : content;
            if (root == null) return;
            _showSequence?.Kill();
            _showSequence = DOTween.Sequence();
            float delay = 0f;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.gameObject.activeSelf || child.name == "Spacer")
                    continue;
                child.localScale = Vector3.zero;
                _showSequence.Insert(delay, child.DOScale(Vector3.one, 0.28f).SetEase(Ease.OutBack));
                delay += 0.06f;
            }
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            _showSequence?.Kill();
            IsShowing = false;

            bgCanvasGroup.DOKill();
            content.DOKill();
            canvas.DOKill();

            Sequence seq = DOTween.Sequence();

            seq.Join(canvas.DOFade(0f, 0.15f));
            seq.Join(bgCanvasGroup.DOFade(0f, 0.15f));

            
            seq.OnComplete(() =>
            {
                if (bgCanvasGroup != null) bgCanvasGroup.alpha = 1;
                if (canvas != null) canvas.alpha = 1;
                gameObject.SetActive(false);
            });
        }

        private void OnDestroy() => _showSequence?.Kill();
    }
}