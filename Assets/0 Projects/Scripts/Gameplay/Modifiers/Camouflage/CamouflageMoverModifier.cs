using System;
using Newtonsoft.Json;

namespace BallSort.Gameplay
{
    [Serializable]
    public class CamouflageMetaData
    {
        // Màu giả hiển thị bên ngoài. Màu thật nằm ở MoverData.colorId.
        public int camoColorId = -1;

        // Park đầy camo ball cùng màu giả có được tính là một lần hoàn thành park không.
        public bool countsAsCompletion;
    }

    /// <summary>
    /// Ball thường khoác lớp ngụy trang: hiển thị màu giả cho tới khi một park được lấp đầy bằng
    /// camo ball cùng màu giả, lúc đó lớp ngụy trang bị lột và lộ màu thật.
    /// </summary>
    public class CamouflageMoverModifier : IMoverModifier, IColorMaskMoverModifier
    {
        private Mover _mover;

        public bool IsCamouflaged { get; private set; } = true;

        // Khởi tạo -1: metaData rỗng/hỏng thì ModifyColorId phải trả về màu thật, chứ không phải màu 0.
        public int CamoColorId { get; } = -1;
        public bool CountsAsCompletion { get; }

        public CamouflageMoverModifier(string metaData)
        {
            var data = Parse(metaData);
            if (data == null) return;

            CamoColorId = data.camoColorId;
            CountsAsCompletion = data.countsAsCompletion;
        }

        public void Initialize(Mover mover)
        {
            _mover = mover;
        }

        // Camouflage là lớp ngoài cùng: bọc ngoài cả Hidden.
        public int MaskLayer => MaskLayers.Camouflage;
        public bool IsMaskActive => IsCamouflaged && CamoColorId != -1;
        public int MaskedColorId => CamoColorId;

        // Không có lớp nào bọc ngoài Camouflage nên không cần làm gì.
        public void OnOuterMaskRemoved() { }

        public bool ModifyCanClick(bool currentCanClick) => currentCanClick;

        // Màu giả được cấp qua MaskedColorId; Mover.ColorId tự chọn lớp ngoài cùng.
        public int ModifyColorId(int currentColorId) => currentColorId;

        // Shuffle tương tác bình thường.
        public bool ModifyCanShuffle(bool canShuffle) => canShuffle;

        public void Peel()
        {
            if (!IsCamouflaged) return;

            IsCamouflaged = false;
            _mover?.NotifyStateChanged();
        }

        public void Dispose()
        {
            _mover = null;
        }

        public static bool IsCamouflagedMover(Mover mover)
        {
            if (mover == null) return false;

            foreach (var mod in mover.Modifiers)
            {
                if (mod is CamouflageMoverModifier { IsCamouflaged: true }) return true;
            }
            return false;
        }

        private static CamouflageMetaData Parse(string metaData)
        {
            if (string.IsNullOrWhiteSpace(metaData)) return null;

            try
            {
                return JsonConvert.DeserializeObject<CamouflageMetaData>(metaData);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"[CamouflageMoverModifier] Failed to parse metaData '{metaData}': {ex}");
                return null;
            }
        }
    }
}
