using System.Collections.Generic;
using BallSort.Gameplay;
using Electron.Eject;
using Games.Core.Services;
using VCGames.LiveOps.Analytics;
using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    /// <summary>
    /// Helper mỏng bọc SDK cho dòng tài nguyên (economy). Gọi tại call-site nơi biết rõ
    /// nguồn (Source.*) / đích (Sink.*). Bắn qua SDK LiveOpsAnalytics (event resource_earn/spend),
    /// resourceType/source/sink là các hằng closed-enum: giá trị lạ sẽ bị SDK gom về 'unknown'.
    /// </summary>
    public static class GameEconomyAnalytics
    {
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
            if (resourceType == ResourceType.Coin) return Eject.GetService<IGameCoinData>()?.Coin ?? 0;
            if (resourceType == ResourceType.Life) return Eject.GetService<IGameLiveData>()?.Life ?? 0;
            if (resourceType == ResourceType.BoosterUndo) return BoosterAmount(BoosterType.Undo);
            if (resourceType == ResourceType.BoosterShuffle) return BoosterAmount(BoosterType.Shuffle);
            if (resourceType == ResourceType.BoosterAddSlot) return BoosterAmount(BoosterType.AddSlot);
            if (resourceType == ResourceType.BoosterRemoveColor) return BoosterAmount(BoosterType.RemoveColor);
            return 0;
        }

        private static int BoosterAmount(BoosterType type)
        {
            return Eject.GetService<IBallSortBoosterData>()?.GetBoosterAmount(type) ?? 0;
        }
    }
}
