using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Editor-side relocation of a whole mover row between holders. Windows/tools depend on this
    /// abstraction (DIP) rather than mutating the document directly.
    /// </summary>
    public interface IMoverMoveService
    {
        /// <summary>
        /// Moves the row (<see cref="RowSize"/> movers) that contains <paramref name="row"/> from
        /// <paramref name="source"/> to <paramref name="target"/>, appended bottom-up. No-op (returns false)
        /// when a holder is missing/continue, the row is empty, or the target lacks room.
        /// </summary>
        bool MoveRow(MapAuthoringContext context, HolderView source, int row, HolderView target);

        /// <summary>
        /// Swaps the row containing <paramref name="aRow"/> in <paramref name="aHolder"/> with the row
        /// containing <paramref name="bRow"/> in <paramref name="bHolder"/> (same holder allowed). No-op when
        /// a holder is missing/continue, it's the same row, or the swap would overflow a holder.
        /// </summary>
        bool SwapRows(MapAuthoringContext context, HolderView aHolder, int aRow, HolderView bHolder, int bRow);
    }
}
