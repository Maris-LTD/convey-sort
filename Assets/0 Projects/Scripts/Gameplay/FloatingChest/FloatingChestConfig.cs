using System;
using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay.FloatingChest
{
    [Serializable]
    public class FloatingChestRewardWeight
    {
        public FloatingChestRewardType type;
        [Min(1)] public int weight = 10;
        [Min(1)] public int minAmount = 1;
        [Min(1)] public int maxAmount = 1;

        public FloatingChestRewardWeight()
        {
        }

        public FloatingChestRewardWeight(FloatingChestRewardType type, int weight, int minAmount, int maxAmount)
        {
            this.type = type;
            this.weight = weight;
            this.minAmount = minAmount;
            this.maxAmount = maxAmount;
        }
    }

    [CreateAssetMenu(fileName = nameof(FloatingChestConfig), menuName = "BallSort/FloatingChest/" + nameof(FloatingChestConfig))]
    public class FloatingChestConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private int maxClaimsPerDay = 4;
        [SerializeField, Min(0f)] private float cooldownSeconds = 180f;
        [SerializeField] private List<FloatingChestRewardWeight> rewardWeights = new();

        public int MaxClaimsPerDay => Mathf.Max(1, maxClaimsPerDay);
        public float CooldownSeconds => Mathf.Max(0f, cooldownSeconds);
        public IReadOnlyList<FloatingChestRewardWeight> RewardWeights => EnsureWeights();

        public void SetLimits(int maxClaims, float cooldown)
        {
            maxClaimsPerDay = maxClaims;
            cooldownSeconds = cooldown;
        }

        public void SetRewardWeights(List<FloatingChestRewardWeight> weights)
        {
            rewardWeights = weights ?? new List<FloatingChestRewardWeight>();
        }

        public FloatingChestReward RollReward(System.Random rng = null)
        {
            var weights = EnsureWeights();
            rng ??= new System.Random();

            int totalWeight = 0;
            for (int i = 0; i < weights.Count; i++)
                totalWeight += Mathf.Max(0, weights[i].weight);

            if (totalWeight <= 0)
                return new FloatingChestReward(FloatingChestRewardType.Coin, 100);

            int roll = rng.Next(totalWeight);
            int accumulated = 0;
            for (int i = 0; i < weights.Count; i++)
            {
                var entry = weights[i];
                if (entry.weight <= 0)
                    continue;

                accumulated += entry.weight;
                if (roll < accumulated)
                {
                    int min = Mathf.Max(1, entry.minAmount);
                    int max = Mathf.Max(min, entry.maxAmount);
                    int amount = min == max ? min : rng.Next(min, max + 1);
                    return new FloatingChestReward(entry.type, amount);
                }
            }

            return new FloatingChestReward(FloatingChestRewardType.Coin, 100);
        }

        private List<FloatingChestRewardWeight> EnsureWeights()
        {
            if (rewardWeights == null || rewardWeights.Count == 0)
            {
                rewardWeights = new List<FloatingChestRewardWeight>
                {
                    new(FloatingChestRewardType.Coin, 40, 100, 300),
                    new(FloatingChestRewardType.AddSlot, 20, 1, 1),
                    new(FloatingChestRewardType.RemoveColor, 20, 1, 1),
                    new(FloatingChestRewardType.Live, 20, 1, 1)
                };
            }
            return rewardWeights;
        }
    }
}
