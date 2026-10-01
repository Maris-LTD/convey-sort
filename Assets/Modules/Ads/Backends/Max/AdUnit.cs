using System;
using UnityEngine;

namespace Games.Modules.Ads.Max
{
    public class AdUnit
    {
        public string Name { get; }

        public string AdUnitId { get; }

        /// <summary>
        /// Càng nhỏ càng ưu tiên
        /// </summary>
        public int Priority { get; }

        public bool IsReady { get; private set; }

        public bool IsRetrying { get; set; }

        public int RetryAttempt { get; private set; }

        public string LastStatus { get; private set; }

        public string LastError { get; private set; }

        public float NextRetryTime { get; private set; }

        public double Revenue { get; private set; }

        public double LoadRevenue { get; private set; }

        public double PaidRevenue { get; private set; }

        public string NetworkName { get; private set; }

        public bool IsWaitingRetry =>
            NextRetryTime > Time.realtimeSinceStartup;

        public AdUnit(string _name,string adUnitId, int priority)
        {
            Name = _name;
            AdUnitId = adUnitId;
            Priority = priority;
        }

        public void SetRevenue(double revenue)
        {
            Revenue = revenue;
        }

        public void SetLoadRevenue(double revenue)
        {
            LoadRevenue = revenue;
        }

        public void SetNetworkName(string networkName)
        {
            NetworkName = networkName;
        }

        public void SetPaidRevenue(double revenue)
        {
            PaidRevenue = revenue;
        }

        public void MarkLoaded()
        {
            IsReady = true;
            RetryAttempt = 0;
            IsRetrying = false;

            LastError = string.Empty;
            LastStatus = $"Loaded (${Revenue:F6})";
        }

        public void MarkLoadFailed(string error)
        {
            IsReady = false;
            RetryAttempt++;

            LastError = error;
            LastStatus = "Load Failed";
        }

        public void MarkNotReady()
        {
            IsReady = false;
        }

        public void ResetRetry()
        {
            RetryAttempt = 0;
            IsRetrying = false;
        }

        public float GetRetryDelay()
        {
            return (float)Math.Pow(
                2,
                Math.Min(6, RetryAttempt));
        }

        public void MarkLoading()
        {
            LastStatus = "Loading";
        }

        public void MarkShowing()
        {
            LastStatus = $"Showing (${Revenue:F6})";
        }

        public void MarkClosed()
        {
            LastStatus = "Closed";
        }

        public void MarkRetry(float delay)
        {
            NextRetryTime =
                Time.realtimeSinceStartup + delay;
        }
    }
}