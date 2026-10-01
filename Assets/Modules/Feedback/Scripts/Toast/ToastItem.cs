using TMPro;
using UnityEngine;
using DG.Tweening;

namespace Games.Modules.Feedback
{
    public class ToastItem : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI txtMessage;

        [SerializeField] private Vector2 idlePos;
        [SerializeField] private Vector2 endPos;
        [SerializeField] private float dismissDuration = 0.2f;

        private Sequence _sequence;

        public string Message { get; private set; }

        private System.Action<ToastItem> _onFinished;

        public bool IsDismissing { get; private set; }

        public bool IsBusy => gameObject.activeSelf;

        public void Show(string message, float duration, System.Action<ToastItem> onFinished)
        {
            Message = message;

            txtMessage.text = message;

            RestartAnimation(duration, onFinished);
        }

        private void RestartAnimation(float duration, System.Action<ToastItem> onFinished)
        {
            _onFinished = onFinished;

            IsDismissing = false;

            _sequence?.Kill();

            RectTransform rect = (RectTransform)transform;

            // vị trí bắt đầu thấp hơn một chút
            Vector2 startPos = Vector2.zero;
            
            rect.anchoredPosition = startPos;
            rect.localScale = Vector2.zero;

            canvasGroup.alpha = 0;

            _sequence = DOTween.Sequence();

            // ===== hiện dần + bay lên =====
            _sequence.Append(
                rect.DOAnchorPos(idlePos, 0.5f)
                    .SetEase(Ease.OutCubic));

            _sequence.Join(
                canvasGroup.DOFade(1f, 0.5f));

            _sequence.Join(
                rect.DOScale(1f, 0.5f)
                    .SetEase(Ease.OutCubic));

            // ===== đứng im =====
            _sequence.AppendInterval(duration);

            // ===== bay nhẹ lên + mờ dần =====
            _sequence.Append(
                rect.DOAnchorPos(endPos, 0.25f)
                    .SetEase(Ease.InCubic));

            _sequence.Join(
                canvasGroup.DOFade(0f, 0.25f));

            _sequence.OnComplete(() =>
            {
                onFinished?.Invoke(this);
            });
        }

        public void DismissImmediately()
        {
            if (IsDismissing)
                return;

            IsDismissing = true;

            _sequence?.Kill();

            RectTransform rect = (RectTransform)transform;

            _sequence = DOTween.Sequence();

            _sequence.Append(
                rect.DOAnchorPos(endPos, dismissDuration)
                    .SetEase(Ease.InCubic));

            _sequence.Join(
                canvasGroup.DOFade(0f, dismissDuration));

            _sequence.OnComplete(() =>
            {
                _onFinished?.Invoke(this);
            });
        }

        public void ResetItem()
        {
            _sequence?.Kill();

            Message = null;
            IsDismissing = false;
            _onFinished = null;

            gameObject.SetActive(false);
        }
    }
}