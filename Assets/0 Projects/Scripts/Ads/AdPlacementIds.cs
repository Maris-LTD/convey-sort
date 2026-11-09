using System;
using System.Collections.Generic;

namespace BallSort
{
    public static class AdPlacementIds
    {
        public const string Victory = "Victory";
        public const string PlayOnContinue = "PlayOnContinue";
        public const string BoosterUndo = "BoosterUndo";
        public const string BoosterShuffle = "BoosterShuffle";
        public const string BoosterAddSlot = "BoosterAddSlot";
        public const string BoosterRemoveColor = "BoosterRemoveColor";
        public const string RefillLives = "RefillLives";
        public const string DailyRewardDouble = "DailyRewardDouble";
        public const string HomeFloatingChest = "HomeFloatingChest";

        public const string WinLevel = "WinLevel";
        public const string LoseLevel = "LoseLevel";
        public const string TryLevelAgain = "TryLevelAgain";
        public const string ResumeLevel = "ResumeLevel";
        public const string QuitLevel = "QuitLevel";

        private static readonly Dictionary<string, RewardPlacement> RewardById = BuildLookup<RewardPlacement>();
        private static readonly Dictionary<string, InterPlacement> InterById = BuildLookup<InterPlacement>();

        public static string Of(RewardPlacement placement) => placement switch
        {
            RewardPlacement.Victory => Victory,
            RewardPlacement.PlayOnContinue => PlayOnContinue,
            RewardPlacement.BoosterUndo => BoosterUndo,
            RewardPlacement.BoosterShuffle => BoosterShuffle,
            RewardPlacement.BoosterAddSlot => BoosterAddSlot,
            RewardPlacement.BoosterRemoveColor => BoosterRemoveColor,
            RewardPlacement.RefillLives => RefillLives,
            RewardPlacement.DailyRewardDouble => DailyRewardDouble,
            RewardPlacement.HomeFloatingChest => HomeFloatingChest,
            _ => placement.ToString()
        };

        public static string Of(InterPlacement placement) => placement switch
        {
            InterPlacement.WinLevel => WinLevel,
            InterPlacement.LoseLevel => LoseLevel,
            InterPlacement.TryLevelAgain => TryLevelAgain,
            InterPlacement.ResumeLevel => ResumeLevel,
            InterPlacement.QuitLevel => QuitLevel,
            _ => placement.ToString()
        };

        public static bool TryReward(string id, out RewardPlacement placement)
        {
            placement = default;
            return !string.IsNullOrEmpty(id) && RewardById.TryGetValue(id, out placement);
        }

        public static bool TryInter(string id, out InterPlacement placement)
        {
            placement = default;
            return !string.IsNullOrEmpty(id) && InterById.TryGetValue(id, out placement);
        }

        private static Dictionary<string, T> BuildLookup<T>() where T : struct, Enum
        {
            var lookup = new Dictionary<string, T>();
            foreach (T value in Enum.GetValues(typeof(T)))
                lookup[value.ToString()] = value;
            return lookup;
        }
    }
}
