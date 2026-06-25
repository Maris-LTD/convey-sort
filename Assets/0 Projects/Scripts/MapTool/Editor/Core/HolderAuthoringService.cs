using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IHolderAuthoringService"/>: owns the "how" of holder creation/deletion —
    /// prefab instantiation, Undo registration, selection and dirtying. Keeps all UnityEditor concerns
    /// out of <see cref="MapAuthoringContext"/>.
    /// </summary>
    public class HolderAuthoringService : IHolderAuthoringService
    {
        private const string UndoCreate = "Create Holder";
        private const string UndoDelete = "Delete Holder";

        public HolderView CreateHolder(MapAuthoringContext context)
        {
            if (context == null || context.HolderPrefab == null)
            {
                Debug.LogError("[HolderAuthoringService] Context or Holder prefab is missing.");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(
                context.HolderPrefab.gameObject, context.Root);
            Undo.RegisterCreatedObjectUndo(go, UndoCreate);

            var holder = go.GetComponent<HolderView>();
            go.transform.position = SuggestSpawnPosition(context);

            var entry = new HolderEntry(holder);
            if (context.PathCount > 0) entry.linkedTrack = 0;

            Undo.RecordObject(context, UndoCreate);
            context.RegisterHolder(entry);
            EditorUtility.SetDirty(context);

            SnapToPath(context, holder);

            RenameByOrder(context);
            Selection.activeGameObject = go;
            return holder;
        }

        public void SnapToPath(MapAuthoringContext context, HolderView holder)
        {
            if (context == null || holder == null) return;

            var entry = context.GetHolderEntry(holder);
            if (entry == null) return;
            if (entry.linkedTrack < 0 || entry.linkedTrack >= context.PathCount) return;

            var track = context.Paths[entry.linkedTrack];
            if (track == null || track.SplineComputer == null) return;

            var snap = HolderPathSnapper.Snap(track.SplineComputer, holder.transform.position, entry.flipped);
            if (!snap.Valid) return;

            Undo.RecordObject(holder.transform, "Snap Holder To Path");
            holder.transform.position = snap.Position;
            var euler = holder.transform.eulerAngles;
            euler.z = snap.RotationZ;
            holder.transform.eulerAngles = euler;
        }

        public void DeleteHolder(MapAuthoringContext context, HolderView holder)
        {
            if (context == null || holder == null) return;

            Undo.RecordObject(context, UndoDelete);
            context.UnregisterHolder(holder);
            EditorUtility.SetDirty(context);

            Undo.DestroyObjectImmediate(holder.gameObject);
            RenameByOrder(context);
        }

        public HolderView SetContinue(MapAuthoringContext context, HolderView holder, bool value)
        {
            if (context == null || holder == null) return holder;

            var entry = context.GetHolderEntry(holder);
            if (entry == null) return holder;

            var prefab = value ? context.ContinueHolderPrefab : context.HolderPrefab;
            if (prefab == null)
            {
                Debug.LogError("[HolderAuthoringService] Missing holder prefab for the continue toggle.");
                return holder;
            }

            bool prefabMatches = PrefabUtility.GetCorrespondingObjectFromSource(holder) == prefab;
            if (entry.isContinue == value && prefabMatches) return holder;

            Undo.RecordObject(context, "Set Is Continue");
            entry.isContinue = value;

            if (prefabMatches)
            {
                EditorUtility.SetDirty(context);
                return holder;
            }

            var oldGo = holder.gameObject;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, context.Root);
            Undo.RegisterCreatedObjectUndo(go, "Set Is Continue");
            go.transform.SetPositionAndRotation(oldGo.transform.position, oldGo.transform.rotation);

            var newHolder = go.GetComponent<HolderView>();
            entry.view = newHolder;
            int capacity = HolderCapacity.Max(entry, newHolder);
            if (entry.movers.Count > capacity)
            {
                Debug.LogWarning($"[HolderAuthoringService] Dropped {entry.movers.Count - capacity} " +
                                 $"mover(s) — the new prefab has only {capacity} slots.", newHolder);
                entry.movers.RemoveRange(capacity, entry.movers.Count - capacity);
            }

            EditorUtility.SetDirty(context);
            Undo.DestroyObjectImmediate(oldGo);

            RenameByOrder(context);
            Selection.activeGameObject = go;
            return newHolder;
        }

        /// <summary>Spreads new holders out a little so they do not stack exactly on top of each other.</summary>
        private static Vector3 SuggestSpawnPosition(MapAuthoringContext context)
        {
            int n = context.HolderCount;
            return context.Root.position + new Vector3((n % 5) * 1.5f, -(n / 5) * 1.5f, 0f);
        }

        private static void RenameByOrder(MapAuthoringContext context)
        {
            var holders = context.Holders;
            for (int i = 0; i < holders.Count; i++)
            {
                if (holders[i]?.view == null) continue;

                string desired = $"Holder_{i}";
                var go = holders[i].view.gameObject;
                if (go.name != desired)
                {
                    Undo.RecordObject(go, "Rename Holder");
                    go.name = desired;
                }
            }
        }
    }
}
