using System.Collections.Generic;
using BallSort.GameData;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BallSort.LevelBalance
{
    public class LevelColorSwapper
    {
        private readonly ColorConfigDb _colorConfigDb;

        private readonly HashSet<int> _usedColors = new();
        private readonly HashSet<int> _reservedColors = new();
        private readonly List<int> _sourcePool = new();
        private readonly List<int> _targetPool = new();
        private readonly Dictionary<int, int> _remap = new();

        public LevelColorSwapper(ColorConfigDb colorConfigDb)
        {
            _colorConfigDb = colorConfigDb;
        }

        public int Swap(LevelData levelData)
        {
            if (levelData == null || _colorConfigDb == null) return 0;

            BuildPools(levelData);
            BuildRemap();
            if (_remap.Count == 0) return 0;

            ReplaceColors(levelData.holders);
            ReplaceColors(levelData.continueHolders);
            return _remap.Count;
        }

        private void BuildRemap()
        {
            _remap.Clear();

            int swapCount = Mathf.Min(_sourcePool.Count / 2, _targetPool.Count);
            if (swapCount <= 0) return;

            Shuffle(_sourcePool);
            Shuffle(_targetPool);

            for (int i = 0; i < swapCount; i++)
            {
                _remap[_sourcePool[i]] = _targetPool[i];
            }
        }

        private static void Shuffle(List<int> pool)
        {
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
        }

        private void BuildPools(LevelData levelData)
        {
            _usedColors.Clear();
            _reservedColors.Clear();
            _sourcePool.Clear();
            _targetPool.Clear();

            CollectMoverColors(levelData.holders, _usedColors);
            CollectMoverColors(levelData.continueHolders, _usedColors);

            HolderMechanicInspector.CollectSameColorIds(levelData.holders, _reservedColors);
            HolderMechanicInspector.CollectSameColorIds(levelData.continueHolders, _reservedColors);

            foreach (var colorId in _usedColors)
            {
                if (!_reservedColors.Contains(colorId)) _sourcePool.Add(colorId);
            }

            var configs = _colorConfigDb.Configs;
            for (int i = 0; i < configs.Count; i++)
            {
                int colorId = configs[i].colorId;
                if (!_usedColors.Contains(colorId)) _targetPool.Add(colorId);
            }
        }

        private static void CollectMoverColors(List<HolderData> holders, HashSet<int> result)
        {
            if (holders == null) return;

            for (int i = 0; i < holders.Count; i++)
            {
                var movers = holders[i]?.movers;
                if (movers == null) continue;

                for (int j = 0; j < movers.Count; j++)
                {
                    if (movers[j] != null) result.Add(movers[j].colorId);
                }
            }
        }

        private void ReplaceColors(List<HolderData> holders)
        {
            if (holders == null) return;

            for (int i = 0; i < holders.Count; i++)
            {
                var movers = holders[i]?.movers;
                if (movers == null) continue;

                for (int j = 0; j < movers.Count; j++)
                {
                    var mover = movers[j];
                    if (mover != null && _remap.TryGetValue(mover.colorId, out int targetColor))
                    {
                        mover.colorId = targetColor;
                    }
                }
            }
        }
    }
}
