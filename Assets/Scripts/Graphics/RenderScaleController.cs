using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MNV
{
    public static class RenderScaleController
    {
        private const string TargetPixelsKey = "render_target_pixels";

        private static float _authoredScale = -1f;

        public static float CurrentScale { get; private set; } = RenderScaleBudget.MaxScale;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            Apply(RenderScaleBudget.DefaultTargetPixels);

            RemoteConfigManager.OnFetchSuccess -= OnRemoteConfigReady;
            RemoteConfigManager.OnFetchSuccess += OnRemoteConfigReady;

#if UNITY_EDITOR
            Application.quitting -= Restore;
            Application.quitting += Restore;
#endif
        }

        private static void OnRemoteConfigReady()
        {
            Apply(RemoteConfigManager.GetFloat(TargetPixelsKey, RenderScaleBudget.DefaultTargetPixels));
        }

        private static void Apply(float targetPixels)
        {
            if (GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset asset)
                return;

            if (_authoredScale < 0f)
                _authoredScale = asset.renderScale;

            CurrentScale = RenderScaleBudget.EvaluateForScreen(targetPixels);

            // Gán lại renderScale gây realloc render target (spike 1 frame) nên bỏ qua khi không đổi.
            if (Mathf.Approximately(asset.renderScale, CurrentScale))
                return;

            asset.renderScale = CurrentScale;
        }

#if UNITY_EDITOR
        // Ghi renderScale trong Editor làm dirty file .asset -> dễ commit nhầm.
        private static void Restore()
        {
            if (_authoredScale < 0f)
                return;

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)
                asset.renderScale = _authoredScale;

            _authoredScale = -1f;
        }
#endif
    }
}
