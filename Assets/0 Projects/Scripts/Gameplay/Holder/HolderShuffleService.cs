using System;
using System.Collections.Generic;
using System.Linq;

namespace VcGame.Gameplay
{
    public class HolderShuffleService : IHolderShuffle
    {
        private const int RowSize = 2;

        public void Execute(List<Mover> movers, Action onComplete = null)
        {
            if (movers.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }
            
            List<List<Mover>> rows = PartitionIntoRows(movers);
            
            List<int> nonEmptyIndices = FindCanShuffleRowIndices(rows);

            if (nonEmptyIndices.Count <= 1)
            {
                onComplete?.Invoke();
                return;
            }
            
            List<int> originalIndices = new (nonEmptyIndices);
            
            ShuffleUntilAllChanged(nonEmptyIndices);

            List<List<Mover>> newRows = RebuildRows(rows, nonEmptyIndices, originalIndices);
            
            FlattenBackToMovers(movers, newRows);
            
            onComplete?.Invoke();
        }

        private List<List<Mover>> PartitionIntoRows(List<Mover> movers)
        {
            var rows = new List<List<Mover>>();

            for (int i = 0; i < movers.Count; i += RowSize)
            {
                var row = new List<Mover>();
                for (int j = 0; j < RowSize && i + j < movers.Count; j++)
                {
                    row.Add(movers[i + j]);   
                }
                rows.Add(row);
            }
            
            return rows;
        }

        private List<int> FindCanShuffleRowIndices(List<List<Mover>> rows)
        {
            var indices = new List<int>();

            for (int i = 0; i < rows.Count; i++)
            {
                bool hasMovers = rows[i].Any(m => m is { CanShuffle: true });

                if (hasMovers)
                {
                    indices.Add(i);
                }
            }
            
            return indices;
        }

        
        private void ShuffleUntilAllChanged(List<int>
            nonEmptyIndices)
        {
            List<int> originalIndices =
                new(nonEmptyIndices);
            bool allChanged = false;

            while (!allChanged)
            {
                // Fisher-Yates shuffle
                for (int i = 0; i <
                                nonEmptyIndices.Count; i++)
                {
                    int rand =
                        UnityEngine.Random.Range(i, nonEmptyIndices.Count);
                    (nonEmptyIndices[i],
                        nonEmptyIndices[rand]) = (nonEmptyIndices[rand],
                        nonEmptyIndices[i]);
                }

                // Check if all changed position
                allChanged = true;
                for (int i = 0; i <
                                nonEmptyIndices.Count; i++)
                {
                    if (nonEmptyIndices[i] ==
                        originalIndices[i])
                    {
                        allChanged = false;
                        break;
                    }
                }
            }
        }

        private List<List<Mover>>
            RebuildRows(List<List<Mover>> rows, List<int>
                shuffledIndices, List<int> originalIndices)
        {
            var newRows = new List<List<Mover>>(rows);

            for (int i = 0; i < shuffledIndices.Count;
                 i++)
            {
                newRows[shuffledIndices[i]] =
                    rows[originalIndices[i]];
            }

            return newRows;
        }

        private void FlattenBackToMovers(List<Mover>
            movers, List<List<Mover>> rows)
        {
            movers.Clear();

            foreach (var row in rows)
            {
                foreach (var mover in row)
                {
                    movers.Add(mover);
                }
            }
        }
    }
}