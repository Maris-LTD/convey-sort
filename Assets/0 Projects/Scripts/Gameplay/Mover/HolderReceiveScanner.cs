using System.Collections.Generic;

namespace BallSort.Gameplay
{
    // Orders the holders whose receive window the mover swept this frame by the order the mover
    // actually meets them along the arc. A fast mover can span several windows in one frame, and
    // unordered iteration would let a downstream holder catch it before one it passed first.
    public class HolderReceiveScanner
    {
        private readonly List<Holder> _holders = new();
        private readonly List<double> _keys = new();

        private double _sweepLo;
        private double _sweepHi;
        private double _sweepStart;
        private double _trackLen;
        private bool _closed;
        private bool _isForward;

        public IReadOnlyList<Holder> Ordered => _holders;

        public void Begin(double sweepLo, double sweepHi, double trackLen, bool closed, bool isForward)
        {
            _holders.Clear();
            _keys.Clear();

            _sweepLo = sweepLo;
            _sweepHi = sweepHi;
            _trackLen = trackLen;
            _closed = closed;
            _isForward = isForward;
            _sweepStart = isForward ? sweepLo : sweepHi;
        }

        public void Add(Holder holder, double winMin, double winMax)
        {
            if (holder == null) return;
            if (!TryGetOverlapOffset(winMin, winMax, out double offset)) return;

            // Entry edge: the window boundary the mover reaches first given the flow direction.
            // A negative key means the mover was already past that edge when the sweep started,
            // so it sorts ahead of windows entered later in the same frame.
            double entry = (_isForward ? winMin : winMax) + offset;
            double key = _isForward ? entry - _sweepStart : _sweepStart - entry;

            int i = _holders.Count;
            _holders.Add(holder);
            _keys.Add(key);
            while (i > 0 && _keys[i - 1] > key)
            {
                _holders[i] = _holders[i - 1];
                _keys[i] = _keys[i - 1];
                i--;
            }
            _holders[i] = holder;
            _keys[i] = key;
        }

        // Interval overlap on the track. When closed, the window is tested at -trackLen/0/+trackLen
        // so a window straddling the seam still matches a sweep measured on either side of it. The
        // matching shift is returned so the entry edge is measured in the same frame of reference.
        private bool TryGetOverlapOffset(double winMin, double winMax, out double offset)
        {
            offset = 0.0;

            if (!_closed || _trackLen <= 0.0)
            {
                return _sweepHi >= winMin && _sweepLo <= winMax;
            }

            for (int k = -1; k <= 1; k++)
            {
                double off = k * _trackLen;
                if (_sweepHi >= winMin + off && _sweepLo <= winMax + off)
                {
                    offset = off;
                    return true;
                }
            }

            return false;
        }
    }
}
