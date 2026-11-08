using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyTasks
{
    public class DailyTaskItemView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private Slider progressBar;
        [SerializeField] private Image rewardIconImage;
        [SerializeField] private TMP_Text rewardAmountText;
        [SerializeField] private Button claimButton;
        [SerializeField] private GameObject inProgressState;
        [SerializeField] private GameObject claimableState;
        [SerializeField] private GameObject claimedState;

        private Action<string> _onClaim;

        public string TaskId { get; private set; }
        public DailyTaskState State { get; private set; }
        public int CurrentProgress { get; private set; }
        public int TargetProgress { get; private set; }
        public Button ClaimButton => claimButton;
        public string Title => titleText != null ? titleText.text : string.Empty;
        public string ProgressText => progressText != null ? progressText.text : string.Empty;
        public string RewardAmountText => rewardAmountText != null ? rewardAmountText.text : string.Empty;
        public Sprite Icon => iconImage != null ? iconImage.sprite : null;
        public Sprite RewardIcon => rewardIconImage != null ? rewardIconImage.sprite : null;

        private void Awake()
        {
            AttachClickListener();
        }

        public void Bind(
            DailyTaskConfigEntry config,
            int currentProgress,
            DailyTaskState state,
            Sprite icon,
            Sprite rewardIcon,
            Action<string> onClaim)
        {
            if (config == null)
                return;

            TaskId = config.taskId;
            State = state;
            CurrentProgress = currentProgress;
            TargetProgress = config.targetProgress;
            _onClaim = onClaim;
            AttachClickListener();

            if (titleText != null)
                titleText.text = config.taskTitle ?? string.Empty;

            if (progressText != null)
                progressText.text = $"{currentProgress}/{config.targetProgress}";

            if (progressBar != null)
            {
                progressBar.minValue = 0;
                progressBar.maxValue = config.targetProgress > 0 ? config.targetProgress : 1;
                progressBar.value = currentProgress;
            }

            if (rewardAmountText != null)
                rewardAmountText.text = config.reward != null ? config.reward.amount.ToString() : string.Empty;

            if (iconImage != null && icon != null)
                iconImage.sprite = icon;

            if (rewardIconImage != null && rewardIcon != null)
                rewardIconImage.sprite = rewardIcon;

            if (inProgressState != null)
                inProgressState.SetActive(state == DailyTaskState.InProgress);

            if (claimableState != null)
                claimableState.SetActive(state == DailyTaskState.Claimable);

            if (claimedState != null)
                claimedState.SetActive(state == DailyTaskState.Claimed);

            if (claimButton != null)
                claimButton.interactable = state == DailyTaskState.Claimable;
        }

        private void AttachClickListener()
        {
            if (claimButton == null)
                return;

            claimButton.onClick.RemoveListener(OnClaimButtonClicked);
            claimButton.onClick.AddListener(OnClaimButtonClicked);
        }

        private void OnClaimButtonClicked()
        {
            if (State == DailyTaskState.Claimable && !string.IsNullOrEmpty(TaskId))
                _onClaim?.Invoke(TaskId);
        }
    }
}
