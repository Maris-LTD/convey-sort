using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class ChainedCompact
    {
        public static List<Mover> GetLiveBlock(Mover mover, IReadOnlyList<Mover> holderMovers, int width,
            List<Mover> buffer)
        {
            if (width <= 0) return null;
            if (!ChainedRelease.TryGetLiveBlock(mover, buffer)) return null;

            var ordered = new List<Mover>(buffer.Count);
            for (int i = 0; i < holderMovers.Count; i++)
            {
                var m = holderMovers[i];
                if (m != null && buffer.Contains(m)) ordered.Add(m);
            }

            if (ordered.Count != buffer.Count) return null;
            if (ordered.Count < width || ordered.Count % width != 0) return null;
            return ordered;
        }
        
        public static bool TryPlaceBlock(Mover[] packed, int width, List<Mover> block)
        {
            if (packed == null || block == null || width <= 0) return false;
            if (packed.Length % width != 0 || block.Count % width != 0) return false;

            int rows = packed.Length / width;
            int need = block.Count / width;
            if (need <= 0 || need > rows) return false;

            for (int bottom = rows - 1; bottom - need + 1 >= 0; bottom--)
            {
                int top = bottom - need + 1;
                if (!RowsEmpty(packed, width, top, bottom)) continue;

                int start = top * width;
                for (int k = 0; k < block.Count; k++) packed[start + k] = block[k];
                return true;
            }

            return false;
        }

        private static bool RowsEmpty(Mover[] packed, int width, int topRow, int bottomRow)
        {
            for (int i = topRow * width; i < (bottomRow + 1) * width; i++)
            {
                if (packed[i] != null) return false;
            }
            return true;
        }
    }
}
