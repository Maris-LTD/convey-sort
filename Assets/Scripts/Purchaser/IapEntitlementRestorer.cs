using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Purchasing;

namespace MNV
{
    public class IapEntitlementRestorer : MonoBehaviour
    {
        private const float ReadyPollInterval = 0.25f;
        private const float ReadyTimeout = 180f;
        private const float FetchRetryDelay = 3f;
        private const float ManualRestoreTimeout = 15f;
        private const int MaxFetchRetries = 2;

        private static IapEntitlementRestorer _instance;

        private IPurchaseService _purchase;
        private Action<bool> _manualDone;
        private Coroutine _manualTimeout;
        private int _retries;

        public static event Action<int> OnEntitlementsRecorded;

        public static bool IsAvailable => _instance != null && _instance._purchase != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!BallSort.Global.AppBuildVariant.IapEnabled)
                return;

            if (_instance != null)
                return;

            var host = new GameObject(nameof(IapEntitlementRestorer));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<IapEntitlementRestorer>();
        }

        public static bool RestoreNow(Action<bool> onDone)
        {
            if (!IsAvailable || _instance._manualDone != null)
                return false;

            _instance.BeginManualRestore(onDone);
            return true;
        }

        private void Start()
        {
            StartCoroutine(SubscribeWhenReady());
        }

        private IEnumerator SubscribeWhenReady()
        {
            var elapsed = 0f;
            while (!IsStoreReady() && elapsed < ReadyTimeout)
            {
                yield return new WaitForSecondsRealtime(ReadyPollInterval);
                elapsed += ReadyPollInterval;
            }

            if (!IsStoreReady())
                yield break;

            _purchase = UnityIAPServices.DefaultPurchase();
            _purchase.OnPurchasesFetched += OnPurchasesFetched;
            _purchase.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
            _purchase.FetchPurchases();
        }

        private static bool IsStoreReady()
        {
            return !IAPManager.IsNullUnchecked && IAPManager.Instance.IsReady;
        }

        private void BeginManualRestore(Action<bool> onDone)
        {
            _manualDone = onDone ?? (_ => { });
            _manualTimeout = StartCoroutine(ManualTimeoutRoutine());

            IAPManager.Instance.RestorePurchases(success =>
            {
                if (!success)
                    CompleteManual(false);
            });
        }

        private IEnumerator ManualTimeoutRoutine()
        {
            yield return new WaitForSecondsRealtime(ManualRestoreTimeout);

            _manualTimeout = null;
            CompleteManual(IapEntitlementRecorder.HasAnyEntitlement());
        }

        private void CompleteManual(bool success)
        {
            if (_manualDone == null)
                return;

            var callback = _manualDone;
            _manualDone = null;

            if (_manualTimeout != null)
            {
                StopCoroutine(_manualTimeout);
                _manualTimeout = null;
            }

            callback(success);
        }

        private void OnPurchasesFetched(Orders orders)
        {
            _retries = 0;

            var recorded = IapEntitlementRecorder.RecordAll(orders);
            if (recorded > 0)
                OnEntitlementsRecorded?.Invoke(recorded);

            CompleteManual(IapEntitlementRecorder.HasAnyEntitlement());
        }

        private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
        {
            CompleteManual(false);

            if (_retries++ >= MaxFetchRetries)
                return;

            StartCoroutine(RetryFetchRoutine());
        }

        private IEnumerator RetryFetchRoutine()
        {
            yield return new WaitForSecondsRealtime(FetchRetryDelay);

            _purchase?.FetchPurchases();
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;

            if (_purchase == null)
                return;

            _purchase.OnPurchasesFetched -= OnPurchasesFetched;
            _purchase.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
        }
    }
}
