using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEditor;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IMoverPaintService"/>. Owns the Undo/dirty/preview-refresh around stamping a brush
    /// onto a single mover, and reuses <see cref="IMoverAuthoringService"/> for the preview rebuild so frozen
    /// groups stay consistent.
    /// </summary>
    public class MoverPaintService : IMoverPaintService
    {
        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();

        public bool Paint(MapAuthoringContext context, HolderView holder, int index, MoverBrush brush)
        {
            if (context == null || holder == null || !brush.HasAnything) return false;

            var entry = context.GetHolderEntry(holder);
            if (entry == null || entry.isContinue) return false;
            if (index < 0 || index >= entry.movers.Count) return false;

            Undo.RecordObject(context, "Paint Mover");
            var mover = entry.movers[index];
            if (brush.paintColor) mover.colorId = brush.colorId;
            if (brush.paintModifier)
            {
                var stamp = brush.modifier != null ? (MoverModifierConfig)brush.modifier.Clone() : null;
                if (brush.mode == MoverPaintMode.Add)
                {
                    mover.AddOrReplaceModifier(stamp);
                }
                else
                {
                    mover.ClearModifiers();
                    mover.modifier = stamp;
                }
            }
            EditorUtility.SetDirty(context);

            _moverService.RefreshPreviews(context, holder);
            return true;
        }
    }
}
