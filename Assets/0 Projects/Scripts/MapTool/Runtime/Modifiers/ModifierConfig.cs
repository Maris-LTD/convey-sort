using System;
using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BallSort.MapTool.Modifiers
{
    /// <summary>
    /// Base for an authoring-side modifier configuration. One concrete subclass per mechanic encapsulates
    /// everything that mechanic needs: its <see cref="MechanicType"/>, how its parameters serialize to the
    /// runtime <c>mechanicData</c> string, and (Phase B) how it previews in the Scene. Adding a new modifier
    /// to the tool is therefore a single new class — no edits to windows, codec or registry.
    /// </summary>
    public abstract class ModifierConfig
    {
        /// <summary>The runtime mechanic enum this config maps to.</summary>
        public abstract MechanicType Type { get; }

        /// <summary>Serializes this config's parameters into the runtime <c>mechanicData</c> string.</summary>
        public abstract string ToMechanicData();

        /// <summary>Restores this config's parameters from a runtime <c>mechanicData</c> string (load round-trip).</summary>
        public abstract void FromMechanicData(string data);

        /// <summary>Deep-copies this config (used to apply a template to many entities independently).</summary>
        public ModifierConfig Clone()
        {
            var copy = (ModifierConfig)Activator.CreateInstance(GetType());
            copy.FromMechanicData(ToMechanicData());
            return copy;
        }

        /// <summary>
        /// Build the real Scene preview for this modifier under <paramref name="host"/>, or return null when
        /// the modifier has no spawned visual. Bypasses the runtime model/event flow on purpose.
        /// </summary>
        public virtual GameObject CreatePreview(Transform host, ColorConfigDb colors) => null;
        
        public virtual GameObject CreateInnerPreview(Transform host, ColorConfigDb colors) => null;

        /// <summary>True if the color database defines the given colorId (guards view SetUp against throwing).</summary>
        protected static bool HasColor(ColorConfigDb colors, int colorId)
        {
            if (colors == null) return false;
            foreach (var config in colors.Configs)
            {
                if (config.colorId == colorId) return true;
            }
            return false;
        }

        /// <summary>
        /// Runs a view's SetUp while preserving the prefab's scale. Several views reset scale to a value
        /// captured in Awake, but Awake does not run on edit-time Instantiate, so it would zero the scale
        /// (making the preview invisible). Capturing/restoring around SetUp keeps the prefab scale.
        /// </summary>
        protected static void SetUpPreservingScale(GameObject go, System.Action setUp)
        {
            if (go == null) return;
            var scale = go.transform.localScale;
            setUp?.Invoke();
            go.transform.localScale = scale;
        }

        /// <summary>Loads a view prefab from Resources and instantiates it at the host's origin.</summary>
        protected static GameObject SpawnView(string resourcePath, Transform host)
        {
            var prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null) return null;

            var go = Object.Instantiate(prefab, host);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            return go;
        }
    }

    /// <summary>Base for modifiers that attach to a holder (type-safe; the holder picker only lists these).</summary>
    public abstract class HolderModifierConfig : ModifierConfig
    {
        /// <summary>
        /// Mover capacity for this holder, independent of the prefab's transient slot count. Used for the
        /// add-mover cap and for export/import layout. Default = the prefab slot count passed in. A fixed
        /// modifier can return a different fixed count (e.g. Star = 12). Returning -1 means an unlimited
        /// queue with no positional padding (e.g. Tunnel: two visible movers, the rest in a backlog).
        /// </summary>
        public virtual int MoverCapacity(int defaultSlotCount) => defaultSlotCount;

        /// <summary>
        /// Custom host-local positions for laying out EVERY mover preview, bypassing the prefab slots. Return
        /// null to use the holder slots. Used by unlimited-queue modifiers (Tunnel) so all movers stay visible
        /// and editable in the scene regardless of the prefab's slot count.
        /// </summary>
        public virtual List<Vector3> MoverPreviewLayout(HolderView holder, int moverCount) => null;

        /// <summary>Uniform scale applied to each mover preview. Used by modifiers that show movers as small
        /// markers off the slots (e.g. Container lays tiny balls on its roof). Default 1 (full size).</summary>
        public virtual float MoverPreviewScale => 1f;

        /// <summary>Grid size (columns × rows) written to HolderData. Default 2×4; Star is 2×6.</summary>
        public virtual Vector2Int HolderSize => DefaultHolderSize;

        /// <summary>Holder grid size for holders without a modifier (2×4).</summary>
        public static Vector2Int DefaultHolderSize => new Vector2Int(2, 4);

        /// <summary>Hides the holder's own renderers in the preview (Star/Tunnel show their own view instead).
        /// ModifierPreviewService re-enables them when the modifier is cleared.</summary>
        protected static void HideHolderRenderers(Transform host)
        {
            var holder = host != null ? host.GetComponent<HolderView>() : null;
            if (holder == null || holder.HolderRenderers == null) return;
            foreach (var r in holder.HolderRenderers)
            {
                if (r != null) r.enabled = false;
            }
        }
    }

    /// <summary>Base for modifiers that attach to a mover (type-safe; the mover picker only lists these).</summary>
    public abstract class MoverModifierConfig : ModifierConfig
    {

        public virtual int PreviewMaskLayer => -1;
    }
}
