using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Generates a starting layout: enter one color per holder to fill (repeat a color for several holders),
    /// press Apply, and the tool fills random holders solid then mixes them by moving whole rows between
    /// holders. Pure UI — all work is delegated to <see cref="ILevelGeneratorService"/> (DIP).
    /// </summary>
    public class LevelGeneratorWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Level Generator")]
        private static void Open()
        {
            var window = GetWindow<LevelGeneratorWindow>("Level Generator");
            window.minSize = new Vector2(320, 320);
            window.Show();
        }

        private readonly ILevelGeneratorService _service = new LevelGeneratorService();

        [Title("Map")]
        [SerializeField, Required]
        private MapAuthoringContext context;

        [Title("Colors (one entry per holder to fill)")]
        [InfoBox("Add one color per holder you want filled; repeat a color to fill several holders with it. " +
                 "Holders are chosen at random; the rest stay empty as buffers.")]
        [SerializeField, ValueDropdown(nameof(ColorOptions)), ListDrawerSettings(ShowFoldout = false)]
        private List<int> holderColors = new();

        [PropertySpace]
        [SerializeField, ToggleLeft]
        [InfoBox("On: no holder ends up with two consecutive same-color rows after shuffling.")]
        private bool superShuffle = true;

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Plan")]
        private string Plan
        {
            get
            {
                if (!HasContext) return "(no map context)";
                int total = AvailableHolderCount;
                int fill = holderColors != null ? holderColors.Count : 0;
                if (fill > total) return $"⚠ {fill} colors but only {total} holders (continue holders excluded)";
                return $"Fill {fill} of {total} holders, leave {total - fill} empty";
            }
        }

        [PropertySpace]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(CanApply))]
        private void Apply()
        {
            if (_service.Generate(context, holderColors, superShuffle)) Repaint();
        }

        [Button(ButtonSizes.Medium), GUIColor(0.6f, 0.8f, 1f), EnableIf(nameof(HasContext))]
        [InfoBox("Re-mixes the current movers by moving rows again (does not refill colors).")]
        private void ShuffleAgain()
        {
            if (_service.ShuffleRows(context, superShuffle)) Repaint();
        }

        [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.5f, 0.5f), EnableIf(nameof(HasContext))]
        [InfoBox("Removes every mover from all holders.")]
        private void ClearAll()
        {
            if (_service.ClearAll(context)) Repaint();
        }

        [Button(ButtonSizes.Medium), GUIColor(0.85f, 0.3f, 0.3f), EnableIf(nameof(HasContext))]
        [InfoBox("Destroys every holder, path and the light (keeps map size).")]
        private void ClearMap()
        {
            bool proceed = EditorUtility.DisplayDialog(
                "Clear All Map",
                "This destroys every holder, path and the light in the scene. Continue?",
                "Clear Map", "Cancel");
            if (proceed && _service.ClearMap(context)) Repaint();
        }

        private bool HasContext => context != null;
        private bool CanApply => HasContext && holderColors is { Count: > 0 } && holderColors.Count <= AvailableHolderCount;

        // Continue holders are excluded from generation, so they don't count toward fillable holders.
        private int AvailableHolderCount
        {
            get
            {
                if (!HasContext) return 0;
                int n = 0;
                foreach (var entry in context.Holders)
                {
                    if (entry?.view != null && !entry.isContinue) n++;
                }
                return n;
            }
        }

        private ValueDropdownList<int> ColorOptions()
        {
            var list = new ValueDropdownList<int>();
            var db = HasContext ? context.ColorConfigDb : null;
            if (db == null) return list;
            foreach (var config in db.Configs) list.Add($"Color {config.colorId}", config.colorId);
            return list;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureContext();
        }

        private void EnsureContext()
        {
            if (context != null) return;
#if UNITY_2023_1_OR_NEWER
            context = FindFirstObjectByType<MapAuthoringContext>();
#else
            context = FindObjectOfType<MapAuthoringContext>();
#endif
        }

        public void ReacquireContext()
        {
            context = null;
            EnsureContext();
            Repaint();
        }
    }
}
