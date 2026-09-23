using System;
using BallSort.Gameplay.Events;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay.GameCamera
{
    public class FocusLayerHighlighter
    {
        private const string UnFocusType = "UnFocus";
        private const string NoneType = "None";

        private static readonly char[] LayerSeparators = { ',', ';', '|' };

        private readonly IEventBus _eventBus;
        private readonly CameraController _cameraController;

        private IDisposable _focusSubscription;

        public FocusLayerHighlighter(IEventBus eventBus, CameraController cameraController)
        {
            _eventBus = eventBus;
            _cameraController = cameraController;
        }

        public void Setup()
        {
            if (_eventBus == null || _focusSubscription != null) return;
            _focusSubscription = _eventBus.SubscribeAsDisposable<FocusObjectEvent>(HandleFocusObjectEvent);
        }

        public void Clear()
        {
            _focusSubscription?.Dispose();
            _focusSubscription = null;
            _cameraController?.ResetTopUiCullingMask();
        }

        private void HandleFocusObjectEvent(FocusObjectEvent evt)
        {
            if (_cameraController == null) return;

            if (string.IsNullOrEmpty(evt.objType) ||
                evt.objType.Equals(UnFocusType, StringComparison.OrdinalIgnoreCase) ||
                evt.objType.Equals(NoneType, StringComparison.OrdinalIgnoreCase))
            {
                _cameraController.ResetTopUiCullingMask();
                return;
            }

            int mask = ParseLayerMask(evt.objType);
            if (mask == 0)
            {
                _cameraController.ResetTopUiCullingMask();
                return;
            }

            _cameraController.AddTopUiCullingLayers(mask);
        }

        private static int ParseLayerMask(string layerNames)
        {
            int mask = 0;
            string[] names = layerNames.Split(LayerSeparators, StringSplitOptions.RemoveEmptyEntries);

            foreach (string name in names)
            {
                string trimmed = name.Trim();
                int layer = LayerMask.NameToLayer(trimmed);
                if (layer == -1) continue;

                mask |= 1 << layer;
            }

            return mask;
        }
    }
}
