using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MaxSdkBase;

namespace Games.Modules.Ads.Max
{
    public abstract class BaseFullscreenAd
    {
        protected readonly MonoBehaviour runner;

        protected readonly List<AdUnit> units = new();

        protected bool isShowing;

        public bool IsReady => units.Any(x => x.IsReady);

        protected BaseFullscreenAd(MonoBehaviour runner, string highId, string mediumId, string lowId)
        {
            this.runner = runner;

            units.Add(new AdUnit("High: ", highId, 0));
            units.Add(new AdUnit("Medium: ", mediumId, 1));
            units.Add(new AdUnit("Low: ", lowId, 2));
        }

        public event Action<string, MaxSdkBase.AdInfo> OnRevenuePaid;

        public virtual void Init()
        {
            runner.StartCoroutine(InitialLoad());
        }

        public List<(string adUnitId, bool isReady)> GetDebugUnits()
        {
            return units.Select(x => (x.AdUnitId, x.IsReady)).ToList();
        }

        public virtual void Dispose()
        {
        }

        private IEnumerator InitialLoad()
        {
            Load(units[2]);

            yield return new WaitForSeconds(0.5f);

            Load(units[1]);

            yield return new WaitForSeconds(0.5f);

            Load(units[0]);
        }

        protected abstract void Load(AdUnit unit);

        protected AdUnit GetUnit(string adUnitId)
        {
            return units.FirstOrDefault(x => x.AdUnitId == adUnitId);
        }

        protected AdUnit GetBestReadyAd()
        {
            //   return units.Where(x => x.IsReady).OrderByDescending(x => x.Revenue).FirstOrDefault();
            return units
                .Where(x => x.IsReady)
                .OrderByDescending(x => x.LoadRevenue)
                .ThenBy(x => x.Priority)
                .FirstOrDefault();
        }

        protected virtual void OnLoadedInternal(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            var unit = GetUnit(adUnitId);

            if (unit == null)
                return;

            unit.SetRevenue(adInfo.Revenue);

            unit.SetLoadRevenue(adInfo.Revenue);

            unit.SetNetworkName(adInfo.NetworkName);

            unit.MarkLoaded();
        }

        protected virtual void OnLoadFailedInternal(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            var unit = GetUnit(adUnitId);

            if (unit == null)
                return;

            unit.MarkLoadFailed($"{errorInfo.Code} - {errorInfo.Message}");

            if (unit.IsRetrying)
                return;

            runner.StartCoroutine(
                RetryLoad(unit));
        }

        protected virtual void OnHiddenInternal(string adUnitId)
        {
            isShowing = false;

            var unit = GetUnit(adUnitId);

            if (unit == null)
                return;

            unit.MarkNotReady();

            Load(unit);
        }

        protected virtual void OnDisplayFailedInternal(string adUnitId)
        {
            isShowing = false;

            var unit = GetUnit(adUnitId);

            if (unit == null)
                return;

            unit.MarkNotReady();
            unit.ResetRetry();

            Load(unit);
        }

        protected void OnRevenuePaidInternal(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if UNITY_EDITOR
            // Tracking...
            Debug.Log($"{GetType().Name} Revenue: {adInfo.Revenue}");
#endif

            var unit = GetUnit(adUnitId);

            if (unit != null)
            {
                unit.SetPaidRevenue(adInfo.Revenue);
            }

            OnRevenuePaid?.Invoke(adUnitId, adInfo);
        }

        private IEnumerator RetryLoad(AdUnit unit)
        {
            unit.IsRetrying = true;

            float delay = unit.GetRetryDelay();

            unit.MarkRetry(delay);

            yield return new WaitForSeconds(delay);

            unit.IsRetrying = false;

            if (unit.IsReady)
                yield break;

            Load(unit);
        }
    }
}