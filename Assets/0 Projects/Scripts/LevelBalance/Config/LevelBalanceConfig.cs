using System.Collections.Generic;
using UnityEngine;

namespace BallSort.LevelBalance
{
    public class LevelBalanceConfig
    {
        private readonly List<LevelRange> _ranges;
        private readonly LevelBalanceEntry[][] _entries;

        public LevelBalanceConfig(List<LevelRange> ranges, LevelBalanceEntry[][] entries)
        {
            _ranges = ranges;
            _entries = entries;
        }

        public int RetryCount => _entries.Length;
        public int RangeCount => _ranges.Count;

        public static string DescribeAttempt(int attemptIndex)
        {
            return attemptIndex <= 0 ? "lượt chơi đầu" : $"retry thứ {attemptIndex}";
        }

        // attemptIndex 0 = lượt chơi đầu, luôn giữ nguyên level. Cặp đoạn đầu của config ứng với retry 1.
        public LevelBalanceEntry Resolve(int level, int attemptIndex)
        {
            if (attemptIndex <= 0) return LevelBalanceEntry.None;
            if (_ranges.Count == 0 || _entries.Length == 0) return LevelBalanceEntry.None;

            var row = _entries[Mathf.Clamp(attemptIndex - 1, 0, _entries.Length - 1)];
            int rangeIndex = IndexOfRange(level);
            if (rangeIndex < 0 || rangeIndex >= row.Length) return LevelBalanceEntry.None;

            return row[rangeIndex] ?? LevelBalanceEntry.None;
        }

        private int IndexOfRange(int level)
        {
            for (int i = 0; i < _ranges.Count; i++)
            {
                if (_ranges[i].Contains(level)) return i;
            }

            return level < _ranges[0].From ? 0 : _ranges.Count - 1;
        }
    }
}
