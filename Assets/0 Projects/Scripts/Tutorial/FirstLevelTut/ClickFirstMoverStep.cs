using System;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using UnityEngine.Events;

namespace BallSort.Tutorial
{
    public class ClickFirstMoverStep : ABaseTutorialStep
    {
        [SerializeField] private int focusHolderId;
        [SerializeField] private RectTransform maskRect;
        [SerializeField] private RectTransform tutTextRect;
        [SerializeField] private Transform handTransform;
        [SerializeField] private SpriteRenderer handSprite;
        [SerializeField] private Transform handRotate;
        [SerializeField] private float textSpacing = 20f;
        [SerializeField] private float multiplier = 80f;
        [SerializeField] private UnityEvent onClick;

        [SerializeField] private Vector2 sizeOffset;
        [SerializeField] private Vector3 handOffset;
        
        private CanvasGroup _maskCanvasGroup;
        private CanvasGroup _tutTextCanvasGroup;

        private IDisposable _moverPointerDownSubscription;

        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameStatusService _gameStatusService;
        
        private Transform _cacheHandParent;
        
        public override void Initialize()
        {
            _maskCanvasGroup = maskRect.GetComponent<CanvasGroup>();
            _tutTextCanvasGroup = tutTextRect.GetComponent<CanvasGroup>();
        }

        public override void Dispose()
        {
            onNextStep = null;
        }

        public override void Run()
        {
            _gameStatusService.IsInputLocked = true;
            this.gameObject.SetActive(true);
            var mapDimensionsResponse = _requestBus.Request<GetMapDimensionsRequest, MapDimensionsResponse>(
                new GetMapDimensionsRequest());

            var holderPositionResponse = _requestBus.Request<GetHolderPositionRequest, HolderPositionResponse>(
                new GetHolderPositionRequest { HolderId = focusHolderId });

            if (!holderPositionResponse.Found)
                return;

            SetupMaskRect(mapDimensionsResponse.Width, mapDimensionsResponse.Height);
            SetupHandPosition(holderPositionResponse.Position);
            ShowUI();

            _eventBus.Publish<HolderFocusEvent>(new()
            {
                holderId = focusHolderId,
            });

            _moverPointerDownSubscription =
                _eventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(OnPlayerMoverClick);
        }

        public override void End()
        {
            this.gameObject.SetActive(false);
            _moverPointerDownSubscription.Dispose();
            _gameStatusService.IsInputLocked = false;
            HideUI();
        }

        private void SetupMaskRect(float mapWidth, float mapHeight)
        {
            maskRect.sizeDelta = new Vector2(mapWidth * multiplier, mapHeight * multiplier) + sizeOffset;
            maskRect.anchoredPosition = Vector2.zero;
        }

        private void SetupHandPosition(Vector3 holderWorldPosition)
        {
            _cacheHandParent = handTransform.parent;
            handTransform.SetParent(null);
            handTransform.localScale = Vector3.one;
            if (handTransform != null)
            {
                handTransform.position = holderWorldPosition + handOffset;
            }

            SetupTutTextPosition();
        }

        private void ShowUI()
        {
            maskRect.gameObject.SetActive(true);
            tutTextRect.gameObject.SetActive(true);
            if (handTransform != null)
                handTransform.gameObject.SetActive(true);

            if (_maskCanvasGroup != null)
                _maskCanvasGroup.alpha = 1f;
            if (_tutTextCanvasGroup != null)
                _tutTextCanvasGroup.alpha = 1f;
            if (handSprite != null)
            {
                var color = handSprite.color;
                color.a = 1f;
                handSprite.color = color;
            }
        }

        private void HideUI()
        {
            maskRect.gameObject.SetActive(false);
            tutTextRect.gameObject.SetActive(false);
            handTransform.SetParent(_cacheHandParent);
            handTransform.localScale = Vector3.one;
            if (handTransform != null)
                handTransform.gameObject.SetActive(false);
        }

        private void SetupTutTextPosition()
        {
            if (tutTextRect == null || maskRect == null)
                return;

            float maskHalfHeight = maskRect.rect.height / 2f;
            float textHalfHeight = tutTextRect.rect.height / 2f;
            float posY = maskHalfHeight + textHalfHeight + textSpacing;

            tutTextRect.anchoredPosition = new Vector2(0, posY);
        }

        private void OnPlayerMoverClick(MoverReleasedFromHolderEvent evt)
        {
            _eventBus.Publish<HolderFocusEvent>(new() {holderId = -1});
            onNextStep?.Invoke();
            onClick?.Invoke();
            HideUI();
        }
    }
}