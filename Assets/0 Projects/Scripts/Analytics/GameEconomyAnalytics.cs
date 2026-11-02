using BallSort.Gameplay;
using Electron.Eject;
using Games.Core.Services;
using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    public static class GameEconomyAnalytics
    {
        public static void Earn(string resourceType, long amount, string source)
        {
            if (amount <= 0) return;
            AnalyticsDebug.Log($"resource_earn {resourceType} +{amount} source={source}");
        }

        public static void Spend(string resourceType, long amount, string sink)
        {
            if (amount <= 0) return;
            AnalyticsDebug.Log($"resource_spend {resourceType} {amount} sink={sink}");
        }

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
    }
}
