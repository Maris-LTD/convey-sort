using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using Spine.Unity;

public class EmulatorHandCursor : MonoBehaviour
{
    private const float MouseDeltaToLegacyAxisScale = 0.1f;

    [Header("UI Ref")] [SerializeField] private RectTransform handRect;
    [SerializeField] private Canvas canvas;

    [Header("Spine Ref")] [SerializeField] private SkeletonGraphic skeletonGraphic;

    [Header("Spine Anim Names")] [SerializeField]
    private string idleAnim = "idle";

    [SerializeField] private string downAnim = "hand_down";
    [SerializeField] private string upAnim = "hand_up";

    [Header("Follow Offset")] [SerializeField]
    private Vector2 screenOffset = new Vector2(20f, -20f);

    [Header("Show Conditions")] [SerializeField]
    private bool showInEditor = true;

    [SerializeField] private bool forceShow = false;

    [Header("BlueStacks / Android Virtual Cursor")] [SerializeField]
    private bool useVirtualCursorOnAndroid = true;

    [SerializeField] private float virtualCursorSensitivity = 18f;
    [SerializeField] private bool clampToScreen = true;
    [SerializeField] private float mousePosStuckTimeToFallback = 0.10f;

    [Header("Playback")] [SerializeField] private int trackIndex = 0;
    [SerializeField] private bool restartIfSpamming = true;

    private bool _enabledForThisDevice;

    private Vector2 _virtualCursorPos;
    private bool _virtualInited;

    private Vector2 _lastMousePos;
    private float _mousePosLastChangedAt;

    private void Awake()
    {
        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (handRect == null) handRect = GetComponent<RectTransform>();
        if (skeletonGraphic == null) skeletonGraphic = GetComponent<SkeletonGraphic>();

        if (handRect == null || skeletonGraphic == null)
        {
            Debug.LogError("[EmulatorHandCursorSpine_BS] Missing handRect or SkeletonGraphic!");
            enabled = false;
            return;
        }

        _enabledForThisDevice = forceShow || ShouldShowHand();
        handRect.gameObject.SetActive(_enabledForThisDevice);
        if (!_enabledForThisDevice) return;

        if (!skeletonGraphic.IsValid) skeletonGraphic.Initialize(true);
        SafeSetIdle();

        var g = skeletonGraphic.GetComponent<Graphic>();
        if (g != null) g.raycastTarget = false;

        _virtualCursorPos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        _virtualInited = true;

        _lastMousePos = ReadMousePosition();
        _mousePosLastChangedAt = Time.unscaledTime;
    }

    private void Update()
    {
        if (!_enabledForThisDevice) return;

        UpdateHandPosition();
        UpdatePressRelease();
    }

    private void UpdateHandPosition()
    {
        Vector2 screenPos = GetPointerScreenPosition() + screenOffset;

        Camera cam = null;
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = canvas.worldCamera;

        var parentRect = handRect.parent as RectTransform;
        if (parentRect == null) parentRect = canvas.transform as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPos, cam, out Vector2 localPos))
        {
            handRect.anchoredPosition = localPos;
        }
    }

    private Vector2 GetPointerScreenPosition()
    {
        if (TryGetActiveTouch(out TouchControl touch))
        {
            Vector2 p = touch.position.ReadValue();
            SyncVirtualCursor(p);
            return p;
        }

        Vector2 mp = ReadMousePosition();
        if (mp != _lastMousePos)
        {
            _lastMousePos = mp;
            _mousePosLastChangedAt = Time.unscaledTime;
        }

        bool mousePosStuck = (Time.unscaledTime - _mousePosLastChangedAt) >= mousePosStuckTimeToFallback;

        if (useVirtualCursorOnAndroid && Application.platform == RuntimePlatform.Android && mousePosStuck)
        {
            UpdateVirtualCursorFromMouseDelta();
            return _virtualCursorPos;
        }

        SyncVirtualCursor(mp);
        return mp;
    }

    private static bool TryGetActiveTouch(out TouchControl touch)
    {
        touch = null;

        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return false;

        var primary = touchscreen.primaryTouch;
        if (primary == null) return false;

        if (!primary.press.isPressed && !primary.press.wasReleasedThisFrame) return false;

        touch = primary;
        return true;
    }

    private static Vector2 ReadMousePosition()
    {
        var mouse = Mouse.current;
        if (mouse != null) return mouse.position.ReadValue();

        var pointer = Pointer.current;
        return pointer != null ? pointer.position.ReadValue() : Vector2.zero;
    }

    private void UpdateVirtualCursorFromMouseDelta()
    {
        var mouse = Mouse.current;
        Vector2 rawDelta = mouse != null ? mouse.delta.ReadValue() : Vector2.zero;

        Vector2 delta = rawDelta * (MouseDeltaToLegacyAxisScale * virtualCursorSensitivity);

        if (!_virtualInited)
        {
            _virtualCursorPos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            _virtualInited = true;
        }

        _virtualCursorPos += delta;

        if (clampToScreen)
        {
            _virtualCursorPos.x = Mathf.Clamp(_virtualCursorPos.x, 0f, Screen.width);
            _virtualCursorPos.y = Mathf.Clamp(_virtualCursorPos.y, 0f, Screen.height);
        }
    }

    private void SyncVirtualCursor(Vector2 screenPos)
    {
        _virtualCursorPos = screenPos;
        _virtualInited = true;
    }

    private void UpdatePressRelease()
    {
        var mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame) PlayDown();
            if (mouse.leftButton.wasReleasedThisFrame) PlayUpThenIdle();
        }

        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return;

        var press = touchscreen.primaryTouch.press;
        if (press.wasPressedThisFrame) PlayDown();
        if (press.wasReleasedThisFrame) PlayUpThenIdle();
    }

    private void PlayDown()
    {
        if (!skeletonGraphic.IsValid) skeletonGraphic.Initialize(true);
        var state = skeletonGraphic.AnimationState;
        if (state == null) return;

        if (!restartIfSpamming && IsCurrent(trackIndex, downAnim)) return;

        state.SetAnimation(trackIndex, downAnim, true);
    }

    private void PlayUpThenIdle()
    {
        if (!skeletonGraphic.IsValid) skeletonGraphic.Initialize(true);
        var state = skeletonGraphic.AnimationState;
        if (state == null) return;

        if (!restartIfSpamming && IsCurrent(trackIndex, upAnim)) return;

        state.SetAnimation(trackIndex, upAnim, false);
        state.AddAnimation(trackIndex, idleAnim, true, 0f);
    }

    private void SafeSetIdle()
    {
        var state = skeletonGraphic.AnimationState;
        if (state == null) return;
        state.SetAnimation(trackIndex, idleAnim, true);
    }

    private bool IsCurrent(int track, string animName)
    {
        var state = skeletonGraphic.AnimationState;
        var current = state?.GetCurrent(track);
        return current != null && current.Animation != null && current.Animation.Name == animName;
    }

    private bool ShouldShowHand()
    {
#if UNITY_EDITOR
        return showInEditor;
#else
            return Application.platform == RuntimePlatform.Android;
#endif
    }
}
