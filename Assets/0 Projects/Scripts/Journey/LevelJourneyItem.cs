using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class LevelJourneyItem : MonoBehaviour, IJourneyItemAnimation, IPointerClickHandler
    {
        // Map ItemType → slot index trong _rewardItems / _rewardText.
        private static readonly Dictionary<ItemType, int> RewardSlot = new()
        {
            { ItemType.Coin, 0 },
            { ItemType.Live, 1 },
            { ItemType.Booster1, 2 },
            { ItemType.Booster2, 3 },
            { ItemType.Booster3, 4 },
            { ItemType.Booster4, 5 },
        };

        [SerializeField] private GameObject _bgDone;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Slider _levelProgressImage;
        [SerializeField] private Slider _sliderDoneImage;
        [SerializeField] private GameObject _lockObject;
        [SerializeField] private GameObject _tickObject;
        [SerializeField] private GameObject[] _rewardItems;
        [SerializeField] private TextMeshProUGUI[] _rewardText;
        [SerializeField] private Transform _previewLabel;
        [SerializeField] private TextMeshProUGUI _textPreview;
        [SerializeField] private TextMeshProUGUI _levelValueText;

        private int _index;
        private int _displayLevel;
        private int _prevDisplayLevel;
        private bool _canShowPreview;
        private int _cachedLevel;

        public void SetUp(LevelRewardJourney data, int displayLevel, int prevDisplayLevel, float progress, bool isUnlocked, bool isClaim, int index, int startLevel)
        {
            DOTween.Kill(_levelProgressImage);
            DOTween.Kill(_sliderDoneImage);
            DOTween.Kill(_previewLabel);
            _index = index;
            _displayLevel = displayLevel;
            _prevDisplayLevel = prevDisplayLevel;
            _cachedLevel = startLevel >= 0 ? startLevel : UserData.Level;
            _lockObject.SetActive(!isUnlocked);
            _tickObject.SetActive(isClaim);
            _bgDone.SetActive(isClaim);
            _levelText.text = displayLevel.ToString();
            _levelProgressImage.value = progress;
            _sliderDoneImage.value = progress >= 1f ? 1f : 0f;
            _previewLabel.localScale = Vector3.zero;
            _textPreview.text = isUnlocked ? "This reward has already been collected!" : "Pass this level to get this reward!";
            _canShowPreview = true;

            UpdateLevelValueTextVisibility();

            SetUpRewards(data);

            // Tránh double-subscribe khi item được tái sử dụng từ pool.
            JourneyController.OnRewardClaimed -= RefreshItem;
            JourneyController.OnRewardClaimed += RefreshItem;
        }

        private void UpdateLevelValueTextVisibility()
        {
            int currentLevel = UserData.Level;
            bool shouldShowText = currentLevel > _prevDisplayLevel && currentLevel <= _displayLevel;

            _levelValueText.transform.parent.gameObject.SetActive(shouldShowText);

            if (shouldShowText)
            {
                _levelValueText.text = currentLevel.ToString();
            }
        }

        private void SetUpRewards(LevelRewardJourney data)
        {
            foreach (var item in _rewardItems) item.SetActive(false);

            foreach (var reward in data.rewardData)
            {
                if (!RewardSlot.TryGetValue(reward.itemType, out int slot))
                    continue;

                _rewardItems[slot].SetActive(true);
                _rewardText[slot].text = reward.itemType == ItemType.Live
                    ? (reward.amount < 60 ? $"{reward.amount}m" : $"{reward.amount / 60}h")
                    : $"x{reward.amount}";
            }
        }

        /// Cập nhật trạng thái tick/lock sau khi user claim reward.
        private void RefreshItem()
        {
            int progressLevel = Mathf.Max(0, UserData.Level - 1);
            _lockObject.SetActive(progressLevel < _displayLevel);
            _tickObject.SetActive(_index < UserData.Data.journeyRewardClaimed);
            _bgDone.SetActive(_index < UserData.Data.journeyRewardClaimed);
        }

        private void OnDisable()
        {
            JourneyController.OnRewardClaimed -= RefreshItem;
        }

        public IEnumerator DoSliderAnimation(float value)
        {
            StopAllCoroutines();
            if (_levelProgressImage.value >= value) yield break;

            int startLevel = _cachedLevel;
            int endLevel = UserData.Level;
            _cachedLevel = endLevel;

            bool shouldShowText = endLevel > _prevDisplayLevel && endLevel <= _displayLevel;

            if (shouldShowText && !_levelValueText.transform.parent.gameObject.activeInHierarchy)
            {
                _levelValueText.transform.parent.gameObject.SetActive(true);
                _levelValueText.transform.parent.DOScale(1f, 0.3f).From(0f).SetEase(Ease.OutBack)
                    .SetTarget(_levelValueText.transform.parent.gameObject)
                    .SetLink(_levelValueText.transform.parent.gameObject);
            }

            // Animate slider
            _levelProgressImage.DOValue(value, 0.3f).SetEase(Ease.Linear)
                .SetLink(_levelProgressImage.gameObject).SetTarget(_levelProgressImage);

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

            // Hide text nếu level nằm ngoài range
            if (!shouldShowText && _levelValueText.transform.parent.gameObject.activeInHierarchy)
            {
                _levelValueText.transform.parent.gameObject.SetActive(false);
            }

            if (value >= 1f)
            {
                yield return _sliderDoneImage.DOValue(1f, 0.4f).SetEase(Ease.Linear)
                    .SetLink(_sliderDoneImage.gameObject).SetTarget(_sliderDoneImage);
                yield return new WaitForSeconds(0.4f);
            }
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (string.IsNullOrEmpty(_textPreview.text)) return;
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
