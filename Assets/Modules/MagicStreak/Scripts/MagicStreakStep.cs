using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using Games.Core.Ui;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakStep : HomeEntryStepComponent
    {
        [SerializeField] private HomeMagicStreakSliderView sliderView;

        [Inject] private readonly IMagicStreakController _controller;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IRewardGranter _rewardGranter;
        [Inject] private readonly IRewardDisplayState _rewardDisplay;
        [Inject] private readonly IRewardPresenter _rewardPresenter;
        private readonly MagicStreakSave _save = new();

        public override IEnumerator Run()
        {
            if (_controller == null)
                yield break;

            _controller.CheckExpiredNow();

            // Event đã hết hạn mà còn mốc chưa nhận: trả thẳng quà, không dựng lại chuỗi
            // MagicStreakPopUp -> Info -> EventPopup của một event không còn chạy.
            // Phải xử lý TRƯỚC TryStartEvent vì StartEvent reset progress/claimed cho tuần mới.
            if (_controller.PendingCompletePopup)
            {
                _controller.PendingCompletePopup = false;
                yield return GrantLeftoverRewards();
            }

            _controller.TryStartEvent();

            if (sliderView != null)
                sliderView.Refresh();

            if (!_controller.PendingIntroPopup)
                yield break;

            _controller.PendingIntroPopup = false;
            _gamePopup.Show<MagicStreakPopUp>();

            yield return null;
            yield return PopupWaits.Closed<MagicStreakPopUp>(_gamePopup);
            yield return PopupWaits.Closed<MagicStreakInfoPopup>(_gamePopup);
            yield return new WaitUntil(() => !_gamePopup.IsVisible<MagicStreakInfoPopup>());
            yield return null;
            yield return PopupWaits.Closed<MagicStreakEventPopup>(_gamePopup);
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }

        private IEnumerator GrantLeftoverRewards()
        {
            var rewards = _controller.RewardController.ClaimAllAvailable(_save.Progress);
            if (rewards.Count == 0)
                yield break;

            _rewardGranter.GrantAll(rewards, MagicStreakIds.Source, true);

            _rewardPresenter.ShowRewards("Magic Streak!", 125, rewards.ToArray());

            yield return null;
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }
    }
}
