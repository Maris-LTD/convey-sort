using System;
using UnityEngine;

namespace Games.Modules.DailyTasks
{
    public class DailyTasksDebugOverlay : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;
        private const float ReferenceWidth = 720f;
        private const float ReferenceHeight = 1280f;
        private const float Margin = 10f;
        private const float ToggleWidth = 110f;
        private const float ButtonHeight = 60f;
        private const float ReportHeight = 240f;
        private const int Columns = 2;

        private DailyTasksDebugActions _actions;
        private (string Label, Action Run)[] _buttons;
        private bool _expanded;
        private string _report = string.Empty;
        private float _nextRefresh;
        private GUIStyle _textStyle;
        private GUIStyle _buttonStyle;

        public static DailyTasksDebugOverlay Spawn(DailyTasksDebugActions actions)
        {
            var host = new GameObject(nameof(DailyTasksDebugOverlay));
            if (Application.isPlaying)
                DontDestroyOnLoad(host);

            var overlay = host.AddComponent<DailyTasksDebugOverlay>();
            overlay._actions = actions;
            overlay._buttons = new (string, Action)[]
            {
                ("+1 Vượt Level", actions.SimulateWinLevel),
                ("+1 Dùng Booster", actions.SimulateUseBooster),
                ("+1 Xếp Bi", actions.SimulateSortBalls),
                ("+20 Điểm N.Động", () => actions.AddActivityPoints(20)),
                ("Xong Hết Task", actions.CompleteAllTasks),
                ("Claim Hết Task", actions.ClaimAllTasks),
                ("Claim Hết Rương", actions.ClaimAllChests),
                ("Mở Popup Tasks", actions.OpenPopup),
                ("Giả Lập Qua Ngày", actions.SimulateNextDay),
                ("Reset Tiến Độ", actions.ResetAll)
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

            float top = (Screen.height - Screen.safeArea.yMax) / scale + Margin + ButtonHeight + Margin;

            if (GUI.Button(new Rect(Margin, top, ToggleWidth, ButtonHeight),
                    _expanded ? "ẨN" : "TASKS", _buttonStyle))
            {
                _expanded = !_expanded;
                if (_expanded)
                    RefreshReport();
            }

            if (_expanded)
            {
                float width = Screen.width / scale;
                DrawPanel(new Rect(Margin, top + ButtonHeight + Margin, width - Margin * 2f, PanelHeight));
            }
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
                fontSize = 18,
                richText = true,
                wordWrap = true
            };
            _textStyle.normal.textColor = Color.white;

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 18,
                wordWrap = true
            };
        }
    }
}
