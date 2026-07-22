using System.Collections;
using DG.Tweening;
using Electron.Eject;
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

        protected override Slider GetProgressSlider() => _progressImage;
        protected override int GetDisplayLevelEnd() => _chapterEnd;

        protected override void OnDisableEvents()
        {
            base.OnDisableEvents();
            JourneyController.OnImageChange -= OnImageChange;
        }

        /// Cập nhật trạng thái tick (ảnh đang dùng) khi user đổi ảnh journey.
        private void OnImageChange()
        {
            _tickObject.SetActive(UserData.Data.journeyImageIndex == _index);
        }

        /// Cập nhật lock + nút dùng ảnh + tick sau khi user claim reward.
        protected override void OnRefreshItem()
        {
            int progressLevel = Mathf.Max(0, UserData.Level - 1);
            _lockObject.SetActive(progressLevel < _chapterEnd);
            _buttonUseChapterReward.gameObject.SetActive(_index < UserData.Data.journeyRewardClaimed);
            _tickObject.SetActive(UserData.Data.journeyImageIndex == _index);
        }

        public void SetUp(ChapterRewardJourney data, int prevDisplayLevel, float progress, bool isUnlocked, bool isClaim, int index, int startLevel)
        {
            DOTween.Kill(_progressDoneImage);
            _chapterEnd = data.end;
            _progressDoneImage.value = progress >= 1f ? 1f : 0f;
            _chapterNameText.text = data.name;
            _levelText.text = $"Level {data.start} - {data.end}";
            _chapterRewardImage.sprite = data.Sprite;
            _buttonUseChapterReward.gameObject.SetActive(isClaim);
            _previewText.text = isUnlocked ? "" : "Reach this level to unlock new chapter!";

            _buttonUseChapterReward.onClick.RemoveAllListeners();
            _buttonUseChapterReward.onClick.AddListener(() => _journeyController.ChangeImage(index));

            SetupBase(prevDisplayLevel, progress, isUnlocked, isClaim, index, startLevel);

            _tickObject.SetActive(UserData.Data.journeyImageIndex == index);

            JourneyController.OnImageChange -= OnImageChange;
            JourneyController.OnImageChange += OnImageChange;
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
