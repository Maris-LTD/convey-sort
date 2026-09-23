using System.Collections;
using UnityEngine;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class CoinFlyStep : HomeEntryStepComponent
    {
        [SerializeField] private CoinRewardFlyPresenter coinRewardPresenter;
        [SerializeField] private string waitMessage = "Please wait";

        private bool _guardOn;

        public override IEnumerator Run()
        {
            if (coinRewardPresenter == null || !coinRewardPresenter.CanPlayAnim())
                yield break;

            bool done = false;
            // Coin đang bay: button trên Home đã disable, overlay này bắt tap để bung
            // toast "Please wait" làm phản hồi cho user.
            SetGuard(true);
            coinRewardPresenter.Play(() => done = true);
            yield return new WaitUntil(() => done);
            SetGuard(false);
        }

        // Bỏ sót guard là toàn game hết ăn tap → nhả cả khi sequence bị huỷ giữa chừng.
        public override void Abort() => SetGuard(false);

        private void SetGuard(bool on)
        {
            if (_guardOn == on)
                return;

            _guardOn = on;
            CoinFlyTapGuard.SetActive(on, waitMessage);
        }
    }
}
