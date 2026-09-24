using System.Collections.Generic;
using System.Text;
using BallSort.Analytics;
using BallSort.Analytics.Amore;
using Games.Modules.Ads;
using VCGames.LiveOps.Analytics;

namespace BallSort
{
    public class AdsAnalyticsAdapter : IAdsAnalytics
    {
        private readonly Dictionary<string, string> _snakeNames = new();

        public string Offered(AdFormatKind format, string placement)
        {
            var pl = Snake(placement);
            var requestId = LiveOpsAnalytics.Ads.Offered(ToLiveOps(format), pl);

            if (format == AdFormatKind.Rewarded)
            {
                AnalyticsDebug.Log($"ad_offered rewarded placement={pl} reqId={requestId}");
                if (AdPlacementIds.TryReward(placement, out var reward))
                    AmoreAdsTracker.LogRvOffer(reward);
            }
            else if (AdPlacementIds.TryInter(placement, out var inter))
            {
                AmoreAdsTracker.LogIntOffer(inter);
            }

            return requestId;
        }

        public void Requested(string requestId, AdFormatKind format, string placement)
        {
            var pl = Snake(placement);
            LiveOpsAnalytics.Ads.Requested(requestId, ToLiveOps(format), pl);

            if (format == AdFormatKind.Rewarded)
                AnalyticsDebug.Log($"ad_requested rewarded placement={pl} reqId={requestId}");
        }

        public void Blocked(AdFormatKind format, string placement, AdsBlockReason reason)
        {
            var kind = format == AdFormatKind.Interstitial ? "inter" : "rewarded";
            AnalyticsDebug.Log($"{kind} {Snake(placement)} bị chặn ({reason}) -> không log funnel");
        }

        public void ShowStarted(string requestId, AdFormatKind format, string placement)
        {
            AdsAnalyticsTracker.Instance?.BeginShow(requestId, ToLiveOps(format), Snake(placement));
        }

        public void ShowCancelled()
        {
            AdsAnalyticsTracker.Instance?.CancelShow();
        }

        public void Unavailable(string requestId, AdFormatKind format, string placement, bool ready, bool allowed,
            AdsBlockReason reason)
        {
            var liveOpsFormat = ToLiveOps(format);
            var pl = Snake(placement);
            var failReason = allowed ? AdFailReason.NoFill : AdFailReason.Capped;
            AnalyticsDebug.Log($"ad_failed {liveOpsFormat} placement={pl} reason={failReason} (ready={ready} allowed={allowed} block={reason})");
            LiveOpsAnalytics.Ads.Failed(requestId, liveOpsFormat, pl, failReason);
        }

        private static string ToLiveOps(AdFormatKind format) => format switch
        {
            AdFormatKind.Interstitial => AdFormat.Interstitial,
            AdFormatKind.Rewarded => AdFormat.Rewarded,
            _ => AdFormat.Banner,
        };

        private string Snake(string pascal)
        {
            if (string.IsNullOrEmpty(pascal)) return pascal;
            if (_snakeNames.TryGetValue(pascal, out var cached)) return cached;

            var sb = new StringBuilder(pascal.Length + 8);
            for (var i = 0; i < pascal.Length; i++)
            {
                var c = pascal[i];
                if (char.IsUpper(c)) { if (i > 0) sb.Append('_'); sb.Append(char.ToLowerInvariant(c)); }
                else sb.Append(c);
            }

            var snake = sb.ToString();
            _snakeNames[pascal] = snake;
            return snake;
        }
    }
}
