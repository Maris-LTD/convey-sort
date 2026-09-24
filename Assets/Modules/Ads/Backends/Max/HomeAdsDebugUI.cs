using UnityEngine;
using UnityEngine.UI;
using System.Text;

namespace Games.Modules.Ads.Max
{
    public class HomeAdsDebugUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Button interButton;
        [SerializeField] private Button rewardButton;
        [SerializeField] private Text debugText;
        private readonly StringBuilder sb = new();
        private MaxAdsBackend backend;

        private void Start()
        {
            interButton.onClick.AddListener(OnClickInter);
            rewardButton.onClick.AddListener(OnClickReward);
            ResolveBackend();
        }

        private void Update()
        {
            UpdateDebugInfo();
        }

        private void OnClickInter()
        {
            bool success = ResolveBackend() && backend.ShowInterstitial(null, null);

            debugText.text = success ? "Show Interstitial" : "Interstitial NOT READY";
        }

        private void OnClickReward()
        {
            bool success = ResolveBackend() && backend.ShowRewarded(null, rewarded =>
                {
                    if (rewarded)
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
            if (backend == null)
                return;

            sb.Clear();

            sb.AppendLine("=== INTERSTITIAL ===");

            foreach (var unit in backend.InterstitialUnits)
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

            foreach (var unit in backend.RewardedUnits)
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

        private bool ResolveBackend()
        {
            if (backend == null)
            {
                var host = FindAnyObjectByType<MaxAdsHost>();
                backend = host != null ? host.Backend : null;
            }

            return backend != null;
        }
    }
}