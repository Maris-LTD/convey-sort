using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{

    public class ChainedGroup
    {

        public const int MinChainedBallCount = 3;

        public int groupId;

        private readonly List<List<Mover>> _segments = new();
        private readonly HashSet<int> _brokenLinks = new();

        /// <summary>Link thứ i nối mắt xích i và i+1 (lò xo dọc). Bắn đúng một lần cho mỗi link.</summary>
        public event Action<int> OnLinkBroken;


        public event Action<int> OnSegmentBroken;

        private readonly HashSet<int> _detachedSegments = new();

        public int SegmentCount => _segments.Count;

        public int TotalMemberCount
        {
            get
            {
                int total = 0;
                for (int i = 0; i < _segments.Count; i++) total += _segments[i].Count;
                return total;
            }
        }

        public void Register(int order, Mover mover)
        {
            if (order < 0 || mover == null) return;

            while (_segments.Count <= order) _segments.Add(new List<Mover>());

            var segment = _segments[order];
            if (!segment.Contains(mover)) segment.Add(mover);
        }

        public IReadOnlyList<Mover> Segment(int order)
            => order >= 0 && order < _segments.Count ? _segments[order] : null;

        public bool IsLinkAlive(int linkIndex)
            => linkIndex >= 0 && linkIndex < _segments.Count - 1 && !_brokenLinks.Contains(linkIndex);

        public bool IsSegmentChained(int order)
            => order >= 0 && order < _segments.Count && !_detachedSegments.Contains(order);

        // Idempotent: ball thứ hai của cùng một mắt xích rời Park không bắn thêm event.
        public void BreakLinksAt(int order)
        {
            DetachSegment(order);
            BreakLink(order - 1);
            BreakLink(order);

            // Ngắt một link có thể làm những mắt xích KHÁC rớt khỏi mọi cụm còn sống (mắt lẻ, hoặc phần
            // còn lại chỉ còn 2 ball). Chúng vẫn nguyên vẹn nên không tự bắn event — phải quét lại.
            RefreshDetachedSegments();
        }

        private void RefreshDetachedSegments()
        {
            for (int order = 0; order < _segments.Count; order++)
            {
                if (!IsSegmentChained(order)) continue;
                if (TryGetLiveRange(order, out _, out _)) continue;

                DetachSegment(order);
            }
        }

        private void DetachSegment(int order)
        {
            if (!IsSegmentChained(order)) return;

            _detachedSegments.Add(order);
            OnSegmentBroken?.Invoke(order);
        }

        private void BreakLink(int linkIndex)
        {
            if (!IsLinkAlive(linkIndex)) return;

            _brokenLinks.Add(linkIndex);
            OnLinkBroken?.Invoke(linkIndex);
        }


        public bool TryGetLiveBlock(int order, List<Mover> result)
        {
            result?.Clear();
            if (!TryGetLiveRange(order, out int low, out int high)) return false;

            if (result != null)
            {
                for (int o = low; o <= high; o++)
                {
                    var segment = _segments[o];
                    for (int i = 0; i < segment.Count; i++) result.Add(segment[i]);
                }
            }
            return true;
        }

        private bool TryGetLiveRange(int order, out int low, out int high)
        {
            low = high = -1;
            if (order < 0 || order >= _segments.Count) return false;

            low = order;
            while (IsLinkAlive(low - 1)) low--;

            high = order;
            while (IsLinkAlive(high)) high++;

            if (high <= low) return false;

            int balls = 0;
            for (int o = low; o <= high; o++) balls += _segments[o].Count;
            return balls >= MinChainedBallCount;
        }

        public int OrderOf(Mover mover)
        {
            if (mover == null) return -1;

            for (int o = 0; o < _segments.Count; o++)
            {
                if (_segments[o].Contains(mover)) return o;
            }
            return -1;
        }
    }
}
