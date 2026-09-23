using System.Collections;
using BallSort.MagicStreak;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class MagicStreakProgressFlyStep : HomeEntryStepComponent
    {
        [SerializeField] private HomeMagicStreakSliderView sliderView;
        [SerializeField] private RectTransform flySource;
        [SerializeField] private bool presentFirst = true;
        [SerializeField] private float presentHold = 0.3f;

        [Inject] private readonly IRewardFly _rewardFly;

        public override IEnumerator Run()
        {
            if (sliderView == null)
                yield break;

            int pending = sliderView.PendingProgress;

            if (pending <= 0)
            {
                sliderView.ReleasePendingProgress();
                yield break;
            }

            bool arrived = false;

            _rewardFly.Fly(new RewardFlyOrder
            {
                RewardId = MagicStreakIds.CrownReward,
                TargetId = MagicStreakIds.CrownTarget,
                From = flySource,
                Amount = pending,
                PresentFirst = presentFirst,
                PresentHold = presentHold,
                OnComplete = () => arrived = true
            });

            yield return new WaitUntil(() => arrived);

            sliderView.ReleasePendingProgress();
            yield return new WaitUntil(() => !sliderView.IsFillAnimating);
        }

        // Sequence bị huỷ giữa chừng: nhả ghim để bar không kẹt ở giá trị cũ.
        public override void Abort()
        {
            if (sliderView != null)
                sliderView.ReleasePendingProgress();
        }
    }
}
