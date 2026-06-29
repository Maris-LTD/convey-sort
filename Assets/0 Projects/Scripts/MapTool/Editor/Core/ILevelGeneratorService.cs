using System.Collections.Generic;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Editor-side level generation: fills holders with solid colors then mixes them by relocating whole
    /// rows between holders. Windows depend on this abstraction (DIP).
    /// </summary>
    public interface ILevelGeneratorService
    {
        /// <summary>
        /// Clears every holder, fills <paramref name="holderColors"/>.Count randomly chosen holders (each
        /// full of one color, in list order) and leaves the rest empty, then redistributes all rows so each
        /// lands in a different holder. Overwrites any existing movers. Returns false on invalid input.
        /// When <paramref name="superShuffle"/> is true, no holder ends up with two consecutive same-color rows.
        /// </summary>
        bool Generate(MapAuthoringContext context, IReadOnlyList<int> holderColors, bool superShuffle);

        /// <summary>Re-runs only the row redistribution on the current mover layout.</summary>
        bool ShuffleRows(MapAuthoringContext context, bool superShuffle);

        /// <summary>Removes all movers from every holder in the document.</summary>
        bool ClearAll(MapAuthoringContext context);

        /// <summary>Destroys every holder, path and the light — resets the map to empty (keeps map size).</summary>
        bool ClearMap(MapAuthoringContext context);
    }
}
