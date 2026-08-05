using DG.Tweening;
using UnityEngine;

namespace MNV
{
    public class PageSwipeDrag : MonoBehaviour
    {
        [SerializeField] private PageManager pageManager;

        [Header("Snap")]
        [SerializeField, Range(0.1f, 0.6f)] private float commitFraction = 0.3f;
        [SerializeField] private float flickSpeed = 900f;
        [SerializeField] private float snapDuration = 0.22f;
        [SerializeField, Range(0f, 1f)] private float edgeResistance = 0.35f;

        private const float DirectionHysteresis = 0.01f;

        private SlidePage current;
        private SlidePage neighbor;
        private PageType neighborType;
        private int direction;
        private float width;
        private float snapEndTime;

        public bool IsDragging { get; private set; }

        private bool IsSnapping => Time.unscaledTime < snapEndTime;

        private void Awake()
        {
            if (pageManager == null)
                pageManager = GetComponent<PageManager>();
        }

        public bool Begin()
        {
            if (IsDragging || IsSnapping || pageManager == null)
                return false;

            current = pageManager.CurrentPage;
            width = pageManager.Width;

            if (current == null || width <= 0f)
                return false;

            current.RectTransform.DOKill();
            current.SetDragX(0f);

            direction = 0;
            neighbor = null;
            IsDragging = true;

            return true;
        }

        public void Drag(float deltaX)
        {
            if (!IsDragging)
                return;

            int wanted = deltaX < 0f ? 1 : -1;

            // Hysteresis: tránh đổi hướng liên tục khi ngón tay rung quanh điểm bắt đầu.
            if (wanted != direction && Mathf.Abs(deltaX) >= width * DirectionHysteresis)
                SetDirection(wanted);

            bool atEdge = direction != 0 && neighbor == null;
            float applied = atEdge ? deltaX * edgeResistance : deltaX;

            current.SetDragX(applied);

            if (neighbor != null)
                neighbor.SetDragX(applied + direction * width);
        }

        public void End(float deltaX, float velocityX)
        {
            if (!IsDragging)
                return;

            IsDragging = false;

            bool commit =
                neighbor != null &&
                (Mathf.Abs(deltaX) >= width * commitFraction ||
                 (Mathf.Abs(velocityX) >= flickSpeed && velocityX * direction < 0f));

            if (commit)
                Commit(deltaX);
            else
                Rollback();
        }

        public void Cancel()
        {
            if (!IsDragging)
                return;

            IsDragging = false;
            Rollback();
        }

        private void SetDirection(int value)
        {
            if (neighbor != null)
            {
                neighbor.HideImmediate();
                neighbor = null;
            }

            direction = value;

            if (direction == 0)
                return;

            if (!pageManager.TryGetNeighbor(direction, out SlidePage page, out PageType type))
                return;

            neighbor = page;
            neighborType = type;

            neighbor.PrepareDrag(direction > 0);
            neighbor.SetDragX(direction * width);
        }

        private void Commit(float deltaX)
        {
            SlidePage outgoing = current;
            SlidePage incoming = neighbor;
            int dir = direction;

            neighbor = null;

            float remaining = Mathf.Clamp01((width - Mathf.Abs(deltaX)) / width);
            float duration = Mathf.Max(snapDuration * remaining, 0.08f);

            snapEndTime = Time.unscaledTime + duration;

            outgoing.MoveX(-dir * width, duration)
                .OnComplete(() => outgoing.gameObject.SetActive(false));

            incoming.MoveX(0f, duration)
                .OnComplete(incoming.CompleteShow);

            pageManager.ApplySwipeResult(neighborType);
        }

        private void Rollback()
        {
            SlidePage outgoing = neighbor;
            int dir = direction;

            neighbor = null;
            snapEndTime = Time.unscaledTime + snapDuration;

            current.MoveX(0f, snapDuration);

            if (outgoing != null)
            {
                outgoing.MoveX(dir * width, snapDuration)
                    .OnComplete(() => outgoing.gameObject.SetActive(false));
            }
        }
    }
}
