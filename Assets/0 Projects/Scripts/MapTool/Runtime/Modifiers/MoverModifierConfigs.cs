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

    /// <summary>
    /// Đánh dấu ball là camo ball. Không có tham số: ball chơi như một ball thường mang đúng colorId của
    /// nó (đó chính là màu ngụy trang), còn màu thật và mechanic sau khi lột nằm ở bảng lộ diện cấp level
    /// (<see cref="CamouflageGroupEntry"/> → <c>LevelData.camouflageData</c>), soạn bằng cửa sổ
    /// Camouflage Data.
    /// </summary>
    public sealed class CamouflageConfig : MoverModifierConfig
    {
        public override MechanicType Type => MechanicType.Camouflage;

        public override string ToMechanicData() => string.Empty;
        public override void FromMechanicData(string data) { }

        // Không còn là lớp che: trước khi lột, ball hiển thị đúng màu của chính nó.
        public override int PreviewMaskLayer => -1;

        // Sơn bằng material ngụy trang CÙNG MÀU (có hoạ tiết) thay vì main material, để designer phân
        // biệt được camo ball với ball thường cùng màu — đúng như người chơi thấy lúc chạy.
        public override GameObject CreatePreview(Transform host, ColorConfigDb colors)
        {
            if (colors == null) return null;

            var mover = host.GetComponent<MoverView>();
            var renderer = mover != null && mover.Display != null ? mover.Display.DisplayRenderer : null;
            if (renderer == null) return null;

            int colorId = ResolveColorId(colors, renderer);
            if (colorId < 0) return null;

            var material = colors.GetCamouflageMaterial(colorId);
            if (material != null) renderer.sharedMaterial = material;

            // Prefab vỏ ngụy trang là tuỳ chọn: chưa có art thì SpawnView trả null và preview chỉ đổi material.
            var go = SpawnView("Mechanics/CamouflageView", host);
            if (go != null)
                SetUpPreservingScale(go, () => go.GetComponent<CamouflageView>()?.SetUp(colorId, colors));
            return go;
        }

        // Config không giữ colorId (nó thuộc về MoverEntry), và host là preview vừa được sinh lại nên
        // renderer đang mang main material của đúng màu đó — dò ngược ra colorId từ material.
        private static int ResolveColorId(ColorConfigDb colors, Renderer renderer)
        {
            foreach (var config in colors.Configs)
            {
                if (config.mainMaterial == renderer.sharedMaterial) return config.colorId;
            }
            return -1;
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
