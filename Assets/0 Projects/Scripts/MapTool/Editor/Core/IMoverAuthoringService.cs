using System.Collections.Generic;
using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    /// <summary>A reference to one mover in the document: the holder it belongs to and its data index.</summary>
    public readonly struct MoverRef
    {
        public readonly HolderView holder;
        public readonly int index;

        public MoverRef(HolderView holder, int index)
        {
            this.holder = holder;
            this.index = index;
        }
    }

    /// <summary>
    /// Editor-side operations on the mover stack of a holder. The stack is data (colorIds on the
    /// <see cref="HolderEntry"/>); scene previews are regenerated from it. Windows depend on this
    /// abstraction (DIP).
    /// </summary>
    public interface IMoverAuthoringService
    {
        /// <summary>Appends a mover (default color) if the holder still has free slots.</summary>
        void AddMover(MapAuthoringContext context, HolderView holder, int colorId = -1);

        void RemoveMoverAt(MapAuthoringContext context, HolderView holder, int index);

        void Clear(MapAuthoringContext context, HolderView holder);

        /// <summary>Fills every remaining slot of the holder with the default color.</summary>
        void FillToCapacity(MapAuthoringContext context, HolderView holder);

        void SetColor(MapAuthoringContext context, HolderView holder, int index, int colorId);

        /// <summary>Sets the same color on many movers at once, refreshing each affected holder once.</summary>
        void SetColors(MapAuthoringContext context, IReadOnlyList<MoverRef> targets, int colorId);

        /// <summary>Destroys and respawns the colored preview movers for one holder from its data.</summary>
        void RefreshPreviews(MapAuthoringContext context, HolderView holder);

        /// <summary>Refreshes previews for every holder in the document.</summary>
        void RefreshAll(MapAuthoringContext context);

        /// <summary>Propagates a frozen group's shared 'remaining' to every mover sharing the groupId.</summary>
        void SyncFrozenRemaining(MapAuthoringContext context, int groupId, int remaining);
    }
}
