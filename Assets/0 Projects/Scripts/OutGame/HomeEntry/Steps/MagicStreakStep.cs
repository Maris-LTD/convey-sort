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
            _controller.TryStartEvent();

            if (sliderView != null)
                sliderView.Refresh();

            if (!_controller.PendingIntroPopup && !_controller.PendingCompletePopup)
                yield break;

            _controller.PendingIntroPopup = false;
            _controller.PendingCompletePopup = false;
            PopupManager.Instance.Show<MagicStreakPopUp>();

            yield return null;
            yield return PopupWaits.Closed<MagicStreakPopUp>();
            yield return PopupWaits.Closed<MagicStreakInfoPopup>();
            yield return PopupWaits.Closed<MagicStreakEventPopup>();
        }
    }
}
