using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using BallSort.Gameplay.Board;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Central authoring tools for the active map: create/reorder/delete paths and holders.
    /// Pure UI — all mutations are delegated to the authoring services (DIP). Per-entity data is
    /// edited in the dedicated data windows; this window only manages the set of objects.
    /// </summary>
    public class MapToolsWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Map Tools")]
        private static void Open()
        {
            var window = GetWindow<MapToolsWindow>("Map Tools");
            window.minSize = new Vector2(320, 380);
            window.Show();
        }

        private readonly IPathAuthoringService _pathService = new PathAuthoringService();
        private readonly IHolderAuthoringService _holderService = new HolderAuthoringService();
        private readonly IGlassConveyorAuthoringService _glassConveyorService = new GlassConveyorAuthoringService();
        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();
        private readonly IMapNormalizeService _normalizeService = new MapNormalizeService();
        private readonly ILightAuthoringService _lightService = new LightAuthoringService();
        private readonly IModifierPreviewService _modifierPreviewService = new ModifierPreviewService();

        [Title("Document")]
        [Tooltip("The map document being edited. Auto-found in the open scene; assign manually to override.")]
        [SerializeField, Required]
        private MapAuthoringContext context;

        // ===================== Map =====================

        [TabGroup("tabs", "Map"), ShowInInspector, LabelText("Width"), MinValue(0f), EnableIf(nameof(HasContext))]
        private float MapWidth
        {
            get => HasContext ? context.Width : 0f;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Map Size");
                context.SetSize(value, context.Height);
                EditorUtility.SetDirty(context);
            }
        }

        [TabGroup("tabs", "Map"), ShowInInspector, LabelText("Height"), MinValue(0f), EnableIf(nameof(HasContext))]
        private float MapHeight
        {
            get => HasContext ? context.Height : 0f;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Map Size");
                context.SetSize(context.Width, value);
                EditorUtility.SetDirty(context);
            }
        }

        [TabGroup("tabs", "Map"), InfoBox("Select the MapAuthoring object to drag the bounds in the Scene view.")]
        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Bounds")]
        private string MapSizeLabel => HasContext ? $"{context.Width:0.##} × {context.Height:0.##}" : "-";

        [TabGroup("tabs", "Map"), PropertySpace]
        [Button(ButtonSizes.Medium), GUIColor(0.6f, 0.8f, 1f), EnableIf(nameof(HasContext))]
        [InfoBox("Moves the map root to (0,0) and shifts all paths/holders so their center is at the origin.")]
        private void CenterMapAtOrigin()
        {
            if (_normalizeService.CenterAtOrigin(context))
            {
                SceneView.RepaintAll();
                Repaint();
            }
        }

        [TabGroup("tabs", "Map"), Title("Level")]
        [ShowInInspector, LabelText("Level Type"), EnableIf(nameof(HasContext))]
        [Tooltip("Difficulty tag (LevelData.levelType). Drives the play-button style in the home screen.")]
        private GameData.LevelType LevelType
        {
            get => HasContext ? context.LevelType : GameData.LevelType.Normal;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Level Type");
                context.SetLevelType(value);
                EditorUtility.SetDirty(context);
            }
        }

        [TabGroup("tabs", "Map"), Title("Movement")]
        [ShowInInspector, LabelText("Speed Moving"), MinValue(0f), EnableIf(nameof(HasContext))]
        [Tooltip("LevelData.speedMoving — tốc độ băng chuyền của level này (ghi đè movingPointVelocity khi vào game).")]
        private float SpeedMoving
        {
            get => HasContext ? context.SpeedMoving : 0f;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Speed Moving");
                context.SetSpeedMoving(value);
                EditorUtility.SetDirty(context);
            }
        }

        [TabGroup("tabs", "Map")]
        [ShowInInspector, LabelText("Default Out Of Duration"), MinValue(0f), EnableIf(nameof(HasContext))]
        [Tooltip("LevelData.defaultOutOfDuration — out of holder mục tiêu; quyết định khoảng số ball hợp lệ.")]
        private float DefaultOutOfDuration
        {
            get => HasContext ? context.DefaultOutOfDuration : 0f;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Default Out Of Duration");
                context.SetDefaultOutOfDuration(value);
                EditorUtility.SetDirty(context);
            }
        }

        [TabGroup("tabs", "Map"), Title("Light")]
        [ShowInInspector, LabelText("Light Number"), MinValue(0), EnableIf(nameof(HasContext))]
        [Tooltip("Tổng số slot/light trên băng chuyền = số ball trên map.")]
        private int LightNumber
        {
            get => HasContext ? context.LightNumber : 0;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Light Number");
                context.SetLightNumber(value);
                EditorUtility.SetDirty(context);
                _lightService.RefreshLabel(context);
            }
        }

        [TabGroup("tabs", "Map")]
        [ShowInInspector, LabelText("Extra Number"), MinValue(0), EnableIf(nameof(HasContext))]
        [Tooltip("Số slot sinh sẵn từ đầu trên băng chuyền nhưng chưa tính vào capacity ban đầu.")]
        private int ExtraNumber
        {
            get => HasContext ? context.ExtraNumber : 0;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Extra Number");
                context.SetExtraNumber(value);
                EditorUtility.SetDirty(context);
            }
        }

        [TabGroup("tabs", "Map"), ShowInInspector, ReadOnly, DisplayAsString]
        [LabelText("Số ball cho phép"), EnableIf(nameof(HasContext))]
        [InfoBox("$SpacingMessage", InfoMessageType.Error, nameof(SpacingOutOfRange))]
        private string BallSpacingRange
        {
            get
            {
                if (!HasContext) return "-";
                var budget = BallSpacingBudget.FromContext(context);
                return budget.Valid
                    ? $"{budget.RangeLabel}   (tổng length {budget.TotalLength:0.##})"
                    : "-";
            }
        }

        private bool SpacingOutOfRange
        {
            get
            {
                if (!HasContext) return false;
                var budget = BallSpacingBudget.FromContext(context);
                return budget.Valid && !budget.InRange;
            }
        }

        private string SpacingMessage
        {
            get
            {
                var budget = BallSpacingBudget.FromContext(context);
                return $"Velocity {budget.Velocity:0.###} — out of holder sẽ là {budget.CurrentDuration:0.###}s, cho phép " +
                       $"{budget.DurationMin:0.###}–{budget.DurationMax:0.###}s. Hãy dùng {budget.RangeLabel} ball, " +
                       $"hoặc đưa tổng length spline về " +
                       $"{budget.LengthMinFor(budget.BallCount):0.##}–{budget.LengthMaxFor(budget.BallCount):0.##} " +
                       "(xem cửa sổ Length Budget).";
            }
        }

        [TabGroup("tabs", "Map"), HorizontalGroup("tabs/Map/light")]
        [Button("Spawn / Select Light"), EnableIf(nameof(HasContext))]
        private void SpawnLight()
        {
            if (_lightService.SpawnOrSelect(context) != null) Repaint();
        }

        [TabGroup("tabs", "Map"), HorizontalGroup("tabs/Map/light")]
        [Button("Remove Light"), GUIColor(0.9f, 0.5f, 0.5f), EnableIf(nameof(HasLight))]
        private void RemoveLight()
        {
            _lightService.Remove(context);
            Repaint();
        }

        [TabGroup("tabs", "Map"), ShowIf(nameof(HasLight))]
        [ShowInInspector, LabelText("Light Position")]
        private Vector3 LightPosition
        {
            get => HasLight ? context.LightView.transform.position : Vector3.zero;
            set
            {
                if (!HasLight) return;
                Undo.RecordObject(context.LightView.transform, "Move Light");
                context.LightView.transform.position = value;
            }
        }

        [TabGroup("tabs", "Map"), ShowIf(nameof(HasLight))]
        [ShowInInspector, LabelText("Light Scale"), MinValue(0.01f)]
        private float LightScale
        {
            get => HasLight
                ? context.LightView.transform.localScale.x
                : GameData.LightDataExtensions.DefaultScale;
            set
            {
                if (!HasLight) return;
                Undo.RecordObject(context.LightView.transform, "Scale Light");
                context.LightView.transform.localScale = Vector3.one * Mathf.Max(0.01f, value);
            }
        }

        // ===================== Paths =====================

        [TabGroup("tabs", "Paths")]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(HasContext))]
        private void CreatePath()
        {
            if (_pathService.CreatePath(context) != null) Repaint();
        }

        [TabGroup("tabs", "Paths"), ShowInInspector, ReadOnly, DisplayAsString, LabelText("Selected")]
        private string SelectedPathLabel
        {
            get
            {
                var path = GetSelectedPath();
                return path == null
                    ? "(none — select a track in the scene)"
                    : $"trackId {context.IndexOf(path)} — {path.name}";
            }
        }

        [TabGroup("tabs", "Paths"), HorizontalGroup("tabs/Paths/reorder")]
        [Button("▲ Move Up"), EnableIf(nameof(CanReorderPath))]
        private void MovePathUp() => MovePath(-1);

        [TabGroup("tabs", "Paths"), HorizontalGroup("tabs/Paths/reorder")]
        [Button("▼ Move Down"), EnableIf(nameof(CanReorderPath))]
        private void MovePathDown() => MovePath(1);

        [TabGroup("tabs", "Paths")]
        [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.5f, 0.5f), EnableIf(nameof(CanReorderPath))]
        private void DeleteSelectedPath()
        {
            var path = GetSelectedPath();
            if (path == null) return;
            _pathService.DeletePath(context, path);
            Repaint();
        }

        [TabGroup("tabs", "Paths"), Title("All Paths (flow order)")]
        [ShowInInspector, ReadOnly, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false), HideLabel]
        private PathTrack[] Paths => HasContext ? context.Paths.ToArray() : Array.Empty<PathTrack>();

        // ===================== Holders =====================

        [TabGroup("tabs", "Holders")]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(HasContext))]
        private void CreateHolder()
        {
            if (_holderService.CreateHolder(context) != null) Repaint();
        }

        [TabGroup("tabs", "Holders"), ShowInInspector, ReadOnly, DisplayAsString, LabelText("Selected")]
        private string SelectedHolderLabel
        {
            get
            {
                var holder = GetSelectedHolder();
                return holder == null
                    ? "(none — select a holder in the scene)"
                    : $"holder {context.IndexOf(holder)} — {holder.name}";
            }
        }

        [TabGroup("tabs", "Holders")]
        [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.5f, 0.5f), EnableIf(nameof(CanDeleteHolder))]
        private void DeleteSelectedHolder()
        {
            var holder = GetSelectedHolder();
            if (holder == null) return;
            _holderService.DeleteHolder(context, holder);
            Repaint();
        }

        [TabGroup("tabs", "Holders"), Title("All Holders")]
        [ShowInInspector, ReadOnly, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false), HideLabel]
        private HolderView[] Holders => HasContext
            ? context.Holders.Where(e => e?.view != null).Select(e => e.view).ToArray()
            : Array.Empty<HolderView>();

        // ===================== Conveyors =====================

        [TabGroup("tabs", "Conveyors")]
        [InfoBox("A Glass Conveyor sits on the road, not on a holder. Drag its Start/End handles in the " +
                 "Scene view — the length and curvature follow the road, and the parks it seals are " +
                 "detected automatically (shown by the gizmo).")]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(HasContext))]
        private void CreateGlassConveyor()
        {
            if (_glassConveyorService.Create(context) != null) Repaint();
        }

        [TabGroup("tabs", "Conveyors"), ShowInInspector, ReadOnly, DisplayAsString, LabelText("Selected")]
        private string SelectedGlassConveyorLabel
        {
            get
            {
                var conveyor = GetSelectedGlassConveyor();
                return conveyor == null
                    ? "(none — select a conveyor or one of its handles)"
                    : $"conveyor {context.IndexOf(conveyor)} — {conveyor.name}";
            }
        }

        [TabGroup("tabs", "Conveyors")]
        [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.5f, 0.5f), EnableIf(nameof(CanDeleteGlassConveyor))]
        private void DeleteSelectedGlassConveyor()
        {
            var conveyor = GetSelectedGlassConveyor();
            if (conveyor == null) return;
            _glassConveyorService.Delete(context, conveyor);
            Repaint();
        }

        [TabGroup("tabs", "Conveyors"), PropertySpace]
        [Button("Refit All To Road"), EnableIf(nameof(HasContext))]
        private void RefitAllGlassConveyors() => _glassConveyorService.RefitAll(context);

        [TabGroup("tabs", "Conveyors"), Title("All Conveyors")]
        [ShowInInspector, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false), HideLabel]
        private GlassConveyorEntry[] GlassConveyors => HasContext
            ? context.GlassConveyors.Where(e => e?.view != null).ToArray()
            : Array.Empty<GlassConveyorEntry>();

        // ===================== Movers =====================

        [TabGroup("tabs", "Movers"), ShowInInspector, ReadOnly, DisplayAsString, LabelText("Holder")]
        private string MoverHolderLabel
        {
            get
            {
                var holder = GetActiveHolder();
                if (holder == null) return "(select a holder or mover in the scene)";
                var entry = context.GetHolderEntry(holder);
                int count = entry?.movers.Count ?? 0;
                return $"holder {context.IndexOf(holder)} — {count}/{holder.SlotCount} movers";
            }
        }

        [TabGroup("tabs", "Movers")]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(CanEditMovers))]
        private void AddMover()
        {
            var holder = GetActiveHolder();
            if (holder == null) return;
            _moverService.AddMover(context, holder);
            Repaint();
        }

        [TabGroup("tabs", "Movers"), HorizontalGroup("tabs/Movers/row")]
        [Button("Remove First"), EnableIf(nameof(CanEditMovers))]
        private void RemoveFirstMover()
        {
            var holder = GetActiveHolder();
            var entry = holder != null ? context.GetHolderEntry(holder) : null;
            if (entry == null || entry.movers.Count == 0) return;
            // Bottom-aligned holders: remove from the start (the top-most mover, list index 0).
            _moverService.RemoveMoverAt(context, holder, 0);
            Repaint();
        }

        [TabGroup("tabs", "Movers"), HorizontalGroup("tabs/Movers/row")]
        [Button("Clear"), EnableIf(nameof(CanEditMovers))]
        private void ClearMovers()
        {
            var holder = GetActiveHolder();
            if (holder == null) return;
            _moverService.Clear(context, holder);
            Repaint();
        }

        [TabGroup("tabs", "Movers")]
        [Button("Fill to Capacity"), EnableIf(nameof(CanEditMovers))]
        private void FillMovers()
        {
            var holder = GetActiveHolder();
            if (holder == null) return;
            _moverService.FillToCapacity(context, holder);
            Repaint();
        }

        [TabGroup("tabs", "Movers"), PropertySpace]
        [Button("Rebuild All Previews"), EnableIf(nameof(HasContext))]
        private void RebuildPreviews() => _moverService.RefreshAll(context);

        [TabGroup("tabs", "Movers"), Title("Swap Color")]
        [ShowInInspector, ValueDropdown(nameof(ActiveColorsDropdown)), LabelText("Source Color"), EnableIf(nameof(HasContext))]
        private int sourceColorId;

        [TabGroup("tabs", "Movers")]
        [ShowInInspector, ValueDropdown(nameof(UnusedColorsDropdown)), LabelText("Target Color (Unused)"), EnableIf(nameof(HasContext))]
        private int targetColorId;

        private List<int> GetActiveColorIds()
        {
            var activeColors = new HashSet<int>();
            if (context == null) return new List<int>();
            foreach (var holder in context.Holders)
            {
                if (holder == null) continue;
                if (holder.movers != null)
                {
                    foreach (var mover in holder.movers)
                    {
                        if (mover == null) continue;
                        activeColors.Add(mover.colorId);
                        foreach (var mod in mover.AllModifiers())
                        {
                            switch (mod)
                            {
                                case LockMoverConfig lockMover: activeColors.Add(lockMover.keyColorId); break;
                            }
                        }
                    }
                }

                foreach (var mod in holder.AllModifiers())
                {
                    switch (mod)
                    {
                        case ContainerConfig container: activeColors.Add(container.requiredColorId); break;
                        case SameColorConfig sameColor: activeColors.Add(sameColor.requiredColorId); break;
                        case LockHolderConfig lockHolder: activeColors.Add(lockHolder.lockColorId); break;
                    }
                }
            }

            // Bảng lộ diện của camouflage nằm ngoài holder nhưng vẫn tham chiếu màu: bỏ sót thì Swap
            // Colors sẽ coi màu reveal là "chưa dùng" và ghi đè lên nó.
            foreach (var group in context.CamouflageGroups)
            {
                if (group == null) continue;
                activeColors.Add(group.camoColorId);

                if (group.reveals == null) continue;
                foreach (var reveal in group.reveals)
                {
                    if (reveal != null) activeColors.Add(reveal.colorId);
                }
            }
            return activeColors.ToList();
        }

        private List<int> GetUnusedColorIds()
        {
            var unused = new List<int>();
            if (context == null || context.ColorConfigDb == null) return unused;
            var activeColors = new HashSet<int>(GetActiveColorIds());
            foreach (var config in context.ColorConfigDb.Configs)
            {
                if (config != null && !activeColors.Contains(config.colorId))
                {
                    unused.Add(config.colorId);
                }
            }
            return unused;
        }

        private ValueDropdownList<int> ActiveColorsDropdown()
        {
            var list = new ValueDropdownList<int>();
            if (context == null || context.ColorConfigDb == null) return list;
            var active = GetActiveColorIds();
            foreach (int colorId in active)
            {
                list.Add($"Color {colorId}", colorId);
            }
            return list;
        }

        private ValueDropdownList<int> UnusedColorsDropdown()
        {
            var list = new ValueDropdownList<int>();
            if (context == null || context.ColorConfigDb == null) return list;
            var unused = GetUnusedColorIds();
            foreach (int colorId in unused)
            {
                list.Add($"Color {colorId}", colorId);
            }
            return list;
        }

        [TabGroup("tabs", "Movers")]
        [Button("Swap Colors"), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(CanSwap))]
        private void SwapColors()
        {
            if (context == null) return;

            Undo.RecordObject(context, "Swap Colors");

            int count = 0;
            foreach (var holder in context.Holders)
            {
                if (holder == null) continue;
                if (holder.movers != null)
                {
                    foreach (var mover in holder.movers)
                    {
                        if (mover == null) continue;
                        if (mover.colorId == sourceColorId)
                        {
                            mover.colorId = targetColorId;
                            count++;
                        }
                        foreach (var mod in mover.AllModifiers())
                        {
                            switch (mod)
                            {
                                case LockMoverConfig lockMover when lockMover.keyColorId == sourceColorId:
                                    lockMover.keyColorId = targetColorId;
                                    count++;
                                    break;
                            }
                        }
                    }
                }

                foreach (var mod in holder.AllModifiers())
                {
                    switch (mod)
                    {
                        case ContainerConfig container when container.requiredColorId == sourceColorId:
                            container.requiredColorId = targetColorId;
                            count++;
                            break;
                        case SameColorConfig sameColor when sameColor.requiredColorId == sourceColorId:
                            sameColor.requiredColorId = targetColorId;
                            count++;
                            break;
                        case LockHolderConfig lockHolder when lockHolder.lockColorId == sourceColorId:
                            lockHolder.lockColorId = targetColorId;
                            count++;
                            break;
                    }
                }
            }

            // Màu camo là KHOÁ tra cứu vào nhóm lộ diện, đổi màu ball mà không đổi khoá thì hàng đợi
            // không còn tìm thấy nhóm nào.
            foreach (var group in context.CamouflageGroups)
            {
                if (group == null) continue;

                if (group.camoColorId == sourceColorId)
                {
                    group.camoColorId = targetColorId;
                    count++;
                }

                if (group.reveals == null) continue;
                foreach (var reveal in group.reveals)
                {
                    if (reveal == null || reveal.colorId != sourceColorId) continue;
                    reveal.colorId = targetColorId;
                    count++;
                }
            }

            if (count > 0)
            {
                EditorUtility.SetDirty(context);
                _moverService.RefreshAll(context);
                Debug.Log($"[MapToolsWindow] Swapped Color {sourceColorId} to Color {targetColorId} on {count} objects.", context);
                
                Selection.objects = new UnityEngine.Object[0];

                var active = GetActiveColorIds();
                if (active.Count > 0 && !active.Contains(sourceColorId))
                {
                    sourceColorId = active[0];
                }
                var unused = GetUnusedColorIds();
                if (unused.Count > 0 && !unused.Contains(targetColorId))
                {
                    targetColorId = unused[0];
                }

                Repaint();
            }
            else
            {
                Debug.LogWarning("[MapToolsWindow] No objects found with the selected source color.");
            }
        }

        private bool CanSwap()
        {
            if (!HasContext) return false;
            var active = GetActiveColorIds();
            var unused = GetUnusedColorIds();
            return active.Contains(sourceColorId) && unused.Contains(targetColorId);
        }

        // ===================== Shared =====================

        private bool HasContext => context != null;
        private bool HasLight => HasContext && context.LightView != null;
        private bool CanReorderPath => HasContext && GetSelectedPath() != null;
        private bool CanDeleteHolder => HasContext && GetSelectedHolder() != null;
        private bool CanDeleteGlassConveyor => HasContext && GetSelectedGlassConveyor() != null;
        private bool CanEditMovers => HasContext && GetActiveHolder() != null;

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshContext();
            _modifierPreviewService.RefreshAll(context);
            _moverService.RefreshAll(context);
        }

        // The holder targeted by mover edits: the selected holder, or the holder owning a selected mover
        // (a mover preview is a child of its holder, so GetComponentInParent resolves both cases).
        private HolderView GetActiveHolder() => GetSelectedHolder();

        private void MovePath(int delta)
        {
            var path = GetSelectedPath();
            if (path == null) return;
            _pathService.MovePath(context, path, delta);
            Repaint();
        }

        private PathTrack GetSelectedPath()
        {
            if (!HasContext || Selection.activeGameObject == null) return null;
            var path = Selection.activeGameObject.GetComponentInParent<PathTrack>();
            return path != null && context.IndexOf(path) >= 0 ? path : null;
        }

        private HolderView GetSelectedHolder()
        {
            if (!HasContext || Selection.activeGameObject == null) return null;
            var holder = Selection.activeGameObject.GetComponentInParent<HolderView>();
            return holder != null && context.IndexOf(holder) >= 0 ? holder : null;
        }

        // Also matches when a Start/End handle is selected, since that is what the designer usually drags.
        private GlassConveyorView GetSelectedGlassConveyor()
        {
            if (!HasContext || Selection.activeGameObject == null) return null;
            var conveyor = Selection.activeGameObject.GetComponentInParent<GlassConveyorView>();
            return conveyor != null && context.IndexOf(conveyor) >= 0 ? conveyor : null;
        }

        // Resolve context + clean lists BETWEEN frames only (never during a draw, or IMGUI's
        // Layout/Repaint passes can disagree on control count).
        private void RefreshContext()
        {
            if (context == null)
            {
#if UNITY_2023_1_OR_NEWER
                context = FindFirstObjectByType<MapAuthoringContext>();
#else
                context = FindObjectOfType<MapAuthoringContext>();
#endif
            }
            if (context != null)
            {
                context.PruneNullPaths();
                context.PruneNullHolders();
                context.PruneNullGlassConveyors();

                var active = GetActiveColorIds();
                if (active.Count > 0 && !active.Contains(sourceColorId))
                {
                    sourceColorId = active[0];
                }
                var unused = GetUnusedColorIds();
                if (unused.Count > 0 && !unused.Contains(targetColorId))
                {
                    targetColorId = unused[0];
                }
            }
        }

        private void OnSelectionChange()
        {
            RefreshContext();
            Repaint();
        }

        public void ReacquireContext()
        {
            context = null;
            RefreshContext();
            _modifierPreviewService.RefreshAll(context);
            _moverService.RefreshAll(context);
            Repaint();
        }
    }
}
