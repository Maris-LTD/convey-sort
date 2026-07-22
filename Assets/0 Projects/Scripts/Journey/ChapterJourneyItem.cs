using System.Collections;
using DG.Tweening;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class ChapterJourneyItem : MonoBehaviour, IJourneyItemAnimation,IPointerClickHandler
    {
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Slider _progressImage;
        [SerializeField] private Slider _progressDoneImage;
        [SerializeField] private GameObject _lockObject;
        [SerializeField] private GameObject _tickObject;
        [SerializeField] private TextMeshProUGUI _chapterNameText;
        [SerializeField] private Image _chapterRewardImage;
        [SerializeField] private Button _buttonUseChapterReward;
        [SerializeField] private Transform _previewLabel;
        [SerializeField] private TextMeshProUGUI _previewText;
        [SerializeField] private TextMeshProUGUI _levelValueText;

        private int _index;
        private int _prevDisplayLevel;
        private int _chapterEnd;
        private bool _canShowPreview;
        private int _cachedLevel;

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

        public void SetUp(ChapterRewardJourney data, int prevDisplayLevel, float progress, bool isUnlocked, bool isClaim, int index, int startLevel)
        {
            DOTween.Kill(_progressImage);
            DOTween.Kill(_progressDoneImage);
            DOTween.Kill(_previewLabel);
            _index = index;
            _prevDisplayLevel = prevDisplayLevel;
            _chapterEnd = data.end;
            _cachedLevel = startLevel >= 0 ? startLevel : UserData.Level;
            _progressImage.value = progress;
            _progressDoneImage.value = progress >= 1f ? 1f : 0f;

            _lockObject.SetActive(!isUnlocked);
            _chapterNameText.text = data.name;
            _levelText.text = $"Level {data.start} - {data.end}";
            _chapterRewardImage.sprite = data.Sprite;
            _buttonUseChapterReward.gameObject.SetActive(isClaim);
            _tickObject.SetActive(UserData.Data.journeyImageIndex == index);

            UpdateLevelValueTextVisibility();

            _buttonUseChapterReward.onClick.RemoveAllListeners();
            _buttonUseChapterReward.onClick.AddListener(() => _journeyController.ChangeImage(index));
            _previewLabel.localScale = Vector3.zero;
            _previewText.text = isUnlocked ? "" : "Reach this level to unlock new chapter!";
            _canShowPreview = true;

            // Tránh double-subscribe khi item được tái sử dụng từ pool.
            JourneyController.OnImageChange -= UpdateItem;
            JourneyController.OnImageChange += UpdateItem;
            JourneyController.OnRewardClaimed -= RefreshItem;
            JourneyController.OnRewardClaimed += RefreshItem;
        }

        private void UpdateLevelValueTextVisibility()
        {
            int currentLevel = UserData.Level;
            bool shouldShowText = currentLevel > _prevDisplayLevel && currentLevel <= _chapterEnd;

            _levelValueText.transform.parent.gameObject.SetActive(shouldShowText);

            if (shouldShowText)
            {
                _levelValueText.text = currentLevel.ToString();
            }
        }

        public IEnumerator DoSliderAnimation(float value)
        {
            StopAllCoroutines();
            if (_progressImage.value >= value) yield break;

            int startLevel = _cachedLevel;
            int endLevel = UserData.Level;
            _cachedLevel = endLevel;

            bool shouldShowText = endLevel > _prevDisplayLevel && endLevel <= _chapterEnd;

            if (shouldShowText && !_levelValueText.transform.parent.gameObject.activeInHierarchy)
            {
                _levelValueText.transform.parent.gameObject.SetActive(true);
                _levelValueText.transform.parent.DOScale(1f, 0.3f).From(0f).SetEase(Ease.OutBack).SetTarget(_levelValueText.transform.parent.gameObject).SetLink(_levelValueText.transform.parent.gameObject);
            }

            // Animate slider
            _progressImage.DOValue(value, 0.3f).SetEase(Ease.Linear).SetLink(_progressImage.gameObject).SetTarget(_progressImage);

            // Animate text từ startLevel -> endLevel
            if (shouldShowText && startLevel < endLevel)
            {
                int displayLevel = startLevel;
                DOTween.To(() => displayLevel, x => displayLevel = x, endLevel, 0.3f)
                    .SetEase(Ease.Linear)
                    .OnUpdate(() => _levelValueText.text = displayLevel.ToString())
                    .SetTarget(_levelValueText)
                    .SetLink(_levelValueText.gameObject);
            }

            yield return new WaitForSeconds(0.3f);

            // Hide text nếu level vượt quá range
            if (!shouldShowText && _levelValueText.transform.parent.gameObject.activeInHierarchy)
            {
                _levelValueText.transform.parent.gameObject.SetActive(false);
            }

            if (value >= 1f)
            {
                _progressDoneImage.value = 1f;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (string.IsNullOrEmpty(_previewText.text)) return;
            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
            if (!_canShowPreview) return;
            _canShowPreview = false;
            DOTween.Sequence().
                Append(_previewLabel.DOScale(1f,0.3f).SetEase(Ease.OutBack).SetLink(_previewLabel.gameObject).SetTarget(_previewLabel)).
                AppendInterval(1f).
                Append(_previewLabel.DOScale(0f, 0.3f).SetEase(Ease.InBack).SetLink(_previewLabel.gameObject).SetTarget(_previewLabel)).
                AppendCallback(()=>_canShowPreview = true);
        }
    }
}