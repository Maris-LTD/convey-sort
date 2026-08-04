using System.Collections.Generic;
using BallSort.GameData;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BallSort.LevelBalance
{
    public class LevelLayerShuffler
    {
        private const int MinPickedHolders = 2;
        private const int MaxAttemptsPerSwap = 8;

        private readonly List<HolderData> _candidates = new();
        private readonly List<HolderData> _picked = new();

        public int Shuffle(LevelData levelData, int minHolder, int maxHolder, int minLayer, int maxLayer)
        {
            var holders = levelData?.holders;
            if (holders == null || holders.Count < MinPickedHolders) return 0;

            CollectCandidates(holders);

            int maxPicked = Mathf.Min(maxHolder, _candidates.Count);
            if (maxPicked < MinPickedHolders) return 0;
            int minPicked = Mathf.Clamp(minHolder, MinPickedHolders, maxPicked);

            int holderCount = Random.Range(minPicked, maxPicked + 1);
            PickHolders(holderCount);

            int lowLayer = Mathf.Max(1, Mathf.Min(minLayer, maxLayer));
            int highLayer = Mathf.Max(lowLayer, maxLayer);
            int layerCount = Random.Range(lowLayer, highLayer + 1);

            int swapTimes = holderCount * layerCount;
            int applied = 0;
            for (int i = 0; i < swapTimes; i++)
            {
                if (TrySwapOnce(layerCount)) applied++;
            }
            return applied;
        }

        private void CollectCandidates(List<HolderData> holders)
        {
            _candidates.Clear();

            for (int i = 0; i < holders.Count; i++)
            {
                var holder = holders[i];
                if (holder?.movers == null || holder.width <= 0) continue;
                if (!HolderMechanicInspector.IsNormalHolder(holder)) continue;
                if (HolderMechanicInspector.HasModifiedMover(holder)) continue;
                if (holder.movers.Count < holder.width) continue;

                _candidates.Add(holder);
            }
        }

        private void PickHolders(int count)
        {
            _picked.Clear();

            for (int i = _candidates.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (_candidates[i], _candidates[j]) = (_candidates[j], _candidates[i]);
            }

            for (int i = 0; i < count && i < _candidates.Count; i++)
            {
                _picked.Add(_candidates[i]);
            }
        }

        private bool TrySwapOnce(int layerCount)
        {
            for (int attempt = 0; attempt < MaxAttemptsPerSwap; attempt++)
            {
                int first = Random.Range(0, _picked.Count);
                int second = Random.Range(0, _picked.Count);
                if (first == second) continue;

                int layerToSwap = Random.Range(0, layerCount);

                if (TrySwapLayers(_picked[first], layerToSwap, _picked[second], layerToSwap)) return true;
            }
            return false;
        }

        private static bool TrySwapLayers(HolderData a, int layerA, HolderData b, int layerB)
        {
            if (a.width != b.width) return false;

            int width = a.width;
            int startA = layerA * width;
            int startB = layerB * width;
            if (startA + width > a.movers.Count || startB + width > b.movers.Count) return false;

            // Slot trống nằm ở phía trước khay, tráo bóng thật vào đó sẽ tạo bóng lơ lửng.
            for (int i = 0; i < width; i++)
            {
                if (LayerCellGrid.IsEmptySlot(a.movers[startA + i])) return false;
                if (LayerCellGrid.IsEmptySlot(b.movers[startB + i])) return false;
            }

            for (int i = 0; i < width; i++)
            {
                (a.movers[startA + i], b.movers[startB + i]) = (b.movers[startB + i], a.movers[startA + i]);
            }
            return true;
        }
    }
}
