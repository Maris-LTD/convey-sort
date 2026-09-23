using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Economy;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class LevelJourneyItem : JourneyItemBase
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
        [SerializeField] private Slider _levelProgressImage;
        [SerializeField] private Slider _sliderDoneImage;
        [SerializeField] private GameObject[] _rewardItems;
        [SerializeField] private TextMeshProUGUI[] _rewardText;
        [Inject] private readonly IGameUserData _userData;
        private readonly JourneySave _save = new();

        private int _displayLevel;

        public void SetUp(LevelRewardJourney data, int displayLevel, int prevDisplayLevel, float progress, bool isUnlocked, bool isClaim, int index, int startLevel)
        {
            _displayLevel = displayLevel;
            _bgDone.SetActive(isClaim);
            _levelText.text = JourneyTextCache.Number(displayLevel);
            _sliderDoneImage.value = progress >= 1f ? 1f : 0f;
            _previewText.text = isUnlocked ? "This reward has already been collected!" : "Pass this level to get this reward!";

            SetUpRewards(data);
            SetupBase(prevDisplayLevel, progress, isUnlocked, isClaim, index, startLevel);
        }

        protected override Slider GetProgressSlider() => _levelProgressImage;
        protected override int GetDisplayLevelEnd() => _displayLevel;

        protected override void OnSetUp()
        {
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
                    ? JourneyTextCache.Duration(reward.amount)
                    : JourneyTextCache.Amount(reward.amount);
            }
        }

        protected override void OnRefreshItem()
        {
            int progressLevel = Mathf.Max(0, _userData.Level - 1);
            _lockObject.SetActive(progressLevel < _displayLevel);
            _tickObject.SetActive(_index < _save.RewardClaimed);
            _bgDone.SetActive(_index < _save.RewardClaimed);
        }

        protected override IEnumerator OnAnimationComplete(float value)
        {
            if (value >= 1f)
            {
                yield return _sliderDoneImage.DOValue(1f, 0.4f).SetEase(Ease.Linear)
                    .SetLink(_sliderDoneImage.gameObject).SetTarget(_sliderDoneImage);
                yield return new WaitForSeconds(0.4f);
            }
        }
    }
}
