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

        /// Component animation đang active (level hoặc chapter).
        public IJourneyItemAnimation ActiveAnimation
        {
            get
            {
                if (_levelRewardItem.gameObject.activeSelf) return _levelRewardItem;
                if (_chapterRewardItem.gameObject.activeSelf) return _chapterRewardItem;
                return null;
            }
        }

        /// Setup item. Slider fill được đặt theo progress tại <paramref name="startLevel"/> (trạng thái cũ).
        /// Nếu startLevel < 0 (chưa cache) → set fill = target (không cần animate lần đầu).
        /// Trả về target progress tại level hiện tại của user (dùng để animate tới).
        public float SetUp(RewardJourney data, int index, bool isClaim, int startLevel)
        {
            int progressLevel = Mathf.Max(0, UserData.Level - 1); // progress tính tại level-1
            int startProgressLevel = Mathf.Max(0, startLevel - 1);
            float targetProgress = 0f;

            // prevDisplayLevel dùng chung cho cả chapter lẫn level item
            int prevDisplayLevel = index == 0 ? 0 : CalculateDisplayLevelByIndex(index - 1);
            if (!data.IsValid())
            {
                _chapterRewardItem.gameObject.SetActive(false);
                _levelRewardItem.gameObject.SetActive(false);
                return targetProgress;
            }

            if (data is ChapterRewardJourney chapterData)
            {
                // Bỏ qua chapter data thiếu sprite
                if (!chapterData.IsValid())
                {
                    _chapterRewardItem.gameObject.SetActive(false);
                }
                else
                {
                    _chapterRewardItem.gameObject.SetActive(true);
                    targetProgress = CalculateChapterProgress(chapterData, index, progressLevel);
                    float startProgress = startLevel < 0 ? targetProgress : CalculateChapterProgress(chapterData, index, startProgressLevel);
                    bool isUnlocked = progressLevel >= chapterData.end;
                    _chapterRewardItem.SetUp(chapterData, prevDisplayLevel, startProgress, isUnlocked, isClaim, index, startLevel);
                }
            }
            else
            {
                _chapterRewardItem.gameObject.SetActive(false);
            }

            if (data is LevelRewardJourney levelData)
            {
                _levelRewardItem.gameObject.SetActive(true);
                int displayLevel = CalculateDisplayLevel(levelData, index);
                targetProgress = CalculateLevelProgress(index, displayLevel, progressLevel);
                float startProgress = startLevel < 0 ? targetProgress : CalculateLevelProgress(index, displayLevel, startProgressLevel);
                bool isUnlocked = progressLevel >= displayLevel;
                _levelRewardItem.SetUp(levelData, displayLevel, prevDisplayLevel, startProgress, isUnlocked, isClaim, index, startLevel);
            }
            else
            {
                _levelRewardItem.gameObject.SetActive(false);
            }

            return targetProgress;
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
        /// Bỏ qua item chapterreward nếu invalid (thiếu sprite).
        private int CalculateDisplayLevelByIndex(int dataIndex)
        {
            var controller = JourneyController.Instance;
            int nonLoopCount = controller.RewardData.rewards.Length;

            if (dataIndex < nonLoopCount)
            {
                // Quét ngược tìm item valid cuối cùng trước dataIndex
                for (int i = dataIndex; i >= 0; i--)
                {
                    var reward = controller.RewardData.rewards[i];
                    if (reward is ChapterRewardJourney chap)
                    {
                        // Skip chapter invalid
                        if (!chap.IsValid())
                            continue;
                        return chap.end;
                    }
                    if (reward is LevelRewardJourney lvl)
                        return lvl.level;
                }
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

        /// Progress (fillAmount 0..1) cho level item, tính theo <paramref name="atLevel"/>.
        /// - atLevel >= itemLevel                 → 1 (hoàn thành)
        /// - atLevel < prevItemLevel              → 0 (chưa tới)
        /// - prevItemLevel <= atLevel < itemLevel → linear giữa 2 level
        private float CalculateLevelProgress(int dataIndex, int displayLevel, int atLevel)
        {
            if (atLevel >= displayLevel)
                return 1f;

            if (dataIndex == 0)
                return 0f;

            int prevItemLevel = CalculateDisplayLevelByIndex(dataIndex - 1);

            if (atLevel < prevItemLevel)
                return 0f;

            int deltaLevel = displayLevel - prevItemLevel;
            if (deltaLevel <= 0)
                return 0f;

            return Mathf.Clamp01((float)(atLevel - prevItemLevel) / deltaLevel);
        }

        /// Progress (fillAmount 0..1) cho chapter item, tính từ mốc item trước đó (level hoặc chapter) tới data.end.
        /// - atLevel >= end           → 1 (hoàn thành)
        /// - atLevel <= prevItemLevel → 0 (chưa tới)
        /// - prevItemLevel < atLevel < end → linear
        private float CalculateChapterProgress(ChapterRewardJourney data, int dataIndex, int atLevel)
        {
            if (atLevel >= data.end)
                return 1f;

            int prevItemLevel = dataIndex == 0 ? data.start : CalculateDisplayLevelByIndex(dataIndex - 1);

            if (atLevel <= prevItemLevel)
                return 0f;

            int delta = data.end - prevItemLevel;
            if (delta <= 0)
                return 0f;

            return Mathf.Clamp01((float)(atLevel - prevItemLevel) / delta);
        }
    }
}
