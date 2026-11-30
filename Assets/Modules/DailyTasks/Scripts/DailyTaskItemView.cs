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
        [SerializeField] private Button goButton;
        [SerializeField] private GameObject inProgressState;
        [SerializeField] private GameObject claimableState;
        [SerializeField] private GameObject claimedState;
        [SerializeField] private TMP_Text[] additionalTitleTexts;
        [SerializeField] private TMP_Text[] additionalProgressTexts;
        [SerializeField] private Slider[] additionalProgressBars;
        [SerializeField] private Image[] additionalRewardIcons;
        [SerializeField] private TMP_Text[] additionalRewardAmountTexts;

        private Action<string> _onClaim;
        private Action<DailyTaskConfigEntry> _onGo;
        private DailyTaskConfigEntry _config;

        public string TaskId { get; private set; }
        public DailyTaskState State { get; private set; }
        public int CurrentProgress { get; private set; }
        public int TargetProgress { get; private set; }
        public Button ClaimButton => claimButton;
        public Button GoButton => goButton;
        public string Title => titleText != null ? titleText.text : string.Empty;
        public string ProgressText => progressText != null ? progressText.text : string.Empty;
        public string RewardAmountText => rewardAmountText != null ? rewardAmountText.text : string.Empty;
        public Sprite Icon => iconImage != null ? iconImage.sprite : null;
        public Sprite RewardIcon => rewardIconImage != null ? rewardIconImage.sprite : null;
        public RectTransform RewardIconRect => rewardIconImage != null ? rewardIconImage.rectTransform : transform as RectTransform;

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
            Action<string> onClaim,
            Action<DailyTaskConfigEntry> onGo = null)
        {
            if (config == null)
                return;

            _config = config;
            TaskId = config.taskId;
            State = state;
            CurrentProgress = currentProgress;
            TargetProgress = config.targetProgress;
            _onClaim = onClaim;
            _onGo = onGo;
            AttachClickListener();

            string safeTitle = (config.taskTitle ?? string.Empty).ToUpperInvariant();
            string progressLabel = $"{currentProgress}/{config.targetProgress}";
            int maxProgress = config.targetProgress > 0 ? config.targetProgress : 1;
            string rewardAmount = config.reward != null ? config.reward.amount.ToString() : string.Empty;

            if (titleText != null)
                titleText.text = safeTitle;
            SetTexts(additionalTitleTexts, safeTitle);

            if (progressText != null)
                progressText.text = progressLabel;
            SetTexts(additionalProgressTexts, progressLabel);

            if (progressBar != null)
                ApplySlider(progressBar, currentProgress, maxProgress);
            if (additionalProgressBars != null)
            {
                for (int i = 0; i < additionalProgressBars.Length; i++)
                    ApplySlider(additionalProgressBars[i], currentProgress, maxProgress);
            }

            if (rewardAmountText != null)
                rewardAmountText.text = rewardAmount;
            SetTexts(additionalRewardAmountTexts, rewardAmount);

            if (iconImage != null && icon != null)
                iconImage.sprite = icon;

            if (rewardIconImage != null && rewardIcon != null)
                rewardIconImage.sprite = rewardIcon;
            if (additionalRewardIcons != null && rewardIcon != null)
            {
                for (int i = 0; i < additionalRewardIcons.Length; i++)
                {
                    if (additionalRewardIcons[i] != null)
                        additionalRewardIcons[i].sprite = rewardIcon;
                }
            }

            if (inProgressState != null)
                inProgressState.SetActive(state == DailyTaskState.InProgress);

            if (claimableState != null)
                claimableState.SetActive(state == DailyTaskState.Claimable);

            if (claimedState != null)
                claimedState.SetActive(state == DailyTaskState.Claimed);

            if (claimButton != null)
                claimButton.interactable = state == DailyTaskState.Claimable;

            if (goButton != null)
                goButton.interactable = state == DailyTaskState.InProgress && _onGo != null;
        }

        private void AttachClickListener()
        {
            if (claimButton != null)
            {
                claimButton.onClick.RemoveListener(OnClaimButtonClicked);
                claimButton.onClick.AddListener(OnClaimButtonClicked);
            }

            if (goButton != null)
            {
                goButton.onClick.RemoveListener(OnGoButtonClicked);
                goButton.onClick.AddListener(OnGoButtonClicked);
            }
        }

        private void OnClaimButtonClicked()
        {
            if (State == DailyTaskState.Claimable && !string.IsNullOrEmpty(TaskId))
                _onClaim?.Invoke(TaskId);
        }

        private void OnGoButtonClicked()
        {
            if (State == DailyTaskState.InProgress && _config != null)
                _onGo?.Invoke(_config);
        }

        private static void SetTexts(TMP_Text[] targets, string value)
        {
            if (targets == null)
                return;

            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                    targets[i].text = value;
            }
        }

        private static void ApplySlider(Slider slider, int value, int max)
        {
            if (slider == null)
                return;

            slider.minValue = 0;
            slider.maxValue = max;
            slider.value = value;
        }
    }
}
