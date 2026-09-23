using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    public class JourneyItem : MonoBehaviour
    {
        [SerializeField] private LevelJourneyItem _levelRewardItem;
        [SerializeField] private ChapterJourneyItem _chapterRewardItem;
        [Inject] private readonly IGameUserData _userData;

        [SerializeField, HideInInspector] private RectTransform _rectTransform;
        
        public RectTransform RectTransform
        {
            get
            {
                // OnValidate chỉ chạy trong editor — prefab chưa từng được validate lại sẽ
                // serialize null. Fallback để runtime không NRE.
                if (_rectTransform == null) _rectTransform = GetComponent<RectTransform>();
                return _rectTransform;
            }
        }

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
            int progressLevel = Mathf.Max(0, _userData.Level - 1); // progress tính tại level-1
            int startProgressLevel = Mathf.Max(0, startLevel - 1);
            float targetProgress = 0f;

            // prevDisplayLevel dùng chung cho cả chapter lẫn level item
            int prevDisplayLevel = index == 0 ? 0 : JourneyLevelMath.DisplayLevelAt(index - 1);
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
                    targetProgress = JourneyLevelMath.ChapterProgress(chapterData, index, progressLevel);
                    float startProgress = startLevel < 0 ? targetProgress : JourneyLevelMath.ChapterProgress(chapterData, index, startProgressLevel);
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
                int displayLevel = JourneyLevelMath.DisplayLevel(levelData, index);
                targetProgress = JourneyLevelMath.LevelProgress(index, displayLevel, progressLevel);
                float startProgress = startLevel < 0 ? targetProgress : JourneyLevelMath.LevelProgress(index, displayLevel, startProgressLevel);
                bool isUnlocked = progressLevel >= displayLevel;
                _levelRewardItem.SetUp(levelData, displayLevel, prevDisplayLevel, startProgress, isUnlocked, isClaim, index, startLevel);
            }
            else
            {
                _levelRewardItem.gameObject.SetActive(false);
            }

            return targetProgress;
        }
    }
}
