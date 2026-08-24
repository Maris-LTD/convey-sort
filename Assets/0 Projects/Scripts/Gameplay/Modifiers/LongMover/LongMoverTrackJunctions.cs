using System.Collections.Generic;
using BallSort.Gameplay.Board;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LongMoverTrackJunctions
    {
        public struct Junction
        {
            public double flowArc;
            public Vector3 exit;
            public Vector3 entry;
            public float gapSqr;
        }

        private const float MinGap = 0.5f;
        private const double Margin = 0.0001;

        private readonly IBoardService _boardService;
        private readonly List<Junction> _junctions = new();

        private int _trackCount = -1;
        private float _cachedTotal = -1f;
        private bool _cachedForward;
        private PathTrack _cachedFirst;
        private PathTrack _cachedLast;

        private double _total;
        private float _minGapSqr;

        public LongMoverTrackJunctions(IBoardService boardService)
        {
            _boardService = boardService;
        }

        public bool CanSplit(float endsSqrDistance)
        {
            return Ensure() && endsSqrDistance > _minGapSqr * 0.25f;
        }

        public bool TryFindCrossing(double arcBack, double arcFront, float endsSqrDistance,
            out Junction junction, out bool frontIsDownstream)
        {
            junction = default;
            frontIsDownstream = true;

            if (!Ensure()) return false;

            double back = ToFlow(arcBack);
            double front = ToFlow(arcFront);

            double forwardSpan = Wrap(front - back);
            frontIsDownstream = forwardSpan <= _total - forwardSpan;

            double start = frontIsDownstream ? back : front;
            double span = frontIsDownstream ? forwardSpan : _total - forwardSpan;
            if (span <= Margin) return false;

            for (int i = 0; i < _junctions.Count; i++)
            {
                var candidate = _junctions[i];

                double offset = Wrap(candidate.flowArc - start);
                if (offset <= Margin || offset >= span - Margin) continue;
                if (endsSqrDistance <= candidate.gapSqr * 0.25f) continue;

                junction = candidate;
                return true;
            }

            return false;
        }

        private bool Ensure()
        {
            if (_boardService == null) return false;

            var tracks = _boardService.GetOrderedTracks();
            if (tracks == null || tracks.Count == 0) return false;

            float total = _boardService.GetTotalPathLength();
            bool forward = _boardService.IsForward;
            var first = tracks[0];
            var last = tracks[tracks.Count - 1];

            if (tracks.Count != _trackCount || !Mathf.Approximately(total, _cachedTotal)
                || forward != _cachedForward || first != _cachedFirst || last != _cachedLast)
            {
                _trackCount = tracks.Count;
                _cachedTotal = total;
                _cachedForward = forward;
                _cachedFirst = first;
                _cachedLast = last;
                Rebuild(tracks, total, forward);
            }

            return _total > 0.0 && _junctions.Count > 0;
        }

        private void Rebuild(IReadOnlyList<PathTrack> tracks, float total, bool forward)
        {
            _junctions.Clear();
            _minGapSqr = 0f;
            _total = total > 0f ? total : 0.0;
            if (_total <= 0.0) return;

            double arc = 0.0;

            for (int i = 0; i < tracks.Count; i++)
            {
                var track = tracks[i];
                if (track == null || track.SplineComputer == null)
                {
                    _junctions.Clear();
                    _total = 0.0;
                    return;
                }

                arc += track.Length();

                var next = tracks[(i + 1) % tracks.Count];
                if (next == null || next.SplineComputer == null) continue;

                Vector3 tail = track.SplineComputer.Evaluate(1.0).position;
                Vector3 head = next.SplineComputer.Evaluate(0.0).position;

                float gapSqr = SqrXY(tail, head);
                if (gapSqr <= MinGap * MinGap) continue;

                _junctions.Add(new Junction
                {
                    flowArc = forward ? arc : _total - arc,
                    exit = forward ? tail : head,
                    entry = forward ? head : tail,
                    gapSqr = gapSqr
                });

                if (_minGapSqr <= 0f || gapSqr < _minGapSqr) _minGapSqr = gapSqr;
            }
        }

        private double ToFlow(double arc) => Wrap(_cachedForward ? arc : _total - arc);

        private double Wrap(double value)
        {
            value %= _total;
            if (value < 0.0) value += _total;
            return value;
        }

        private static float SqrXY(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            return dx * dx + dy * dy;
        }
    }
}
