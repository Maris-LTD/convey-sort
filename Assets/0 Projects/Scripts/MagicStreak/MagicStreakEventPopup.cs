using System.Collections.Generic;
using BallSort.Gameplay;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    [PopupPath("UI/Popups/MagicStreakEventPopup")]
    public class MagicStreakEventPopup : PopupBase
    {
        [Header("Header UI")] 
        [SerializeField] private Button _infoButton;
        [SerializeField] private UIMagicStreakSlider _slider;

        [Header("Reward Grid")]
        [SerializeField] private Transform _rewardGridContainer;
        [SerializeField] private UIRewardMagicStreak _rewardCellPrefab;

        [Inject] private readonly IGamePopup _gamePopup;

        private readonly float _itemHeight = 350f;

        private List<UIRewardMagicStreak> _rewardCells = new();
        private UIRewardMagicStreak _fakeCell;

        [Inject] private readonly IMagicStreakController _magicStreakController;
        
        public override void Init()
        {
            base.Init();
            _infoButton.onClick.AddListener(ShowInfoPopUp);

            InitRewardCells();
        }
        
        private void InitRewardCells()
        {
            if (_magicStreakController == null) return;

            var rewardCtrl = _magicStreakController.RewardController;
            int totalMilestones = rewardCtrl.GetTotalMilestones();
            var containerRect = _rewardGridContainer.GetComponent<RectTransform>();
            containerRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _itemHeight * (totalMilestones + 1));

            if (_fakeCell == null)
            {
                _fakeCell = Instantiate(_rewardCellPrefab, _rewardGridContainer);
                _fakeCell.transform.SetSiblingIndex(0);
            }
            _fakeCell.gameObject.SetActive(true);
            _fakeCell.Setup(-1, null);
            _fakeCell.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;

            for (int i = 0; i < totalMilestones; i++)
            {
                UIRewardMagicStreak cell;
                if (i < _rewardCells.Count)
                {
                    cell = _rewardCells[i];
                }
                else
                {
                    cell = Instantiate(_rewardCellPrefab, _rewardGridContainer);
                    _rewardCells.Add(cell);
                }
                cell.gameObject.SetActive(true);
                cell.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, (i + 1) * _itemHeight, 0);
                cell.Setup(i, OnCellClaim);
            }

            // Ẩn các cell thừa
            for (int i = totalMilestones; i < _rewardCells.Count; i++)
                _rewardCells[i].gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            RefreshRewardCells();
            _slider.PlayEnterAnimation();
        }
        
        private void RefreshRewardCells(bool animate = false)
        {
            if (_fakeCell != null)
                _fakeCell.Refresh(animate);

            foreach (var cell in _rewardCells)
            {
                if (cell.gameObject.activeSelf)
                    cell.Refresh(animate);
            }
        }

        private void OnCellClaim(UIRewardMagicStreak cell, int milestoneIndex)
        {
            if (_magicStreakController == null) return;

            var rewards = _magicStreakController.RewardController.ClaimUpTo(milestoneIndex, UserData.Data.magicStreakProgress);
            if (rewards.Count == 0)
            {
                Debug.LogWarning($"Cannot claim milestone {milestoneIndex}");
                return;
            }

            // Claim xong: progress/claimed đã đổi → tween lại toàn bộ dải bar.
            RefreshRewardCells(animate: true);
            GiveReward(rewards.ToArray());
            ShowRewardPopup(rewards);
            _magicStreakController.RefreshSlider();
        }
        
        private void GiveReward(RewardData[] rewards)
        {
            foreach (var reward in rewards)
            {
                switch (reward.itemType)
                {
                    case ItemType.Coin:
                        UserData.AddCoin(reward.amount, isEventCallLater : true);
                        break;

                    case ItemType.Live:
                        UserData.SetUnlimitedLife(reward.amount);
                        break;

                    case ItemType.Booster1:
                        UserData.AddQuantity(BoosterType.Undo,reward.amount);
                        break;

                    case ItemType.Booster2:
                        UserData.AddQuantity(BoosterType.Shuffle,reward.amount);
                        break;

                    case ItemType.Booster3:
                        UserData.AddQuantity(BoosterType.AddSlot,reward.amount);
                        break;

                    case ItemType.Booster4:
                        UserData.AddQuantity(BoosterType.RemoveColor,reward.amount);
                        break;
                }
            }

            UserData.CallALlEvent();
        }

        private void ShowRewardPopup(List<RewardData> rewards)
        {
            var rewardPopup = _gamePopup.Show<RewardPopup>();
            rewardPopup.Setup("Magic Streak Rewards!", rewards.ToArray());

            rewardPopup.SetOnHideComplete(() =>
            {
                RewardGranter.GrantAll(rewards);
                RefreshRewardCells(animate: true);
            });
        }

        private void ShowInfoPopUp()
        {
            _gamePopup.Show<MagicStreakInfoPopup>();
        }
    }
}