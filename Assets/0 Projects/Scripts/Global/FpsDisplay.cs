using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace BallSort.Global
{
    /// <summary>
    /// Overlay FPS ở góc trên phải màn hình, mặc định bật trong Development build.
    /// Tự spawn sau khi scene load nên không cần gắn vào prefab/scene nào.
    /// Bật/tắt: đặt <see cref="Enabled"/> = false, bấm F1, hoặc chạm 3 ngón lên màn hình.
    /// </summary>
    public class FpsDisplay : MonoBehaviour
    {
        private static bool? _enabled;

        /// <summary>Cho phép tắt overlay từ code (ví dụ theo remote config) trước hoặc sau khi spawn.</summary>
        public static bool Enabled
        {
            get => _enabled ?? Debug.isDebugBuild;
            set => _enabled = value;
        }

        private const float SampleInterval = 0.5f;   // Chu kỳ cập nhật số liệu hiển thị.
        private const float LogInterval = 5f;        // Chu kỳ đẩy FPS ra Console, 0 = tắt.
        private const int ToggleTouchCount = 3;

        private static FpsDisplay _instance;

        private int _frameCount;
        private float _elapsed;
        private float _fps;
        private float _frameMs;
        private float _worstFrameMs;
        private float _logElapsed;
        private GUIStyle _style;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoCreate()
        {
            if (_instance != null) return;

            GameObject go = new GameObject("[FpsDisplay]");
            _instance = go.AddComponent<FpsDisplay>();
            DontDestroyOnLoad(go);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        private void Update()
        {
            // if (WantsToggle()) Enabled = !Enabled;
            //
            // // Vẫn đo liên tục để số liệu không bị lệch sau khi bật lại overlay.
            // float unscaled = Time.unscaledDeltaTime;
            // _frameCount++;
            // _elapsed += unscaled;
            // _worstFrameMs = Mathf.Max(_worstFrameMs, unscaled * 1000f);
            //
            // if (_elapsed < SampleInterval) return;
            //
            // _fps = _frameCount / _elapsed;
            // _frameMs = _elapsed / _frameCount * 1000f;
            //
            // if (LogInterval > 0f)
            // {
            //     _logElapsed += _elapsed;
            //     if (_logElapsed >= LogInterval)
            //     {
            //         _logElapsed = 0f;
            //         GameLogger.Log($"[FPS] {_fps:0.} fps | avg {_frameMs:0.0} ms | worst {_worstFrameMs:0.0} ms");
            //     }
            // }
            //
            // _frameCount = 0;
            // _elapsed = 0f;
            // _worstFrameMs = 0f;
        }

        // Project đang để Active Input Handling = Input System (New), nên UnityEngine.Input
        // sẽ ném InvalidOperationException. Đọc qua Input System package, giữ nhánh legacy để phòng đổi setting.
        private static bool WantsToggle()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame) return true;

            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null) return false;

            // Chạm đúng 3 ngón, chỉ tính ở frame ngón cuối vừa đặt xuống.
            int pressed = 0;
            bool beganThisFrame = false;
            foreach (TouchControl touch in touchscreen.touches)
            {
                if (!touch.press.isPressed) continue;
                pressed++;
                if (touch.press.wasPressedThisFrame) beganThisFrame = true;
            }

            return beganThisFrame && pressed == ToggleTouchCount;
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.F1)) return true;

            if (Input.touchCount != ToggleTouchCount) return false;
            return Input.GetTouch(ToggleTouchCount - 1).phase == TouchPhase.Began;
#else
            return false;
#endif
        }

        private void OnGUI()
        {
            if (!Enabled) return;

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = Mathf.Max(14, Screen.height / 40),
                    alignment = TextAnchor.UpperRight,
                    fontStyle = FontStyle.Bold,
                };
            }

            // Xanh >= 50 fps, vàng >= 30 fps, đỏ khi thấp hơn.
            _style.normal.textColor = _fps >= 50f ? Color.green : _fps >= 30f ? Color.yellow : Color.red;

            float width = _style.fontSize * 8f;
            float height = _style.fontSize * 2.6f;
            Rect rect = new Rect(Screen.width - width - 12f, 12f, width, height);

            // Nền mờ để đọc được trên nền sáng.
            Color prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.35f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = prev;

            GUI.Label(rect, $"{_fps:0.} FPS\n{_frameMs:0.0} ms", _style);
        }
    }
}
