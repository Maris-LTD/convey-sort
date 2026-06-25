using System;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using UnityEngine;
using BallSort.Gameplay.Services;
using Electron.Eject;

namespace BallSort.Tutorial
{
    public class ClickBoosterButtonStep : ABaseTutorialStep
    {
        [SerializeField] private BoosterType boosterType;
        [SerializeField] private RectTransform maskRect;
        [SerializeField] private float multiplier = 1.2f;
        
        private CanvasGroup _maskCanvasGroup;
        private IDisposable _boosterClickSubscription;
        
        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IEventBus _eventBus;

        public override void Initialize()
        {
            _maskCanvasGroup = maskRect.GetComponent<CanvasGroup>();
        }

        public override void Dispose()
        {
            onNextStep = null;
        }

        public override void Run()
        {
            this.gameObject.SetActive(true);

            var response = _requestBus.Request<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(
                new GetBoosterButtonRectRequest { BoosterType = boosterType });

            if (!response.Found)
                return;

            SetupMaskPosition(response.WorldPosition, response.SizeDelta);
            ShowUI();

            _boosterClickSubscription =
                _eventBus.SubscribeAsDisposable<RequestUseBoosterEvent>(OnBoosterButtonClick);
        }

        public override void End()
        {
            this.gameObject.SetActive(false);
            _boosterClickSubscription?.Dispose();
            HideUI();
        }

        private void SetupMaskPosition(Vector3 buttonWorldPos, Vector2 buttonSizeDelta)
        {
            var screenPos = RectTransformUtility.WorldToScreenPoint(Camera.main, buttonWorldPos);
            var canvas = maskRect.GetComponentInParent<Canvas>();
            var canvasRect = canvas.GetComponent<RectTransform>();

            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                maskRect.position = screenPos;
            }
            else
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    screenPos,
                    canvas.worldCamera,
                    out Vector2 localPos);
                maskRect.anchoredPosition = localPos;
            }

            maskRect.sizeDelta = new Vector2(buttonSizeDelta.x * multiplier, buttonSizeDelta.y * multiplier);
        }

        private void ShowUI()
        {
            maskRect.gameObject.SetActive(true);

            if (_maskCanvasGroup != null)
                _maskCanvasGroup.alpha = 1f;
        }

        private void HideUI()
        {
            maskRect.gameObject.SetActive(false);
        }

        private void OnBoosterButtonClick(RequestUseBoosterEvent evt)
        {
            onNextStep?.Invoke();
        }
    }
}