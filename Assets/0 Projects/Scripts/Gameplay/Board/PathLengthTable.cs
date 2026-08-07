using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    // Ordered track list plus a cumulative-length index over it. Rebuilt lazily whenever the track
    // set changes, so per-frame queries never recompute spline lengths or walk the track list.
    public class PathLengthTable
    {
        private readonly List<PathTrack> _tracks = new();
        private readonly List<int> _trackIds = new();
        private readonly Dictionary<int, int> _indexById = new();
        private readonly List<double> _starts = new();
        private float _totalLength = -1f;

        // Live internal list: queried every frame, so it must not be copied.
        public List<PathTrack> Tracks => _tracks;

        public PathTrack First => _tracks.Count > 0 ? _tracks[0] : null;

        public PathTrack Last => _tracks.Count > 0 ? _tracks[^1] : null;

        public float TotalLength
        {
            get
            {
                Ensure();
                return _totalLength > 0f ? _totalLength : 0f;
            }
        }

        public void Clear()
        {
            _tracks.Clear();
            _trackIds.Clear();
            _indexById.Clear();
            _starts.Clear();
            _totalLength = -1f;
        }

        public void Add(int trackId, PathTrack track)
        {
            _indexById[trackId] = _tracks.Count;
            _tracks.Add(track);
            _trackIds.Add(trackId);
            _totalLength = -1f;
        }

        // Maps a distance along the whole path to the track containing it, by binary search.
        public bool TryGetTrackAtDistance(double distance, out PathTrack track, out int trackId,
            out double percent)
        {
            track = null;
            trackId = -1;
            percent = 0.0;

            Ensure();
            if (_totalLength <= 0f || _starts.Count == 0) return false;

            double wrapped = distance % _totalLength;
            if (wrapped < 0) wrapped += _totalLength;

            // Last index whose start is <= wrapped.
            int lo = 0;
            int hi = _starts.Count - 1;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (_starts[mid] <= wrapped) lo = mid;
                else hi = mid - 1;
            }

            var candidate = _tracks[lo];
            if (candidate == null || candidate.SplineComputer == null) return false;

            float len = candidate.Length();
            if (len > 0f)
            {
                percent = (wrapped - _starts[lo]) / len;
                if (percent < 0.0) percent = 0.0;
                else if (percent > 1.0) percent = 1.0;
            }

            track = candidate;
            trackId = _trackIds[lo];
            return true;
        }

        // Cumulative distance of a position already known to ride a specific track: one Project on
        // that track, instead of projecting onto every track to find the nearest one.
        public bool TryGetCumulativeDistanceOnTrack(int trackId, Vector3 position,
            out double cumulativeDistance)
        {
            cumulativeDistance = 0.0;

            Ensure();
            if (_totalLength <= 0f || _starts.Count == 0) return false;
            if (!_indexById.TryGetValue(trackId, out int index)) return false;

            var track = _tracks[index];
            if (track == null || track.SplineComputer == null) return false;

            double percent = track.SplineComputer.Project(position).percent;
            cumulativeDistance = _starts[index] + percent * track.Length();
            return true;
        }

        private void Ensure()
        {
            if (_totalLength > 0f) return;

            _starts.Clear();

            double sum = 0.0;
            for (int i = 0; i < _tracks.Count; i++)
            {
                _starts.Add(sum);
                sum += _tracks[i].Length();
            }

            if (sum > 0.0)
            {
                _totalLength = (float)sum;
            }
            else
            {
                // Splines have no samples yet; don't keep a table built from zero lengths.
                _starts.Clear();
            }
        }
    }
}
