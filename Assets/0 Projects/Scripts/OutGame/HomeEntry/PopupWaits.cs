using System.Collections;
using Games.Core.Ui;
using MNV;
using MNV.RewardFly;
using UnityEngine;

namespace BallSort.OutGame.HomeEntry
{
    public static class PopupWaits
    {
        // Popup tắt xong mới tới màn fly reward; chờ cả hai để không chèn popup kế tiếp lên giữa màn fly.
        public static IEnumerator RewardPopupDone()
        {
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
            yield return new WaitUntil(() => !RewardClaimFlyRunner.IsPlaying);
        }

        public static IEnumerator Closed<T>() where T : PopupBase
        {
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<T>());
        }
    }
}
