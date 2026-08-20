using BallSort.Gameplay;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IModifierPreviewService"/>. Spawns the holder's modifier visual from its config
    /// (HideFlags.DontSave, regenerated from data) and clears the previous one on refresh.
    /// </summary>
    public class ModifierPreviewService : IModifierPreviewService
    {
        public void RefreshHolder(MapAuthoringContext context, HolderView holder)
        {
            if (context == null || holder == null) return;

            ClearHolderPreview(holder);

            // Generic restore: undo any slot/renderer changes a previous modifier preview applied (e.g. Star),
            // so switching or clearing modifiers reverts the holder to its prefab state. Must run after the
            // preview is cleared, since the overridden slots point into the destroyed preview.
            holder.RestoreOriginalSlots();
            holder.ReverseHitBoxSize();
            holder.RestoreOriginalMaterials();
            if (holder.HolderRenderers != null)
            {
                foreach (var r in holder.HolderRenderers)
                {
                    if (r != null) r.enabled = true;
                }
            }

            var entry = context.GetHolderEntry(holder);
            if (entry == null) return;

            foreach (var modifier in entry.AllModifiers())
            {
                var preview = modifier.CreatePreview(holder.transform, context.ColorConfigDb);
                if (preview == null) continue;

                preview.AddComponent<ModifierPreview>();
                SetHideFlagsRecursively(preview, HideFlags.DontSave);
            }
        }

        public void RefreshAll(MapAuthoringContext context)
        {
            if (context == null) return;
            foreach (var entry in context.Holders)
            {
                if (entry?.view != null) RefreshHolder(context, entry.view);
            }
        }

        private static void ClearHolderPreview(HolderView holder)
        {
            foreach (var preview in holder.GetComponentsInChildren<ModifierPreview>(true))
            {
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
            }
        }

        private static void SetHideFlagsRecursively(GameObject go, HideFlags flags)
        {
            go.hideFlags = flags;
            foreach (Transform child in go.transform)
            {
                SetHideFlagsRecursively(child.gameObject, flags);
            }
        }
    }
}
