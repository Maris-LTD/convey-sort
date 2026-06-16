using UnityEditor;
using UnityEngine;
using VcGame.Gameplay;

namespace VcGame.MapTool.Editor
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

            Undo.RecordObject(context, UndoCreate);
            context.RegisterHolder(new HolderEntry(holder));
            EditorUtility.SetDirty(context);

            RenameByOrder(context);
            Selection.activeGameObject = go;
            return holder;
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
