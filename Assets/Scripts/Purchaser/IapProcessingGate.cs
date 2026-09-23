using System.Collections;
using UnityEngine;
using Games.Modules.GameFlow;

namespace MNV
{
    // PurchaseProcessingPopup + timeout bắt buộc: không có backstop thì một callback store không về
    // là popup che vĩnh viễn, người chơi tưởng game hỏng và không mua được nữa.
    public class IapProcessingGate
    {
        private readonly MonoBehaviour _runner;
        private Coroutine _timeout;
        private bool _shown;

        public IapProcessingGate(MonoBehaviour runner)
        {
            _runner = runner;
        }

        public void Show(float timeoutSeconds)
        {
            Cancel();
            _shown = true;
            PopupManager.Instance.Show<PurchaseProcessingPopup>();
            _timeout = _runner.StartCoroutine(HideAfter(timeoutSeconds));
        }

        // Không chạm PopupManager khi chưa từng show: order replay lúc mở app cũng đi qua đây, lúc đó
        // PopupManager có thể còn chưa có trong scene.
        public void Hide()
        {
            Cancel();

            if (!_shown)
                return;

            _shown = false;
            PopupManager.Instance.Hide<PurchaseProcessingPopup>();
        }

        private void Cancel()
        {
            if (_timeout == null)
                return;

            _runner.StopCoroutine(_timeout);
            _timeout = null;
        }

        private IEnumerator HideAfter(float seconds)
        {
            // Realtime: timeScale có thể = 0 khi popup đang mở.
            yield return new WaitForSecondsRealtime(seconds);

            _timeout = null;
            _shown = false;
            PopupManager.Instance.Hide<PurchaseProcessingPopup>();
            Debug.LogWarning("[IAPManager] Purchase processing timed out - popup force hidden");
        }
    }
}
