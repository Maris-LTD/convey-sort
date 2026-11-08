using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyTasks
{
    public class DailyChestMilestoneView : MonoBehaviour
    {
        [SerializeField] private Image chestIconImage;
        [SerializeField] private TMP_Text pointsText;
        [SerializeField] private Button chestButton;
        [SerializeField] private GameObject lockedState;
        [SerializeField] private GameObject claimableState;
        [SerializeField] private GameObject claimedState;
        [SerializeField] private Image rewardIconImage;
        [SerializeField] private TMP_Text rewardAmountText;

        private Action<string> _onClaim;

        public string MilestoneId { get; private set; }
        public int RequiredPoints { get; private set; }
        public DailyChestState State { get; private set; }
        public Button ChestButton => chestButton;
        public string PointsText => pointsText != null ? pointsText.text : string.Empty;
        public Sprite ChestIcon => chestIconImage != null ? chestIconImage.sprite : null;
        public Sprite RewardIcon => rewardIconImage != null ? rewardIconImage.sprite : null;
        public string RewardAmountText => rewardAmountText != null ? rewardAmountText.text : string.Empty;

        private void Awake()
        {
            AttachClickListener();
        }

        public void Bind(
            DailyChestMilestone milestone,
            DailyChestState state,
            Sprite chestIcon,
            Sprite rewardIcon,
            Action<string> onClaim)
        {
            if (milestone == null)
                return;

            MilestoneId = milestone.milestoneId;
            RequiredPoints = milestone.requiredPoints;
            State = state;
            _onClaim = onClaim;
            AttachClickListener();

            if (pointsText != null)
                pointsText.text = milestone.requiredPoints.ToString();

            if (chestIconImage != null && chestIcon != null)
                chestIconImage.sprite = chestIcon;

            if (rewardAmountText != null)
                rewardAmountText.text = milestone.reward != null ? milestone.reward.amount.ToString() : string.Empty;

            if (rewardIconImage != null && rewardIcon != null)
                rewardIconImage.sprite = rewardIcon;

            if (lockedState != null)
                lockedState.SetActive(state == DailyChestState.Locked);

            if (claimableState != null)
                claimableState.SetActive(state == DailyChestState.Claimable);

            if (claimedState != null)
                claimedState.SetActive(state == DailyChestState.Claimed);

            if (chestButton != null)
                chestButton.interactable = state == DailyChestState.Claimable;
        }

        private void AttachClickListener()
        {
            if (chestButton == null)
                return;

            chestButton.onClick.RemoveListener(OnChestButtonClicked);
            chestButton.onClick.AddListener(OnChestButtonClicked);
        }

        private void OnChestButtonClicked()
        {
            if (State == DailyChestState.Claimable && !string.IsNullOrEmpty(MilestoneId))
                _onClaim?.Invoke(MilestoneId);
        }
    }
}
