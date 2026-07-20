using System.Collections;
using DG.Tweening;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class ChapterJourneyItem : MonoBehaviour, IJourneyItemAnimation
    {
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Image _progressImage;
        [SerializeField] private Image _progressDoneImage;
        [SerializeField] private GameObject _lockObject;
        [SerializeField] private GameObject _tickObject;
        [SerializeField] private TextMeshProUGUI _chapterNameText;
        [SerializeField] private Image _chapterRewardImage;
        [SerializeField] private Button _buttonUseChapterReward;

        private int _index;
        private int _chapterEnd;

        [Inject] private readonly IJourneyController _journeyController;

        private void OnDisable()
        {
            JourneyController.OnImageChange -= UpdateItem;
            JourneyController.OnRewardClaimed -= RefreshItem;
        }

        /// Cập nhật trạng thái tick (ảnh đang dùng) khi user đổi ảnh journey.
        private void UpdateItem()
        {
            _tickObject.SetActive(UserData.Data.journeyImageIndex == _index);
        }

        /// Cập nhật lock + nút dùng ảnh + tick sau khi user claim reward.
        private void RefreshItem()
        {
            int progressLevel = Mathf.Max(0, UserData.Level - 1);
            _lockObject.SetActive(progressLevel < _chapterEnd);
            _buttonUseChapterReward.gameObject.SetActive(_index < UserData.Data.journeyRewardClaimed);
            _tickObject.SetActive(UserData.Data.journeyImageIndex == _index);
        }

        public void SetUp(ChapterRewardJourney data, float progress, bool isUnlocked, bool isClaim, int index)
        {
            DOTween.Kill(_progressImage);
            DOTween.Kill(_progressDoneImage);
            _index = index;
            _chapterEnd = data.end;
            _progressImage.fillAmount = progress;
            _progressDoneImage.fillAmount = progress >= 1f ? 1f : 0f;
            _lockObject.SetActive(!isUnlocked);
            _chapterNameText.text = data.name;
            _levelText.text = $"Level {data.start} - {data.end}";
            _chapterRewardImage.sprite = data.Sprite;
            _buttonUseChapterReward.gameObject.SetActive(isClaim);
            _tickObject.SetActive(UserData.Data.journeyImageIndex == index);

            _buttonUseChapterReward.onClick.RemoveAllListeners();
            _buttonUseChapterReward.onClick.AddListener(() => _journeyController.ChangeImage(index));

            // Tránh double-subscribe khi item được tái sử dụng từ pool.
            JourneyController.OnImageChange -= UpdateItem;
            JourneyController.OnImageChange += UpdateItem;
            JourneyController.OnRewardClaimed -= RefreshItem;
            JourneyController.OnRewardClaimed += RefreshItem;
        }

        public IEnumerator DoSliderAnimation(float value)
        {
            StopAllCoroutines();
            if (_progressImage.fillAmount >= value) yield break;
            _progressImage.DOFillAmount(value, 0.3f).SetEase(Ease.Linear).SetLink(_progressImage.gameObject).SetTarget(_progressImage);
            yield return new WaitForSeconds(0.3f);
            if (value >= 1f)
            {
                _progressDoneImage.DOFillAmount(1f, 0.9f).SetEase(Ease.Linear).SetLink(_progressDoneImage.gameObject).SetTarget(_progressDoneImage);
                yield return new WaitForSeconds(0.9f);
            }
        }
    }
}