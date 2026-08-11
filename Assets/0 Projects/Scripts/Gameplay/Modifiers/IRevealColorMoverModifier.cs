namespace BallSort.Gameplay
{
    /// <summary>
    /// Một modifier có thể thay hẳn màu gốc của ball lúc runtime. Khác <see cref="IColorMaskMoverModifier"/>
    /// ở chỗ đây không phải lớp che tạm: màu mới trở thành màu THẬT của ball
    /// (<see cref="Mover.TrueColorId"/>), nên Remove Color booster và luật hoàn thành holder đều theo nó.
    ///
    /// Tồn tại vì <c>LevelData</c> mà runtime đang chạy là instance nằm trong cache của LiveOps
    /// (xem <c>LevelLoader.Load</c>): ghi thẳng vào <c>MoverData.colorId</c> sẽ rò rỉ sang lần chơi lại.
    /// </summary>
    public interface IRevealColorMoverModifier : IMoverModifier
    {
        bool HasRevealedColor { get; }

        int RevealedColorId { get; }
    }
}
