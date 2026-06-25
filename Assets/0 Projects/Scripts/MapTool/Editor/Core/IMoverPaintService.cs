using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;

namespace BallSort.MapTool.Editor
{
    /// <summary>A brush snapshot: which fields to stamp onto a mover, and the values to stamp.</summary>
    public readonly struct MoverBrush
    {
        public readonly bool paintColor;
        public readonly int colorId;
        public readonly bool paintModifier;
        public readonly MoverModifierConfig modifier; // template; null clears the mover's modifier

        public MoverBrush(bool paintColor, int colorId, bool paintModifier, MoverModifierConfig modifier)
        {
            this.paintColor = paintColor;
            this.colorId = colorId;
            this.paintModifier = paintModifier;
            this.modifier = modifier;
        }

        public bool HasAnything => paintColor || paintModifier;
    }

    /// <summary>
    /// Editor-side "stamp a brush onto one mover" operation: sets the mover's color and/or modifier in place.
    /// Tools depend on this abstraction (DIP) rather than mutating the document directly.
    /// </summary>
    public interface IMoverPaintService
    {
        /// <summary>
        /// Applies <paramref name="brush"/> to the mover at <paramref name="index"/> in <paramref name="holder"/>;
        /// the modifier is cloned per mover. No-op (false) when the holder is missing/continue, the index is out
        /// of range, or the brush stamps nothing.
        /// </summary>
        bool Paint(MapAuthoringContext context, HolderView holder, int index, MoverBrush brush);
    }
}
