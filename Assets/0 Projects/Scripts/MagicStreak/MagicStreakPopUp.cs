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

        [Header("Event Complete")]
        [SerializeField] private GameObject _eventComplete;
        [SerializeField] private Button _continueButton;

        [Inject] private readonly IGamePopup _gamePopup;

        public override void Init()
        {
            _playButton.onClick.AddListener(() =>
            {
                _gamePopup.Hide(this);
                _gamePopup.Show<MagicStreakInfoPopup>().SetOnHideComplete(() =>
                {
                    _gamePopup.Show<MagicStreakEventPopup>();
                });
            });

            _continueButton.onClick.AddListener(OnContinueClicked);
        }

        public override void Refresh()
        {
            bool isCompleted = MagicStreakEventController.Instance != null && MagicStreakEventController.Instance.IsEventCompleted;
            _eventStart.SetActive(!isCompleted);
            _eventComplete.SetActive(isCompleted);
        }

        private void OnContinueClicked()
        {
            var controller = MagicStreakEventController.Instance;
            if (controller == null)
                return;

            var rewards = controller.RewardController.ClaimAllAvailable(UserData.Data.magicStreakProgress);

            if (rewards.Count == 0)
            {
                _gamePopup.Hide(this);
                return;
            }

            var rewardPopup = _gamePopup.Show<RewardPopup>();
            rewardPopup.Setup("Magic Streak Rewards!", rewards.ToArray());

            rewardPopup.SetOnHideComplete(() =>
            {
                RewardGranter.GrantAll(rewards);
                _gamePopup.Hide(this);
            });
        }
    }
}
