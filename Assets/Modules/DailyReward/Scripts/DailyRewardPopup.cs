using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyReward
{
    [PopupPath("DailyReward/DailyRewardPopup")]
    public class DailyRewardPopup : PopupBase
    {
        [SerializeField] private List<DailyRewardItem> items = new();
        [SerializeField] private Button claimButton;
        [SerializeField] private Button claimDoubleButton;
        [SerializeField] private TMP_Text comeBackTomorrowText;

        [Inject] private readonly IDailyRewardController _injectedController;
        [Inject] private readonly IRewardIconProvider _iconProvider;
        [Inject] private readonly IGameAds _injectedGameAds;
        [Inject] private readonly IRewardClaimFlyPlayer _injectedFlyPlayer;

        private IDailyRewardController _overrideController;
        private IGameAds _overrideGameAds;
        private IRewardClaimFlyPlayer _overrideFlyPlayer;
        private readonly PopupRewardFlyBuffer _flyBuffer = new();

        public IReadOnlyList<DailyRewardItem> Items => items;
        public Button ClaimButton => claimButton;
        public Button ClaimDoubleButton => claimDoubleButton;
        public TMP_Text ComeBackTomorrowText => comeBackTomorrowText;

        private IDailyRewardController Controller => _overrideController ?? _injectedController;
        private IGameAds GameAds => _overrideGameAds ?? _injectedGameAds;
        private IRewardClaimFlyPlayer FlyPlayer => _overrideFlyPlayer ?? _injectedFlyPlayer;

        public void SetFlyPlayer(IRewardClaimFlyPlayer flyPlayer)
        {
            _overrideFlyPlayer = flyPlayer;
        }

        public void SetController(IDailyRewardController controller)
        {
            _overrideController = controller;
        }

        public void SetGameAds(IGameAds gameAds)
        {
            _overrideGameAds = gameAds;
        }

        public override void Init()
        {
            base.Init();
            if (claimButton != null)
            {
                claimButton.onClick.RemoveListener(OnClaimClicked);
                claimButton.onClick.AddListener(OnClaimClicked);
            }

            if (claimDoubleButton != null)
            {
                claimDoubleButton.onClick.RemoveListener(OnClaimDoubleClicked);
                claimDoubleButton.onClick.AddListener(OnClaimDoubleClicked);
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
                if (claimDoubleButton != null)
                    claimDoubleButton.interactable = false;
                if (comeBackTomorrowText != null)
                    comeBackTomorrowText.gameObject.SetActive(false);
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

            bool canClaim = controller.CanClaimToday();
            if (claimButton != null)
            {
                claimButton.gameObject.SetActive(canClaim);
                claimButton.interactable = canClaim;
            }

            if (comeBackTomorrowText != null)
                comeBackTomorrowText.gameObject.SetActive(!canClaim);

            if (claimDoubleButton != null)
            {
                bool canShowReward = GameAds == null || GameAds.CanShowReward(DailyRewardIds.DailyRewardDouble);
                claimDoubleButton.gameObject.SetActive(canClaim);
                claimDoubleButton.interactable = canClaim && canShowReward;
                if (canClaim && canShowReward)
                    GameAds?.NotifyRewardOffered(DailyRewardIds.DailyRewardDouble);
            }
        }

        private void OnDisable() => _flyBuffer.PlayPending(FlyPlayer, _iconProvider);

        private void OnClaimClicked()
        {
            IDailyRewardController controller = Controller;
            if (controller == null || !controller.CanClaimToday())
            {
                SetClaimButtonsInteractable(false);
                return;
            }

            SetClaimButtonsInteractable(false);
            ClaimWithMultiplier(controller, 1);
        }

        private void OnClaimDoubleClicked()
        {
            IDailyRewardController controller = Controller;
            if (controller == null || !controller.CanClaimToday())
            {
                SetClaimButtonsInteractable(false);
                return;
            }

            IGameAds ads = GameAds;
            if (ads == null)
            {
                ClaimWithMultiplier(controller, 2);
                return;
            }

            if (!ads.CanShowReward(DailyRewardIds.DailyRewardDouble))
                return;

            SetClaimButtonsInteractable(false);
            bool shown = ads.TryShowReward(
                DailyRewardIds.DailyRewardDouble,
                onComplete: () => ClaimWithMultiplier(controller, 2),
                onFail: Refresh);

            if (!shown)
                Refresh();
        }

        private void SetClaimButtonsInteractable(bool interactable)
        {
            if (claimButton != null)
                claimButton.interactable = interactable;
            if (claimDoubleButton != null)
                claimDoubleButton.interactable = interactable;
        }

        private void ClaimWithMultiplier(IDailyRewardController controller, int multiplier)
        {
            int dayIndex = controller.GetCurrentDayIndex();
            DailyRewardEntry entry = controller.GetReward(dayIndex);
            bool claimed = multiplier > 1 ? controller.TryClaimDouble() : controller.TryClaim();
            if (claimed && entry != null)
            {
                RectTransform source = items != null && dayIndex >= 0 && dayIndex < items.Count && items[dayIndex] != null
                    ? items[dayIndex].transform as RectTransform
                    : null;
                _flyBuffer.Add(entry.itemType, entry.amount * multiplier, source);
                if (entry.extraRewards != null)
                {
                    for (int i = 0; i < entry.extraRewards.Count; i++)
                    {
                        DailyRewardBundleItem extra = entry.extraRewards[i];
                        if (extra != null)
                            _flyBuffer.Add(extra.itemType, extra.amount * multiplier, source);
                    }
                }
            }

            Refresh();
            if (claimed)
                _flyBuffer.ClosePopupAndReserve(this, FlyPlayer);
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
