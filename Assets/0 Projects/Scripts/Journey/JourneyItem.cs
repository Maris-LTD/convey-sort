using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    public class JourneyItem : MonoBehaviour
    {
        [SerializeField] private LevelJourneyItem _levelRewardItem;
        [SerializeField] private ChapterJourneyItem _chapterRewardItem;

        [SerializeField, HideInInspector] private RectTransform _rectTransform;
        
        public RectTransform RectTransform => _rectTransform;

        private void OnValidate()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public int ItemIndex { get; set; }

        public void SetUp(RewardJourney data, int index, bool isClaim)
        {
            int userLevel = UserData.Data.level;

            if (data is ChapterRewardJourney chapterData)
            {
                _chapterRewardItem.gameObject.SetActive(true);
                float progress = CalculateChapterProgress(chapterData, index);
                bool isUnlocked = userLevel >= chapterData.end;
                _chapterRewardItem.SetUp(chapterData, progress, isUnlocked, isClaim);
            }
            else
            {
                _chapterRewardItem.gameObject.SetActive(false);
            }

            if (data is LevelRewardJourney levelData)
            {
                _levelRewardItem.gameObject.SetActive(true);
                int displayLevel = CalculateDisplayLevel(levelData, index);
                float progress = CalculateLevelProgress(index, displayLevel);
                bool isUnlocked = userLevel >= displayLevel;
                _levelRewardItem.SetUp(levelData, displayLevel, progress, isUnlocked, isClaim);
            }
            else
            {
                _levelRewardItem.gameObject.SetActive(false);
            }
        }

        // ─── Level calculations ─────────────────────────────────────────────────

        /// Level hiển thị: non-loop dùng data.level; loop cộng +10 liên tục.
        private int CalculateDisplayLevel(LevelRewardJourney data, int dataIndex)
        {
            var controller = JourneyController.Instance;
            int nonLoopCount = controller.RewardData.rewards.Length;
            if (dataIndex < nonLoopCount)
                return data.level;

            return CalcLoopLevel(dataIndex, nonLoopCount, controller);
        }

        /// Level hiển thị chỉ từ dataIndex (tự lấy data từ controller).
        private int CalculateDisplayLevelByIndex(int dataIndex)
        {
            var controller = JourneyController.Instance;
            int nonLoopCount = controller.RewardData.rewards.Length;

            if (dataIndex < nonLoopCount)
            {
                var reward = controller.RewardData.rewards[dataIndex];
                if (reward is LevelRewardJourney lvl)
                    return lvl.level;
                if (reward is ChapterRewardJourney chap)
                    return chap.end;
                return 0;
            }

            return CalcLoopLevel(dataIndex, nonLoopCount, controller);
        }

        private int CalcLoopLevel(int dataIndex, int nonLoopCount, JourneyController controller)
        {
            int loopIndex = dataIndex - nonLoopCount;

            int lastNonLoopLevel = 0;
            for (int i = nonLoopCount - 1; i >= 0; i--)
            {
                if (controller.RewardData.rewards[i] is LevelRewardJourney last)
                {
                    lastNonLoopLevel = last.level;
                    break;
                }
            }

            return lastNonLoopLevel + (loopIndex + 1) * 10;
        }

        // ─── Progress calculations ──────────────────────────────────────────────

        /// Progress (fillAmount 0..1) cho level item.
        /// - userLevel >= itemLevel                 → 1 (hoàn thành)
        /// - userLevel < prevItemLevel              → 0 (chưa tới)
        /// - prevItemLevel <= userLevel < itemLevel → linear giữa 2 level
        private float CalculateLevelProgress(int dataIndex, int displayLevel)
        {
            int userLevel = UserData.Data.level;

            if (userLevel >= displayLevel)
                return 1f;

            if (dataIndex == 0)
                return 0f;

            int prevItemLevel = CalculateDisplayLevelByIndex(dataIndex - 1);

            if (userLevel < prevItemLevel)
                return 0f;

            int deltaLevel = displayLevel - prevItemLevel;
            if (deltaLevel <= 0)
                return 0f;

            return Mathf.Clamp01((float)(userLevel - prevItemLevel) / deltaLevel);
        }

        /// Progress (fillAmount 0..1) cho chapter item, tính từ mốc item trước đó (level hoặc chapter) tới data.end.
        /// - userLevel >= end           → 1 (hoàn thành)
        /// - userLevel <= prevItemLevel → 0 (chưa tới)
        /// - prevItemLevel < userLevel < end → linear
        private float CalculateChapterProgress(ChapterRewardJourney data, int dataIndex)
        {
            int userLevel = UserData.Data.level;

            if (userLevel >= data.end)
                return 1f;

            int prevItemLevel = dataIndex == 0 ? data.start : CalculateDisplayLevelByIndex(dataIndex - 1);

            if (userLevel <= prevItemLevel)
                return 0f;

            int delta = data.end - prevItemLevel;
            if (delta <= 0)
                return 0f;

            return Mathf.Clamp01((float)(userLevel - prevItemLevel) / delta);
        }
    }
}
