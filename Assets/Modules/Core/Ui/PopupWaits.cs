using System.Collections;
using Games.Core.Services;
using UnityEngine;

namespace Games.Core.Ui
{
    public static class PopupWaits
    {
        // Popup tắt xong mới tới màn fly reward; chờ cả hai để không chèn popup kế tiếp lên giữa màn fly.
        public static IEnumerator RewardPopupDone(IRewardDisplayState rewardDisplay)
        {
            if (rewardDisplay == null)
                yield break;

            yield return new WaitUntil(() => !rewardDisplay.IsBusy);
        }

        public static IEnumerator Closed<T>(IGamePopup popup) where T : PopupBase
        {
            if (popup == null)
                yield break;

            yield return new WaitUntil(() => !popup.IsShowing<T>());
        }
    }
}
