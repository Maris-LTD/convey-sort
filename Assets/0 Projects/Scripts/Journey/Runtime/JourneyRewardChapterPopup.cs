using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    [PopupPath("UI/Popups/JourneyRewardChapterPopup")]
    public class JourneyRewardChapterPopup : PopupBase
    {
        [SerializeField] private Image _rewardImage;
        [SerializeField] private TextMeshProUGUI _chapterNameText;
        [SerializeField] private TextMeshProUGUI _levelRangeText;
        [SerializeField] private Button _claimButton;

        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IRewardGranter _rewardGranter;
        [Inject] private readonly IRewardPresenter _rewardPresenter;
        [Inject] private readonly IGameAnalytics _analytics;

        private int _chapterRewardIndex;

        private void Start()
        {
            _claimButton.onClick.AddListener(OnClaimReward);
        }

        public void SetUpReward(int index)
        {
            if (_journeyController.GetRewardJourney(index) is ChapterRewardJourney chapterReward)
            {
                _chapterRewardIndex = index;
                _rewardImage.sprite = chapterReward.Sprite;
                _chapterNameText.text = chapterReward.name;
                _levelRangeText.text = $"Level {chapterReward.start} - {chapterReward.end}";

                if (chapterReward.start == 0 && chapterReward.end == 0)
                {
                    _levelRangeText.gameObject.SetActive(false);
                }
                else
                {
                    _levelRangeText.gameObject.SetActive(true);
                }
                
                return;
            }

            Hide();
        }

        private void OnClaimReward()
        {
            bool hasPendingLevel = _journeyController.PendingLevelReward;
            var levelRewards = hasPendingLevel ? _journeyController.BuildLevelReward() : null;

            _journeyController.OnClaimReward();

            _journeyController.ChangeImage(_chapterRewardIndex);

            _analytics?.EventComplete(JourneyIds.Event);

            Hide();

            if (hasPendingLevel && levelRewards != null && levelRewards.Count > 0)
            {
                _rewardPresenter.ShowRewards("Journey Rewards!", 100, levelRewards.ToArray());
                _rewardGranter?.GrantAll(levelRewards, JourneyIds.Source, addToCache:true);
            }
        }
    }
}