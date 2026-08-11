using BallSort.GameData;
using BallSort.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool.Modifiers
{
    /// <summary>Mover color is hidden until near the top of the stack (no parameters).</summary>
    public sealed class HiddenConfig : MoverModifierConfig
    {
        public override MechanicType Type => MechanicType.Hidden;
        public override string ToMechanicData() => string.Empty;
        public override void FromMechanicData(string data) { }

        public override int PreviewMaskLayer => MaskLayers.Hidden;

        // Mirrors runtime HiddenMoverView: hide the mover's own display and cover it with the HiddenView.
        // The host is a freshly regenerated mover preview (destroyed on refresh), so disabling its renderer
        // needs no restore. The real color underneath is shown by a gizmo (see MapHiddenGizmoDrawer).
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var mover = host.GetComponent<MoverView>();
            var renderer = mover != null && mover.Display != null ? mover.Display.DisplayRenderer : null;
            if (renderer != null) renderer.enabled = false;

            return SpawnView("Mechanics/HiddenView", host);
        }


        public override GameObject CreateInnerPreview(Transform host, ColorConfigDb colors)
            => SpawnView("Mechanics/HiddenView", host);
    }

    /// <summary>Mover is frozen as part of a group; melts after enough holder completions.</summary>
    public sealed class FrozenConfig : MoverModifierConfig
    {
        [Tooltip("Frozen group id — movers sharing a group melt together.")]
        public int groupId;

        [Tooltip("Holder completions remaining before this group melts.")]
        [MinValue(0)] public int remaining = 1;

        public override MechanicType Type => MechanicType.Frozen;

        // Inner format is Newtonsoft JSON at runtime; FrozenMetaData is plain-field [Serializable],
        // so JsonUtility produces the same shape and round-trips through both serializers.
        public override string ToMechanicData() =>
            JsonUtility.ToJson(new FrozenMetaData { groupId = groupId, remaining = remaining });

        public override void FromMechanicData(string data)
        {
            if (string.IsNullOrEmpty(data)) return;
            var meta = JsonUtility.FromJson<FrozenMetaData>(data);
            if (meta == null) return;
            groupId = meta.groupId;
            remaining = meta.remaining;
        }

        // Frozen is grouped: movers sharing a groupId are covered by ONE frozen view. That requires a
        // map-wide pass, so it is handled by the mover preview service, not per mover here.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var   go = SpawnView("Mechanics/Ice", host);
            return go;
        }
    }

    /// <summary>Mover is a key; flies to unlock the matching-color lock holder when released.</summary>
    public sealed class LockMoverConfig : MoverModifierConfig
    {
        [Tooltip("Color of the lock this key opens. -1 = none.")]
        public int keyColorId = -1;

        public override MechanicType Type => MechanicType.Locked;
        public override string ToMechanicData() => keyColorId.ToString();
        public override void FromMechanicData(string data)
        {
            if (!int.TryParse(data, out keyColorId)) keyColorId = -1;
        }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            var go = SpawnView("Mechanics/Key", host);
            go.transform.localPosition = new Vector3(0, 0, -0.7f);
            if (go != null && HasColor(colors, keyColorId))
                SetUpPreservingScale(go, () => go.GetComponent<KeyView>()?.SetUp(keyColorId));
            return go;
        }
    }

    public sealed class ScrewMoverConfig : MoverModifierConfig
    {
        public override MechanicType Type => MechanicType.Screw;
        public override string ToMechanicData() => string.Empty;
        public override void FromMechanicData(string data) { }

        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
            => SpawnView("Mechanics/ScrewView", host);
    }

    /// <summary>Ball thường được ngụy trang bằng một màu giả; lột khi một park đầy camo ball cùng màu giả.</summary>
    public sealed class CamouflageConfig : MoverModifierConfig
    {
        [Tooltip("Màu ngụy trang hiển thị bên ngoài. Màu thật là colorId của mover. -1 = không ngụy trang.")]
        public int camoColorId = -1;

        [Tooltip("Park đầy camo ball cùng màu giả có tính là một lần hoàn thành park không (mở khoá GlassRoom, tan băng Frozen...).")]
        public bool countsAsCompletion;

        public override MechanicType Type => MechanicType.Camouflage;

        // camoColorId = -1 là camo hỏng: runtime coi như không có lớp che, preview cũng vậy.
        public override int PreviewMaskLayer => camoColorId >= 0 ? MaskLayers.Camouflage : -1;

        public override string ToMechanicData() =>
            JsonUtility.ToJson(new CamouflageMetaData
            {
                camoColorId = camoColorId,
                countsAsCompletion = countsAsCompletion
            });

        public override void FromMechanicData(string data)
        {
            if (string.IsNullOrEmpty(data)) return;
            var meta = JsonUtility.FromJson<CamouflageMetaData>(data);
            if (meta == null) return;
            camoColorId = meta.camoColorId;
            countsAsCompletion = meta.countsAsCompletion;
        }


        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            if (colors == null || !HasColor(colors, camoColorId)) return null;

            var mover = host.GetComponent<MoverView>();
            var renderer = mover != null && mover.Display != null ? mover.Display.DisplayRenderer : null;
            if (renderer == null) return null;

            var material = colors.GetCamouflageMaterial(camoColorId);
            if (material == null) material = colors.GetMainMaterial(camoColorId);
            if (material != null) renderer.sharedMaterial = material;

            // Prefab vỏ ngụy trang là tuỳ chọn: chưa có art thì SpawnView trả null và preview chỉ đổi material.
            var go = SpawnView("Mechanics/CamouflageView", host);
            if (go != null)
                SetUpPreservingScale(go, () => go.GetComponent<CamouflageView>()?.SetUp(camoColorId, colors));
            return go;
        }
    }

    public sealed class StarMoverConfig : MoverModifierConfig
    {
        public override MechanicType Type => MechanicType.Star;
        public override string ToMechanicData() => string.Empty;
        public override void FromMechanicData(string data) { }

        // No spawned visual: Star repaints the mover with the per-color star material. The host is a freshly
        // regenerated mover preview whose renderer already holds the main material, so the source color is
        // recovered by matching it back to a ColorConfig.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            if (colors == null) return null;
            var mover = host.GetComponent<MoverView>();
            var renderer = mover != null && mover.Display != null ? mover.Display.DisplayRenderer : null;
            if (renderer == null) return null;

            foreach (var config in colors.Configs)
            {
                if (config.mainMaterial != renderer.sharedMaterial) continue;
                if (config.starMaterial != null) renderer.sharedMaterial = config.starMaterial;
                break;
            }
            return null;
        }
    }
}
