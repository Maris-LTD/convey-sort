using TMPro;
using UnityEngine;
using DG.Tweening;

namespace MNV
{
    public class ToastItem : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI txtMessage;

        private Sequence _sequence;

        public string Message { get; private set; }

        private int _stackCount;

        public void Show(string message, float duration, System.Action<ToastItem> onFinished)
        {
            Message = message;
            _stackCount = 1;

            txtMessage.text = message;

            RestartAnimation(duration, onFinished);
        }

        private void RestartAnimation(float duration, System.Action<ToastItem> onFinished)
        {
            _sequence?.Kill();

            RectTransform rect = (RectTransform)transform;

            // vị trí bắt đầu thấp hơn một chút
            Vector2 startPos = Vector2.zero;

            // vị trí hiển thị chính thức
            Vector2 idlePos = new Vector2(0, 1000);

            // vị trí kết thúc bay nhẹ lên trên
            Vector2 endPos = new Vector2(0, 1300);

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

        public void IncreaseStack(float duration, System.Action<ToastItem> onFinished)
        {
            _stackCount++;

            txtMessage.text = $"{Message} x{_stackCount}";

            RestartAnimation(duration, onFinished);
        }


        public void ResetItem()
        {
            _sequence?.Kill();

            Message = null;
            _stackCount = 0;

            gameObject.SetActive(false);
        }
    }
}