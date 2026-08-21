using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace BallSort.MapTool.Editor
{
    // Star holders override their slots to the 12-slot star view for authoring (mirrors the runtime). Those
    // slot transforms live on a HideFlags.DontSave preview, so saving the scene with the override active would
    // serialize broken references on the holder. This guard restores the prefab slots right before a save and
    // re-applies the previews right after, keeping the saved file clean while the editing view stays correct.
    [InitializeOnLoad]
    public static class StarSlotSaveGuard
    {
        private static readonly IModifierPreviewService ModifierPreview = new ModifierPreviewService();
        private static readonly IMoverAuthoringService MoverAuthoring = new MoverAuthoringService();

        static StarSlotSaveGuard()
        {
            EditorSceneManager.sceneSaving += OnSceneSaving;
            EditorSceneManager.sceneSaved += OnSceneSaved;
        }

        private static MapAuthoringContext FindContext()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return null;
#if UNITY_2023_1_OR_NEWER
            return Object.FindFirstObjectByType<MapAuthoringContext>();
#else
            return Object.FindObjectOfType<MapAuthoringContext>();
#endif
        }

        private static void OnSceneSaving(Scene scene, string path)
        {
            var context = FindContext();
            if (context == null) return;

            foreach (var entry in context.Holders)
            {
                var holder = entry?.view;
                if (holder == null) continue;

                holder.RestoreOriginalSlots();
                holder.ReverseHitBoxSize();
                if (holder.HolderRenderers == null) continue;
                foreach (var r in holder.HolderRenderers)
                {
                    if (r != null) r.enabled = true;
                }
            }
        }

        private static void OnSceneSaved(Scene scene)
        {
            var context = FindContext();
            if (context == null) return;

            ModifierPreview.RefreshAll(context);
            MoverAuthoring.RefreshAll(context);
        }
    }
}
