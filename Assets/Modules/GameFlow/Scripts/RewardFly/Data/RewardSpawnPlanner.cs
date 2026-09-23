using System;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public readonly struct RewardSpawnPlan
    {
        public readonly int[] Amounts;
        public readonly bool ShowAmountText;

        public RewardSpawnPlan(int[] amounts, bool showAmountText)
        {
            Amounts = amounts;
            ShowAmountText = showAmountText;
        }

        public int IconCount => Amounts?.Length ?? 0;
    }

    public static class RewardSpawnPlanner
    {
        public static RewardSpawnPlan Build(int totalAmount, RewardSpawnMode mode, int maxSpawnCount)
        {
            totalAmount = Mathf.Max(0, totalAmount);
            if (totalAmount == 0)
                return new RewardSpawnPlan(Array.Empty<int>(), false);

            if (mode == RewardSpawnMode.SingleWithAmount)
                return new RewardSpawnPlan(new[] { totalAmount }, true);

            int iconCount = Mathf.Clamp(totalAmount, 1, Mathf.Max(1, maxSpawnCount));
            var amounts = new int[iconCount];
            int per = totalAmount / iconCount;
            int remainder = totalAmount - (per * iconCount);
            for (int i = 0; i < iconCount; i++)
                amounts[i] = per + (i < remainder ? 1 : 0);

            return new RewardSpawnPlan(amounts, false);
        }
    }
}
