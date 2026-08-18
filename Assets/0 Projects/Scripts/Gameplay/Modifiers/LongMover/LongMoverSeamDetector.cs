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

            var frontSlot = front.movement != null ? front.movement.TargetObject : null;
            var backSlot = back.movement != null ? back.movement.TargetObject : null;
            if (frontSlot == null || backSlot == null) return false;

            // Lúc vừa release, TargetObject đã trỏ vào slot point ở bên kia seam nhưng ball vẫn còn ở miệng
            // holder, nên chỉ được đọc arc của slot khi ball đã thực sự ngồi lên slot đó.
            if (!IsSeatedOnSlot(front, frontSlot) || !IsSeatedOnSlot(back, backSlot)) return false;

            if (!_boardService.TryGetSlotInfo(frontSlot, out double frontDist, out _)) return false;
            if (!_boardService.TryGetSlotInfo(backSlot, out double backDist, out _)) return false;

            double total = _boardService.GetTotalPathLength();
            if (total <= 0.0) return false;

            double gap = _boardService.V >= 0f ? frontDist - backDist : backDist - frontDist;
            return gap < total * -0.5;
        }

        private bool IsSeatedOnSlot(MoverView view, Transform slot)
        {
            float tolerance = _boardService.Segment > 0f ? _boardService.Segment * 0.5f : 0.5f;

            Vector3 delta = view.transform.position - slot.position;
            delta.z = 0f;
            return delta.sqrMagnitude <= tolerance * tolerance;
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
