using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class ChapterJourneyItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Image _progressImage;
        [SerializeField] private GameObject _lockObject;
        [SerializeField] private GameObject _tickObject;
        [SerializeField] private TextMeshProUGUI _chapterNameText;
        [SerializeField] private Image _chapterRewardImage;
        [SerializeField] private Button _buttonUseChapterReward;

        public void SetUp(ChapterRewardJourney data, float progress, bool isUnlocked, bool isClaim)
        {
            _progressImage.fillAmount = progress;
            _lockObject.SetActive(!isUnlocked);
            _tickObject.SetActive(isClaim);
            _chapterNameText.text = data.name;
            _levelText.text = $"Level {data.start} - {data.end}";
            _chapterRewardImage.sprite = data.Sprite;
        }
    }
}
