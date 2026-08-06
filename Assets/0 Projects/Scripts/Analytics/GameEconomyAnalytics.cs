using System.Collections.Generic;
using BallSort.Gameplay;
using MNV;
using VCGames.LiveOps.Analytics;
using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    /// <summary>
    /// Helper mỏng bọc SDK cho dòng tài nguyên (economy). Gọi tại call-site nơi biết rõ
    /// nguồn (Source.*) / đích (Sink.*). Bắn qua SDK LiveOpsAnalytics (event resource_earn/spend),
    /// KHÔNG dùng tên tự đặt — dùng đúng hằng trong AnalyticsSchema (registry studio).
    ///
    /// resourceType/source/sink là các hằng closed-enum: giá trị lạ sẽ bị SDK gom về 'unknown'.
    /// </summary>
    public static class GameEconomyAnalytics
    {
        /// <summary>
        /// Giá trị sink/source cho dòng MẠNG mà registry chưa khai. sink/source là enum ĐÓNG nên
        /// ingest sẽ gom về 'unknown' + cảnh báo cho tới khi khai — volume vẫn ghi đủ, chỉ mất nhãn.
        /// TODO(analytics): khai sink 'play_level' và source 'life_regen' trong
        /// big-data/schema/registry/games/ballsort.yaml rồi regen, sau đó trỏ về hằng sinh ra.
        /// </summary>
        public static class PendingRegistry
        {
            public const string SinkPlayLevel = "play_level";
            public const string SourceLifeRegen = "life_regen";
        }

        public static void Earn(string resourceType, long amount, string source)
        {
            if (amount <= 0) return;
            AnalyticsDebug.Log($"resource_earn {resourceType} +{amount} source={source} balance={BalanceOf(resourceType)}");
            LiveOpsAnalytics.Track(EventName.ResourceEarn, new Dictionary<string, object>
            {
                [ParamName.ResourceType] = resourceType,
                [ParamName.Amount] = amount,
                [ParamName.Source] = source,
                [ParamName.BalanceAfter] = BalanceOf(resourceType),
            });
        }

        public static void Spend(string resourceType, long amount, string sink)
        {
            if (amount <= 0) return;
            // amount LUÔN DƯƠNG; nhận/tiêu phân biệt bằng event (resource_earn vs resource_spend).
            AnalyticsDebug.Log($"resource_spend {resourceType} {amount} sink={sink} balance={BalanceOf(resourceType)}");
            LiveOpsAnalytics.Track(EventName.ResourceSpend, new Dictionary<string, object>
            {
                [ParamName.ResourceType] = resourceType,
                [ParamName.Amount] = amount,
                [ParamName.Sink] = sink,
                [ParamName.BalanceAfter] = BalanceOf(resourceType),
            });
        }

        /// <summary>Map BoosterType -> hằng ResourceType/Sink tương ứng (tên khớp registry).</summary>
        public static string BoosterResource(BoosterType type) => type switch
        {
            BoosterType.Undo => ResourceType.BoosterUndo,
            BoosterType.Shuffle => ResourceType.BoosterShuffle,
            BoosterType.AddSlot => ResourceType.BoosterAddSlot,
            BoosterType.RemoveColor => ResourceType.BoosterRemoveColor,
            _ => "unknown",
        };

        public static string BoosterSink(BoosterType type) => type switch
        {
            BoosterType.Undo => Sink.BoosterUndo,
            BoosterType.Shuffle => Sink.BoosterShuffle,
            BoosterType.AddSlot => Sink.BoosterAddSlot,
            BoosterType.RemoveColor => Sink.BoosterRemoveColor,
            _ => "unknown",
        };

        // Số dư sau giao dịch để anti-cheat/economy soi bất thường.
        private static long BalanceOf(string resourceType)
        {
            if (resourceType == ResourceType.Coin) return UserData.Data.coin;
            if (resourceType == ResourceType.Life) return UserData.Data.life;
            if (resourceType == ResourceType.BoosterUndo) return UserData.GetBoosterAmount(BoosterType.Undo);
            if (resourceType == ResourceType.BoosterShuffle) return UserData.GetBoosterAmount(BoosterType.Shuffle);
            if (resourceType == ResourceType.BoosterAddSlot) return UserData.GetBoosterAmount(BoosterType.AddSlot);
            if (resourceType == ResourceType.BoosterRemoveColor) return UserData.GetBoosterAmount(BoosterType.RemoveColor);
            return 0;
        }
    }
}
