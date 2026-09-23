using System;
using System.Collections;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class ChapterJourneyItem : JourneyItemBase
    {
        [SerializeField] private Slider _progressImage;
        [SerializeField] private Slider _progressDoneImage;
        [SerializeField] private Image _chapterRewardImage;
        [SerializeField] private TextMeshProUGUI _chapterNameText;
        [SerializeField] private Button _buttonUseChapterReward;

        private int _chapterEnd;

        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly IGameUserData _userData;
        private readonly JourneySave _save = new();

        // Xem chú thích ở JourneyItemBase.RefreshItemHandler.
        private Action _imageChangeHandler;
        private Action ImageChangeHandler => _imageChangeHandler ??= OnImageChange;

        private void Awake()
        {
            // Listener gắn 1 lần cho cả đời item (item được pool nên Awake chỉ chạy 1 lần).
            // Trước đây RemoveAllListeners + lambda capture `index` chạy lại mỗi lần SetUp →
            // alloc closure + delegate mỗi spawn. Giờ đọc _index lúc click, luôn là giá trị mới.
            _buttonUseChapterReward.onClick.AddListener(OnUseChapterRewardClicked);
        }

        private void OnUseChapterRewardClicked()
        {
            _journeyController.ChangeImage(_index);
        }

        protected override Slider GetProgressSlider() => _progressImage;
        protected override int GetDisplayLevelEnd() => _chapterEnd;

        protected override void OnDisableEvents()
        {
            base.OnDisableEvents();
            JourneyController.OnImageChange -= ImageChangeHandler;
        }

        /// Cập nhật trạng thái tick (ảnh đang dùng) khi user đổi ảnh journey.
        private void OnImageChange()
        {
            _tickObject.SetActive(_save.ImageIndex == _index);
        }

        /// Cập nhật lock + nút dùng ảnh + tick sau khi user claim reward.
        protected override void OnRefreshItem()
        {
            int progressLevel = Mathf.Max(0, _userData.Level - 1);
            _lockObject.SetActive(progressLevel < _chapterEnd);
            _buttonUseChapterReward.gameObject.SetActive(_index < _save.RewardClaimed);
            _tickObject.SetActive(_save.ImageIndex == _index);
        }

        public void SetUp(ChapterRewardJourney data, int prevDisplayLevel, float progress, bool isUnlocked, bool isClaim, int index, int startLevel)
        {
            DOTween.Kill(_progressDoneImage);
            _chapterEnd = data.end;
            _progressDoneImage.value = progress >= 1f ? 1f : 0f;
            _chapterNameText.text = data.name;

            // Chapter default (ảnh 0) có sẵn từ đầu, không gắn với mốc level nào -> ẩn hẳn nhãn
            // thay vì để chuỗi rỗng, tránh còn trơ lại khung/nền của nhãn.
            bool showLevelRange = !data.IsDefaultChapter;
            _levelText.gameObject.SetActive(showLevelRange);
            if (showLevelRange)
                _levelText.text = JourneyTextCache.LevelRange(data.start, data.end);
            _chapterRewardImage.sprite = data.Sprite;
            _buttonUseChapterReward.gameObject.SetActive(isClaim);
            _previewText.text = isUnlocked ? "" : "Reach this level to unlock new chapter!";

            SetupBase(prevDisplayLevel, progress, isUnlocked, isClaim, index, startLevel);

            _tickObject.SetActive(_save.ImageIndex == index);

            JourneyController.OnImageChange -= ImageChangeHandler;
            JourneyController.OnImageChange += ImageChangeHandler;
        }

        protected override void OnSetUp()
        {
        }

        protected override IEnumerator OnAnimationComplete(float value)
        {
            if (value >= 1f)
                _progressDoneImage.value = 1f;
            yield break;
        }
    }
}
