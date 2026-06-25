using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Runs all <see cref="IMapValidator"/> checks against the active map and lists the issues. Validators
    /// are auto-discovered, so adding/removing a check needs no changes here.
    /// </summary>
    public class MapValidatorWindow : OdinEditorWindow
    {
        [MenuItem("VcGame/Map Tool/Validator")]
        private static void Open()
        {
            var window = GetWindow<MapValidatorWindow>("Map Validator");
            window.minSize = new Vector2(320, 280);
            window.Show();
        }

        private readonly MapValidationRunner _runner = new();
        private MapAuthoringContext _context;
        private List<ValidationIssue> _issues = new();
        private bool _hasRun;

        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), PropertyOrder(-100)]
        private void Validate()
        {
            EnsureContext();
            _issues = _runner.Run(_context);
            _hasRun = true;
        }

        [OnInspectorGUI]
        private void DrawResults()
        {
            GUILayout.Space(6f);

            if (!_hasRun)
            {
                EditorGUILayout.HelpBox("Press Validate to run the checks.", MessageType.None);
                return;
            }

            if (_issues.Count == 0)
            {
                EditorGUILayout.HelpBox("All checks passed ✓", MessageType.Info);
                return;
            }

            int errors = _issues.Count(i => i.Severity == ValidationSeverity.Error);
            int warnings = _issues.Count(i => i.Severity == ValidationSeverity.Warning);
            EditorGUILayout.LabelField($"{errors} error(s), {warnings} warning(s)", EditorStyles.boldLabel);
            GUILayout.Space(2f);

            foreach (var issue in _issues)
            {
                EditorGUILayout.HelpBox(issue.Message, ToMessageType(issue.Severity));
            }
        }

        private static MessageType ToMessageType(ValidationSeverity severity) => severity switch
        {
            ValidationSeverity.Error => MessageType.Error,
            ValidationSeverity.Warning => MessageType.Warning,
            _ => MessageType.Info,
        };

        protected override void OnEnable()
        {
            base.OnEnable();
            Validate();
        }

        private void EnsureContext()
        {
            if (_context != null) return;
#if UNITY_2023_1_OR_NEWER
            _context = FindFirstObjectByType<MapAuthoringContext>();
#else
            _context = FindObjectOfType<MapAuthoringContext>();
#endif
        }
    }
}
