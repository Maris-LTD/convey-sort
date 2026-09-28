using UnityEngine;

namespace Games.Modules.Ads
{
    public class AdsDebugOverlay : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;
        private const float ReferenceWidth = 720f;
        private const float ReferenceHeight = 1280f;
        private const float Margin = 10f;
        private const float ToggleWidth = 110f;
        private const float ButtonHeight = 64f;
        private const float PanelHeight = 820f;

        private AdsDebugReport _report;
        private IAdsConfigService _config;
        private IInterCadenceInspector _cadence;

        private bool _expanded;
        private readonly GUIContent _content = new();
        private float _nextRefresh;
        private Vector2 _scroll;
        private GUIStyle _textStyle;
        private GUIStyle _buttonStyle;

        public static AdsDebugOverlay Spawn(AdsDebugReport report, IAdsConfigService config, IInterCadenceInspector cadence)
        {
            var host = new GameObject(nameof(AdsDebugOverlay));
            DontDestroyOnLoad(host);

            var overlay = host.AddComponent<AdsDebugOverlay>();
            overlay._report = report;
            overlay._config = config;
            overlay._cadence = cadence;
            return overlay;
        }

        private void Update()
        {
            if (!_expanded || Time.unscaledTime < _nextRefresh)
                return;

            Refresh();
        }

        private void OnGUI()
        {
            EnsureStyles();

            float scale = Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            float width = Screen.width / scale;
            float top = (Screen.height - Screen.safeArea.yMax) / scale + Margin;

            if (GUI.Button(new Rect(width - ToggleWidth - Margin, top, ToggleWidth, ButtonHeight), _expanded ? "ẨN" : "ADS", _buttonStyle))
                Toggle();

            if (_expanded)
                DrawPanel(new Rect(Margin, top + ButtonHeight + Margin, width - Margin * 2f, PanelHeight));
        }

        private void DrawPanel(Rect area)
        {
            GUI.Box(area, GUIContent.none);
            GUI.Box(area, GUIContent.none);

            var textArea = new Rect(area.x + Margin, area.y + Margin, area.width - Margin * 2f,
                area.height - ButtonHeight - Margin * 3f);
            float contentHeight = _textStyle.CalcHeight(_content, textArea.width - 20f);

            _scroll = GUI.BeginScrollView(textArea, _scroll, new Rect(0f, 0f, textArea.width - 20f, contentHeight));
            GUI.Label(new Rect(0f, 0f, textArea.width - 20f, contentHeight), _content, _textStyle);
            GUI.EndScrollView();

            float buttonY = area.yMax - ButtonHeight - Margin;
            float buttonWidth = (area.width - Margin * 3f) / 2f;

            if (GUI.Button(new Rect(area.x + Margin, buttonY, buttonWidth, ButtonHeight), "Giả lập đã hiện inter", _buttonStyle))
            {
                _config.NotifyInterShown();
                Refresh();
            }

            if (GUI.Button(new Rect(area.x + Margin * 2f + buttonWidth, buttonY, buttonWidth, ButtonHeight), "Reset cadence", _buttonStyle))
            {
                _cadence.Reset();
                Refresh();
            }
        }

        private void Toggle()
        {
            _expanded = !_expanded;
            if (_expanded)
                Refresh();
        }

        private void Refresh()
        {
            _nextRefresh = Time.unscaledTime + RefreshInterval;
            _content.text = _report.Build();
        }

        private void EnsureStyles()
        {
            if (_textStyle != null)
                return;

            _textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                richText = true,
                wordWrap = true
            };
            _textStyle.normal.textColor = Color.white;

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
        }
    }
}
