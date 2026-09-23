using BallSort.Adapter;
using BallSort.Gameplay.Events;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class AddSlotFlyTargetResolver
    {
        private readonly IRequestBus _requestBus;

        public AddSlotFlyTargetResolver(IRequestBus requestBus)
        {
            _requestBus = requestBus;
        }

        public bool UseUiTarget => GameConfigAdapter.IsUiLightViewEnabled;

        public bool TryResolve(Canvas canvas, RectTransform uiTarget, out Vector3 position)
        {
            if (UseUiTarget && uiTarget != null)
            {
                position = uiTarget.position;
                return true;
            }

            if (TryResolveWorldLight(canvas, out position)) return true;

            if (uiTarget != null)
            {
                position = uiTarget.position;
                return true;
            }

            position = Vector3.zero;
            return false;
        }

        private bool TryResolveWorldLight(Canvas canvas, out Vector3 position)
        {
            position = Vector3.zero;

            if (_requestBus == null || canvas == null) return false;
            if (canvas.transform is not RectTransform canvasRect) return false;

            if (!_requestBus.TryRequest<GetLightViewPositionRequest, Vector3>(new GetLightViewPositionRequest(),
                    out var worldPos)) return false;

            var worldCam = Camera.main != null ? Camera.main : canvas.worldCamera;
            if (worldCam == null) return false;

            var screenPos = worldCam.WorldToScreenPoint(worldPos);
            var uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            return RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screenPos, uiCam,
                out position);
        }
    }
}
