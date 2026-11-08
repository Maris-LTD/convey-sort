using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyReward
{
    [PopupPath("DailyReward/DailyRewardPopup")]
    public class DailyRewardPopup : PopupBase
    {
        [SerializeField] private List<DailyRewardItem> items = new();
        [SerializeField] private Button claimButton;

        [Inject] private readonly IDailyRewardController _injectedController;
        [Inject] private readonly IRewardIconProvider _iconProvider;

        private IDailyRewardController _overrideController;

        public IReadOnlyList<DailyRewardItem> Items => items;
        public Button ClaimButton => claimButton;

        private IDailyRewardController Controller => _overrideController ?? _injectedController;

        public void SetController(IDailyRewardController controller)
        {
            _overrideController = controller;
        }

        public override void Init()
        {
            base.Init();
            if (claimButton != null)
            {
                claimButton.onClick.RemoveListener(OnClaimClicked);
                claimButton.onClick.AddListener(OnClaimClicked);
            }

            Refresh();
        }

        public override void Refresh()
        {
            IDailyRewardController controller = Controller;
            if (controller == null)
            {
                if (claimButton != null)
                    claimButton.interactable = false;
                return;
            }

            int cycleDays = controller.GetCycleDays();
            int count = items != null ? items.Count : 0;

            for (int i = 0; i < count; i++)
            {
                DailyRewardItem item = items[i];
                if (item == null)
                    continue;

                bool inCycle = i < cycleDays;
                item.gameObject.SetActive(inCycle);
                if (!inCycle)
                    continue;

                DailyRewardEntry entry = controller.GetReward(i);
                DailyRewardDayState state = controller.GetDayState(i);
                Sprite icon = ResolveIcon(entry);
                string amount = entry != null ? entry.amount.ToString() : string.Empty;
                string rewardName = ResolveRewardName(entry);

                item.SetReward(icon, amount, rewardName, i + 1, state);
            }

            if (claimButton != null)
                claimButton.interactable = controller.CanClaimToday();
        }

        private void OnClaimClicked()
        {
            IDailyRewardController controller = Controller;
            if (controller == null || !controller.CanClaimToday())
            {
                if (claimButton != null)
                    claimButton.interactable = false;
                return;
            }

            if (claimButton != null)
                claimButton.interactable = false;

            controller.TryClaim();
            Refresh();
        }

        private Sprite ResolveIcon(DailyRewardEntry entry)
        {
            if (entry == null)
                return null;

            if (entry.icon != null)
                return entry.icon;

            return _iconProvider != null ? _iconProvider.GetIcon(entry.itemType) : null;
        }

        private static string ResolveRewardName(DailyRewardEntry entry)
        {
            if (entry == null)
                return string.Empty;

            if (!string.IsNullOrEmpty(entry.rewardName))
                return entry.rewardName;

            return entry.itemType switch
            {
                ItemType.Coin => "Coins",
                ItemType.Booster3 => "Add Slot",
                ItemType.Booster4 => "Remove Color",
                _ => entry.itemType.ToString()
            };
        }
    }
}
