using System;
using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.Gameplay.Board;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// The in-scene "map document": the single source of truth every map-tool window reads/writes.
    /// This component is intentionally a passive state holder — it only owns data and pure list
    /// operations. All scene mutation (instantiate, Undo, selection) lives in the editor services
    /// so this class keeps a single responsibility and stays free of UnityEditor dependencies.
    /// </summary>
    [DisallowMultipleComponent]
    public class MapAuthoringContext : SerializedMonoBehaviour
    {
        [Title("Prefabs")]
        [Tooltip("Runtime PathTrack prefab reused as the authoring object so the scene shows the real in-game shape.")]
        [SerializeField, Required, AssetsOnly]
        private PathTrack pathTrackPrefab;

        [Tooltip("Runtime Holder prefab reused as the authoring object.")]
        [SerializeField, Required, AssetsOnly]
        private HolderView holderPrefab;

        [Tooltip("Runtime ContinueHolder prefab used for holders marked Is Continue.")]
        [SerializeField, Required, AssetsOnly]
        private HolderView continueHolderPrefab;

        [Tooltip("Runtime MoverView prefab spawned as a colored preview inside holder slots.")]
        [SerializeField, Required, AssetsOnly]
        private MoverView moverViewPrefab;

        [Tooltip("Color database mapping colorId -> color/material for mover previews and color pickers.")]
        [SerializeField, Required, AssetsOnly]
        private ColorConfigDb colorConfigDb;

        [Tooltip("Runtime LightView prefab spawned once as the light marker.")]
        [SerializeField, Required, AssetsOnly]
        private LightView lightViewPrefab;

        [Tooltip("Runtime GlassConveyor prefab reused as the authoring object so the scene shows the real tunnel.")]
        [SerializeField, AssetsOnly]
        private GlassConveyorView glassConveyorPrefab;

        [Title("Map Size")]
        [Tooltip("Full play-area width (world units). Camera fits this size; the bounds are centered on this object.")]
        [SerializeField, MinValue(0f)]
        private float width = 8f;

        [Tooltip("Full play-area height (world units).")]
        [SerializeField, MinValue(0f)]
        private float height = 12f;

        [Title("Light")]
        [Tooltip("Total slots/lights on the conveyor (LevelData.lightData.number) — the max movers on the splines.")]
        [SerializeField, MinValue(0)]
        private int lightNumber = 8;

        [Tooltip("Extra slots spawned from the start without claiming initial capacity (LevelData.lightData.extraNumber).")]
        [SerializeField, MinValue(0)]
        private int extraNumber = 0;

        [SerializeField, HideInInspector]
        private LightView lightView; // the single spawned light instance (position = its transform)

        [Title("Movement")]
        [Tooltip("Tốc độ chạy trên băng chuyền (LevelData.speedMoving). Vào game sẽ ghi đè MoverMovementData.movingPointVelocity.")]
        [SerializeField, MinValue(0f)]
        private float speedMoving = 8f;

        [Tooltip("Out of holder duration mục tiêu của level (LevelData.defaultOutOfDuration) — gốc để tính khoảng số ball hợp lệ.")]
        [SerializeField, MinValue(0f)]
        private float defaultOutOfDuration = 0.125f;

        [Title("Flow")]
        [Tooltip("Direction sheep flow along the ordered tracks. 1 = forward, -1 = backward. Drives gizmo arrows + export moveDir.")]
        [SerializeField, ValueDropdown(nameof(MoveDirOptions))]
        private int moveDir = 1;

        [Title("Level")]
        [Tooltip("Difficulty tag (LevelData.levelType). Drives the play-button style in the home screen.")]
        [SerializeField]
        private LevelType levelType = LevelType.Normal;

        [Title("Paths (order = track flow order)")]
        [Tooltip("Ordered list of tracks. The index is the trackId; sheep flow track0 -> track1 -> ...")]
        [SerializeField, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false), LabelText("Tracks")]
        private List<PathTrack> paths = new();

        // Odin-serialized (not Unity) so the polymorphic per-holder / per-mover modifier configs survive.
        [Title("Holders")]
        [OdinSerialize, NonSerialized, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false)]
        private List<HolderEntry> holders = new();

        // Cấp level, không gắn với holder nào: bảng lộ diện của từng màu ngụy trang.
        // Odin-serialized cho đồng bộ với holders (cùng một blob serializationData).
        [Title("Camouflage")]
        [OdinSerialize, NonSerialized, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false)]
        private List<CamouflageGroupEntry> camouflageGroups = new();

        // Cấp level, gắn với path chứ không gắn với holder nào: mái kính chắn một đoạn Road.
        [Title("Glass Conveyors")]
        [OdinSerialize, NonSerialized, ListDrawerSettings(IsReadOnly = true, ShowFoldout = false)]
        private List<GlassConveyorEntry> glassConveyors = new();

        private static readonly ValueDropdownList<int> MoveDirOptions = new()
        {
            { "Forward (1)", 1 },
            { "Backward (-1)", -1 },
        };

        public PathTrack PathTrackPrefab => pathTrackPrefab;

        public HolderView HolderPrefab => holderPrefab;

        public HolderView ContinueHolderPrefab => continueHolderPrefab;

        public MoverView MoverViewPrefab => moverViewPrefab;

        public ColorConfigDb ColorConfigDb => colorConfigDb;

        public LightView LightViewPrefab => lightViewPrefab;

        public GlassConveyorView GlassConveyorPrefab => glassConveyorPrefab;

        public LightView LightView => lightView;

        public int LightNumber => lightNumber;

        public void SetLightNumber(int value) => lightNumber = Mathf.Max(0, value);

        public int ExtraNumber => extraNumber;

        public void SetExtraNumber(int value) => extraNumber = Mathf.Max(0, value);

        public int TotalSlots => lightNumber + extraNumber;

        public void SetLightView(LightView value) => lightView = value;

        public Transform Root => transform;

        public float SpeedMoving => speedMoving;

        public void SetSpeedMoving(float value) => speedMoving = Mathf.Max(0f, value);

        public float DefaultOutOfDuration => defaultOutOfDuration;

        public void SetDefaultOutOfDuration(float value) => defaultOutOfDuration = Mathf.Max(0f, value);

        public int MoveDir => moveDir;

        public void SetMoveDir(int value) => moveDir = value >= 0 ? 1 : -1;

        public LevelType LevelType => levelType;

        public void SetLevelType(LevelType value) => levelType = value;

        public float Width => width;

        public float Height => height;

        /// <summary>Full play-area size (width, height). Bounds are centered on this object.</summary>
        public Vector2 MapSize => new(width, height);

        public void SetSize(float newWidth, float newHeight)
        {
            width = Mathf.Max(0f, newWidth);
            height = Mathf.Max(0f, newHeight);
        }

        // ----- Paths -----

        public IReadOnlyList<PathTrack> Paths => paths;

        public int PathCount => paths.Count;

        public int IndexOf(PathTrack path) => paths.IndexOf(path);

        /// <summary>Registers a path at the given index (appends when index is out of range).</summary>
        public void RegisterPath(PathTrack path, int index = -1)
        {
            if (path == null || paths.Contains(path)) return;

            if (index < 0 || index >= paths.Count)
            {
                paths.Add(path);
            }
            else
            {
                paths.Insert(index, path);
            }
        }

        /// <summary>
        /// Removes a path and repairs holder links so trackIds stay consistent with the new indices:
        /// holders pointing at the removed track become unassigned (-1); higher links shift down by one.
        /// </summary>
        public void UnregisterPath(PathTrack path)
        {
            if (path == null) return;

            int removed = paths.IndexOf(path);
            if (removed < 0) return;

            paths.RemoveAt(removed);

            foreach (var holder in holders)
            {
                if (holder == null) continue;
                if (holder.linkedTrack == removed) holder.linkedTrack = -1;
                else if (holder.linkedTrack > removed) holder.linkedTrack--;
            }
        }

        /// <summary>Moves a path to a new index, clamping into range. Returns the resulting index.</summary>
        public int MovePath(PathTrack path, int newIndex)
        {
            int current = paths.IndexOf(path);
            if (current < 0) return -1;

            newIndex = Mathf.Clamp(newIndex, 0, paths.Count - 1);
            if (newIndex == current) return current;

            paths.RemoveAt(current);
            paths.Insert(newIndex, path);
            RemapLinksAfterMove(current, newIndex);
            return newIndex;
        }

        // linkedTrack stores a path index, so reordering must follow the moved track and shift the indices
        // that slid over to fill/make room — otherwise holders silently point at a different track.
        private void RemapLinksAfterMove(int oldIndex, int newIndex)
        {
            foreach (var holder in holders)
            {
                if (holder == null) continue;
                int link = holder.linkedTrack;
                if (link < 0) continue;

                if (link == oldIndex) holder.linkedTrack = newIndex;
                else if (oldIndex < newIndex && link > oldIndex && link <= newIndex) holder.linkedTrack = link - 1;
                else if (newIndex < oldIndex && link >= newIndex && link < oldIndex) holder.linkedTrack = link + 1;
            }
        }

        /// <summary>Drops destroyed/null entries that can appear after manual deletion in the hierarchy.</summary>
        public bool PruneNullPaths()
        {
            int before = paths.Count;
            paths.RemoveAll(p => p == null);
            return paths.Count != before;
        }

        // ----- Holders -----

        public IReadOnlyList<HolderEntry> Holders => holders;

        public int HolderCount => holders.Count;

        public HolderEntry GetHolderEntry(HolderView view)
        {
            if (view == null) return null;
            foreach (var entry in holders)
            {
                if (entry != null && entry.view == view) return entry;
            }
            return null;
        }

        public int IndexOf(HolderView view)
        {
            for (int i = 0; i < holders.Count; i++)
            {
                if (holders[i] != null && holders[i].view == view) return i;
            }
            return -1;
        }

        public void RegisterHolder(HolderEntry entry)
        {
            if (entry?.view == null || GetHolderEntry(entry.view) != null) return;
            holders.Add(entry);
        }

        public void UnregisterHolder(HolderView view)
        {
            holders.RemoveAll(e => e == null || e.view == view);
        }

        /// <summary>Drops entries whose holder GameObject was destroyed in the hierarchy.</summary>
        public bool PruneNullHolders()
        {
            int before = holders.Count;
            holders.RemoveAll(e => e == null || e.view == null);
            return holders.Count != before;
        }

        // ----- Camouflage -----

        public IReadOnlyList<CamouflageGroupEntry> CamouflageGroups => camouflageGroups;

        public CamouflageGroupEntry GetCamouflageGroup(int camoColorId)
        {
            foreach (var group in camouflageGroups)
            {
                if (group != null && group.camoColorId == camoColorId) return group;
            }
            return null;
        }

        /// <summary>Adds a group, ignoring a colorId that already has one (one group per camo color).</summary>
        public void RegisterCamouflageGroup(CamouflageGroupEntry entry)
        {
            if (entry == null || GetCamouflageGroup(entry.camoColorId) != null) return;
            camouflageGroups.Add(entry);
        }

        public void UnregisterCamouflageGroup(int camoColorId)
        {
            camouflageGroups.RemoveAll(g => g == null || g.camoColorId == camoColorId);
        }

        public void ClearCamouflageGroups() => camouflageGroups.Clear();

        // ----- Glass Conveyors -----

        public IReadOnlyList<GlassConveyorEntry> GlassConveyors => glassConveyors;

        public int GlassConveyorCount => glassConveyors.Count;

        public GlassConveyorEntry GetGlassConveyorEntry(GlassConveyorView view)
        {
            if (view == null) return null;
            foreach (var entry in glassConveyors)
            {
                if (entry != null && entry.view == view) return entry;
            }
            return null;
        }

        public int IndexOf(GlassConveyorView view)
        {
            for (int i = 0; i < glassConveyors.Count; i++)
            {
                if (glassConveyors[i] != null && glassConveyors[i].view == view) return i;
            }
            return -1;
        }

        public void RegisterGlassConveyor(GlassConveyorEntry entry)
        {
            if (entry?.view == null || GetGlassConveyorEntry(entry.view) != null) return;
            glassConveyors.Add(entry);
        }

        public void UnregisterGlassConveyor(GlassConveyorView view)
        {
            glassConveyors.RemoveAll(e => e == null || e.view == view);
        }

        /// <summary>Drops entries whose tunnel GameObject was destroyed in the hierarchy.</summary>
        public bool PruneNullGlassConveyors()
        {
            int before = glassConveyors.Count;
            glassConveyors.RemoveAll(e => e == null || e.view == null);
            return glassConveyors.Count != before;
        }
    }
}
