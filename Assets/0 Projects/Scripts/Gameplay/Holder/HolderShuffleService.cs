using System;
using System.Collections.Generic;
using System.Linq;

namespace BallSort.Gameplay
{
    public class HolderShuffleService : IHolderShuffle
    {
        public void Execute(List<Mover> movers, int columns, Action onComplete = null)
        {
            if (movers.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            int rowSize = columns > 0 ? columns : 2;

            List<List<Mover>> rows = PartitionIntoRows(movers, rowSize);

            // Lock each Long pair's two rows into one indivisible block so shuffling never splits a pair.
            rows = LongMoverShuffle.MergeAdjacentPairRows(rows, rowSize);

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

        public bool CanExecute(List<Mover> movers, int columns)
        {
            if (movers == null || movers.Count == 0) return false;

            int rowSize = columns > 0 ? columns : 2;
            return FindCanShuffleRowIndices(BuildBlocks(movers, rowSize)).Count > 1;
        }
        
        private List<List<Mover>> BuildBlocks(List<Mover> movers, int rowSize)
        {
            List<List<Mover>> rows = PartitionIntoRows(movers, rowSize);
            rows = LongMoverShuffle.MergeAdjacentPairRows(rows, rowSize);
            // rows = ChainedShuffle.MergeChainedRows(rows);
            return rows;
        }

        private List<List<Mover>> PartitionIntoRows(List<Mover> movers, int rowSize)
        {
            var rows = new List<List<Mover>>();

            for (int i = 0; i < movers.Count; i += rowSize)
            {
                var row = new List<Mover>();
                for (int j = 0; j < rowSize && i + j < movers.Count; j++)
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