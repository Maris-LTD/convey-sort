using Electron.Eject;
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
            // Build level reward TRƯỚC khi claim — OnClaimReward() sẽ advance
            // journeyRewardClaimed vượt qua các item level, nên phải gộp trước.
            bool hasPendingLevel = _journeyController.PendingLevelReward;
            var levelRewards = hasPendingLevel ? _journeyController.BuildLevelReward() : null;

            // Nhận chapter reward (đồng thời advance claimedIndex qua các level đã đạt).
            _journeyController.OnClaimReward();

            _journeyController.ChangeImage(_chapterRewardIndex);

            // Xong một chương = xong một vòng của journey. Phần thưởng KHÔNG log ở đây — nó đi
            // bằng resource_earn(source=journey) trong RewardGranter.
            BallSort.Analytics.GameFunnelAnalytics.EventComplete(
                VCGames.LiveOps.Analytics.Game.LiveopsEventId.Journey);

            Hide();

            // Sau đó nhận level reward (nếu có).
            if (hasPendingLevel && levelRewards != null && levelRewards.Count > 0)
            {
                var rewardPopup = _gamePopup.Show<RewardPopup>();
                rewardPopup.Setup("Journey Rewards!", 100, levelRewards.ToArray());
                RewardGranter.GrantAll(levelRewards, VCGames.LiveOps.Analytics.Game.Source.Journey, addToCache:true);
            }
        }
    }
}