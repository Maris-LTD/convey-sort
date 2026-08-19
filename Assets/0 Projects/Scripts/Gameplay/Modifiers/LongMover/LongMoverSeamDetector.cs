using BallSort.Gameplay.Board;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LongMoverSeamDetector
    {
        private readonly IBoardService _boardService;

        private Transform _frontParent;
        private Transform _backParent;
        private int _frontTrackId = -1;
        private int _backTrackId = -1;

        public LongMoverSeamDetector(IBoardService boardService)
        {
            _boardService = boardService;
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

            var mod = LongMoverReception.GetModifier(front.Mover);
            if (mod != null && LongMoverSeamCatchUp.IsActive(mod.GroupId)) return true;

            if (front.movement == null || back.movement == null) return false;
            if (front.movement.TargetObject == null || back.movement.TargetObject == null) return false;

            double total = _boardService.GetTotalPathLength();
            if (total <= 0.0) return false;

            if (!TryGetArc(front.transform, ref _frontParent, ref _frontTrackId, out double frontDist)) return false;
            if (!TryGetArc(back.transform, ref _backParent, ref _backTrackId, out double backDist)) return false;

            double gap = _boardService.IsForward ? frontDist - backDist : backDist - frontDist;
            return gap < total * -0.5;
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

        public bool TryGetSeamBounds(out Vector3 wrapEntry, out Vector3 wrapExit)
        {
            wrapEntry = default;
            wrapExit = default;

            if (_boardService == null) return false;

            var tracks = _boardService.GetOrderedTracks();
            if (tracks == null || tracks.Count == 0) return false;

            var first = tracks[0];
            var last = tracks[tracks.Count - 1];
            if (first == null || last == null) return false;
            if (first.SplineComputer == null || last.SplineComputer == null) return false;

            Vector3 chainStart = first.SplineComputer.Evaluate(0.0).position;
            Vector3 chainEnd = last.SplineComputer.Evaluate(1.0).position;

            bool forward = _boardService.IsForward;
            wrapEntry = forward ? chainStart : chainEnd;
            wrapExit = forward ? chainEnd : chainStart;
            return true;
        }
    }
}
