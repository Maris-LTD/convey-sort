using System.Collections.Generic;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Các phép tính và phép sửa trên bảng lộ diện của camouflage. Cửa sổ chỉ là view; mọi thay đổi dữ
    /// liệu (Undo + SetDirty trên <see cref="MapAuthoringContext"/>) đi qua đây — giống
    /// <see cref="IMoverAuthoringService"/>.
    /// </summary>
    public interface ICamouflageAuthoringService
    {
        /// <summary>Số camo ball trên map theo từng màu (khoá = colorId của chính camo ball).</summary>
        Dictionary<int, int> CountCamoBallsByColor(MapAuthoringContext context);

        /// <summary>
        /// Số ball thường trên map theo từng màu — không camo và KHÔNG star. Star ball bị loại vì nó chỉ
        /// vào được Star holder, nên nó không bao giờ xếp chung holder với camo ball cùng màu.
        /// </summary>
        Dictionary<int, int> CountOrdinaryBallsByColor(MapAuthoringContext context);

        /// <summary>
        /// Tạo group cho mọi màu camo đang có trên map và xoá group của màu không còn camo ball nào.
        /// Giữ nguyên <c>reveals</c> của các group cũ.
        /// </summary>
        void RebuildGroups(MapAuthoringContext context);

        /// <summary>Pad/trim hàng đợi của một màu cho khớp số camo ball trên map.</summary>
        void SyncRevealCount(MapAuthoringContext context, int camoColorId);

        void SyncAllRevealCounts(MapAuthoringContext context);

        /// <summary>Ghi một màu vào toàn bộ entry trong khoảng [start, start+count).</summary>
        void FillRange(MapAuthoringContext context, int camoColorId, int start, int count, int colorId);

        /// <summary>Tổng số ball mỗi màu SAU KHI mọi camo ball đã lột, tách riêng thường và star.</summary>
        RevealTotals ComputePostRevealTotals(MapAuthoringContext context);

        /// <summary>
        /// Sức chứa holder THƯỜNG, dùng để chia block hiển thị và kiểm bội số; -1 nếu map không có
        /// holder thường nào. Star holder bị loại ra vì nó có sức chứa riêng.
        /// </summary>
        int ResolveHolderCapacity(MapAuthoringContext context, out bool mixedCapacities);

        /// <summary>Sức chứa Star holder trên map; -1 nếu map không có Star holder nào.</summary>
        int ResolveStarHolderCapacity(MapAuthoringContext context);
    }

    /// <summary>
    /// Tổng ball theo màu, tách làm hai rổ. Star ball và ball thường KHÔNG bao giờ hoàn thành chung một
    /// holder — <c>MoverReceptionValidator</c> chặn theo ExclusiveKey, star ball chỉ vào Star holder — nên
    /// hai rổ này có mốc bội số khác nhau và cộng gộp lại là con số vô nghĩa.
    /// </summary>
    public readonly struct RevealTotals
    {
        public readonly Dictionary<int, int> Normal;
        public readonly Dictionary<int, int> Star;

        public RevealTotals(Dictionary<int, int> normal, Dictionary<int, int> star)
        {
            Normal = normal;
            Star = star;
        }
    }
}
