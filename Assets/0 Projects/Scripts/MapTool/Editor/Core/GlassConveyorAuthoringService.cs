using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IGlassConveyorAuthoringService"/>. Owns the "how" of tunnel creation: prefab
    /// instantiation, the two road handles, Undo, selection and dirtying.
    ///
    /// The handles are real saved GameObjects (not throwaway previews) because their positions are the only
    /// authored data — everything else about the tunnel is derived from the road.
    /// </summary>
    public class GlassConveyorAuthoringService : IGlassConveyorAuthoringService
    {
        private const string UndoCreate = "Create Glass Conveyor";
        private const string UndoDelete = "Delete Glass Conveyor";
        private const string StartName = "Start";
        private const string EndName = "End";

        // Default tunnel length as a fraction of the whole road, used only for the initial placement.
        private const double DefaultSpanFraction = 0.12;

        public GlassConveyorView Create(MapAuthoringContext context)
        {
            if (context == null) return null;
            if (context.GlassConveyorPrefab == null)
            {
                Debug.LogError("[GlassConveyorAuthoringService] Glass Conveyor prefab is missing on the context.");
                return null;
            }

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid)
            {
                Debug.LogError("[GlassConveyorAuthoringService] Create a path first — the tunnel is shaped by the road.");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(
                context.GlassConveyorPrefab.gameObject, context.Root);
            Undo.RegisterCreatedObjectUndo(go, UndoCreate);

            var view = go.GetComponent<GlassConveyorView>();

            // Seed the window just after the existing tunnels so a second Create is visible instead of
            // landing exactly on top of the first.
            double span = road.TotalLength * DefaultSpanFraction;
            double start = context.GlassConveyorCount * span * 1.5;

            // Position the root once, here — Refit never touches it (see the note there).
            if (road.TryEvaluate(start + span * 0.5, out Vector3 anchor)) go.transform.position = anchor;

            var startHandle = CreateHandle(go.transform, StartName, road, start);
            var endHandle = CreateHandle(go.transform, EndName, road, start + span);

            var entry = new GlassConveyorEntry(view, startHandle, endHandle);

            Undo.RecordObject(context, UndoCreate);
            context.RegisterGlassConveyor(entry);
            EditorUtility.SetDirty(context);

            RenameByOrder(context);
            Refit(context, entry);

            Selection.activeGameObject = endHandle.gameObject;
            return view;
        }

        public void Delete(MapAuthoringContext context, GlassConveyorView view)
        {
            if (context == null || view == null) return;

            Undo.RecordObject(context, UndoDelete);
            context.UnregisterGlassConveyor(view);
            EditorUtility.SetDirty(context);

            Undo.DestroyObjectImmediate(view.gameObject);
            RenameByOrder(context);
        }

        public void Refit(MapAuthoringContext context, GlassConveyorEntry entry)
        {
            if (context == null || entry == null || !entry.IsValid) return;

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid) return;

            // Snap both handles onto the road so the authored window always describes a point on the path,
            // never a spot floating beside it.
            double start = SnapHandle(road, entry.startHandle);
            double end = SnapHandle(road, entry.endHandle);

            // Deliberately does NOT move the view root. The handles are its children, so repositioning the
            // root would drag them, which changes the window, which moves the root again — the tunnel would
            // crawl along the road a little on every scene tick. The root's transform is irrelevant to the
            // geometry anyway: the spline points are written through InverseTransformPoint and the decor is
            // placed from the road, so both are correct wherever the root sits.
            entry.view.SetUp(entry.requiredCompletions);
            entry.view.Fit(road, start, end, entry.nodeCount, entry.widthScale, entry.depthOffset,
                entry.lateralOffset);
        }

        public void RefitAll(MapAuthoringContext context)
        {
            if (context == null) return;
            foreach (var entry in context.GlassConveyors)
            {
                Refit(context, entry);
            }
        }

        public bool TryGetWindow(MapAuthoringContext context, GlassConveyorEntry entry,
            out double startDistance, out double endDistance)
        {
            startDistance = 0.0;
            endDistance = 0.0;
            if (context == null || entry == null || !entry.IsValid) return false;

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid) return false;

            startDistance = road.Project(entry.startHandle.position);
            endDistance = road.Project(entry.endHandle.position);
            return true;
        }

        private static Transform CreateHandle(Transform parent, string name, RoadSampler road, double distance)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, UndoCreate);
            go.transform.SetParent(parent, false);

            if (road.TryEvaluate(distance, out Vector3 position))
            {
                go.transform.position = position;
            }

            return go.transform;
        }

        // Returns the handle's arc distance after snapping it back onto the nearest point of the road.
        private static double SnapHandle(RoadSampler road, Transform handle)
        {
            double distance = road.Project(handle.position);
            if (road.TryEvaluate(distance, out Vector3 onRoad) && onRoad != handle.position)
            {
                Undo.RecordObject(handle, "Snap Glass Conveyor Handle");
                handle.position = onRoad;
            }
            return distance;
        }

        private static void RenameByOrder(MapAuthoringContext context)
        {
            var conveyors = context.GlassConveyors;
            for (int i = 0; i < conveyors.Count; i++)
            {
                if (conveyors[i]?.view == null) continue;
                conveyors[i].view.gameObject.name = $"GlassConveyor_{i}";
            }
        }
    }
}
