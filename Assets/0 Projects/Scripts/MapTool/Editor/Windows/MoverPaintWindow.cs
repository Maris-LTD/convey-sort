using System.Linq;
using BallSort.MapTool.Modifiers;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Brush palette for <see cref="MoverPaintTool"/>: configure a color and/or modifier here, then click
    /// movers in the scene to stamp this data onto them. Independent of scene selection (unlike MoverDataWindow).
    /// </summary>
    public class MoverPaintWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Mover Paint Brush")]
        public static void Open()
        {
            var window = GetWindow<MoverPaintWindow>("Mover Paint");
            window.minSize = new Vector2(280, 300);
            window.Show();
        }

        // The active window without creating/focusing one (used by the tool during OnToolGUI).
        public static MoverPaintWindow Opened =>
            Resources.FindObjectsOfTypeAll<MoverPaintWindow>().FirstOrDefault();

        // Transient inspector state — never persisted (keeps the window valid to save into a Unity layout).
        [System.NonSerialized] private MapAuthoringContext _context;
        [System.NonSerialized] private int _brushColor;
        [System.NonSerialized] private MoverModifierConfig _brushModifier;

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header => "Set the brush, then click movers in the scene (Paint Mover tool).";

        [BoxGroup("Apply"), PropertyOrder(-50), LabelText("Paint Color"), ShowInInspector]
        public bool PaintColor { get; private set; } = true;

        [BoxGroup("Apply"), PropertyOrder(-49), LabelText("Paint Modifier"), ShowInInspector]
        public bool PaintModifier { get; private set; } = true;

        [PropertyOrder(0), OnInspectorGUI]
        private void DrawColorPalette()
        {
            EnsureContext();
            var db = _context != null ? _context.ColorConfigDb : null;
            if (db == null)
            {
                EditorGUILayout.HelpBox("No MapAuthoringContext / ColorConfigDb found in the scene.",
                    MessageType.Info);
                return;
            }

            GUILayout.Space(6f);
            EditorGUILayout.LabelField("Brush Color", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(!PaintColor))
            {
                if (MoverColorPalette.Draw(db, _brushColor, out int picked))
                {
                    _brushColor = picked;
                    Repaint();
                }
                EditorGUILayout.LabelField("Selected", $"Color {_brushColor}");
            }
        }

        [BoxGroup("Apply"), PropertyOrder(-48), LabelText("Modifier Mode"), ShowInInspector]
        [EnableIf(nameof(PaintModifier))]
        [Tooltip("Overwrite = replace the mover's modifier set. Add = stack on, replacing any same-type modifier.")]
        public MoverPaintMode ModifierMode { get; private set; } = MoverPaintMode.Overwrite;

        [Title("Brush Modifier"), PropertyOrder(10)]
        [Tooltip("Modifier stamped onto the mover. In Overwrite mode, None clears the mover's modifiers.")]
        [ShowInInspector, HideLabel, EnableIf(nameof(PaintModifier))]
        private MoverModifierConfig BrushModifier
        {
            get => _brushModifier;
            set => _brushModifier = value;
        }

        public MoverBrush CurrentBrush =>
            new(PaintColor, _brushColor, PaintModifier, _brushModifier, ModifierMode);

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureContext();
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

        public void ReacquireContext()
        {
            _context = null;
            EnsureContext();
            Repaint();
        }
    }
}
