using UnityEngine;
using UnityEngine.UI;
using System.Text;

namespace MNV.Advertising
{
    public class HomeAdsDebugUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Button interButton;
        [SerializeField] private Button rewardButton;
        [SerializeField] private Text debugText;
        private readonly StringBuilder sb = new();

        private void Start()
        {
            interButton.onClick.AddListener(OnClickInter);
            rewardButton.onClick.AddListener(OnClickReward);
        }

        private void Update()
        {
            UpdateDebugInfo();
        }

        private void OnClickInter()
        {
            bool success = AdsManager.Instance.ShowInterstitial();

            debugText.text = success ? "Show Interstitial" : "Interstitial NOT READY";
        }

        private void OnClickReward()
        {
            bool success = AdsManager.Instance.ShowRewarded(() =>
                {
                    debugText.text = "Reward Granted!";
                });

            if (!success)
            {
                debugText.text = "Rewarded NOT READY";
            }
            else
            {
                debugText.text = "Show Rewarded";
            }
        }

        private void UpdateDebugInfo()
        {
            if (AdsManager.Instance == null)
                return;

            sb.Clear();

            sb.AppendLine("=== INTERSTITIAL ===");

            foreach (var unit in AdsManager.Instance.GetInterstitialUnits())
            {
                sb.AppendLine($"{unit.Name} ({unit.AdUnitId})");
                sb.AppendLine($"Network : {unit.NetworkName}");
                sb.AppendLine($"Ready : {unit.IsReady}");
                sb.AppendLine($"Status : {unit.LastStatus}");
                sb.AppendLine($"Load Revenue : {unit.LoadRevenue:F6}");
                sb.AppendLine($"Paid Revenue : {unit.PaidRevenue:F6}");

                if (!string.IsNullOrEmpty(unit.LastError))
                    sb.AppendLine($"Error : {unit.LastError}");

                float retry = Mathf.Max(0, unit.NextRetryTime - Time.realtimeSinceStartup);

                if (retry > 0)
                    sb.AppendLine($"Retry : {retry:0.0}s");

                sb.AppendLine();
            }

            sb.AppendLine("=== REWARDED ===");

            foreach (var unit in AdsManager.Instance.GetRewardedUnits())
            {
                sb.AppendLine($"{unit.Name} ({unit.AdUnitId})");
                sb.AppendLine($"Network : {unit.NetworkName}");
                sb.AppendLine($"Ready : {unit.IsReady}");
                sb.AppendLine($"Status : {unit.LastStatus}");
                sb.AppendLine($"Load Revenue : {unit.LoadRevenue:F6}");
                sb.AppendLine($"Paid Revenue : {unit.PaidRevenue:F6}");

                if (!string.IsNullOrEmpty(unit.LastError))
                    sb.AppendLine($"Error : {unit.LastError}");

                float retry =
                    Mathf.Max(0, unit.NextRetryTime - Time.realtimeSinceStartup);

                if (retry > 0)
                    sb.AppendLine($"Retry : {retry:0.0}s");

                sb.AppendLine();
            }

            debugText.text = sb.ToString();
        }

        private void AppendInterStatus(StringBuilder sb)
        {
            sb.AppendLine("--- INTERSTITIAL ---");

            var inter = AdsManager.Instance.GetInterstitialDebug();

            foreach (var i in inter)
            {
                sb.AppendLine($"{i.adUnitId} | Ready: {i.isReady}");
            }
        }

        private void AppendRewardStatus(StringBuilder sb)
        {
            sb.AppendLine("--- REWARDED ---");

            var reward = AdsManager.Instance.GetRewardedDebug();

            foreach (var r in reward)
            {
                sb.AppendLine($"{r.adUnitId} | Ready: {r.isReady}");
            }
        }
    }
}