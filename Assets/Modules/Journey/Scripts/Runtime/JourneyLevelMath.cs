using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.Journey
{
    public static class JourneyLevelMath
    {
        private static JourneyRewardData _source;
        private static int _nonLoopCount;
        private static int _lastNonLoopLevel;

        // dataIndex → display level. Trước đây mỗi lần spawn item phải quét ngược mảng rewards
        // 3-4 lần (prevDisplayLevel + trong LevelProgress + nhánh startProgress), mỗi lần tới
        // ~500 phần tử. Data là ScriptableObject bất biến lúc runtime nên memo được vô điều kiện.
        private static readonly Dictionary<int, int> DisplayLevelByIndex = new();

        /// Level của item non-loop cuối cùng — mốc để tính level của vùng loop.
        public static int LastNonLoopLevel
        {
            get
            {
                EnsureCache();
                return _lastNonLoopLevel;
            }
        }

        /// Level hiển thị: non-loop dùng data.level; loop cộng +10 liên tục.
        public static int DisplayLevel(LevelRewardJourney data, int dataIndex)
        {
            EnsureCache();
            return dataIndex < _nonLoopCount ? data.level : LoopLevel(dataIndex);
        }

        /// Level hiển thị chỉ từ dataIndex. Bỏ qua ChapterReward invalid (thiếu sprite).
        public static int DisplayLevelAt(int dataIndex)
        {
            if (dataIndex < 0) return 0;

            EnsureCache();

            if (DisplayLevelByIndex.TryGetValue(dataIndex, out int cached))
                return cached;

            int result = dataIndex < _nonLoopCount
                ? ScanBackwardForLevel(dataIndex)
                : LoopLevel(dataIndex);

            DisplayLevelByIndex[dataIndex] = result;
            return result;
        }

        /// Progress (fillAmount 0..1) cho level item, tính theo <paramref name="atLevel"/>.
        /// - atLevel >= displayLevel               → 1 (hoàn thành)
        /// - atLevel < prevItemLevel               → 0 (chưa tới)
        /// - prevItemLevel <= atLevel < displayLevel → linear giữa 2 level
        public static float LevelProgress(int dataIndex, int displayLevel, int atLevel)
        {
            if (atLevel >= displayLevel)
                return 1f;

            if (dataIndex == 0)
                return 0f;

            int prevItemLevel = DisplayLevelAt(dataIndex - 1);

            if (atLevel < prevItemLevel)
                return 0f;

            int deltaLevel = displayLevel - prevItemLevel;
            if (deltaLevel <= 0)
                return 0f;

            return Mathf.Clamp01((float)(atLevel - prevItemLevel) / deltaLevel);
        }

        /// Progress cho chapter item, tính từ mốc item trước đó (level hoặc chapter) tới data.end.
        /// - atLevel >= end                → 1 (hoàn thành)
        /// - atLevel <= prevItemLevel      → 0 (chưa tới)
        /// - prevItemLevel < atLevel < end → linear
        public static float ChapterProgress(ChapterRewardJourney data, int dataIndex, int atLevel)
        {
            if (atLevel >= data.end)
                return 1f;

            int prevItemLevel = dataIndex == 0 ? data.start : DisplayLevelAt(dataIndex - 1);

            if (atLevel <= prevItemLevel)
                return 0f;

            int delta = data.end - prevItemLevel;
            if (delta <= 0)
                return 0f;

            return Mathf.Clamp01((float)(atLevel - prevItemLevel) / delta);
        }

        private static int ScanBackwardForLevel(int dataIndex)
        {
            for (int i = dataIndex; i >= 0; i--)
            {
                var reward = _source.rewards[i];

                if (reward is ChapterRewardJourney chap)
                {
                    if (!chap.IsValid())
                        continue;
                    return chap.end;
                }

                if (reward is LevelRewardJourney lvl)
                    return lvl.level;
            }

            return 0;
        }

        private static int LoopLevel(int dataIndex)
        {
            int loopIndex = dataIndex - _nonLoopCount;
            return _lastNonLoopLevel + (loopIndex + 1) * 10;
        }

        private static void EnsureCache()
        {
            var data = JourneyController.Instance.RewardData;
            if (ReferenceEquals(data, _source)) return;

            _source = data;
            _nonLoopCount = data.rewards.Length;
            _lastNonLoopLevel = 0;
            DisplayLevelByIndex.Clear();

            for (int i = _nonLoopCount - 1; i >= 0; i--)
            {
                if (data.rewards[i] is LevelRewardJourney last)
                {
                    _lastNonLoopLevel = last.level;
                    break;
                }
            }
        }
    }
}
