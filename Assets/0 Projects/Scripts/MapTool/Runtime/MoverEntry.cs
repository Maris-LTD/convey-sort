using System;
using BallSort.MapTool.Modifiers;

namespace BallSort.MapTool
{
    /// <summary>
    /// Authoring data for one mover in a holder's stack: its color and an optional modifier.
    /// (The modifier is a polymorphic config serialized by Odin on the owning <see cref="MapAuthoringContext"/>.)
    /// </summary>
    [Serializable]
    public class MoverEntry
    {
        public int colorId;
        public MoverModifierConfig modifier;

        public MoverEntry() { }

        public MoverEntry(int colorId)
        {
            this.colorId = colorId;
        }
    }
}
