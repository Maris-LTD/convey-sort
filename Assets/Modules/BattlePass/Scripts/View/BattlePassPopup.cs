using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    [PopupPath("BattlePass/BattlePassPopup")]
    public class BattlePassPopup : PopupBase
    {
        public const string RewardTitle = "Battle Pass";
        public const float RewardTitleSize = 125f;

        [SerializeField] private GameObject _eventStart;
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _hideButton;
        [SerializeField] private GameObject _eventComplete;
        [SerializeField] private Button _continueButton;

        [Inject] private readonly BattlePassService _service;
        [Inject] private readonly BattlePassNavigator _navigator;
        [Inject] private readonly IGamePopup _popup;
        [Inject] private readonly IRewardPresenter _rewardPresenter;

        private BattlePassPopupMode _mode;

        public BattlePassPopupMode Mode => _mode;

        public override void Init()
        {
            _playButton.onClick.AddListener(Play);
            _hideButton.onClick.AddListener(Hide);
            _continueButton.onClick.AddListener(Hide);
        }

        public void SetMode(BattlePassPopupMode mode) => _mode = mode;

        public override void Refresh()
        {
            _eventStart.SetActive(_mode == BattlePassPopupMode.Join);
            _eventComplete.SetActive(_mode == BattlePassPopupMode.Finished);
        }

        public override void Hide()
        {
            bool wasShowing = IsShowing;
            base.Hide();
            if (wasShowing && _mode == BattlePassPopupMode.Finished)
                Settle();
        }

        private void Play()
        {
            if (_service == null || !_service.Join())
            {
                Hide();
                return;
            }

            _popup.Hide(this);
            _navigator.ShowInfo(_navigator.ShowEvent);
        }

        private void Settle()
        {
            if (_service == null)
                return;

            SeasonSettlementResult result = _service.CommitSettlement(addToCache: true);
            List<RewardData> rewards = result.CollectGrant();
            if (rewards.Count > 0)
                _rewardPresenter?.ShowRewards(RewardTitle, RewardTitleSize, rewards.ToArray());
        }
    }
}
