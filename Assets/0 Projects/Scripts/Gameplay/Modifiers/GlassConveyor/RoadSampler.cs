using System.Collections.Generic;
using BallSort.Gameplay.Board;
using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.Gameplay
{
 
    public class RoadSampler
    {
        private readonly List<PathTrack> _tracks = new();
        private readonly List<double> _starts = new();

        private readonly List<float> _lengths = new();

        public float TotalLength { get; }

        public bool IsValid => TotalLength > 0f && _tracks.Count > 0;

        public RoadSampler(IReadOnlyList<PathTrack> tracks)
        {
            if (tracks == null) return;

            double sum = 0.0;
            foreach (var track in tracks)
            {
                if (track == null || track.SplineComputer == null) continue;

                float length = track.Length();
                _tracks.Add(track);
                _starts.Add(sum);
                _lengths.Add(length);
                sum += length;
            }

            TotalLength = (float)sum;
        }

        /// <summary>World position at a cumulative distance. Wraps, so the loop seam is not a special case.</summary>
        public bool TryEvaluate(double distance, out Vector3 position)
        {
            position = Vector3.zero;
            if (!TryEvaluateSample(distance, out SplineSample sample)) return false;

            position = sample.position;
            return true;
        }


        public bool TryEvaluateSample(double distance, out SplineSample sample)
        {
            sample = default;
            if (!IsValid) return false;

            double wrapped = distance % TotalLength;
            if (wrapped < 0) wrapped += TotalLength;

            int index = IndexAt(wrapped);
            float length = _lengths[index];
            double percent = length > 0f ? (wrapped - _starts[index]) / length : 0.0;

            sample = _tracks[index].SplineComputer.Evaluate(Mathf.Clamp01((float)percent));
            return true;
        }

        public double Project(Vector3 worldPos)
        {
            if (!IsValid) return 0.0;

            double closest = double.MaxValue;
            double best = 0.0;

            for (int i = 0; i < _tracks.Count; i++)
            {
                var sample = _tracks[i].SplineComputer.Project(worldPos);
                float distance = Vector3.Distance(worldPos, sample.position);
                if (distance < closest)
                {
                    closest = distance;
                    best = _starts[i] + sample.percent * _lengths[i];
                }
            }

            return best;
        }

        public bool Contains(double from, double to, double distance)
        {
            if (!IsValid) return false;

            double span = Normalize(to - from);
            double offset = Normalize(distance - from);
            return offset <= span;
        }

        private double Normalize(double value)
        {
            value %= TotalLength;
            if (value < 0) value += TotalLength;
            return value;
        }

        // Last track whose start is <= distance.
        private int IndexAt(double distance)
        {
            int lo = 0;
            int hi = _starts.Count - 1;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (_starts[mid] <= distance) lo = mid;
                else hi = mid - 1;
            }
            return lo;
        }
    }
}
