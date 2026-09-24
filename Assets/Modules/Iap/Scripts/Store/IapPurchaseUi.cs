using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Iap
{
    // PurchaseProcessingPopup + timeout bắt buộc: không có backstop thì một callback store không về
    // là popup che vĩnh viễn, người chơi tưởng game hỏng và không mua được nữa.
    internal sealed class IapPurchaseUi
    {
        private const float ProcessingTimeout = 60f;
        private const string SuccessTitle = "Purchase Success!";
        private const float SuccessTitleSize = 100f;

        [Inject] private readonly IGamePopup _popup;
        [Inject] private readonly IRewardPresenter _rewardPresenter;

        private CancellationTokenSource _timeout;
        private bool _shown;

        public void ShowProcessing()
        {
            CancelTimeout();
            _shown = true;
            _popup.Show<PurchaseProcessingPopup>();
            _timeout = new CancellationTokenSource();
            HideAfter(ProcessingTimeout, _timeout.Token).Forget();
        }

        // Không chạm PopupManager khi chưa từng show: order replay lúc mở app cũng đi qua đây, lúc đó
        // PopupManager có thể còn chưa có trong scene.
        public void HideProcessing()
        {
            CancelTimeout();

            if (!_shown)
                return;

            _shown = false;
            _popup.Hide<PurchaseProcessingPopup>();
        }

        public void ShowFailed()
        {
            HideProcessing();
            _popup.Get<PurchaseFailedPopup>().Setup();
            _popup.Show<PurchaseFailedPopup>();
        }

        public void ShowSuccess(IReadOnlyList<RewardData> rewards)
        {
            _rewardPresenter.ShowRewards(SuccessTitle, SuccessTitleSize, rewards.ToArray());
        }

        private void CancelTimeout()
        {
            if (_timeout == null)
                return;

            _timeout.Cancel();
            _timeout.Dispose();
            _timeout = null;
        }

        private async UniTaskVoid HideAfter(float seconds, CancellationToken token)
        {
            // Realtime: timeScale có thể = 0 khi popup đang mở.
            bool cancelled = await UniTask.Delay(TimeSpan.FromSeconds(seconds), DelayType.Realtime,
                cancellationToken: token).SuppressCancellationThrow();
            if (cancelled)
                return;

            _timeout?.Dispose();
            _timeout = null;
            _shown = false;
            _popup.Hide<PurchaseProcessingPopup>();
            Debug.LogWarning("[IAPManager] Purchase processing timed out - popup force hidden");
        }
    }
}
