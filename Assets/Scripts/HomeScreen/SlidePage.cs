using DG.Tweening;
using UnityEngine;

namespace MNV
{
    public class SlidePage : PageBase
    {
        [SerializeField] private float duration = 0.25f;

        public RectTransform RectTransform => (RectTransform)transform;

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

        public void CompleteShow()
        {
            OnShowComplete();
        }

        public void HideImmediate()
        {
            RectTransform.DOKill();
            gameObject.SetActive(false);
        }

        public virtual void Show(bool fromRight)
        {
            Rect.DOKill();

            gameObject.SetActive(true);

            Rect.anchoredPosition = fromRight
                ? new Vector2(Width, 0)
                : new Vector2(-Width, 0);

            Rect.DOAnchorPos(Vector2.zero, duration)
                .SetEase(Ease.OutCubic)
                .OnComplete(OnShowComplete);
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