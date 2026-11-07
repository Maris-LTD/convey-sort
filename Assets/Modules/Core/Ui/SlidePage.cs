using DG.Tweening;
using UnityEngine;

namespace Games.Core.Ui
{
    public class SlidePage : PageBase
    {
        [SerializeField] private float duration = 0.25f;

        private bool showCompleted;

        public RectTransform RectTransform => (RectTransform)transform;

        public bool IsActivating { get; private set; }

        private float Width =>
            ((RectTransform)Rect.parent).rect.width;

        // Bật page + chạy hiệu ứng nội dung như Show(), nhưng bỏ tween vị trí để drag tự điều khiển.
        public void PrepareDrag(bool fromRight)
        {
            Show(fromRight);
            RectTransform.DOKill();
        }

        public void SetDragX(float x)
        {
            RectTransform rect = RectTransform;
            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
        }

        public Tween MoveX(float x, float moveDuration)
        {
            RectTransform rect = RectTransform;
            rect.DOKill();

            return rect.DOAnchorPosX(x, moveDuration).SetEase(Ease.OutCubic);
        }

        // DOKill(false) không chạy OnComplete → mọi điểm mà page đã đứng yên ở x=0 đều phải gọi
        // hàm này, và nó phải idempotent để gọi nhiều lần không lặp hiệu ứng.
        public void CompleteShow()
        {
            if (showCompleted)
                return;

            showCompleted = true;
            OnShowComplete();
        }

        // Page mở sẵn lúc vào scene: không qua transition nên coi như đã show xong,
        // tránh việc drag đầu tiên kích lại OnShowComplete và chạy trùng hiệu ứng entry.
        public void ShowImmediate()
        {
            IsActivating = true;
            gameObject.SetActive(true);
            IsActivating = false;
            showCompleted = true;
        }

        // Page bị Hide() bằng tween sẽ nằm ở x = ±Width; bật lại mà không kéo về 0 thì page ở ngoài màn hình.
        public void ResetToCenter()
        {
            RectTransform rect = RectTransform;
            rect.DOKill();
            rect.anchoredPosition = new Vector2(0, rect.anchoredPosition.y);
        }

        public void HideImmediate()
        {
            RectTransform.DOKill();
            gameObject.SetActive(false);
        }

        public virtual void Show(bool fromRight)
        {
            Rect.DOKill();

            showCompleted = false;

            IsActivating = true;
            gameObject.SetActive(true);
            IsActivating = false;

            Rect.anchoredPosition = fromRight
                ? new Vector2(Width, 0)
                : new Vector2(-Width, 0);

            Rect.DOAnchorPos(Vector2.zero, duration)
                .SetEase(Ease.OutCubic)
                .OnComplete(CompleteShow);
        }

        /// <summary>
        /// Gọi sau khi transition trượt vào hoàn tất.
        /// </summary>
        protected virtual void OnShowComplete()
        {
        }

        public void Hide(bool moveLeft)
        {
            Rect.DOKill();

            Rect.DOAnchorPos(
                    new Vector2(moveLeft ? -Width : Width, 0),
                    duration)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
        }
    }
}