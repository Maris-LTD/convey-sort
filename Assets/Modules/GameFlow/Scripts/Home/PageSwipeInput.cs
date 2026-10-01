using Games.Core.Ui;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Games.Modules.GameFlow
{
    public class PageSwipeInput : MonoBehaviour
    {
        [SerializeField] private PageSwipeDrag drag;
        [SerializeField] private RectTransform swipeArea;

        [SerializeField, Range(0.005f, 0.1f)] private float deadZone = 0.02f;
        [SerializeField, Range(1f, 3f)] private float horizontalBias = 1.2f;
        [SerializeField, Range(0.1f, 0.9f)] private float velocitySmooth = 0.5f;

        private readonly List<RaycastResult> raycastResults = new();

        private RectTransform area;
        private Camera uiCamera;
        private Transform ownCanvasRoot;
        private PointerEventData pointerData;

        private bool wasPressed;
        private bool tracking;
        private bool dragging;
        private int trackedTouchId;
        private Vector2 startPosition;
        private float dragOriginX;
        private float lastX;
        private float velocityX;

        private float DeadZonePixels => Screen.width * deadZone;

        private void Awake()
        {
            area = swipeArea != null ? swipeArea : (RectTransform)transform;

            if (drag == null)
                drag = GetComponent<PageSwipeDrag>();

            Canvas canvas = GetComponentInParent<Canvas>();

            if (canvas != null)
            {
                ownCanvasRoot = canvas.rootCanvas.transform;

                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    uiCamera = canvas.worldCamera;
            }
        }

        private void OnDisable()
        {
            AbortDrag();
            wasPressed = false;
        }

        private void AbortDrag()
        {
            if (dragging && drag != null)
                drag.Cancel();

            tracking = false;
            dragging = false;
        }

        private void Update()
        {
            Pointer pointer = Pointer.current;

            if (pointer == null)
                return;

            bool pressed = pointer.press.isPressed;
            Vector2 position = pointer.position.ReadValue();

            if (PageSwipeGate.IsBlocked && !dragging)
            {
                AbortDrag();
                wasPressed = pressed;
                return;
            }

            // Đa chạm: nhả ngón đang kéo trong khi ngón khác còn giữ thì press vẫn true nhưng
            // position nhảy sang ngón mới → deltaX vọt lên hàng trăm px trong 1 frame. Huỷ luôn.
            int touchId = CurrentTouchId();

            if (pressed && wasPressed && touchId != trackedTouchId)
            {
                AbortDrag();

                trackedTouchId = touchId;
                wasPressed = true;

                return;
            }

            if (pressed && !wasPressed)
                Begin(position);
            else if (pressed)
                Track(position);
            else if (wasPressed)
                End(position);

            wasPressed = pressed;
        }

        private static int CurrentTouchId()
        {
            Touchscreen touchscreen = Touchscreen.current;

            return touchscreen != null ? touchscreen.primaryTouch.touchId.ReadValue() : 0;
        }

        private void Begin(Vector2 position)
        {
            tracking = false;
            dragging = false;
            trackedTouchId = CurrentTouchId();

            if (drag == null || !RectTransformUtility.RectangleContainsScreenPoint(area, position, uiCamera))
                return;

            if (IsBlockedByOverlay(position))
                return;

            tracking = true;
            startPosition = position;
        }

        private void Track(Vector2 position)
        {
            if (!tracking)
                return;

            if (!dragging)
            {
                TryStartDrag(position);
                return;
            }

            float frameVelocity =
                (position.x - lastX) / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);

            velocityX = Mathf.Lerp(velocityX, frameVelocity, velocitySmooth);
            lastX = position.x;

            drag.Drag(position.x - dragOriginX);
        }

        private void TryStartDrag(Vector2 position)
        {
            Vector2 delta = position - startPosition;
            float dead = DeadZonePixels;

            if (delta.sqrMagnitude < dead * dead)
                return;

            bool horizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y) * horizontalBias;

            if (!horizontal || !drag.Begin())
            {
                tracking = false;
                return;
            }

            dragging = true;
            dragOriginX = position.x;
            lastX = position.x;
            velocityX = 0f;
        }

        private void End(Vector2 position)
        {
            if (dragging)
                drag.End(position.x - dragOriginX, velocityX);

            tracking = false;
            dragging = false;
        }

        // Chặn swipe khi điểm chạm rơi vào canvas khác đè lên (popup...), thay vì canvas của page.
        private bool IsBlockedByOverlay(Vector2 position)
        {
            EventSystem eventSystem = EventSystem.current;

            if (eventSystem == null || ownCanvasRoot == null)
                return false;

            pointerData ??= new PointerEventData(eventSystem);
            pointerData.position = position;

            raycastResults.Clear();
            eventSystem.RaycastAll(pointerData, raycastResults);

            if (raycastResults.Count == 0)
                return false;

            return !raycastResults[0].gameObject.transform.IsChildOf(ownCanvasRoot);
        }
    }
}
