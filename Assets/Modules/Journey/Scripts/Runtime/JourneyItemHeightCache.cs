using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Journey
{
    /// Prefab JourneyRewardItem: root có VerticalLayoutGroup + ContentSizeFitter(preferred) và
    /// bật đúng 1 trong 2 child (level / chapter), child thì size cố định (hàng reward là
    /// HorizontalLayoutGroup nên số reward chỉ đổi bề rộng). Height vì vậy chỉ có 3 giá trị theo
    /// loại → chỉ cần ForceRebuildLayoutImmediate 1 lần cho mỗi loại, thay vì mỗi lần spawn.
    public class JourneyItemHeightCache
    {
        private enum Kind
        {
            None = 0,
            Level = 1,
            Chapter = 2
        }

        private const int KIND_COUNT = 3;
        private const int SAMPLE_CAP = 4096;   // chặn _sum phình to làm mất độ chính xác float

        private readonly float[] _heights = new float[KIND_COUNT];
        private float _measuredWidth = -1f;
        private float _sum;
        private int _count;

        /// Height trung bình theo SỐ LẦN SPAWN (không phải theo loại) — phản ánh đúng tỉ lệ
        /// level/chapter thực tế user cuộn qua, nên dùng được để estimate content height.
        /// Trả 0 khi chưa đo được gì.
        public float Average => _count > 0 ? _sum / _count : 0f;

        /// Height là kết quả của layout nên chỉ chắc chắn còn đúng khi bề rộng content không đổi.
        public void InvalidateIfWidthChanged(float width)
        {
            if (Mathf.Approximately(width, _measuredWidth)) return;

            _measuredWidth = width;
            for (int i = 0; i < KIND_COUNT; i++)
                _heights[i] = 0f;
            _sum = 0f;
            _count = 0;
        }

        public float Measure(RewardJourney reward, RectTransform rt)
        {
            int kind = (int)GetKind(reward);
            float h = _heights[kind];

            if (h <= 0f)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
                h = rt.rect.height;

                // Layout chưa dựng xong (canvas chưa build) — không cache giá trị rác.
                if (h <= 0f) return h;

                _heights[kind] = h;
            }

            if (_count >= SAMPLE_CAP)
            {
                _sum = Average * (SAMPLE_CAP / 2);
                _count = SAMPLE_CAP / 2;
            }

            _sum += h;
            _count++;
            return h;
        }

        private static Kind GetKind(RewardJourney reward)
        {
            if (reward == null || !reward.IsValid()) return Kind.None;
            if (reward is ChapterRewardJourney) return Kind.Chapter;
            if (reward is LevelRewardJourney) return Kind.Level;
            return Kind.None;
        }
    }
}
