using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public static class StageClaims
    {
        private static readonly BattlePassTrack[] Tracks = { BattlePassTrack.Free, BattlePassTrack.Premium };

        public static StageState GetState(BattlePassSaveData save, BattlePassConfig config, int stage,
            BattlePassTrack track)
        {
            if (!config.IsValidStage(stage))
                return StageState.Empty;

            if (IsClaimed(save, stage, track))
                return StageState.Claimed;

            if (config.GetRewards(stage, track).Count == 0)
                return StageState.Empty;

            if (!KeyProgression.IsReached(save, config, stage))
                return StageState.Locked;

            if (track == BattlePassTrack.Premium && !save.premium)
                return StageState.RequiresPremium;

            return StageState.Claimable;
        }

        public static bool IsClaimed(BattlePassSaveData save, int stage, BattlePassTrack track) =>
            save.ClaimsOf(track).Contains(stage);

        public static bool TryClaim(BattlePassSaveData save, BattlePassConfig config, int stage,
            BattlePassTrack track, out IReadOnlyList<RewardData> rewards)
        {
            rewards = Array.Empty<RewardData>();
            if (GetState(save, config, stage, track) != StageState.Claimable)
                return false;

            save.ClaimsOf(track).Add(stage);
            rewards = config.GetRewards(stage, track);
            return true;
        }

        public static int ClaimableCount(BattlePassSaveData save, BattlePassConfig config)
        {
            int count = 0;
            int reached = KeyProgression.CurrentStage(save, config);
            for (int stage = 0; stage < reached; stage++)
            {
                foreach (BattlePassTrack track in Tracks)
                {
                    if (GetState(save, config, stage, track) == StageState.Claimable)
                        count++;
                }
            }

            return count;
        }

        public static List<RewardData> CollectClaimable(BattlePassSaveData save, BattlePassConfig config)
        {
            var rewards = new List<RewardData>();
            int reached = KeyProgression.CurrentStage(save, config);
            for (int stage = 0; stage < reached; stage++)
            {
                foreach (BattlePassTrack track in Tracks)
                {
                    if (GetState(save, config, stage, track) == StageState.Claimable)
                        rewards.AddRange(config.GetRewards(stage, track));
                }
            }

            return rewards;
        }

        public static List<RewardData> ClaimAll(BattlePassSaveData save, BattlePassConfig config)
        {
            var rewards = new List<RewardData>();
            int reached = KeyProgression.CurrentStage(save, config);
            for (int stage = 0; stage < reached; stage++)
            {
                foreach (BattlePassTrack track in Tracks)
                {
                    if (TryClaim(save, config, stage, track, out IReadOnlyList<RewardData> claimed))
                        rewards.AddRange(claimed);
                }
            }

            return rewards;
        }
    }
}
