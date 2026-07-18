using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class LevelJourneyItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Image _levelProgressImage;
        [SerializeField] private GameObject _sliderDoneImage;
        [SerializeField] private GameObject _lockObject;
        [SerializeField] private GameObject _tickObject;
        [SerializeField] private GameObject[] _rewardItems;
        [SerializeField] private TextMeshProUGUI[] _rewardText;

        public void SetUp(LevelRewardJourney data, int displayLevel, float progress, bool isUnlocked, bool isClaim)
        {
            _lockObject.SetActive(!isUnlocked);
            _tickObject.SetActive(isClaim);
            _levelText.text = displayLevel.ToString();
            _levelProgressImage.fillAmount = progress;
            _sliderDoneImage.SetActive(progress >= 1f);

            foreach (var item in _rewardItems) item.SetActive(false);
            foreach (var reward in data.rewardData)
            {
                switch (reward.itemType)
                {
                    case ItemType.Coin:
                        _rewardItems[0].SetActive(true);
                        _rewardText[0].text = $"x{reward.amount}";
                        break;
                    case ItemType.Live:
                        _rewardItems[1].SetActive(true);
                        _rewardText[1].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster1:
                        _rewardItems[2].SetActive(true);
                        _rewardText[2].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster2:
                        _rewardItems[3].SetActive(true);
                        _rewardText[3].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster3:
                        _rewardItems[4].SetActive(true);
                        _rewardText[4].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster4:
                        _rewardItems[5].SetActive(true);
                        _rewardText[5].text = $"x{reward.amount}";
                        break;
                }
            }
        }
    }
}
