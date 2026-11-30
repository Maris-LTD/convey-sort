using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyTasks
{
    [PopupPath("DailyTasks/DailyTasksPopup")]
    public class DailyTasksPopup : PopupBase
    {
        [Header("Activity Points")]
        [SerializeField] private TMP_Text activityPointsText;
        [SerializeField] private Slider activitySlider;

        [Header("Milestones")]
        [SerializeField] private List<DailyChestMilestoneView> chestMilestones = new();

        [Header("Tasks")]
        [SerializeField] private List<DailyTaskItemView> taskItems = new();

        [Header("Actions")]
        [SerializeField] private Button claimAllButton;
        [SerializeField] private Image claimAllButtonImage;
        [SerializeField] private Sprite claimAllActiveSprite;
        [SerializeField] private Sprite claimAllDisabledSprite;

        [Inject] private readonly IDailyTasksController _injectedController;
        [Inject] private readonly IRewardIconProvider _iconProvider;
        [Inject] private readonly IRewardClaimFlyPlayer _injectedFlyPlayer;
        [Inject] private readonly IGameplayLauncher _injectedGameplayLauncher;

        private IDailyTasksController _overrideController;
        private IRewardIconProvider _overrideIconProvider;
        private IRewardClaimFlyPlayer _overrideFlyPlayer;
        private IGameplayLauncher _overrideGameplayLauncher;
        private readonly PopupRewardFlyBuffer _flyBuffer = new();

        public IReadOnlyList<DailyTaskItemView> TaskItems => taskItems;
        public IReadOnlyList<DailyChestMilestoneView> ChestMilestones => chestMilestones;
        public TMP_Text ActivityPointsText => activityPointsText;
        public Slider ActivitySlider => activitySlider;
        public Button ClaimAllButton => claimAllButton;
        public Button CloseButton => closeButtons != null && closeButtons.Length > 0 ? closeButtons[0] : null;

        private IDailyTasksController Controller => _overrideController ?? _injectedController;
        private IRewardIconProvider IconProvider => _overrideIconProvider ?? _iconProvider;
        private IRewardClaimFlyPlayer FlyPlayer => _overrideFlyPlayer ?? _injectedFlyPlayer;
        private IGameplayLauncher GameplayLauncher => _overrideGameplayLauncher ?? _injectedGameplayLauncher;

        public void SetFlyPlayer(IRewardClaimFlyPlayer flyPlayer) => _overrideFlyPlayer = flyPlayer;
        public void SetGameplayLauncher(IGameplayLauncher launcher) => _overrideGameplayLauncher = launcher;
        public void SetController(IDailyTasksController controller) => _overrideController = controller;

        public void SetIconProvider(IRewardIconProvider iconProvider) => _overrideIconProvider = iconProvider;

        public override void Init()
        {
            base.Init();
            AttachClaimAllListener();
            Refresh();
        }

        public override void Refresh()
        {
            IDailyTasksController controller = Controller;
            if (controller == null)
                return;

            int currentPoints = controller.GetCurrentActivityPoints();
            IReadOnlyList<DailyChestMilestone> milestones = controller.GetChestMilestones();
            int maxPoints = CalculateMaxPoints(milestones);

            if (activityPointsText != null)
                activityPointsText.text = $"{currentPoints}/{maxPoints}";

            if (activitySlider != null)
            {
                activitySlider.minValue = 0;
                activitySlider.maxValue = maxPoints > 0 ? maxPoints : 1;
                activitySlider.value = currentPoints;
            }

            int milestoneSlots = chestMilestones != null ? chestMilestones.Count : 0;
            int milestoneCount = milestones != null ? milestones.Count : 0;
            for (int i = 0; i < milestoneSlots; i++)
            {
                DailyChestMilestoneView view = chestMilestones[i];
                if (view == null)
                    continue;

                bool inRange = i < milestoneCount;
                view.gameObject.SetActive(inRange);
                if (!inRange)
                    continue;

                DailyChestMilestone milestone = milestones[i];
                DailyChestState state = controller.GetChestState(milestone.milestoneId);
                Sprite rewardIcon = ResolveRewardIcon(milestone.reward);
                view.Bind(milestone, state, null, rewardIcon, OnClaimChestClicked);
            }

            IReadOnlyList<DailyTaskConfigEntry> tasks = controller.GetTasks();
            int taskSlots = taskItems != null ? taskItems.Count : 0;
            int taskCount = tasks != null ? tasks.Count : 0;
            bool hasAnyClaimable = false;
            for (int i = 0; i < taskSlots; i++)
            {
                DailyTaskItemView view = taskItems[i];
                if (view == null)
                    continue;

                bool inRange = i < taskCount;
                view.gameObject.SetActive(inRange);
                if (!inRange)
                    continue;

                DailyTaskConfigEntry task = tasks[i];
                DailyTaskState state = controller.GetTaskState(task.taskId);
                if (state == DailyTaskState.Claimable)
                    hasAnyClaimable = true;

                int progress = controller.GetTaskProgress(task.taskId);
                Sprite rewardIcon = ResolveRewardIcon(task.reward);
                System.Action<DailyTaskConfigEntry> onGo = IsIngameTask(task.taskType) ? OnGoTaskClicked : null;
                view.Bind(task, progress, state, null, rewardIcon, OnClaimTaskClicked, onGo);
            }

            if (claimAllButton != null)
                claimAllButton.interactable = hasAnyClaimable;

            if (claimAllButtonImage != null && claimAllActiveSprite != null && claimAllDisabledSprite != null)
                claimAllButtonImage.sprite = hasAnyClaimable ? claimAllActiveSprite : claimAllDisabledSprite;
        }

        private void AttachClaimAllListener()
        {
            if (claimAllButton == null)
                return;

            claimAllButton.onClick.RemoveListener(OnClaimAllClicked);
            claimAllButton.onClick.AddListener(OnClaimAllClicked);
        }

        private void OnDisable() => _flyBuffer.PlayPending(FlyPlayer, IconProvider);

        private static bool IsIngameTask(DailyTaskType taskType) =>
            taskType == DailyTaskType.WinLevels || taskType == DailyTaskType.UseBoosters || taskType == DailyTaskType.SortBalls;

        private void OnGoTaskClicked(DailyTaskConfigEntry task)
        {
            if (task == null || !IsIngameTask(task.taskType))
                return;

            if (IsShowing)
                Hide();

            GameplayLauncher?.PlayCurrentLevel();
        }

        private void OnClaimAllClicked()
        {
            IDailyTasksController controller = Controller;
            if (controller == null)
                return;

            IReadOnlyList<DailyTaskConfigEntry> tasks = controller.GetTasks();
            if (tasks == null)
                return;

            bool claimedAny = false;
            for (int i = 0; i < tasks.Count; i++)
            {
                DailyTaskConfigEntry task = tasks[i];
                if (task != null && controller.GetTaskState(task.taskId) == DailyTaskState.Claimable && controller.TryClaimTask(task.taskId))
                {
                    if (task.reward != null)
                        _flyBuffer.Add(task.reward.itemType, task.reward.amount, FindTaskSourceRect(task.taskId));
                    claimedAny = true;
                }
            }

            if (!claimedAny)
                return;

            Refresh();
            _flyBuffer.ClosePopupAndReserve(this, FlyPlayer);
        }

        private void OnClaimTaskClicked(string taskId)
        {
            IDailyTasksController controller = Controller;
            if (controller == null)
                return;

            DailyTaskConfigEntry task = controller.GetTask(taskId);
            if (!controller.TryClaimTask(taskId))
                return;

            if (task?.reward != null)
                _flyBuffer.Add(task.reward.itemType, task.reward.amount, FindTaskSourceRect(taskId));
            Refresh();
            _flyBuffer.ClosePopupAndReserve(this, FlyPlayer);
        }

        private RectTransform FindTaskSourceRect(string taskId)
        {
            if (taskItems == null)
                return null;

            for (int i = 0; i < taskItems.Count; i++)
            {
                DailyTaskItemView view = taskItems[i];
                if (view != null && view.TaskId == taskId)
                    return view.RewardIconRect;
            }

            return null;
        }

        private void OnClaimChestClicked(string milestoneId)
        {
            if (Controller != null && Controller.TryClaimChest(milestoneId)) Refresh();
        }

        private static int CalculateMaxPoints(IReadOnlyList<DailyChestMilestone> milestones)
        {
            if (milestones == null || milestones.Count == 0)
                return 100;
            int max = 0;
            for (int i = 0; i < milestones.Count; i++)
                if (milestones[i] != null && milestones[i].requiredPoints > max)
                    max = milestones[i].requiredPoints;
            return max > 0 ? max : 100;
        }

        private Sprite ResolveRewardIcon(DailyTaskReward reward)
        {
            if (reward == null)
                return null;
            return reward.icon != null ? reward.icon : (IconProvider != null ? IconProvider.GetIcon(reward.itemType) : null);
        }
    }
}
