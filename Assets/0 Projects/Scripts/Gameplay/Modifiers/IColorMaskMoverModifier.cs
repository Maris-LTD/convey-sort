namespace BallSort.Gameplay
{
    /// <summary>
    /// Một lớp che màu bọc quanh ball. Nhiều lớp xếp chồng được — ví dụ Camouflage bọc ngoài Hidden bọc
    /// ngoài màu thật là 3 lớp. Quy tắc: <b>lớp ngoài cùng còn hoạt động là lớp duy nhất có hiệu lực</b>
    /// (màu hiển thị, chặn click, hình ảnh); mọi lớp bên trong nằm im cho tới khi nó trở thành lớp ngoài.
    ///
    /// Không dùng thứ tự modifier trong metaData để quyết định: thứ tự đó do designer xếp primary/extra
    /// nên không đáng tin, đảo thứ tự sẽ ra hai kết quả khác nhau.
    /// </summary>
    public interface IColorMaskMoverModifier
    {
        /// <summary>Càng lớn càng ở lớp ngoài. Xem <see cref="MaskLayers"/>.</summary>
        int MaskLayer { get; }

        /// <summary>Lớp này còn che hay đã bị bóc.</summary>
        bool IsMaskActive { get; }

        /// <summary>Màu lớp này hiển thị khi nó là lớp ngoài cùng. -1 = ẩn hoàn toàn.</summary>
        int MaskedColorId { get; }

        /// <summary>Một lớp bên ngoài vừa bị bóc — lớp này có thể đã trở thành lớp ngoài cùng.</summary>
        void OnOuterMaskRemoved();
    }

    public static class MaskLayers
    {
        public const int Hidden = 10;
        public const int Camouflage = 20;
    }
}
