using System.Collections.Generic;
using BallSort.GameData;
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

        // Hai cách đổi đều giữ nguyên số bóng mỗi màu: đổi sang màu chưa xuất hiện (màu cũ biến mất), hoặc
        // hai màu đang có tráo cho nhau. Cách thứ hai vẫn dùng được khi color config đã hết màu mới.
        private void BuildRemap()
        {
            _remap.Clear();

            int budget = _sourcePool.Count / 2;
            if (budget <= 0) return;

            Shuffle(_sourcePool);
            Shuffle(_targetPool);

            int freshCursor = 0;
            int changed = 0;

            for (int i = 0; i < _sourcePool.Count && changed < budget; i++)
            {
                int source = _sourcePool[i];
                if (_remap.ContainsKey(source)) continue;

                bool canUseFresh = freshCursor < _targetPool.Count;
                int partner = FindFreePartner(i + 1);
                bool canPair = partner >= 0 && changed + 2 <= budget;

                if (canUseFresh && (!canPair || Random.Range(0, 2) == 0))
                {
                    _remap[source] = _targetPool[freshCursor++];
                    changed++;
                    continue;
                }

                if (!canPair) break;

                _remap[source] = partner;
                _remap[partner] = source;
                changed += 2;
            }
        }

        private int FindFreePartner(int startIndex)
        {
            for (int i = startIndex; i < _sourcePool.Count; i++)
            {
                if (!_remap.ContainsKey(_sourcePool[i])) return _sourcePool[i];
            }
            return -1;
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

            HolderMechanicInspector.CollectMechanicColorIds(levelData.holders, _reservedColors);
            HolderMechanicInspector.CollectMechanicColorIds(levelData.continueHolders, _reservedColors);
            HolderMechanicInspector.CollectCamouflageDataColorIds(levelData.camouflageData, _reservedColors);

            foreach (var colorId in _usedColors)
            {
                if (!_reservedColors.Contains(colorId)) _sourcePool.Add(colorId);
            }

            var configs = _colorConfigDb.Configs;
            for (int i = 0; i < configs.Count; i++)
            {
                int colorId = configs[i].colorId;
                if (_usedColors.Contains(colorId) || _reservedColors.Contains(colorId)) continue;

                _targetPool.Add(colorId);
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
                    if (!LayerCellGrid.IsEmptySlot(movers[j])) result.Add(movers[j].colorId);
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
