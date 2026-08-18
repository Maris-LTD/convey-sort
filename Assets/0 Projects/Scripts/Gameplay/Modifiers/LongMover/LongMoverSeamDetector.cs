using BallSort.Gameplay.Board;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LongMoverSeamDetector
    {
        private readonly IBoardService _boardService;

        public LongMoverSeamDetector(IBoardService boardService)
        {
            _boardService = boardService;
        }

        public bool IsStraddlingSeam(MoverView front, MoverView back)
        {
            if (_boardService == null || front == null || back == null) return false;

            var frontSlot = front.movement != null ? front.movement.TargetObject : null;
            var backSlot = back.movement != null ? back.movement.TargetObject : null;
            if (frontSlot == null || backSlot == null) return false;

            if (!_boardService.TryGetSlotInfo(frontSlot, out double frontDist, out _)) return false;
            if (!_boardService.TryGetSlotInfo(backSlot, out double backDist, out _)) return false;

            double total = _boardService.GetTotalPathLength();
            if (total <= 0.0) return false;

            double gap = _boardService.V >= 0f ? frontDist - backDist : backDist - frontDist;
            return gap < total * -0.5;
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

            bool forward = _boardService.V >= 0f;
            wrapEntry = forward ? chainStart : chainEnd;
            wrapExit = forward ? chainEnd : chainStart;
            return true;
        }
    }
}
