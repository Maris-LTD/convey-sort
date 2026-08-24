using BallSort.Gameplay.Board;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LongMoverSeamDetector
    {
        private readonly IBoardService _boardService;
        private readonly LongMoverTrackJunctions _junctions;

        private Transform _frontParent;
        private Transform _backParent;
        private int _frontTrackId = -1;
        private int _backTrackId = -1;

        private bool _hasSplit;
        private Vector3 _frontEdge;
        private Vector3 _backEdge;

        public LongMoverSeamDetector(IBoardService boardService)
        {
            _boardService = boardService;
            _junctions = new LongMoverTrackJunctions(boardService);
        }

        public bool IsStraddlingSeam(LongMoverModifier modifier, IGameplayRegistry registry)
        {
            var group = modifier?.Group;
            if (group == null || !group.IsComplete) return false;
            if (LongMoverSeamCatchUp.IsActive(modifier.GroupId)) return true;
            if (registry == null) return false;

            return IsStraddlingSeam(registry.GetMoverView(group.Leader), registry.GetMoverView(group.Follower));
        }

        public bool IsStraddlingSeam(MoverView front, MoverView back)
        {
            if (_boardService == null || front == null || back == null) return false;

            float endsSqr = SqrXY(front.transform.position, back.transform.position);
            if (!_junctions.CanSplit(endsSqr)) return DropSplit();

            if (!TryGetArc(front.transform, ref _frontParent, ref _frontTrackId, out double frontDist))
            {
                return DropSplit();
            }

            if (!TryGetArc(back.transform, ref _backParent, ref _backTrackId, out double backDist))
            {
                return DropSplit();
            }

            if (_junctions.TryFindCrossing(backDist, frontDist, endsSqr, out var junction,
                    out bool frontIsDownstream))
            {
                _frontEdge = frontIsDownstream ? junction.entry : junction.exit;
                _backEdge = frontIsDownstream ? junction.exit : junction.entry;
                _hasSplit = true;
                return true;
            }

            if (_hasSplit)
            {
                var mod = LongMoverReception.GetModifier(front.Mover);
                if (mod != null && LongMoverSeamCatchUp.IsActive(mod.GroupId)) return true;
            }

            return DropSplit();
        }

        public bool TryGetSplitEdges(out Vector3 frontEdge, out Vector3 backEdge)
        {
            frontEdge = _frontEdge;
            backEdge = _backEdge;
            return _hasSplit;
        }

        private bool DropSplit()
        {
            _hasSplit = false;
            return false;
        }

        private bool TryGetArc(Transform ball, ref Transform cachedParent, ref int cachedTrackId,
            out double distance)
        {
            var parent = ball.parent;
            if (parent != cachedParent)
            {
                cachedParent = parent;
                cachedTrackId = ResolveTrackId(parent);
            }

            if (cachedTrackId != -1 &&
                _boardService.TryGetCumulativeDistanceOnTrack(cachedTrackId, ball.position, out distance))
            {
                return true;
            }

            distance = _boardService.GetCumulativeDistance(ball.position);
            return true;
        }

        private int ResolveTrackId(Transform parent)
        {
            if (parent == null) return -1;

            var track = parent.GetComponent<PathTrack>();
            return track != null ? _boardService.GetPathId(track) : -1;
        }

        private static float SqrXY(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            return dx * dx + dy * dy;
        }
    }
}
