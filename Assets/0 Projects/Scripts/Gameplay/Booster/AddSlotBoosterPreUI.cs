using BallSort.Gameplay.Events;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    [PopupPath("UI/Popups/AddSlotPreUse")]
    public class AddSlotBoosterPreUI : BoosterPreUseAnimatedUI
    {
        [SerializeField] private RectTransform maskRect;
        [SerializeField] private TMP_Text text;

        [Inject] private readonly IRequestBus _requestBus;

        private Canvas _canvas;

        protected override string FocusObjectType => "InSplines";

        protected override void Awake()
        {
            base.Awake();
            _canvas = GetComponentInParent<Canvas>();
        }

        protected override void OnBeforeShow()
        {
            SetSlotText();
            RepositionMask();
        }

        private void RepositionMask()
        {
            if (_canvas == null) _canvas = GetComponentInParent<Canvas>();
            if (maskRect == null || _canvas == null) return;

            if (!_requestBus.TryRequest<GetLightViewPositionRequest, Vector3>(new GetLightViewPositionRequest(),
                    out var lightPos)) return;

            var worldCam = Camera.main;
            if (worldCam == null) worldCam = _canvas.worldCamera;
            if (worldCam == null) return;

            if (maskRect.parent is not RectTransform parentRect) return;

            var screenPos = worldCam.WorldToScreenPoint(lightPos);
            var uiCam = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPos, uiCam,
                    out var localPoint))
            {
                maskRect.anchoredPosition = localPoint;
            }
        }

        private void SetSlotText()
        {
            var lightView = FindAnyObjectByType<LightView>();
            if (lightView != null)
            {
                text.text = lightView.NumberText.text;
            }
        }
    }
}