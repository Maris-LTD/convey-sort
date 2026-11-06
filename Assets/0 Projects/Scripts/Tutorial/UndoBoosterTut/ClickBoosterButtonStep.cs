using System;
using System.Collections;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using DG.Tweening;
using Games.Core.Events;
using UnityEngine;
using Electron.Eject;

namespace BallSort.Tutorial
{
    public class ClickBoosterButtonStep : ABaseTutorialStep
    {
        [SerializeField] private BoosterType boosterType;
        [SerializeField] private RectTransform maskRect;
        [SerializeField] private float multiplier = 1.2f;
        [SerializeField] private float delayTime = 0.5f;

        private CanvasGroup _maskCanvasGroup;
        private IDisposable _boosterClickSubscription;

        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameStatusService _gameStatusService;

        private Coroutine _setupMaskCoroutine;

        public BoosterType BoosterType => boosterType;

        public override void Initialize()
        {
            if (maskRect != null)
                _maskCanvasGroup = maskRect.GetComponent<CanvasGroup>();
        }

        public override void Dispose()
        {
            onNextStep = null;
        }

        public override void Run()
        {
            if (!BoosterAvailability.IsEnabled(boosterType))
            {
                if (_gameStatusService != null)
                    _gameStatusService.IsInputLocked = false;

                _eventBus?.Publish(new HolderFocusEvent { holderId = -1 });
                gameObject.SetActive(false);
                onNextStep?.Invoke();
                return;
            }

            this.gameObject.SetActive(true);

            if (_gameStatusService != null)
                _gameStatusService.IsInputLocked = true;

            _eventBus?.Publish(new HolderFocusEvent { holderId = -2 });

            _setupMaskCoroutine = StartCoroutine(SetUpMaskCoroutine());
        }

        public override void End()
        {
            this.gameObject.SetActive(false);
            if (_setupMaskCoroutine != null)
            {
                StopCoroutine(_setupMaskCoroutine);
                _setupMaskCoroutine = null;
            }
            _boosterClickSubscription?.Dispose();
            _boosterClickSubscription = null;

            _eventBus?.Publish(new BoosterFocusEvent { BoosterType = boosterType, Focused = false });
            _eventBus?.Publish(new HolderFocusEvent { holderId = -1 });
            if (_gameStatusService != null)
                _gameStatusService.IsInputLocked = false;

            HideUI();
        }

        private IEnumerator SetUpMaskCoroutine()
        {
            yield return new WaitForSeconds(delayTime);
            var response = _requestBus != null
                ? _requestBus.Request<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(
                    new GetBoosterButtonRectRequest { BoosterType = boosterType })
                : new BoosterButtonRectResponse { Found = false };

            if (!response.Found)
            {
                if (_gameStatusService != null)
                    _gameStatusService.IsInputLocked = false;

                _eventBus?.Publish(new HolderFocusEvent { holderId = -1 });
                onNextStep?.Invoke();
                yield break;
            }

            SetupMaskPosition(response.WorldPosition, response.SizeDelta);
            ShowUI();

            _eventBus?.Publish(new BoosterFocusEvent { BoosterType = boosterType, Focused = true });

            _boosterClickSubscription =
                _eventBus?.SubscribeAsDisposable<RequestUseBoosterEvent>(OnBoosterButtonClick);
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
            if (maskRect != null)
                maskRect.gameObject.SetActive(true);

            if (_maskCanvasGroup != null)
                _maskCanvasGroup.DOFade(1, 0.2f);
        }

        private void HideUI()
        {
            if (maskRect != null)
                maskRect.gameObject.SetActive(false);
            
            if (_maskCanvasGroup != null)
                _maskCanvasGroup.alpha = 0f;
        }

        private void OnBoosterButtonClick(RequestUseBoosterEvent evt)
        {
            onNextStep?.Invoke();
        }
    }
}