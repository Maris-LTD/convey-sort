using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BallSort.Gameplay
{
    public class PostProcessingManager : MonoBehaviour
    {
        [Inject] private readonly IEventBus _eventBus;
        [SerializeField] private Volume postProcessingVolume;
        [SerializeField] private RenderObjects highLightOpaque;
        [SerializeField] private RenderObjects highlightTransparent;
        [SerializeField] private Camera mainCamera;
        
        private float _defaultPostExposure;
        private ColorAdjustments _colorAdjustments;

        private LayerMask _defaultOpaqueLayerMask;
        private LayerMask _defaultTransparentLayerMask;
        private bool _defaultsCached;

        private static readonly char[] LayerSeparators = { ',', ';', '|' };

        private System.IDisposable _focusSubscription;

        private void Awake()
        {
            InitializeDefaults();
        }

        public void Setup()
        {
            _focusSubscription = _eventBus.SubscribeAsDisposable<FocusObjectEvent>(HandleFocusObjectEvent);
        }

        public void Clear()
        {
            _focusSubscription?.Dispose();
            _focusSubscription = null;
            UnFocus();
        }

        private void HandleFocusObjectEvent(FocusObjectEvent evt)
        {
            if (string.IsNullOrEmpty(evt.objType) ||
                evt.objType.Equals("UnFocus", System.StringComparison.OrdinalIgnoreCase) ||
                evt.objType.Equals("None", System.StringComparison.OrdinalIgnoreCase))
            {
                UnFocus();
            }
            else
            {
                InitializeDefaults();
                ApplyFocus(evt.objType);
            }
        }

        private void InitializeDefaults()
        {
            if (_defaultsCached) return;

            if (postProcessingVolume != null && postProcessingVolume.profile != null)
            {
                if (postProcessingVolume.profile.TryGet<ColorAdjustments>(out var colorAdjustments))
                {
                    _colorAdjustments = colorAdjustments;
                    _defaultPostExposure = _colorAdjustments.postExposure.value;
                }
            }

            if (highLightOpaque != null && highLightOpaque.settings is { filterSettings: not null })
            {
                _defaultOpaqueLayerMask = highLightOpaque.settings.filterSettings.LayerMask;
            }

            if (highlightTransparent != null && highlightTransparent.settings is { filterSettings: not null })
            {
                _defaultTransparentLayerMask = highlightTransparent.settings.filterSettings.LayerMask;
            }

            _defaultsCached = true;
        }

        [ContextMenu("Focus In Holder")]
        public void FocusInHolder()
        {
            InitializeDefaults();
            ApplyFocus("InHolder");
        }

        [ContextMenu("Focus Light View")]
        public void FocusLightView()
        {
            InitializeDefaults();
            ApplyFocus("LightView");
        }

        [ContextMenu("Focus In Splines")]
        public void FocusInSplines()
        {
            InitializeDefaults();
            ApplyFocus("InSplines");
        }

        [ContextMenu("UnFocus")]
        public void UnFocus()
        {
            InitializeDefaults();

            if (mainCamera)
            {
                var cameraData = mainCamera?.GetUniversalAdditionalCameraData();
                if (cameraData != null)
                {
                    cameraData.renderPostProcessing = false;
                }   
            }
            
            if (_colorAdjustments != null)
            {
                _colorAdjustments.postExposure.value = _defaultPostExposure;
            }

            if (highLightOpaque != null && highLightOpaque.settings is { filterSettings: not null })
            {
                highLightOpaque.settings.filterSettings.LayerMask = _defaultOpaqueLayerMask;
                highLightOpaque.Create();
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    UnityEditor.EditorUtility.SetDirty(highLightOpaque);
                }
#endif
            }

            if (highlightTransparent != null && highlightTransparent.settings is { filterSettings: not null })
            {
                highlightTransparent.settings.filterSettings.LayerMask = _defaultTransparentLayerMask;
                highlightTransparent.Create();
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    UnityEditor.EditorUtility.SetDirty(highlightTransparent);
                }
#endif
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.SceneView.RepaintAll();
            }
#endif
        }

        private void ApplyFocus(string layerNames)
        {
            if (mainCamera)
            {
                var cameraData = mainCamera?.GetUniversalAdditionalCameraData();
                if (cameraData != null)
                {
                    cameraData.renderPostProcessing = true;
                }   
            }

            int mask = 0;
            string[] names = layerNames.Split(LayerSeparators, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string name in names)
            {
                string trimmed = name.Trim();
                int layer = LayerMask.NameToLayer(trimmed);
                if (layer == -1)
                {
                    Debug.LogWarning($"Layer '{trimmed}' not found.");
                    continue;
                }

                mask |= 1 << layer;
            }

            if (mask == 0) return;

            LayerMask targetMask = mask;

            if (_colorAdjustments != null)
            {
                _colorAdjustments.postExposure.value = -6f;
            }

            if (highLightOpaque != null && highLightOpaque.settings is { filterSettings: not null })
            {
                highLightOpaque.settings.filterSettings.LayerMask = targetMask;
                highLightOpaque.Create();
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    UnityEditor.EditorUtility.SetDirty(highLightOpaque);
                }
#endif
            }

            if (highlightTransparent != null && highlightTransparent.settings is { filterSettings: not null })
            {
                highlightTransparent.settings.filterSettings.LayerMask = targetMask;
                highlightTransparent.Create();
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    UnityEditor.EditorUtility.SetDirty(highlightTransparent);
                }
#endif
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.SceneView.RepaintAll();
            }
#endif
        }
    }
}