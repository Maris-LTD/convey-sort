using Sirenix.OdinInspector;
using UnityEngine;
using VcGame.GameData;
using VcGame.Gameplay;

namespace VcGame.MapTool.Modifiers
{
    /// <summary>Holder is locked until another holder completes the required color.</summary>
    public sealed class ContainerConfig : HolderModifierConfig
    {
        [Tooltip("Color the linked holder must complete before this one unlocks.")]
        public int requiredColorId;

        public override MechanicType Type => MechanicType.Container;
        public override string ToMechanicData() => requiredColorId.ToString();
        public override void FromMechanicData(string data) => int.TryParse(data, out requiredColorId);

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/ContainerView", host);
            if (go != null && HasColor(colors, requiredColorId)) go.GetComponent<ContainerView>()?.SetUp(requiredColorId);
            return go;
        }
    }

    /// <summary>Holder is locked until N other holders complete.</summary>
    public sealed class GlassRoomConfig : HolderModifierConfig
    {
        [Tooltip("Number of other holder completions required before this unlocks.")]
        [MinValue(0)] public int requiredCompletions = 1;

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

    /// <summary>Holder accepts only one specific color.</summary>
    public sealed class SameColorConfig : HolderModifierConfig
    {
        [Tooltip("The only color this holder accepts.")]
        public int requiredColorId;

        public override MechanicType Type => MechanicType.SameColor;
        public override string ToMechanicData() => requiredColorId.ToString();
        public override void FromMechanicData(string data) => int.TryParse(data, out requiredColorId);
    }

    /// <summary>Queue-like holder (no parameters).</summary>
    public sealed class TunnelConfig : HolderModifierConfig
    {
        public override MechanicType Type => MechanicType.Tunnel;
        public override string ToMechanicData() => string.Empty;
        public override void FromMechanicData(string data) { }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
            => SpawnView("Mechanics/Tunnel", host);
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
                SetUpPreservingScale(go, () => go.GetComponent<LockView>()?.SetUp(lockColorId));
            return go;
        }
    }
}
