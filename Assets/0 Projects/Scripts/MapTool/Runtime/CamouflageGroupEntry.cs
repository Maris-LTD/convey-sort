using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Authoring data cho một màu ngụy trang, khoá bằng chính màu đó. Mỗi màu camo trong level là độc
    /// nhất nên <see cref="camoColorId"/> đủ để tra cứu, và <see cref="reveals"/> là thứ tự CỐ ĐỊNH của
    /// các ball sau khi lộ. Đối ứng của <see cref="BallSort.GameData.CamouflageData"/> khi export.
    ///
    /// Camo ball cùng màu không phân biệt được với nhau, nên tuy entry được cấp lúc holder hoàn thành,
    /// tập kết quả của cả level vẫn cố định bất kể người chơi gộp ball theo cách nào.
    /// </summary>
    [Serializable]
    public class CamouflageGroupEntry
    {
        [Tooltip("Màu camo — cũng chính là colorId của các camo ball mang màu này trên map.")]
        public int camoColorId;

        [Tooltip("Lần hoàn thành giả có tính là một lần hoàn thành holder không (Frozen tan băng, GlassRoom mở khoá...).")]
        public bool countsAsCompletion;

        [Tooltip("Thứ tự cố định của các ball sau khi lộ. Số entry phải bằng số camo ball màu này trên map.")]
        public List<BallRevealEntry> reveals = new();

        public CamouflageGroupEntry() { }

        public CamouflageGroupEntry(int camoColorId)
        {
            this.camoColorId = camoColorId;
        }
    }

    /// <summary>Một ô trong hàng đợi lộ diện: màu thật và mechanic mà ball sẽ mang sau khi lột.</summary>
    [Serializable]
    public class BallRevealEntry
    {
        public int colorId;

        [Tooltip("Chỉ ba giá trị không tham số này biểu diễn được trong bảng reveal.")]
        [ValueDropdown(nameof(AllowedMechanics))]
        public MechanicType mechanicType = MechanicType.None;

        public BallRevealEntry() { }

        public BallRevealEntry(int colorId, MechanicType mechanicType = MechanicType.None)
        {
            this.colorId = colorId;
            this.mechanicType = mechanicType;
        }

        public static readonly MechanicType[] Allowed =
        {
            MechanicType.None, MechanicType.Hidden, MechanicType.Star
        };

        private static readonly ValueDropdownList<MechanicType> AllowedMechanics = new()
        {
            { "Ball thường", MechanicType.None },
            { "Hidden", MechanicType.Hidden },
            { "Star", MechanicType.Star },
        };
    }
}
