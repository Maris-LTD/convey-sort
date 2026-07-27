using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;

namespace BallSort.MapTool.Editor
{
    /// <summary>How the brush applies its modifier: replace the mover's whole modifier set, or add onto it.</summary>
    public enum MoverPaintMode
    {
        Overwrite,
        Add,
    }

    /// <summary>A brush snapshot: which fields to stamp onto a mover, and the values to stamp.</summary>
    public readonly struct MoverBrush
    {
        public readonly bool paintColor;
        public readonly int colorId;
        public readonly bool paintModifier;
        public readonly MoverModifierConfig modifier; // template; null clears when overwriting
        public readonly MoverPaintMode mode;

        public MoverBrush(bool paintColor, int colorId, bool paintModifier, MoverModifierConfig modifier,
            MoverPaintMode mode)
        {
            this.paintColor = paintColor;
            this.colorId = colorId;
            this.paintModifier = paintModifier;
            this.modifier = modifier;
            this.mode = mode;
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
        /// the modifier is cloned per mover. In Overwrite mode it replaces the whole modifier set (null clears);
        /// in Add mode it stacks on, replacing any existing modifier of the same type. No-op (false) when the
        /// holder is missing/continue, the index is out of range, or the brush stamps nothing.
        /// </summary>
        bool Paint(MapAuthoringContext context, HolderView holder, int index, MoverBrush brush);
    }
}
