using System;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    public class BattlePassDebugOverlay : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;
        private const float ReferenceWidth = 720f;
        private const float ReferenceHeight = 1280f;
        private const float Margin = 10f;
        private const float ToggleWidth = 110f;
        private const float ButtonHeight = 64f;
        private const float ReportHeight = 300f;
        private const int Columns = 2;

        private BattlePassDebugActions _actions;
        private (string Label, Action Run)[] _buttons;
        private bool _expanded;
        private string _report = string.Empty;
        private float _nextRefresh;
        private GUIStyle _textStyle;
        private GUIStyle _buttonStyle;

        public static BattlePassDebugOverlay Spawn(BattlePassDebugActions actions)
        {
            var host = new GameObject(nameof(BattlePassDebugOverlay));
            DontDestroyOnLoad(host);

            var overlay = host.AddComponent<BattlePassDebugOverlay>();
            overlay._actions = actions;
            overlay._buttons = new (string, Action)[]
            {
                ("Join (bỏ qua level)", actions.JoinIgnoringLevel),
                ("Mở popup", actions.OpenPopup),
                ("+1 key", () => actions.AddKeys(1)),
                ("+10 key", () => actions.AddKeys(10)),
                ("Thắng Normal", () => actions.SimulateWin(0)),
                ("Thắng Hard", () => actions.SimulateWin(1)),
                ("Thắng SuperHard", () => actions.SimulateWin(2)),
                ("Xong hết stage", actions.CompleteAllStages),
                ("Bật/tắt premium", actions.TogglePremium),
                ("Kết thúc season", actions.EndSeason),
                ("Popup Finished", actions.ShowFinished),
                ("Reset tất cả", actions.ResetAll),
            };
            return overlay;
        }

        private void Update()
        {
            if (_expanded && Time.unscaledTime >= _nextRefresh)
                RefreshReport();
        }

        private void RefreshReport()
        {
            _nextRefresh = Time.unscaledTime + RefreshInterval;
            _report = _actions.BuildReport();
        }

        private void OnGUI()
        {
            if (_actions == null)
                return;

            EnsureStyles();

            float scale = Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            float width = Screen.width / scale;
            float top = (Screen.height - Screen.safeArea.yMax) / scale + Margin + ButtonHeight + Margin;

            if (GUI.Button(new Rect(width - ToggleWidth - Margin, top, ToggleWidth, ButtonHeight),
                    _expanded ? "ẨN" : "BP", _buttonStyle))
            {
                _expanded = !_expanded;
                if (_expanded)
                    RefreshReport();
            }

            if (_expanded)
                DrawPanel(new Rect(Margin, top + ButtonHeight + Margin, width - Margin * 2f, PanelHeight));
        }

        private float PanelHeight =>
            ReportHeight + Mathf.Ceil(_buttons.Length / (float)Columns) * (ButtonHeight + Margin) + Margin * 2f;

        private void DrawPanel(Rect area)
        {
            GUI.Box(area, GUIContent.none);
            GUI.Box(area, GUIContent.none);

            var reportArea = new Rect(area.x + Margin, area.y + Margin, area.width - Margin * 2f, ReportHeight - Margin);
            GUI.Label(reportArea, _report, _textStyle);

            float buttonWidth = (area.width - Margin * (Columns + 1)) / Columns;
            for (int i = 0; i < _buttons.Length; i++)
            {
                int row = i / Columns;
                int column = i % Columns;
                var rect = new Rect(area.x + Margin + column * (buttonWidth + Margin),
                    area.y + ReportHeight + Margin + row * (ButtonHeight + Margin), buttonWidth, ButtonHeight);

                if (!GUI.Button(rect, _buttons[i].Label, _buttonStyle))
                    continue;

                _buttons[i].Run();
                RefreshReport();
            }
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
                wordWrap = true
            };
        }
    }
}
