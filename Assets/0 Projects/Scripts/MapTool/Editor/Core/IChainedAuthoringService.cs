using System.Collections.Generic;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Thao tác author cụm Chained trên selection hiện tại. Designer chỉ cần chọn trọn 2..4 hàng liền nhau
    /// trong một Park; service tự cấp groupId chưa dùng và gán order theo thứ tự hàng, thay vì điền tay
    /// từng ball (rất dễ sai order — thứ mà runtime dựa vào để bắc dây và ngắt xích).
    /// </summary>
    public interface IChainedAuthoringService
    {
        /// <summary>groupId nhỏ nhất chưa dùng trong toàn map.</summary>
        int NextFreeGroupId(MapAuthoringContext context);

        /// <summary>Biến selection thành một cụm. false + <paramref name="error"/> khi selection không hợp lệ.</summary>
        bool Chain(MapAuthoringContext context, IReadOnlyList<MoverRef> targets, out string error);

        /// <summary>Gỡ mechanic Chained khỏi mọi ball trong selection. true nếu có gỡ được gì.</summary>
        bool Unchain(MapAuthoringContext context, IReadOnlyList<MoverRef> targets);
    }
}
