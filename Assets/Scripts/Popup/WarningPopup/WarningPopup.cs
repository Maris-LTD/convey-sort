using BallSort.GameData;
using DG.Tweening;
using UnityEngine;

namespace MNV.WarningPopup
{
    [PopupPath("UI/Popups/WarningPopup")]
    public class WarningPopup : PopupBase
    {
        [SerializeField] private CanvasGroup contentCanvasGroup;
        [SerializeField] private GameObject hardPart;
        [SerializeField] private GameObject superHardPart;
        [SerializeField] private float startDelay = 0.5f;
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private float displayDuration = 2f;

        private Sequence _sequence;

        public void Setup(LevelType levelType)
        {
            hardPart.SetActive(levelType == LevelType.Hard);
            superHardPart.SetActive(levelType == LevelType.SuperHard);
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();

            _sequence?.Kill();

            content.localScale = Vector3.one;
            bgCanvasGroup.alpha = 0f;
            if (contentCanvasGroup != null)
                contentCanvasGroup.alpha = 0f;

            _sequence = DOTween.Sequence();
            _sequence.AppendInterval(startDelay);
            _sequence.Append(bgCanvasGroup.DOFade(1f, fadeDuration));
            if (contentCanvasGroup != null)
                _sequence.Join(contentCanvasGroup.DOFade(1f, fadeDuration));

            _sequence.AppendInterval(displayDuration);
            _sequence.OnComplete(Hide);
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;
            _sequence?.Kill();

            _sequence = DOTween.Sequence();
            _sequence.Join(bgCanvasGroup.DOFade(0f, fadeDuration));
            if (contentCanvasGroup != null)
                _sequence.Join(contentCanvasGroup.DOFade(0f, fadeDuration));

            _sequence.OnComplete(() =>
            {
                gameObject.SetActive(false);
                if (_invokeCallbackOnHide)
                {
                    _onHideComplete?.Invoke();
                    _invokeCallbackOnHide = false;
                }
                _onHideComplete = null;
            });
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }
    }
}
