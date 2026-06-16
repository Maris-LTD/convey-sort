using System.Linq;
using UnityEditor;
using UnityEngine;
using VcGame.GameData;
using VcGame.Gameplay;

namespace VcGame.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IMoverAuthoringService"/>. Owns the mover-stack data edits (with Undo on the
    /// document) and the lifecycle of the colored preview MoverViews spawned inside holder slots.
    /// Previews are throwaway visuals (HideFlags.DontSave) regenerated from data — never the source of truth.
    /// </summary>
    public class MoverAuthoringService : IMoverAuthoringService
    {
        private const string UndoEdit = "Edit Movers";

        public void AddMover(MapAuthoringContext context, HolderView holder, int colorId = -1)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null) return;
            if (entry.moverColorIds.Count >= holder.SlotCount)
            {
                Debug.LogWarning($"[MoverAuthoringService] Holder is full ({holder.SlotCount} slots).");
                return;
            }

            Undo.RecordObject(context, UndoEdit);
            entry.moverColorIds.Add(colorId < 0 ? DefaultColorId(context) : colorId);
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void RemoveMoverAt(MapAuthoringContext context, HolderView holder, int index)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null || index < 0 || index >= entry.moverColorIds.Count) return;

            Undo.RecordObject(context, UndoEdit);
            entry.moverColorIds.RemoveAt(index);
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void Clear(MapAuthoringContext context, HolderView holder)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null || entry.moverColorIds.Count == 0) return;

            Undo.RecordObject(context, UndoEdit);
            entry.moverColorIds.Clear();
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void FillToCapacity(MapAuthoringContext context, HolderView holder)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null) return;

            Undo.RecordObject(context, UndoEdit);
            int color = DefaultColorId(context);
            while (entry.moverColorIds.Count < holder.SlotCount)
            {
                entry.moverColorIds.Add(color);
            }
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void SetColor(MapAuthoringContext context, HolderView holder, int index, int colorId)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null || index < 0 || index >= entry.moverColorIds.Count) return;
            if (entry.moverColorIds[index] == colorId) return;

            Undo.RecordObject(context, UndoEdit);
            entry.moverColorIds[index] = colorId;
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void SetColors(MapAuthoringContext context, System.Collections.Generic.IReadOnlyList<MoverRef> targets, int colorId)
        {
            if (context == null || targets == null || targets.Count == 0) return;

            Undo.RecordObject(context, UndoEdit);
            var affected = new System.Collections.Generic.HashSet<HolderView>();
            foreach (var target in targets)
            {
                var entry = context.GetHolderEntry(target.holder);
                if (entry == null || target.index < 0 || target.index >= entry.moverColorIds.Count) continue;
                entry.moverColorIds[target.index] = colorId;
                affected.Add(target.holder);
            }
            EditorUtility.SetDirty(context);

            foreach (var holder in affected)
            {
                RefreshPreviews(context, holder);
            }
        }

        public void RefreshPreviews(MapAuthoringContext context, HolderView holder)
        {
            if (context == null || holder == null) return;

            ClearPreviews(holder);

            var entry = context.GetHolderEntry(holder);
            if (entry == null || context.MoverViewPrefab == null) return;

            // Holders are bottom-aligned: movers occupy the LAST slots, leaving empty slots at the
            // start. So list index i maps to slot (offset + i); the marker still stores the data index.
            int count = Mathf.Min(entry.moverColorIds.Count, holder.SlotCount);
            int offset = holder.SlotCount - count;
            for (int i = 0; i < count; i++)
            {
                var slot = holder.GetSlot(offset + i);
                if (slot == null) continue;

                var go = Object.Instantiate(context.MoverViewPrefab.gameObject, slot);
                go.name = $"MoverPreview_{i}";
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;

                go.AddComponent<MoverPreview>().index = i;
                SetHideFlagsRecursively(go, HideFlags.DontSave);

                ApplyColor(go.GetComponent<MoverView>(), context.ColorConfigDb, entry.moverColorIds[i]);
            }
        }

        public void RefreshAll(MapAuthoringContext context)
        {
            if (context == null) return;
            foreach (var entry in context.Holders)
            {
                if (entry?.view != null) RefreshPreviews(context, entry.view);
            }
        }

        private static void ClearPreviews(HolderView holder)
        {
            var previews = holder.GetComponentsInChildren<MoverPreview>(true);
            foreach (var preview in previews)
            {
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
            }
        }

        private static void ApplyColor(MoverView moverView, ColorConfigDb db, int colorId)
        {
            if (moverView == null || db == null) return;
            var renderer = moverView.Display != null ? moverView.Display.DisplayRenderer : null;
            if (renderer == null) return;
            if (db.Configs.All(c => c.colorId != colorId)) return; // unknown color -> leave prefab default

            renderer.sharedMaterial = db.GetMainMaterial(colorId);
        }

        private static int DefaultColorId(MapAuthoringContext context)
        {
            var configs = context.ColorConfigDb != null ? context.ColorConfigDb.Configs : null;
            return configs != null && configs.Count > 0 ? configs[0].colorId : 0;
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
