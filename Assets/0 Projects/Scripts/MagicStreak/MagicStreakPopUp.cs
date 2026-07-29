using System;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    [PopupPath("UI/Popups/MagicStreakPopup")]
    public class MagicStreakPopUp : PopupBase
    {
        [Header("Event Start")]
        [SerializeField] private GameObject _eventStart;
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _hideButton;

        [Header("Event Complete")]
        [SerializeField] private GameObject _eventComplete;
        [SerializeField] private Button _continueButton;

        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IMagicStreakController _magicStreakController;

        public override void Init()
        {
            _playButton.onClick.AddListener(StartEvent);
            _hideButton.onClick.AddListener(StartEvent);
            _continueButton.onClick.AddListener(OnContinueClicked);
        }

        private void StartEvent()
        {
            _gamePopup.Hide(this);
            _gamePopup.Show<MagicStreakInfoPopup>().SetOnHideComplete(() =>
            {
                _gamePopup.Show<MagicStreakEventPopup>();
            });
        }

        public override void Refresh()
        {
            bool isCompleted = _magicStreakController != null && _magicStreakController.IsEventCompleted;
            _eventStart.SetActive(!isCompleted);
            _eventComplete.SetActive(isCompleted);
        }

        private void OnContinueClicked()
        {
            if (_magicStreakController == null)
                return;

            var rewards = _magicStreakController.RewardController.ClaimAllAvailable(UserData.Data.magicStreakProgress);

            if (rewards.Count == 0)
            {
                _gamePopup.Hide(this);
                return;
            }

            var rewardPopup = _gamePopup.Show<RewardPopup>();
            rewardPopup.Setup("Magic Streak Rewards!", rewards.ToArray());

            rewardPopup.SetOnHideComplete(() =>
            {
                MagicStreakRewardGranter.GrantAll(rewards);
                _gamePopup.Hide(this);
            });
        }
    }
}
