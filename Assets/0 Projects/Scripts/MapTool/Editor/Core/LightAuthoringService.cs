using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="ILightAuthoringService"/>: spawns/removes the single light marker (a real, saved
    /// object since its position is part of the level data) with Undo and selection. Keeps UnityEditor
    /// concerns out of <see cref="MapAuthoringContext"/>.
    /// </summary>
    public class LightAuthoringService : ILightAuthoringService
    {
        private const string UndoCreate = "Spawn Light";
        private const string UndoDelete = "Remove Light";

        public LightView SpawnOrSelect(MapAuthoringContext context)
        {
            if (context == null) return null;

            if (context.LightView != null)
            {
                RefreshLabel(context);
                Selection.activeGameObject = context.LightView.gameObject;
                return context.LightView;
            }

            if (context.LightViewPrefab == null)
            {
                Debug.LogError("[LightAuthoringService] Light prefab is missing on the context.");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(
                context.LightViewPrefab.gameObject, context.Root);
            Undo.RegisterCreatedObjectUndo(go, UndoCreate);
            go.name = "Light";

            var light = go.GetComponent<LightView>();

            Undo.RecordObject(context, UndoCreate);
            context.SetLightView(light);
            EditorUtility.SetDirty(context);

            RefreshLabel(context);
            Selection.activeGameObject = go;
            return light;
        }

        public void Remove(MapAuthoringContext context)
        {
            if (context == null || context.LightView == null) return;

            var go = context.LightView.gameObject;

            Undo.RecordObject(context, UndoDelete);
            context.SetLightView(null);
            EditorUtility.SetDirty(context);

            Undo.DestroyObjectImmediate(go);
        }

        public void RefreshLabel(MapAuthoringContext context)
        {
            var tmp = context != null && context.LightView != null ? context.LightView.NumberText : null;
            if (tmp == null) return;

            Undo.RecordObject(tmp, "Set Light Text");
            tmp.text = $"0/{context.LightNumber}";
            EditorUtility.SetDirty(tmp);
        }
    }
}
