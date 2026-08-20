using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool.Modifiers
{
    /// <summary>Holder is locked until another holder completes the required color.</summary>
    public sealed class ContainerConfig : HolderModifierConfig
    {
        [Tooltip("Color the linked holder must complete before this one unlocks.")]
        public int requiredColorId;

        public override MechanicType Type => MechanicType.Container;
        public override string ToMechanicData() => requiredColorId.ToString();
        public override void FromMechanicData(string data) => int.TryParse(data, out requiredColorId);

        public override float MoverPreviewScale => 0.4f;

        // The container view covers the holder, hiding the movers inside. Lay tiny mover markers on the roof
        // (local z = -1, toward the camera) in a compact grid so the contents stay visible/editable.
        public override List<Vector3> MoverPreviewLayout(HolderView holder, int moverCount)
        {
            var positions = new List<Vector3>();
            if (moverCount <= 0) return positions;

            const float z = -1f;
            const float spacing = 0.8f;
            int width = Mathf.Max(1, HolderSize.x);
            int rows = Mathf.CeilToInt(moverCount / (float)width);
            float xStart = -(width - 1) * spacing * 0.5f;
            float yStart = (rows - 1) * spacing * 0.5f - 2.5f;

            for (int i = 0; i < moverCount; i++)
            {
                int row = i / width;
                int col = i % width;
                positions.Add(new Vector3(xStart + col * spacing, yStart - row * spacing, z));
            }

            return positions;
        }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/ContainerView", host);
            if (go != null && HasColor(colors, requiredColorId))
                go.GetComponent<ContainerView>()?.SetUp(requiredColorId);
            return go;
        }
    }

    /// <summary>Holder is locked until N other holders complete.</summary>
    public sealed class GlassRoomConfig : HolderModifierConfig
    {
        [Tooltip("Number of other holder completions required before this unlocks.")] [MinValue(0)]
        public int requiredCompletions = 1;

        public override MechanicType Type => MechanicType.GlassRoom;
        public override string ToMechanicData() => requiredCompletions.ToString();
        public override void FromMechanicData(string data) => int.TryParse(data, out requiredCompletions);

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/GlassRoomView", host);
            if (go != null) go.GetComponent<GlassRoomView>()?.SetUp(requiredCompletions);
            return go;
        }
    }

    public sealed class GarageConfig : HolderModifierConfig
    {
        [Tooltip("Number of other holder completions required before this unlocks.")] [MinValue(0)]
        public int requiredCompletions = 1;

        public override MechanicType Type => MechanicType.Garage;
        public override string ToMechanicData() => requiredCompletions.ToString();
        public override void FromMechanicData(string data) => int.TryParse(data, out requiredCompletions);

        public override float MoverPreviewScale => 0.4f;

        // The garage view covers the holder, hiding the movers inside. Lay tiny mover markers on the roof
        // (local z = -1, toward the camera) in a compact grid so the contents stay visible/editable.
        public override List<Vector3> MoverPreviewLayout(HolderView holder, int moverCount)
        {
            var positions = new List<Vector3>();
            if (moverCount <= 0) return positions;

            const float z = -1f;
            const float spacing = 0.8f;
            int width = Mathf.Max(1, HolderSize.x);
            int rows = Mathf.CeilToInt(moverCount / (float)width);
            float xStart = -(width - 1) * spacing * 0.5f;
            float yStart = (rows - 1) * spacing * 0.5f - 2.5f;

            for (int i = 0; i < moverCount; i++)
            {
                int row = i / width;
                int col = i % width;
                positions.Add(new Vector3(xStart + col * spacing, yStart - row * spacing, z));
            }

            return positions;
        }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/GarageView", host);
            if (go != null) go.GetComponent<GarageView>()?.SetUp(requiredCompletions);
            return go;
        }
    }

    /// <summary>Holder accepts only one specific color.</summary>
    public sealed class SameColorConfig : HolderModifierConfig
    {
        [Tooltip("The only color this holder accepts.")]
        public int requiredColorId;

        public override MechanicType Type => MechanicType.SameColor;
        public override string ToMechanicData() => requiredColorId.ToString();
        public override void FromMechanicData(string data) => int.TryParse(data, out requiredColorId);

        // Mirrors SameColorViewHolderModifier: no spawned view, just swaps BoxOut/BoxIn to the required
        // color's out/in materials. ModifierPreviewService restores them when the modifier is cleared.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            if (host == null || !HasColor(colors, requiredColorId)) return null;
            host.GetComponent<HolderView>()?.OverrideMaterials(
                colors.GetSameColorOutMaterial(requiredColorId),
                colors.GetSameColorOutMaterial(requiredColorId));
            return null;
        }
    }

    /// <summary>Queue-like holder: shows two movers, the rest queue in an unlimited backlog (no parameters).</summary>
    public sealed class TunnelConfig : HolderModifierConfig
    {
        public override MechanicType Type => MechanicType.Tunnel;
        public override string ToMechanicData() => string.Empty;

        public override void FromMechanicData(string data)
        {
        }

        public override int MoverCapacity(int defaultSlotCount) => -1;

        // Lay every queued mover out as a grid (width movers per row), rows growing opposite the holder's up
        // so all stay visible/editable. Positions are holder-local, so local +X is transform.right and local
        // -Y is the reverse of transform.up; movers keep identity local rotation, inheriting the tunnel's
        // rotation. Authoring-only; the runtime mechanic is untouched.
        public override List<Vector3> MoverPreviewLayout(HolderView holder, int moverCount)
        {
            var positions = new List<Vector3>();
            if (holder == null || moverCount <= 0) return positions;

            int width = Mathf.Max(1, HolderSize.x);
            int slots = holder.SlotCount;

            Vector3 basePos = slots > 0
                ? holder.transform.InverseTransformPoint(holder.GetSlot(0).position)
                : Vector3.zero;
            float colSpacing = slots > 1
                ? (holder.transform.InverseTransformPoint(holder.GetSlot(1).position) - basePos).magnitude
                : 1f;
            float rowSpacing = slots > width
                ? (holder.transform.InverseTransformPoint(holder.GetSlot(width).position) - basePos).magnitude
                : colSpacing;

            for (int i = 0; i < moverCount; i++)
            {
                int row = i / width;
                int col = i % width;
                positions.Add(basePos + Vector3.right * (colSpacing * col) + Vector3.down * (rowSpacing * row));
            }

            return positions;
        }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/Tunnel", host);
            HideHolderRenderers(host);

            var tunnelInstance = go.transform.GetChild(2);
            tunnelInstance.transform.position = new Vector3(tunnelInstance.transform.position.x,
                tunnelInstance.transform.position.y, 2);

            var tunnelText = go.transform.GetChild(3);
            tunnelText.gameObject.SetActive(false);

            return go;
        }
    }

    /// <summary>Holder is a lock; opened by releasing the matching-color key mover.</summary>
    public sealed class LockHolderConfig : HolderModifierConfig
    {
        [Tooltip("Color of the key that unlocks this holder. -1 = none.")]
        public int lockColorId = -1;

        public override MechanicType Type => MechanicType.Locked;
        public override string ToMechanicData() => lockColorId.ToString();

        public override void FromMechanicData(string data)
        {
            if (!int.TryParse(data, out lockColorId)) lockColorId = -1;
        }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/Lock", host);
            if (go != null && HasColor(colors, lockColorId))
                SetUpPreservingScale(go, () => go.GetComponent<LockView>()?.SetUp(lockColorId, false));

            var boxLid = go.transform.GetChild(1).GetChild(0);
            boxLid.gameObject.SetActive(false);

            return go;
        }
    }

    public sealed class StarHolderConfig : HolderModifierConfig
    {
        private static int _starSlotCount = -1;

        public override MechanicType Type => MechanicType.Star;
        public override string ToMechanicData() => string.Empty;

        public override void FromMechanicData(string data)
        {
        }

        public override Vector2Int HolderSize => new Vector2Int(2, 6);

        // Star always holds the star view's slot count (12), regardless of the host prefab. Read from the
        // prefab so it stays correct if the star view's slots change.
        public override int MoverCapacity(int defaultSlotCount)
        {
            if (_starSlotCount < 0)
            {
                var prefab = Resources.Load<GameObject>("Mechanics/Star");
                var view = prefab != null ? prefab.GetComponent<StarView>() : null;
                _starSlotCount = view != null && view.Slots != null ? view.Slots.Count : defaultSlotCount;
            }

            return _starSlotCount;
        }

        // Mirrors StarViewHolderModifier: the star holds 12 movers, so the star view's slots replace the
        // holder's prefab slots and the holder's own renderers are hidden (only the star shows). The generic
        // restore in ModifierPreviewService reverts both when the modifier is cleared.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/Star", host);
            var holder = host.GetComponent<HolderView>();
            var starView = go != null ? go.GetComponent<StarView>() : null;
            if (holder == null || starView == null || starView.Slots == null || starView.Slots.Count == 0)
                return go;

            holder.OverrideSlots(starView.Slots);
            if (starView.BoxCollider2D != null)
            {
                holder.OverrideHitBoxSize(starView.BoxCollider2D.size, starView.BoxCollider2D.offset);
            }
            HideHolderRenderers(host);
            return go;
        }
    }
}