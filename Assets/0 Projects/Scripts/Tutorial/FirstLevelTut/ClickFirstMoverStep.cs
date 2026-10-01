using System;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using UnityEngine.Events;

namespace BallSort.Tutorial
{
    public class ClickFirstMoverStep : ABaseTutorialStep
    {
        [SerializeField] private int focusHolderId;
        // -1: trỏ vào holder như cũ; >=0: trỏ vào mover thứ x trong holder đó.
        [SerializeField] private int focusMoverIndex = -1;
        [SerializeField] private string focusObjType = "InHolder";
        [SerializeField] private RectTransform tutTextRect;
        [SerializeField] private Transform handTransform;
        [SerializeField] private SpriteRenderer handSprite;
        [SerializeField] private Transform handRotate;
        [SerializeField] private float textSpacing = 20f;
        [SerializeField] private float multiplier = 80f;
        [SerializeField] private UnityEvent onClick;

        [SerializeField] private Vector2 sizeOffset;
        [SerializeField] private Vector3 handOffset;

        private CanvasGroup _tutTextCanvasGroup;

        private IDisposable _moverPointerDownSubscription;

        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameStatusService _gameStatusService;

        private Transform _cacheHandParent;

        public override void Initialize()
        {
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

            var focusPositionResponse = _requestBus.Request<GetHolderPositionRequest, HolderPositionResponse>(
                new GetHolderPositionRequest { HolderId = focusHolderId, MoverIndex = focusMoverIndex });

            if (!focusPositionResponse.Found)
                return;

            SetupHandPosition(focusPositionResponse.Position);
            SetupTutTextPosition(mapDimensionsResponse.Height);
            ShowUI();

            _eventBus.Publish<HolderFocusEvent>(new()
            {
                holderId = focusHolderId,
            });

            _eventBus.Publish<FocusObjectEvent>(new() { objType = focusObjType });

            _moverPointerDownSubscription =
                _eventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(OnPlayerMoverClick);
        }

        public override void End()
        {
            this.gameObject.SetActive(false);
            _moverPointerDownSubscription.Dispose();
            _gameStatusService.IsInputLocked = false;
            _eventBus.Publish<FocusObjectEvent>(new() { objType = "UnFocus" });
            HideUI();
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
        }

        private void ShowUI()
        {
            if (handTransform != null)
                handTransform.gameObject.SetActive(true);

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
            handTransform.SetParent(_cacheHandParent);
            handTransform.localScale = Vector3.one;
            if (handTransform != null)
                handTransform.gameObject.SetActive(false);
        }

        private void SetupTutTextPosition(float mapHeight)
        {
            if (tutTextRect == null)
                return;

            float mapHalfHeight = (mapHeight * multiplier + sizeOffset.y) / 2f;
            float textHalfHeight = tutTextRect.rect.height / 2f;
            float posY = -mapHalfHeight - textHalfHeight - textSpacing;

            tutTextRect.anchoredPosition = new Vector2(0, posY);
        }

        private void OnPlayerMoverClick(MoverReleasedFromHolderEvent evt)
        {
            _eventBus.Publish<HolderFocusEvent>(new() {holderId = -1});
            _eventBus.Publish<FocusObjectEvent>(new() { objType = "UnFocus" });
            onNextStep?.Invoke();
            onClick?.Invoke();
            HideUI();
        }
    }
}
