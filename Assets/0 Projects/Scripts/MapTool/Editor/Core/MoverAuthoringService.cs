using System.Collections.Generic;
using System.Linq;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IMoverAuthoringService"/>. Owns the mover-stack data edits (with Undo on the
    /// document) and the lifecycle of the colored preview MoverViews spawned inside holder slots.
    /// Previews are throwaway visuals (HideFlags.DontSave) regenerated from data — never the source of truth.
    /// </summary>
    public class MoverAuthoringService : IMoverAuthoringService
    {
        private const string UndoEdit = "Edit Movers";


        private const float InnerPreviewScale = 0.5f;
        private const float InnerPreviewShrink = 0.6f;
        private const float InnerPreviewStartZ = -0.6f;
        private const float InnerPreviewStepZ = -0.5f;
        private const float StarCubeSize = 0.8f;

        public void AddMover(MapAuthoringContext context, HolderView holder, int colorId = -1)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null) return;
            int capacity = HolderCapacity.Max(entry, holder);
            if (entry.movers.Count >= capacity)
            {
                Debug.LogWarning($"[MoverAuthoringService] Holder is full ({capacity} slots).");
                return;
            }

            Undo.RecordObject(context, UndoEdit);
            entry.movers.Add(new MoverEntry(colorId < 0 ? DefaultColorId(context) : colorId));
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void RemoveMoverAt(MapAuthoringContext context, HolderView holder, int index)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null || index < 0 || index >= entry.movers.Count) return;

            Undo.RecordObject(context, UndoEdit);
            entry.movers.RemoveAt(index);
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void Clear(MapAuthoringContext context, HolderView holder)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null || entry.movers.Count == 0) return;

            Undo.RecordObject(context, UndoEdit);
            entry.movers.Clear();
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void FillToCapacity(MapAuthoringContext context, HolderView holder)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null) return;

            Undo.RecordObject(context, UndoEdit);
            int color = DefaultColorId(context);
            while (entry.movers.Count < holder.SlotCount)
            {
                entry.movers.Add(new MoverEntry(color));
            }
            EditorUtility.SetDirty(context);
            RefreshPreviews(context, holder);
        }

        public void SetColor(MapAuthoringContext context, HolderView holder, int index, int colorId)
        {
            var entry = context?.GetHolderEntry(holder);
            if (entry == null || index < 0 || index >= entry.movers.Count) return;
            if (entry.movers[index].colorId == colorId) return;

            Undo.RecordObject(context, UndoEdit);
            entry.movers[index].colorId = colorId;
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
                if (entry == null || target.index < 0 || target.index >= entry.movers.Count) continue;
                entry.movers[target.index].colorId = colorId;
                affected.Add(target.holder);
            }
            EditorUtility.SetDirty(context);

            foreach (var holder in affected)
            {
                SpawnMoverPreviews(context, holder);
            }
            RebuildGroupVisuals(context);
        }

        public void RefreshPreviews(MapAuthoringContext context, HolderView holder)
        {
            SpawnMoverPreviews(context, holder);
            RebuildGroupVisuals(context);
        }

        // Chuẩn hoá cụm Chained TRƯỚC khi dựng lại visual: mọi thao tác thêm/xoá/di chuyển mover đều làm
        // lệch lưới hàng, nên order/groupId phải được tính lại từ vị trí hiện tại rồi mới vẽ.
        private static void RebuildGroupVisuals(MapAuthoringContext context)
        {
            ChainedGroupNormalizer.Normalize(context);
            RebuildFrozenGroups(context);
            LongMoverGroupPreviewBuilder.Rebuild(context);
            ChainedGroupPreviewBuilder.Rebuild(context);
        }

        // Spawns the colored mover previews (and per-mover modifier visuals) for a single holder.
        private static void SpawnMoverPreviews(MapAuthoringContext context, HolderView holder)
        {
            if (context == null || holder == null) return;

            ClearPreviews(holder);

            var entry = context.GetHolderEntry(holder);
            if (entry == null || context.MoverViewPrefab == null) return;

            // Custom layout (e.g. Tunnel): place EVERY mover by computed host-local position so none are hidden
            // behind the prefab's slot count.
            float scale = entry.modifier?.MoverPreviewScale ?? 1f;

            var layout = entry.modifier?.MoverPreviewLayout(holder, entry.movers.Count);
            if (layout != null)
            {
                int n = Mathf.Min(entry.movers.Count, layout.Count);
                for (int i = 0; i < n; i++)
                {
                    SpawnOne(context, holder.transform, entry.movers[i], i, layout[i], scale);
                }
                return;
            }

            // Holders are bottom-aligned: movers occupy the LAST slots, leaving empty slots at the
            // start. So list index i maps to slot (offset + i); the marker still stores the data index.
            int count = Mathf.Min(entry.movers.Count, holder.SlotCount);
            int offset = holder.SlotCount - count;
            for (int i = 0; i < count; i++)
            {
                var slot = holder.GetSlot(offset + i);
                if (slot == null) continue;
                SpawnOne(context, slot, entry.movers[i], i, Vector3.zero, scale);
            }
        }

        private static void SpawnOne(MapAuthoringContext context, Transform parent, MoverEntry mover, int index,
            Vector3 localPos, float scale = 1f)
        {
            var go = Object.Instantiate(context.MoverViewPrefab.gameObject, parent);
            go.name = $"MoverPreview_{index}";
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one * scale;

            go.AddComponent<MoverPreview>().index = index;

            ApplyColor(go.GetComponent<MoverView>(), context.ColorConfigDb, mover.colorId);


            var masks = new List<MoverModifierConfig>();
            foreach (var modifier in mover.AllModifiers())
            {
                if (modifier.PreviewMaskLayer >= 0) masks.Add(modifier);
            }
            masks.Sort((a, b) => b.PreviewMaskLayer.CompareTo(a.PreviewMaskLayer));
            var outerMask = masks.Count > 0 ? masks[0] : null;

            // Spawn each mover modifier's visual as a child (cleaned up with the mover preview).
            foreach (var modifier in mover.AllModifiers())
            {
                if (modifier.PreviewMaskLayer >= 0 && !ReferenceEquals(modifier, outerMask)) continue;
                modifier.CreatePreview(go.transform, context.ColorConfigDb);
            }

            if (outerMask != null && outerMask.PreviewMaskLayer == MaskLayers.Camouflage)
            {
                SpawnInnerPreviewChain(go, masks, mover, context.ColorConfigDb);
            }

            // Hide-flag the whole subtree last, so spawned modifier visuals are included.
            SetHideFlagsRecursively(go, HideFlags.DontSave);
        }


        private static void SpawnInnerPreviewChain(GameObject root, List<MoverModifierConfig> masks, MoverEntry mover,
            ColorConfigDb db)
        {
            int depth = 1;
            for (int i = 1; i < masks.Count; i++)
            {
                if (PlaceInnerPreview(masks[i].CreateInnerPreview(root.transform, db), depth)) depth++;
            }
            PlaceInnerPreview(SpawnRealColorBall(root, db, mover), depth);
        }

        private static bool PlaceInnerPreview(GameObject inner, int depth)
        {
            if (inner == null) return false;

            inner.name = $"InnerPreview_{depth}";
            inner.transform.localPosition = new Vector3(0f, 0f, InnerPreviewStartZ + InnerPreviewStepZ * (depth - 1));
            inner.transform.localScale *= InnerPreviewScale * Mathf.Pow(InnerPreviewShrink, depth - 1);
            return true;
        }


        private static GameObject SpawnRealColorBall(GameObject root, ColorConfigDb db, MoverEntry mover)
        {
            bool known = db != null && db.Configs.Any(c => c.colorId == mover.colorId);

            if (mover.FirstModifier<StarMoverConfig>() != null)
            {
                return SpawnStarCube(root, known ? db.GetStarMaterial(mover.colorId) ?? db.GetMainMaterial(mover.colorId) : null);
            }

            var display = root.GetComponent<MoverView>()?.Display;
            if (display == null || display.gameObject == root) return null;

            var clone = Object.Instantiate(display.gameObject, root.transform);
            var renderer = clone.GetComponent<MoverDisplay>()?.DisplayRenderer;
            if (renderer != null)
            {
                renderer.enabled = true;
                if (known) renderer.sharedMaterial = db.GetMainMaterial(mover.colorId);
            }
            return clone;
        }

        private static GameObject SpawnStarCube(GameObject root, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.SetParent(root.transform, false);
            cube.transform.localRotation = Quaternion.identity;
            // Khối 1x1x1 trông to hơn quả cầu cùng đường kính, thu lại cho cân với ball tròn.
            cube.transform.localScale = Vector3.one * StarCubeSize;

            // Preview không cần va chạm; collider còn làm nhiễu pick trong Scene view.
            var collider = cube.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);

            if (material != null) cube.GetComponent<MeshRenderer>().sharedMaterial = material;
            return cube;
        }

        public void RefreshAll(MapAuthoringContext context)
        {
            if (context == null) return;
            foreach (var entry in context.Holders)
            {
                if (entry?.view != null) SpawnMoverPreviews(context, entry.view);
            }
            RebuildGroupVisuals(context);
        }

        public void SyncFrozenRemaining(MapAuthoringContext context, int groupId, int remaining)
        {
            if (context == null) return;

            Undo.RecordObject(context, UndoEdit);
            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    if (mover == null) continue;
                    foreach (var frozen in mover.AllModifiers().OfType<FrozenConfig>())
                    {
                        if (frozen.groupId == groupId) frozen.remaining = remaining;
                    }
                }
            }
            EditorUtility.SetDirty(context);
        }

        // Frozen movers are grouped: one frozen view per groupId, covering all its movers across the map.
        private static void RebuildFrozenGroups(MapAuthoringContext context)
        {
            if (context == null) return;

            ClearFrozenGroupPreviews(context);

            var prefab = Resources.Load<GameObject>("Mechanics/Frozen");
            if (prefab == null) return;

            // Collect frozen mover previews by groupId.
            var groups = new Dictionary<int, List<MoverView>>();
            var remainingByGroup = new Dictionary<int, int>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;
                foreach (var preview in entry.view.GetComponentsInChildren<MoverPreview>())
                {
                    int i = preview.index;
                    if (i < 0 || i >= entry.movers.Count) continue;
                    var frozen = entry.movers[i].AllModifiers().OfType<FrozenConfig>().FirstOrDefault();
                    if (frozen == null) continue;

                    var moverView = preview.GetComponent<MoverView>();
                    if (moverView == null) continue;

                    if (!groups.TryGetValue(frozen.groupId, out var list))
                    {
                        list = new List<MoverView>();
                        groups[frozen.groupId] = list;
                    }
                    list.Add(moverView);
                    remainingByGroup[frozen.groupId] = frozen.remaining;
                }
            }

            foreach (var pair in groups)
            {
                var go = Object.Instantiate(prefab, context.Root);
                go.name = $"FrozenGroup_{pair.Key}";
                go.AddComponent<FrozenGroupPreview>();

                var view = go.GetComponent<FrozenView>();
                if (view != null) view.SetUpPreview(pair.Value, remainingByGroup[pair.Key]);

                SetHideFlagsRecursively(go, HideFlags.DontSave);
            }
        }

        private static void ClearFrozenGroupPreviews(MapAuthoringContext context)
        {
            foreach (var preview in context.Root.GetComponentsInChildren<FrozenGroupPreview>(true))
            {
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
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
