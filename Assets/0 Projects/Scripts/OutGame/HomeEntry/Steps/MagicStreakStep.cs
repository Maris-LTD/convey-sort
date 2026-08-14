using System.Collections;
using BallSort.MagicStreak;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class MagicStreakStep : HomeEntryStepComponent
    {
        [SerializeField] private HomeMagicStreakSliderView sliderView;

        [Inject] private readonly IMagicStreakController _controller;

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
            PopupManager.Instance.Show<MagicStreakPopUp>();

            yield return null;
            yield return PopupWaits.Closed<MagicStreakPopUp>();
            yield return PopupWaits.Closed<MagicStreakInfoPopup>();
            yield return PopupWaits.Closed<MagicStreakEventPopup>();
        }

        private IEnumerator GrantLeftoverRewards()
        {
            var rewards = _controller.RewardController.ClaimAllAvailable(UserData.Data.magicStreakProgress);
            if (rewards.Count == 0)
                yield break;

            RewardGranter.GrantAll(rewards, VCGames.LiveOps.Analytics.Game.Source.MagicStreak, true);

            PopupManager.Instance.Show<RewardPopup>().Setup("Magic Streak!", 125, rewards.ToArray());

            yield return null;
            yield return PopupWaits.RewardPopupDone();
        }
    }
}
