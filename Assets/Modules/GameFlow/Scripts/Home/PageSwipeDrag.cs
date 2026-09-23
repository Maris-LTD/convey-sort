using DG.Tweening;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class PageSwipeDrag : MonoBehaviour
    {
        [SerializeField] private PageManager pageManager;

        [Header("Snap")]
        [SerializeField, Range(0.1f, 0.6f)] private float commitFraction = 0.3f;
        [SerializeField] private float flickSpeed = 900f;
        [SerializeField] private float snapDuration = 0.22f;
        [SerializeField, Range(0f, 1f)] private float edgeResistance = 0.35f;

        private const float DirectionHysteresis = 0.03f;

        private SlidePage current;
        private SlidePage neighbor;
        private string neighborId;
        private int direction;
        private float width;
        private float snapEndTime;

        public bool IsDragging { get; private set; }

        private bool IsSnapping => Time.unscaledTime < snapEndTime;

        private void Awake()
        {
            if (pageManager == null)
                pageManager = GetComponent<PageManager>();

            if (pageManager != null)
                pageManager.RegisterSwipeDrag(this);
        }

        private void OnDisable()
        {
            ForceStop();
        }

        // Cắt drag/snap và đưa page hiện tại về đúng vị trí ngay lập tức.
        // Bắt buộc gọi trước khi PageManager.Open() đổi page, nếu không state của 2 bên sẽ lệch nhau.
        public void ForceStop()
        {
            if (neighbor != null)
            {
                neighbor.HideImmediate();
                neighbor = null;
            }

            if (current != null)
            {
                current.RectTransform.DOKill();
                current.SetDragX(0f);
                current.CompleteShow();
            }

            current = null;
            direction = 0;
            snapEndTime = 0f;
            IsDragging = false;
        }

        public bool Begin()
        {
            if (IsDragging || IsSnapping || pageManager == null)
                return false;

            current = pageManager.CurrentPage;
            width = pageManager.Width;

            if (current == null || width <= 0f)
                return false;

            // Có thể đang cắt ngang tween Show() của Open() → page đứng luôn ở x = 0,
            // phải chốt CompleteShow thủ công vì DOKill không chạy OnComplete.
            current.RectTransform.DOKill();
            current.SetDragX(0f);
            current.CompleteShow();

            direction = 0;
            neighbor = null;
            IsDragging = true;

            return true;
        }

        public void Drag(float deltaX)
        {
            if (!IsDragging || current == null)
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
            if (!IsDragging || current == null)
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
            if (!IsDragging || current == null)
                return;

            IsDragging = false;
            Rollback();
        }

        private void SetDirection(int value)
        {
            direction = value;

            SlidePage next = null;
            string nextId = neighborId;

            if (direction != 0 &&
                pageManager.TryGetNeighbor(direction, out SlidePage page, out string pageId))
            {
                next = page;
                nextId = pageId;
            }

            // Đổi hướng nhưng vẫn ra cùng một page (hoặc cùng ở mép) → không teardown/Show lại,
            // tránh chạy lặp hiệu ứng nội dung của page khi ngón tay rung quanh điểm bắt đầu.
            if (next == neighbor)
                return;

            if (neighbor != null)
                neighbor.HideImmediate();

            neighbor = next;
            neighborId = nextId;

            if (neighbor == null)
                return;

            neighbor.PrepareDrag(direction > 0);
            neighbor.SetDragX(direction * width);
        }

        private void Commit(float deltaX)
        {
            SlidePage outgoing = current;
            SlidePage incoming = neighbor;
            int dir = direction;

            neighbor = null;

            // current phải trỏ sang page mới ngay, nếu không ForceStop() giữa lúc snap
            // sẽ kéo page đang bay ra quay về x = 0 và để nó đứng chồng lên page mới.
            current = incoming;

            float remaining = Mathf.Clamp01((width - Mathf.Abs(deltaX)) / width);
            float duration = Mathf.Max(snapDuration * remaining, 0.08f);

            snapEndTime = Time.unscaledTime + duration;

            outgoing.MoveX(-dir * width, duration)
                .OnComplete(() => outgoing.gameObject.SetActive(false));

            incoming.MoveX(0f, duration)
                .OnComplete(incoming.CompleteShow);

            pageManager.ApplySwipeResult(neighborId);
        }

        private void Rollback()
        {
            SlidePage outgoing = neighbor;
            SlidePage settling = current;
            int dir = direction;

            neighbor = null;
            snapEndTime = Time.unscaledTime + snapDuration;

            settling.MoveX(0f, snapDuration)
                .OnComplete(settling.CompleteShow);

            if (outgoing != null)
            {
                outgoing.MoveX(dir * width, snapDuration)
                    .OnComplete(() => outgoing.gameObject.SetActive(false));
            }
        }
    }
}
